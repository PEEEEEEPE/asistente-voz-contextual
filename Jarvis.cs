using System.Diagnostics;
using System.IO;

namespace AsistentePC;

static class Jarvis
{
    // Va a la bandeja, la mira una vez y regresa a tu ventana
    public static async Task<string> Inbox(string tab, IntPtr back)
    {
        var url = tab switch { "Gmail" => "https://mail.google.com", "Instagram" => "https://www.instagram.com/direct/inbox/", _ => "https://web.whatsapp.com" };
        if (!Tabs.Select(tab)) Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        await Task.Delay(4000);
        var answer = await Screen.Ask($"Es mi bandeja de {tab}. Di de quién es cada mensaje visible y de qué trata, "
            + "máximo 6, primero los no leídos. Solo texto corrido, sin símbolos. Si no ves la bandeja, dilo.");
        if (back != IntPtr.Zero) Actions.SetForegroundWindow(back);
        return answer;
    }

    // Los últimos archivos de tu escritorio, descargas y documentos
    public static string Files()
    {
        var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        var options = new EnumerationOptions { IgnoreInaccessible = true };
        var names = new[] { Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
                Path.Combine(home, "Downloads"), Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) }
            .Where(Directory.Exists)
            .SelectMany(f => new DirectoryInfo(f).EnumerateFiles("*", options))
            .Where(f => f.Extension != ".lnk")
            .OrderByDescending(f => f.LastWriteTime).Take(6).Select(f => f.Name).ToList();
        return names.Count == 0 ? "No veo archivos recientes." : "Tus archivos más recientes: " + string.Join(". ", names);
    }
}
