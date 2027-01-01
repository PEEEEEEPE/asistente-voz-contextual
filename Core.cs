using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Security;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace AsistentePC;

// Lógica de estudio y trabajo que no depende de la ventana ni de internet

class Deliverable
{
    public string Title { get; set; } = "";
    public DateTime Due { get; set; }
    public List<Step> Steps { get; set; } = new();
    public string Reminded { get; set; } = "";
}
class Step { public string Text { get; set; } = ""; public bool Done { get; set; } public DateTime Day { get; set; } }
class Card
{
    public string Front { get; set; } = "";
    public string Back { get; set; } = "";
    public int Box { get; set; }                 // 0 a 4: más alto, se repite menos
    public DateTime Next { get; set; }
    public int Misses { get; set; }
}

static class Store
{
    public static string Folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AsistentePC");
    public static List<T> Load<T>(string name)
    {
        var file = Path.Combine(Folder, name + ".json");
        try { return File.Exists(file) ? JsonSerializer.Deserialize<List<T>>(File.ReadAllText(file)) ?? new() : new(); }
        catch (JsonException) { File.Copy(file, file + ".dañado", true); return new(); }
    }
    public static void Save<T>(string name, List<T> items)
    {
        Directory.CreateDirectory(Folder);
        var file = Path.Combine(Folder, name + ".json");
        File.WriteAllText(file + ".tmp", JsonSerializer.Serialize(items, new JsonSerializerOptions { WriteIndented = true }));
        File.Move(file + ".tmp", file, true);
    }
}

// Deshacer lo último que se borró o renombró
static class Undo
{
    static readonly Stack<(string What, Action Back)> done = new();
    public static void Add(string what, Action back) => done.Push((what, back));
    public static string Last()
    {
        if (done.Count == 0) return "No hay nada que deshacer.";
        var (what, back) = done.Pop();
        back();
        return "Deshice: " + what + ".";
    }
}

static class Dates
{
    static readonly string[] Months = { "enero", "febrero", "marzo", "abril", "mayo", "junio", "julio", "agosto", "septiembre", "octubre", "noviembre", "diciembre" };
    static readonly string[] Days = { "domingo", "lunes", "martes", "miercoles", "jueves", "viernes", "sabado" };

    static string Plain(string text) => text.ToLowerInvariant().Replace('á', 'a').Replace('é', 'e').Replace('í', 'i').Replace('ó', 'o').Replace('ú', 'u');

    // "el 15 de enero", "15/01", "mañana", "el viernes", "en 3 días"
    public static DateTime? Find(string text, DateTime today)
    {
        var t = Plain(text);
        today = today.Date;
        var m = Regex.Match(t, @"\b(\d{1,2}) de (" + string.Join("|", Months) + @"|setiembre)(?: (?:de |del )?(\d{4}))?");
        if (m.Success)
        {
            int month = m.Groups[2].Value == "setiembre" ? 9 : Array.IndexOf(Months, m.Groups[2].Value) + 1;
            return Make(int.Parse(m.Groups[1].Value), month, m.Groups[3].Value, today);
        }
        m = Regex.Match(t, @"\b(\d{1,2})[/-](\d{1,2})(?:[/-](\d{4}))?\b");
        if (m.Success) return Make(int.Parse(m.Groups[1].Value), int.Parse(m.Groups[2].Value), m.Groups[3].Value, today);
        if (Regex.IsMatch(t, @"\bpasado mañana\b")) return today.AddDays(2);
        if (Regex.IsMatch(t, @"\b(?<!por la )(?<!de la )mañana\b")) return today.AddDays(1);
        if (Regex.IsMatch(t, @"\bhoy\b")) return today;
        m = Regex.Match(t, @"\ben (\d{1,3}) (dia|semana)s?\b");
        if (m.Success) return today.AddDays(int.Parse(m.Groups[1].Value) * (m.Groups[2].Value == "semana" ? 7 : 1));
        m = Regex.Match(t, @"\b(" + string.Join("|", Days) + @")\b");
        if (m.Success)
        {
            int wait = (Array.IndexOf(Days, m.Groups[1].Value) - (int)today.DayOfWeek + 7) % 7;
            return today.AddDays(wait == 0 ? 7 : wait);
        }
        return null;
    }

