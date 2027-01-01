using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;

namespace AsistentePC;

// Opcional: cualquier API compatible con OpenAI (Ollama local, etc.)
static class Ai
{
    static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(90) };

    // Responde preguntas en pocas frases
    public static string Context = ""; // ventana activa

    public static Task<string> Answer(string question) => Chat(
        $"Te llamas Lumi, una asistente amable. No repitas siempre las mismas frases. No puedes ver mensajes, correos ni apps del usuario: nunca afirmes lo que hay en ellos. Responde en español, claro y en máximo 3 frases. Si no sabes algo, dilo. Fecha y hora actual: {DateTime.Now:dd/MM/yyyy HH:mm}. {Context}", question);

    static readonly List<(string Role, string Text)> history = new();
    public static void Forget() => history.Clear();

    // Conversación con memoria de los últimos mensajes
    public static async Task<string> Chat(string instructions, string request)
    {
        var past = string.Join("\n", history.Select(h => $"{h.Role}: {h.Text}"));
        var answer = await Send(instructions + (past.Length > 0 ? "\nConversación anterior:\n" + past : ""), request);
        history.Add(("Alumno", request.Length > 1500 ? request[..1500] : request));
        history.Add(("Tú", answer.Length > 1500 ? answer[..1500] : answer));
        while (history.Count > 16) history.RemoveAt(0);
        return answer;
    }

    const string Backup = "openai/gpt-oss-20b";
    static readonly Dictionary<string, string> cache = new(StringComparer.OrdinalIgnoreCase);

    public static async Task<string> Send(string instructions, string request)
    {
        if (request.Length > 6000) request = request[..6000];
        // La hora cambia cada minuto: no forma parte de la clave
        var id = System.Text.RegularExpressions.Regex.Replace(instructions, @"\d\d/\d\d/\d{4} \d\d:\d\d", "") + "|" + request;
        bool timely = System.Text.RegularExpressions.Regex.IsMatch(request, "hora|hoy|fecha|d[ií]a", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        if (!timely && cache.TryGetValue(id, out var saved)) return saved;
        var model = Environment.GetEnvironmentVariable("AI_MODEL")
            ?? throw new InvalidOperationException("IA apagada. Define AI_MODEL (ver README).");
        var url = Environment.GetEnvironmentVariable("AI_URL") ?? (Environment.GetEnvironmentVariable("AI_KEY") != null
            ? "https://api.groq.com/openai/v1/chat/completions" : "http://localhost:11434/v1/chat/completions");
        var (safe, hidden) = Redact.Hide(instructions + "\u0001" + request);
        var halves = safe.Split('\u0001', 2);
        var models = url.StartsWith("https://api.groq.com/") && model != Backup ? new[] { model, Backup } : new[] { model };
        string reply = "";
        foreach (var name in models)
        {
            using var message = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = JsonContent.Create(new
                {
                    model = name,
                    messages = new[]
                    {
                        new { role = "system", content = halves[0] },
                        new { role = "user", content = halves[1] }
                    }
                }, options: new JsonSerializerOptions { DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull })
            };
            var key = Environment.GetEnvironmentVariable("AI_KEY");
            if (key != null) message.Headers.Authorization = new("Bearer", key);

            using var response = await Http.SendAsync(message);
            if (response.StatusCode == System.Net.HttpStatusCode.TooManyRequests && name != models[^1]) continue;
            response.EnsureSuccessStatusCode();
            using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            reply = json.RootElement.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString() ?? "";
            break;
        }
        reply = Redact.Restore(reply, hidden);
        if (cache.Count > 50) cache.Clear();
        if (!timely) cache[id] = reply;
        return reply;
    }

    static string previous = "";
    const string Guide = @"Entiende la intención aunque haya faltas, muletillas o frases indirectas.
Ejemplos: ""quiero oír música"" -> abrir spotify. ""está muy fuerte"" -> bajar volumen. ""tengo que hacer una carta"" -> abrir word.
Además de la lista puedes usar: modo estudio | termina | avisame en N minutos | recuerdame X en N minutos | examen X | que me toca hoy.
Si falta un dato importante, responde con R: y pregunta solo eso. No inventes órdenes que no pidieron.
Tú NO puedes ver mensajes ni correos: nunca digas si hay o no. Para eso responde solo la orden: revisar whatsapp, revisar correo o revisar instagram.
";

    public static async Task<List<string>> Plan(string request)
    {
        var context = previous.Length > 0 ? "Pedido anterior (solo contexto): " + previous + "\n" : "";
        previous = request;
        var text = await Send(Guide + context + Context + "\n" + "Convierte el pedido en comandos, uno por línea, sin explicar. Corrige faltas de ortografía. Para abrir programas de Windows usa el nombre del ejecutable (notepad, calc, mspaint, explorer). Si el pedido es una pregunta o charla y no una orden, responde solo una línea que empiece con R: con la respuesta breve en español. Para órdenes solo puedes usar:\n" + Actions.Help, request);
        // Las líneas que no son un comando pertenecen al "escribir" anterior
        string[] starts = { "abrir ", "ir a ", "escribir ", "copiar", "pegar", "seleccionar todo", "clic ", "pulsar ", "esperar ", "buscar ", "subir volumen", "bajar volumen", "modo estudio", "termina", "avisame", "recuerdame", "examen", "que me toca", "silenciar", "captura", "revisar ", "minimizar", "leer", "callar", "cerrar" };
        var plan = new List<string>();
        foreach (var line in text.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            if (line.StartsWith("```")) continue;
            bool isCommand = starts.Any(s => line.StartsWith(s, StringComparison.OrdinalIgnoreCase));
            if (!isCommand && plan.Count > 0 && plan[^1].StartsWith("escribir ", StringComparison.OrdinalIgnoreCase))
                plan[^1] += "\n" + line;
            else plan.Add(line);
        }
        return plan;
    }
}
