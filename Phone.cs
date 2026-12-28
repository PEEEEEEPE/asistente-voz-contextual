using System.IO;
using System.Net.Http;
using System.Security.Cryptography;

namespace AsistentePC;

// Une la PC y el teléfono con avisos de ntfy.sh y un código secreto
static class Phone
{
    static readonly HttpClient Http = new() { Timeout = Timeout.InfiniteTimeSpan };

    public static string Code()
    {
        var file = Path.Combine(AppContext.BaseDirectory, "telefono.txt");
        if (!File.Exists(file)) File.WriteAllText(file, "apc-" + Convert.ToHexString(RandomNumberGenerator.GetBytes(8)).ToLower());
        return File.ReadAllText(file).Trim();
    }

    public static async Task Send()
    {
        using var message = new HttpRequestMessage(HttpMethod.Post, $"https://ntfy.sh/{Code()}")
        { Content = new StringContent("Toca para abrir tu asistente") };
        message.Headers.Add("Click", $"https://peeeeeepe.github.io/asistente-voz-contextual/#{Code()}");
        (await Http.SendAsync(message)).EnsureSuccessStatusCode();
    }

    // Espera hasta que el teléfono pida volver
    public static async Task WaitReturn()
    {
        using var reader = new StreamReader(await Http.GetStreamAsync($"https://ntfy.sh/{Code()}-pc/json"));
        while (await reader.ReadLineAsync() is string line)
            if (line.Contains("\"event\":\"message\"")) return;
    }
}
