using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Reflection;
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

        var url = json.RootElement.GetProperty("assets").EnumerateArray()
            .First(a => a.GetProperty("name").GetString() == "AsistentePC.exe")
            .GetProperty("browser_download_url").GetString()!;
        var exe = Environment.ProcessPath!;
        await File.WriteAllBytesAsync(exe + ".new", await http.GetByteArrayAsync(url));
        File.Move(exe, exe + ".old", true); // Windows permite renombrar un .exe abierto
        File.Move(exe + ".new", exe);
        Process.Start(new ProcessStartInfo(exe) { UseShellExecute = true });
        System.Windows.Application.Current.Shutdown();
        return "Actualizando...";
    }

    public static void CleanOld()
    {
        try { File.Delete(Environment.ProcessPath + ".old"); } catch { }
    }
}