    static DateTime? Make(int day, int month, string year, DateTime today)
    {
        int y = year.Length > 0 ? int.Parse(year) : today.Year;
        if (month < 1 || month > 12 || y < 2000 || y > 2200 || day < 1 || day > DateTime.DaysInMonth(y, month)) return null;
        var date = new DateTime(y, month, day);
        return year.Length == 0 && date < today ? date.AddYears(1) : date;
    }

    // Cada línea de un texto que trae una fecha
    public static List<(DateTime Due, string Line)> Detect(string text, DateTime today) =>
        text.Split(new[] { '\n', ';' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .SelectMany(line => Find(line, today) is DateTime date ? new[] { (date, line.Length > 90 ? line[..90] : line) } : Array.Empty<(DateTime, string)>())
            .ToList();
}

static class Planner
{
    // Pasos repartidos entre hoy y un día antes de la entrega
    public static List<Step> Split(IReadOnlyList<string> steps, DateTime today, DateTime due)
    {
        int free = Math.Max(0, (due.Date - today.Date).Days - 1);
        return steps.Select((s, i) => new Step { Text = s, Day = today.Date.AddDays(steps.Count < 2 ? 0 : (int)Math.Round(i * free / (double)(steps.Count - 1))) }).ToList();
    }

    public static readonly string[] Default = { "Leer la consigna y anotar lo que piden", "Reunir fuentes y apuntes", "Hacer el esquema", "Redactar el borrador", "Revisar, citar y corregir" };

    public static void Review(Card card, bool knew, DateTime today)
    {
        if (knew) card.Box = Math.Min(4, card.Box + 1);
        else { card.Box = 0; card.Misses++; }
        card.Next = today.Date.AddDays(new[] { 0, 1, 3, 7, 14 }[card.Box]);
    }

    // "pregunta | respuesta" o "pregunta: respuesta", una por línea
    public static List<Card> Cards(string text) => text.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
        .Select(line => Regex.Match(line, @"^(?:[-*•]|\d+[.)])?\s*(.+?)\s*(?:\||::|: |\t)\s*(.+?)\s*\|?$"))
        .Where(m => m.Success && m.Groups[1].Value.Trim('-', ' ').Length > 0 && m.Groups[2].Value.Trim('-', ' ').Length > 0)
        .Select(m => new Card { Front = m.Groups[1].Value.Trim('|', ' '), Back = m.Groups[2].Value.Trim() }).ToList();
}

// Citas en los tres formatos más pedidos. Autores separados con ";" como "Apellido, Nombre"
static class Cite
{
    public static string Format(string style, string authors, string year, string title, string source, string url)
    {
        var people = authors.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Select(a =>
        {
            var p = a.Split(',', 2, StringSplitOptions.TrimEntries);
            return p.Length == 2 ? (Last: p[0], First: p[1]) : (Last: p[0], First: "");
        }).ToList();
        string Initials(string first) => string.Join(" ", first.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(n => n[0] + "."));
        string End(string s) => s.Length == 0 || s.EndsWith('.') || s.EndsWith('?') || s.EndsWith('!') ? s : s + ".";
        string Join(params string[] parts) => string.Join(" ", parts.Where(p => p.Length > 0));
        title = title.Trim().TrimEnd('.'); source = source.Trim().TrimEnd('.'); url = url.Trim(); year = year.Trim();

        if (style == "IEEE")
        {
            var names = people.Select(p => Join(Initials(p.First), p.Last)).ToList();
            var who = names.Count < 3 ? string.Join(" and ", names) : string.Join(", ", names.Take(names.Count - 1)) + ", and " + names[^1];
            var rest = string.Join(", ", new[] { source, year }.Where(p => p.Length > 0));
            return Join(who.Length > 0 ? who + "," : "", "\"" + title + ",\"", End(rest), url.Length > 0 ? "[Online]. Available: " + url : "");
        }
        if (style == "MLA")
        {
            var who = people.Count == 0 ? "" : string.Join(", ", new[] { people[0].Last, people[0].First }.Where(p => p.Length > 0));
            if (people.Count == 2) who += ", and " + Join(people[1].First, people[1].Last);
            else if (people.Count > 2) who += ", et al.";
            var rest = string.Join(", ", new[] { source, year, url }.Where(p => p.Length > 0));
            return Join(End(who), "\"" + title + ".\"", End(rest));
        }
        var list = people.Select(p => p.First.Length > 0 ? p.Last + ", " + Initials(p.First) : p.Last).ToList();
        var author = list.Count < 2 ? string.Join("", list) : string.Join(", ", list.Take(list.Count - 1)) + ", & " + list[^1];
        var date = "(" + (year.Length > 0 ? year : "s. f.") + ").";
        return author.Length > 0 ? Join(End(author), date, End(title), End(source), url) : Join(End(title), date, End(source), url);
    }
}

// Tapa claves, tarjetas y teléfonos antes de enviar texto a la IA, y los devuelve en la respuesta
static class Redact
{
    static readonly Regex Secret = new(
        @"gsk_\w{10,}|sk-[\w-]{16,}|gh[pousr]_\w{20,}|(?<=(?:contraseña|password|clave)\s*[:=]\s*)\S+|\b(?:\d[ -]?){12,18}\d\b|(?<![\w/])(?:\+\d{1,3}[ -]?)?\b\d{4}[ -]?\d{4}\b(?![\w/])",
        RegexOptions.IgnoreCase);

    public static (string Text, List<string> Hidden) Hide(string text, List<string>? hidden = null)
    {
        hidden ??= new();
        var clean = Secret.Replace(text, m =>
        {
            // 2025-2026 es un rango de años, no un teléfono
            if (Regex.IsMatch(m.Value, @"^(19|20)\d\d[ -]?(19|20)\d\d$")) return m.Value;
            hidden.Add(m.Value);
            return $"[OCULTO{hidden.Count}]";
        });
        return (clean, hidden);
    }

    public static string Restore(string text, List<string> hidden)
    {
        for (int i = 0; i < hidden.Count; i++) text = text.Replace($"[OCULTO{i + 1}]", hidden[i]);
        return text;
    }
}

static class Files
{
    static readonly string[] Readable = { ".txt", ".md", ".docx", ".pdf", ".csv" };
    public static bool CanRead(string file) => Readable.Contains(Path.GetExtension(file).ToLowerInvariant());

    // Busca por nombre de proyecto en Documentos, Escritorio y Descargas
    public static List<string> Search(string word, IEnumerable<string> folders) => folders.Where(Directory.Exists)
        .SelectMany(f => Directory.EnumerateFiles(f, "*", new EnumerationOptions { RecurseSubdirectories = true, IgnoreInaccessible = true, MaxRecursionDepth = 4 }))
        .Where(f => Path.GetRelativePath(Path.GetPathRoot(f)!, f).Contains(word, StringComparison.OrdinalIgnoreCase))
        .OrderByDescending(File.GetLastWriteTime).Take(100).ToList();

    // Vista previa: nada se renombra hasta confirmar
    public static List<(string From, string To)> Preview(string folder, string prefix, string find, string replace, bool number)
    {
        var plan = new List<(string, string)>();
        var taken = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        int n = 1;
        foreach (var file in Directory.GetFiles(folder).OrderBy(f => f, StringComparer.OrdinalIgnoreCase))
        {
            if ((File.GetAttributes(file) & (FileAttributes.Hidden | FileAttributes.System)) != 0) continue;
            var name = Path.GetFileNameWithoutExtension(file);
            if (find.Length > 0) name = name.Replace(find, replace, StringComparison.OrdinalIgnoreCase);
            name = prefix + (number ? $"{n++:00} " : "") + name;
            foreach (var c in Path.GetInvalidFileNameChars()) name = name.Replace(c, '-');
            var target = Path.Combine(folder, name.Trim() + Path.GetExtension(file));
            if (target == file || name.Trim().Length == 0) continue;
            var free = target;
            for (int i = 2; taken.Contains(free) || File.Exists(free); i++) free = Path.Combine(folder, $"{name.Trim()} ({i}){Path.GetExtension(file)}");
            taken.Add(free);
            plan.Add((file, free));
        }
        return plan;
    }

    public static void Rename(List<(string From, string To)> plan)
    {
        var moved = new List<(string From, string To)>();
        void Back() { foreach (var (from, to) in Enumerable.Reverse(moved)) if (File.Exists(to) && !File.Exists(from)) File.Move(to, from); }
        try { foreach (var step in plan) { File.Move(step.From, step.To); moved.Add(step); } }
        catch { Back(); throw; }
        Undo.Add($"renombrar {moved.Count} archivos", Back);
    }
}

static class Export
{
    public static void Docx(string file, string text)
    {
        File.Delete(file);
        using var zip = ZipFile.Open(file, ZipArchiveMode.Create);
        void Add(string name, string xml)
        {
            using var writer = new StreamWriter(zip.CreateEntry(name).Open(), new UTF8Encoding(false));
            writer.Write("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" + xml);
        }
        Add("[Content_Types].xml", "<Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\"><Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/><Default Extension=\"xml\" ContentType=\"application/xml\"/><Override PartName=\"/word/document.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.wordprocessingml.document.main+xml\"/></Types>");
        Add("_rels/.rels", "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\"><Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument\" Target=\"word/document.xml\"/></Relationships>");
        var body = string.Concat(text.Replace("\r", "").Split('\n').Select(line =>
            "<w:p><w:r><w:t xml:space=\"preserve\">" + SecurityElement.Escape(new string(line.Where(c => c >= ' ' || c == '\t').ToArray())) + "</w:t></w:r></w:p>"));
        Add("word/document.xml", "<w:document xmlns:w=\"http://schemas.openxmlformats.org/wordprocessingml/2006/main\"><w:body>" + body + "</w:body></w:document>");
    }

    // PDF sencillo de texto, carta, Helvetica 11
    public static void Pdf(string file, string text)
    {
        var latin = Encoding.Latin1;
        var lines = new List<string>();
        foreach (var raw in text.Replace("\r", "").Replace("\t", "    ").Split('\n'))
        {
            var line = raw.Replace('“', '"').Replace('”', '"').Replace('’', '\'').Replace('‘', '\'').Replace('–', '-').Replace('—', '-').Replace("•", "-").Replace("…", "...");
            while (line.Length > 88)
            {
                int cut = line.LastIndexOf(' ', 88);
                if (cut < 20) cut = 88;
                lines.Add(line[..cut]); line = line[cut..].TrimStart();
            }
            lines.Add(line);
        }
        var pages = lines.Chunk(46).ToList();
        var objects = new List<string> { "<< /Type /Catalog /Pages 2 0 R >>", "",
            "<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica /Encoding /WinAnsiEncoding >>" };
        var kids = new List<int>();
        foreach (var page in pages)
        {
            var content = "BT /F1 11 Tf 15 TL 72 730 Td " + string.Concat(page.Select(l => "(" + l.Replace("\\", "\\\\").Replace("(", "\\(").Replace(")", "\\)") + ") Tj T* ")) + "ET";
            objects.Add($"<< /Length {latin.GetByteCount(content)} >>\nstream\n{content}\nendstream");
            objects.Add($"<< /Type /Page /Parent 2 0 R /MediaBox [0 0 612 792] /Resources << /Font << /F1 3 0 R >> >> /Contents {objects.Count} 0 R >>");
            kids.Add(objects.Count);
        }
        objects[1] = $"<< /Type /Pages /Count {kids.Count} /Kids [{string.Join(" ", kids.Select(k => k + " 0 R"))}] >>";
        using var stream = File.Create(file);
        void Write(string s) { var bytes = latin.GetBytes(s); stream.Write(bytes); }
        var at = new List<long>();
        Write("%PDF-1.4\n");
        for (int i = 0; i < objects.Count; i++) { at.Add(stream.Position); Write($"{i + 1} 0 obj\n{objects[i]}\nendobj\n"); }
        long table = stream.Position;
        Write($"xref\n0 {objects.Count + 1}\n0000000000 65535 f \n" + string.Concat(at.Select(p => $"{p:0000000000} 00000 n \n")));
        Write($"trailer\n<< /Size {objects.Count + 1} /Root 1 0 R >>\nstartxref\n{table}\n%%EOF");
    }

    public static string Docx(string file) // leer el texto de un .docx
    {
        using var zip = ZipFile.OpenRead(file);
        using var reader = new StreamReader(zip.GetEntry("word/document.xml")!.Open());
        var xml = reader.ReadToEnd().Replace("</w:p>", "\n");
        return System.Net.WebUtility.HtmlDecode(Regex.Replace(xml, "<[^>]+>", ""));
    }
}

static class Chunks
{
    // Trozos que la IA puede leer enteros, cortando en espacios
    public static List<string> Of(string text, int size = 5500)
    {
        var parts = new List<string>();
        while (text.Length > size)
        {
            int cut = text.LastIndexOfAny(new[] { ' ', '\n' }, size);
            if (cut < size / 2) cut = size;
            parts.Add(text[..cut]); text = text[cut..].TrimStart();
        }
        if (text.Trim().Length > 0) parts.Add(text);
        return parts;
    }
}
