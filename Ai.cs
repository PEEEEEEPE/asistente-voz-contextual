using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;

namespace AsistentePC;

// Opcional: cualquier API compatible con OpenAI (Ollama local, etc.)
static class Ai
{
    static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(90) };

    public static async Task<List<string>> Plan(string request)
    {
        var model = Environment.GetEnvironmentVariable("AI_MODEL")
            ?? throw new InvalidOperationException("IA apagada. Define AI_MODEL (ver README).");
        var url = Environment.GetEnvironmentVariable("AI_URL") ?? "http://localhost:11434/v1/chat/completions";
        using var message = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = JsonContent.Create(new
            {
                model,
                messages = new[]
                {
                    new { role = "system", content = "Convierte el pedido en comandos, uno por línea, sin explicar. Solo puedes usar:\n" + Actions.Help },
                    new { role = "user", content = request }
                }
            })
        };
        var key = Environment.GetEnvironmentVariable("AI_KEY");
        if (key != null) message.Headers.Authorization = new("Bearer", key);

        using var response = await Http.SendAsync(message);
        response.EnsureSuccessStatusCode();
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var text = json.RootElement.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString() ?? "";
        return text.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(l => !l.StartsWith("```")).ToList();
    }
}
