using System;
using System.IO;
using System.Linq;
using System.IO.Compression;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using UglyToad.PdfPig;

namespace AsistentePC;

/// <summary>
/// Utilidades locales para convertir apuntes y documentos en material de estudio.
/// No envía archivos a servicios externos.
/// </summary>
public static class StudyWorkTools
{
    public sealed record QuizQuestion(string Question, string Answer);
    public sealed record StudySummary(string Title, int WordCount, string Text, IReadOnlyList<string> KeyPoints);

    /// <summary>Extrae texto de PDF, TXT, Markdown y DOCX. Otros formatos se rechazan explícitamente.</summary>
    public static string ReadDocument(string path)
    {
        if (string.IsNullOrWhiteSpace(path)) throw new ArgumentException("Selecciona un archivo.", nameof(path));
        if (!File.Exists(path)) throw new FileNotFoundException("No se encontró el documento.", path);

        var extension = Path.GetExtension(path).ToLowerInvariant();
        return extension switch
        {
            ".txt" or ".md" or ".csv" => File.ReadAllText(path, Encoding.UTF8),
            ".pdf" => ReadPdf(path),
            ".docx" => ReadDocx(path),
            _ => throw new NotSupportedException("Formato no compatible. Usa PDF, DOCX, TXT, Markdown o CSV.")
        };
    }

    static string ReadPdf(string path)
    {
        var result = new StringBuilder();
        using var pdf = PdfDocument.Open(path);
        foreach (var page in pdf.GetPages())
        {
            if (!string.IsNullOrWhiteSpace(page.Text))
                result.AppendLine(page.Text);
            result.AppendLine();
        }
        return result.ToString().Trim();
    }

    static string ReadDocx(string path)
    {
        using var archive = ZipFile.OpenRead(path);
        var entry = archive.GetEntry("word/document.xml")
            ?? throw new InvalidDataException("El DOCX no contiene el documento principal.");
        using var stream = entry.Open();
        var xml = XDocument.Load(stream);
        XNamespace w = "http://schemas.openxmlformats.org/wordprocessingml/2006/main";
        return string.Join(Environment.NewLine,
            xml.Descendants(w + "p").Select(p =>
                string.Concat(p.Descendants(w + "t").Select(t => t.Value))));
    }

    /// <summary>Genera un resumen extractivo sencillo; no inventa datos ni sustituye la lectura.</summary>
    public static StudySummary Summarize(string title, string source, int maxKeyPoints = 7)
    {
        if (string.IsNullOrWhiteSpace(source)) throw new ArgumentException("El documento no contiene texto.");
        maxKeyPoints = Math.Clamp(maxKeyPoints, 1, 15);
        var sentences = Regex.Split(Regex.Replace(source, @"\s+", " ").Trim(), @"(?<=[.!?])\s+")
            .Where(s => s.Length >= 35).ToArray();

        var words = Regex.Matches(source.ToLowerInvariant(), @"[\p{L}\p{N}]{3,}")
            .Select(m => m.Value).ToArray();
        var stop = new HashSet<string>(new[] { "para", "como", "este", "esta", "desde", "hasta", "sobre", "entre", "cuando", "donde", "porque", "tambien", "pero", "que", "con", "por", "una", "uno", "los", "las", "del", "sin", "sus", "son", "ser", "the", "and", "for", "with", "that", "this" });
        var frequency = words.Where(w => !stop.Contains(w)).GroupBy(w => w)
            .ToDictionary(g => g.Key, g => g.Count());
        var ranked = sentences.Select((sentence, index) => new
            {
                Sentence = sentence.Trim(),
                Index = index,
                Score = Regex.Matches(sentence.ToLowerInvariant(), @"[\p{L}\p{N}]{3,}")
                    .Select(m => m.Value).Where(w => frequency.ContainsKey(w)).Sum(w => frequency[w])
            })
            .OrderByDescending(x => x.Score).ThenBy(x => x.Index)
            .Take(maxKeyPoints).OrderBy(x => x.Index)
            .Select(x => x.Sentence).ToArray();

        return new StudySummary(title, words.Length,
            string.Join(Environment.NewLine + Environment.NewLine, ranked), ranked);
    }

    /// <summary>Convierte líneas del tipo pregunta | respuesta en tarjetas editables.</summary>
    public static IReadOnlyList<QuizQuestion> MakeFlashcards(string notes)
    {
        return notes.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(line => Regex.Match(line.Trim(), @"^(?<q>.+?)\s*(?:\||::|\t)\s*(?<a>.+)$"))
            .Where(m => m.Success)
            .Select(m => new QuizQuestion(m.Groups["q"].Value.Trim(), m.Groups["a"].Value.Trim()))
            .Where(q => q.Question.Length > 0 && q.Answer.Length > 0)
            .ToArray();
    }

    /// <summary>Guarda un resumen como Markdown UTF-8 en la ubicación elegida por el usuario.</summary>
    public static void ExportSummaryMarkdown(StudySummary summary, string destination)
    {
        if (summary is null) throw new ArgumentNullException(nameof(summary));
        if (string.IsNullOrWhiteSpace(destination)) throw new ArgumentException("Indica dónde guardar el archivo.");
        var safeTitle = summary.Title.Replace("\r", " ").Replace("\n", " ").Trim();
        var content = new StringBuilder()
            .Append("# ").AppendLine(string.IsNullOrWhiteSpace(safeTitle) ? "Resumen de estudio" : safeTitle)
            .AppendLine()
            .Append("Palabras del documento: ").AppendLine(summary.WordCount.ToString())
            .AppendLine()
            .AppendLine("## Ideas principales")
            .AppendLine()
            .AppendLine(summary.Text)
            .AppendLine()
            .AppendLine("> Resumen automático extractivo: comprueba los puntos con el documento original.")
            .ToString();
        File.WriteAllText(destination, content, new UTF8Encoding(false));
    }
}
