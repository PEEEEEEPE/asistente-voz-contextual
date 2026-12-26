using System.Text.RegularExpressions;

namespace AsistentePC;

// Traduce la forma de hablar a los comandos de la app. Para enseñarle más, agrega palabras aquí.
static class Words
{
    // Relleno que se ignora al principio
    const string Filler = "porfa|porfis|por favor|oye|hey|ey|ahora|luego|despues|quiero que|quiero|necesito|puedes|podes|me|que";

    // El orden importa: las frases largas van antes que las cortas
    static readonly (string Command, string Ways)[] Verbs =
    {
        ("seleccionar todo", "seleccionar todo|selecciona todo|seleccioname todo|marca todo|marcar todo|sombrea todo"),
        ("pegar en ", "pegar en|pega en|pegame en|pegalo en|pegar dentro de"),
        ("pegar", "pegar|pega|pegame|pegalo"),
        ("copiar", "copiar|copia|copiame|copialo"),
        ("abrir ", "abrir|abre|abreme|abri|abrime|abras|inicia|iniciar|iniciame|lanza|lanzar|ejecuta|ejecutar|arranca|metete a|entra a|entra en"),
        ("escribir ", "escribir|escribe|escribeme|escribi|escribime|pon|poner|ponme|anota|anotar|apunta|redacta|teclea"),
        ("ir a ", "ir a|ve a|anda a|cambia a|cambiate a|pasate a|muestrame|enfoca"),
        ("clic ", "clic en|click en|dale clic en|dale click en|clic|click|presiona en|pulsa en"),
        ("esperar ", "esperar|espera|esperate|aguarda|pausa")
    };

    static readonly Dictionary<string, string> Programs = new()
    {
        ["bloc de notas"] = "bloc de notas|block de notas|blok de notas|blog de notas|bloc|notas|notepad",
        ["calculadora"] = "calculadora|calcu|calculador",
        ["explorador"] = "explorador|explorador de archivos|mis archivos|archivos|carpetas",
        ["chrome"] = "chrome|google chrome|google|crome",
        ["msedge"] = "edge|navegador|internet",
        ["paint"] = "paint|pain|dibujo",
        ["word"] = "word|wor|guord",
        ["excel"] = "excel|exel",
        ["configuracion"] = "configuracion|ajustes"
    };

    static string Plain(string s) => new(s.ToLowerInvariant().Select(c => c switch
    {
        'á' => 'a', 'é' => 'e', 'í' => 'i', 'ó' => 'o', 'ú' => 'u', _ => c
    }).ToArray());

    public static List<string> Understand(string text)
    {
        var verbs = string.Join("|", Verbs.Select(v => v.Ways));
        var result = new List<string>();
        foreach (var part in Regex.Split(text, @"\s*(?:;| y luego | y despu[eé]s )\s*", RegexOptions.IgnoreCase))
        {
            var rest = part.Trim();
            while (rest.Length > 0)
            {
                // Separa en " y " solo si sigue otra orden y no es texto a escribir
                var command = Translate(rest);
                var and = Regex.Match(Plain(rest), $@" y (?=(?:{verbs})\b)");
                if (and.Success && !command.StartsWith("escribir ") && (!command.StartsWith("copiar ") || command.StartsWith("copiar y ")))
                {
                    result.Add(Translate(rest[..and.Index]));
                    rest = rest[(and.Index + and.Length)..];
                }
                else { result.Add(command); break; }
            }
        }
        return result;
    }

    static string Translate(string text)
    {
        var skip = Regex.Match(Plain(text), $@"^(?:(?:{Filler})\b[\s,]*)*").Length;
        text = text[skip..].Trim();
        var plain = Plain(text);
        foreach (var (command, ways) in Verbs)
        {
            var match = Regex.Match(plain, $@"^(?:{ways})\b");
            if (!match.Success) continue;
            var arg = text[match.Length..].Trim();
            if (command is "escribir " or "copiar")
                return arg.Length == 0 ? command.Trim() : command.Trim() + " " + arg;

            arg = Regex.Replace(arg, @"[\s,]*\b(porfa|porfis|por favor)\b[\s.!]*$", "", RegexOptions.IgnoreCase);
            if (command is "clic " or "esperar ")
                return command + string.Join(" ", Regex.Matches(arg, @"\d+").Select(m => m.Value));
            if (command is "abrir ")
            {
                arg = Regex.Replace(arg, @"^(?:(?:el|la|los|las|un|una|programa|aplicacion|app)\s+)+", "", RegexOptions.IgnoreCase);
                arg = Program(arg);
            }
            return (command + arg).Trim();
        }
        return text;
    }

    // Reconoce el programa aunque tenga una o dos letras mal
    static string Program(string name)
    {
        var plain = Plain(name);
        var best = Programs
            .SelectMany(p => p.Value.Split('|').Select(way => (p.Key, Distance: Distance(plain, way), way.Length)))
            .OrderBy(x => x.Distance).First();
        int allowed = best.Length >= 8 ? 2 : best.Length >= 5 ? 1 : 0;
        return best.Distance <= allowed ? best.Key : name;
    }

    static int Distance(string a, string b)
    {
        var row = Enumerable.Range(0, b.Length + 1).ToArray();
        for (int i = 1; i <= a.Length; i++)
        {
            int diagonal = row[0];
            row[0] = i;
            for (int j = 1; j <= b.Length; j++)
            {
                int above = row[j];
                row[j] = Math.Min(Math.Min(row[j] + 1, row[j - 1] + 1), diagonal + (a[i - 1] == b[j - 1] ? 0 : 1));
                diagonal = above;
            }
        }
        return row[b.Length];
    }
}
