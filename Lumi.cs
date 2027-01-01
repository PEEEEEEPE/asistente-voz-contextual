using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace AsistentePC;

// La personalidad de Lumi y todo lo que sabe hacer sin internet
static class Lumi
{
    public static string Folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AsistentePC");
    static readonly Random random = new();
    static readonly Dictionary<string, int> last = new();
    // Elige una frase distinta a la de la vez anterior
    static string Pick(string kind, params string[] options)
    {
        int previous = last.GetValueOrDefault(kind, -1), next = random.Next(options.Length);
        if (next == previous) next = (next + 1) % options.Length;
        last[kind] = next;
        return options[next];
    }

    static string Plain(string text)
    {
        var clean = new StringBuilder();
        foreach (var c in text.ToLowerInvariant().Replace("ñ", "#").Normalize(NormalizationForm.FormD))
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark) clean.Append(c);
        return string.Join(" ", clean.ToString().Replace('#', 'ñ').Split(new[] { ' ', ',', '¿', '?', '¡', '!' }, StringSplitOptions.RemoveEmptyEntries)).Trim('.');
    }

    // Devuelve null si no es algo que Lumi conteste por su cuenta
    public static string? Reply(string text)
    {
        var said = Plain(text);
        if (said.StartsWith("lumi ")) said = said[5..];
        if (said.EndsWith(" lumi")) said = said[..^5];

        if (Grades(said) is string grade) return grade;

        switch (said)
        {
            case "hola" or "holi" or "ola" or "hey" or "buenas" or "que onda" or "que tal" or "saludos" or "hola que tal" or "lumi":
                return Pick("hola", "¡Hola! ¿Qué tal?", "¡Hey! ¿Cómo va todo?", "¡Buenas! ¿Qué hacemos hoy?", "¡Hola, hola! Aquí estoy.", "¡Qué gusto verte! ¿En qué te ayudo?");
            case "como estas" or "como te va" or "que haces" or "hola como estas":
                return Pick("estas", "Muy bien, lista para ayudar. ¿Y tú?", "Aquí, esperando tu próxima idea. ¿Cómo estás tú?", "¡Con mucha energía! ¿Qué tal tu día?");
            case "quien eres" or "como te llamas" or "cual es tu nombre" or "que eres" or "presentate":
                return Pick("quien", "Soy Lumi, tu asistente.", "Me llamo Lumi y vivo en tu pantalla.", "¡Lumi, a tus órdenes!", "Soy Lumi, te ayudo a estudiar y trabajar.");
            case "que puedes hacer" or "que sabes hacer":
                return Pick("puedo", "Te ayudo a estudiar y trabajar: resumo, explico, corrijo textos y llevo tus tareas. Escribe \"ayuda\".", "Estudio y trabajo: escribe \"ayuda\" y te muestro la lista.");
            case "gracias" or "muchas gracias":
                return Pick("gracias", "¡Con gusto!", "Para eso estoy.", "¡De nada!", "Cuando quieras.");
            case "adios" or "bye" or "hasta luego" or "nos vemos":
                return Pick("adios", "¡Hasta luego!", "Nos vemos pronto.", "¡Que te vaya bien!");
            case "mis tareas" or "ver tareas":
                var list = Tasks();
                return list.Count == 0 ? "No tienes tareas pendientes." : "Tus tareas:\n" + string.Join("\n", list.Select((t, i) => $"{i + 1}. {t}"));
        }

        // "agrega tarea estudiar", "borra tarea 2": se guardan en tu PC
        var words = text.Trim().Split(' ', 3, StringSplitOptions.RemoveEmptyEntries);
        if (words.Length == 3 && Plain(words[1]) == "tarea")
        {
            var tasks = Tasks();
            if (Plain(words[0]) is "agrega" or "nueva" or "añade") tasks.Add(words[2]);
            else if (Plain(words[0]) is "borra" or "quita" && int.TryParse(words[2].Trim('.'), out var n) && n >= 1 && n <= tasks.Count) tasks.RemoveAt(n - 1);
            else return null;
            Directory.CreateDirectory(Folder);
            File.WriteAllLines(Path.Combine(Folder, "tareas.txt"), tasks);
            return "Listo. Tienes " + tasks.Count + " pendientes.";
        }
        return null;
    }

    // "promedio de 8 9 7.5" y "llevo 6.5 en el 60% y quiero 7"
    static string? Grades(string said)
    {
        var es = CultureInfo.InvariantCulture;
        var m = System.Text.RegularExpressions.Regex.Match(said, @"^(?:saca(?:me)? )?(?:el )?promedio(?: de)? ((?:\d+(?:\.\d+)?(?: y)? ?)+)$");
        if (m.Success)
        {
            var grades = m.Groups[1].Value.Split(' ', StringSplitOptions.RemoveEmptyEntries).Where(n => n != "y").Select(n => double.Parse(n, es)).ToList();
            return "Tu promedio es " + grades.Average().ToString("0.##", es) + ".";
        }
        m = System.Text.RegularExpressions.Regex.Match(said, @"^llevo (\d+(?:\.\d+)?) (?:en|de)(?: el| un)? (\d+) ?(?:%|por ciento)? y (?:quiero|necesito)(?: sacar)? (\d+(?:\.\d+)?)$");
        if (!m.Success) return null;
        double now = double.Parse(m.Groups[1].Value, es), done = double.Parse(m.Groups[2].Value, es), goal = double.Parse(m.Groups[3].Value, es);
        if (done <= 0 || done >= 100) return "El porcentaje que llevas debe estar entre 1 y 99.";
        var need = (goal * 100 - now * done) / (100 - done);
        if (need <= 0) return "Ya alcanzaste esa nota.";
        var text = $"Necesitas {need.ToString("0.##", es)} en el {(100 - done).ToString(es)} % que falta.";
        return goal <= 10 && need > 10 ? text + " En escala de 10 ya no alcanza." : text;
    }

    public static void SaveTasks(List<string> tasks)
    {
        Directory.CreateDirectory(Folder);
        File.WriteAllLines(Path.Combine(Folder, "tareas.txt"), tasks);
    }

    public static List<string> Tasks()
    {
        var file = Path.Combine(Folder, "tareas.txt");
        return File.Exists(file) ? File.ReadAllLines(file).ToList() : new();
    }
}
