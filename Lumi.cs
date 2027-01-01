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
    static int secret;               // juego de adivinar
    static DateTime? started;        // cronómetro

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

        if (secret > 0 && int.TryParse(said, out var guess))
        {
            if (guess < secret) return Pick("mas", "Más alto.", "Sube un poco.", "Te quedaste corto.");
            if (guess > secret) return Pick("menos", "Más bajo.", "Baja un poco.", "Te pasaste.");
            secret = 0;
            return Pick("gana", "¡Correcto! Ganaste.", "¡Eso! Adivinaste.", "¡Bien jugado! Era ese.");
        }

        switch (said)
        {
            case "hola" or "holi" or "ola" or "hey" or "buenas" or "que onda" or "que tal" or "saludos" or "hola que tal" or "lumi":
                return Pick("hola", "¡Hola! ¿Qué tal?", "¡Hey! ¿Cómo va todo?", "¡Buenas! ¿Qué hacemos hoy?", "¡Hola, hola! Aquí estoy.", "¡Qué gusto verte! ¿En qué te ayudo?");
            case "como estas" or "como te va" or "que haces" or "hola como estas":
                return Pick("estas", "Muy bien, lista para ayudar. ¿Y tú?", "Aquí, esperando tu próxima idea. ¿Cómo estás tú?", "¡Con mucha energía! ¿Qué tal tu día?");
            case "quien eres" or "como te llamas" or "cual es tu nombre" or "que eres" or "presentate":
                return Pick("quien", "Soy Lumi, tu asistente.", "Me llamo Lumi y vivo en tu pantalla.", "¡Lumi, a tus órdenes!", "Soy Lumi, la mascota que te ayuda con tu PC.");
            case "que puedes hacer" or "que sabes hacer":
                return Pick("puedo", "Abro apps, llevo tus tareas, cuento chistes y mucho más. Escribe \"ayuda\".", "Bastante: escribe \"ayuda\" y te muestro la lista.");
            case "gracias" or "muchas gracias":
                return Pick("gracias", "¡Con gusto!", "Para eso estoy.", "¡De nada!", "Cuando quieras.");
            case "adios" or "bye" or "hasta luego" or "nos vemos":
                return Pick("adios", "¡Hasta luego!", "Nos vemos pronto.", "¡Que te vaya bien!");
            case "te quiero":
                return Pick("quiero", "¡Qué lindo! Me alegra ayudarte.", "Gracias, me sacaste una sonrisa.");
            case "cuentame un chiste" or "dime un chiste" or "chiste" or "otro chiste":
                return Pick("chiste", "¿Qué le dice un bit al otro? Nos vemos en el bus.",
                    "¿Por qué la computadora fue al médico? Porque tenía un virus.",
                    "¿Qué hace una abeja en el gimnasio? Zum-ba.",
                    "¿Por qué el libro de mate está triste? Tiene muchos problemas.",
                    "¿Qué le dice una pared a la otra? Nos vemos en la esquina.");
            case "dime una adivinanza" or "adivinanza":
                return Pick("adivinanza", "Tiene agujas pero no cose. ¿Qué es? (el reloj)",
                    "Cuanto más le quitas, más grande es. ¿Qué es? (un hoyo)",
                    "Tiene teclas pero no abre puertas. ¿Qué es? (el teclado o un piano)");
            case "dime un dato curioso" or "dato curioso":
                return Pick("dato", "Los pulpos tienen tres corazones.", "Un día en Venus dura más que su año.",
                    "La miel bien guardada puede durar muchísimos años.", "Los tiburones existen desde antes que los árboles.");
            case "motivame" or "dame animos" or "frase del dia":
                return Pick("animo", "Un paso pequeño hoy también cuenta.", "Empieza por cinco minutos; lo demás viene solo.", "Vas mejor de lo que crees. Sigue.");
            case "tira una moneda" or "cara o cruz":
                return random.Next(2) == 0 ? "Salió cara." : "Salió cruz.";
            case "tira un dado":
                return $"Salió {random.Next(1, 7)}.";
            case "juguemos" or "adivina el numero" or "juego":
                secret = random.Next(1, 101);
                return "Pensé un número del 1 al 100. Adivínalo.";
            case "me rindo" when secret > 0:
                var was = secret; secret = 0;
                return $"Era el {was}. ¡A la próxima!";
            case "inicia cronometro" or "iniciar cronometro":
                started = DateTime.Now;
                return "Cronómetro en marcha.";
            case "para cronometro" or "deten cronometro" or "detener cronometro":
                if (started is not DateTime begin) return "No hay un cronómetro en marcha.";
                var time = DateTime.Now - begin; started = null;
                return $"Fueron {(int)time.TotalMinutes} minutos y {time.Seconds} segundos.";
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

    static List<string> Tasks()
    {
        var file = Path.Combine(Folder, "tareas.txt");
        return File.Exists(file) ? File.ReadAllLines(file).ToList() : new();
    }

    public static string Password()
    {
        const string letters = "abcdefghijkmnpqrstuvwxyzABCDEFGHJKLMNPQRSTUVWXYZ23456789#$%&*";
        return new string(Enumerable.Range(0, 16).Select(_ => letters[RandomNumberGenerator.GetInt32(letters.Length)]).ToArray());
    }
}
