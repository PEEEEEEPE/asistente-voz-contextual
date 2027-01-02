using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;

namespace AsistentePC;

// Descarga la última versión publicada en TU repositorio y reemplaza el .exe
static class Update
{
    const string Latest = "https://api.github.com/repos/PEEEEEEPE/asistente-voz-contextual/releases/latest";

    public static async Task<string> Run()
    {
        using var http = new HttpClient();
        http.DefaultRequestHeaders.UserAgent.ParseAdd("AsistentePC");
        using var json = JsonDocument.Parse(await http.GetStringAsync(Latest));
        var tag = json.RootElement.GetProperty("tag_name").GetString()!;
        var mine = Assembly.GetExecutingAssembly().GetName().Version!.Build;
        if (int.Parse(tag.TrimStart('v')) <= mine) return "Ya tienes la última versión.";

        var asset = json.RootElement.GetProperty("assets").EnumerateArray()
            .First(a => a.GetProperty("name").GetString() == "AsistentePC.exe");
        var url = asset.GetProperty("browser_download_url").GetString()!;
        if (!url.StartsWith("https://github.com/PEEEEEEPE/asistente-voz-contextual/releases/download/", StringComparison.OrdinalIgnoreCase))
            return "La dirección de descarga no es la esperada. No se instaló.";
        var bytes = await http.GetByteArrayAsync(url);
        // La huella que publica GitHub debe coincidir: si no, no se instala
        var expected = asset.TryGetProperty("digest", out var digest) ? digest.GetString() : null;
        if (!string.Equals(expected, "sha256:" + Convert.ToHexString(SHA256.HashData(bytes)), StringComparison.OrdinalIgnoreCase))
            return "La descarga no pasó la verificación. No se instaló.";
        var exe = Environment.ProcessPath!;
        await File.WriteAllBytesAsync(exe + ".new", bytes);
        File.Move(exe, exe + ".old", true); // Windows permite renombrar un .exe abierto
        try { File.Move(exe + ".new", exe); }
        catch { File.Move(exe + ".old", exe); throw; }
        Process.Start(new ProcessStartInfo(exe) { UseShellExecute = true });
        System.Windows.Application.Current.Shutdown();
        return "Actualizando...";
    }

    public static void CleanOld()
    {
        try { File.Delete(Environment.ProcessPath + ".old"); } catch { }
    }
}
