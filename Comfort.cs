using System.IO;
using Microsoft.Win32;

namespace AsistentePC;

static class Comfort
{
    // Solo para tu usuario: no pide administrador
    public static void StartWithWindows(bool on)
    {
        using var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run");
        if (on) key.SetValue("AsistentePC", $"\"{Environment.ProcessPath}\"");
        else key.DeleteValue("AsistentePC", false);
    }

    // rutinas.txt (junto al .exe), una por línea:  modo clase = abre gmail; abre word
    public static string? Routine(string name)
    {
        var file = Path.Combine(AppContext.BaseDirectory, "rutinas.txt");
        if (!File.Exists(file)) return null;
        return File.ReadLines(file)
            .Select(l => l.Split('=', 2, StringSplitOptions.TrimEntries))
            .FirstOrDefault(p => p.Length == 2 && p[0].Equals(name, StringComparison.OrdinalIgnoreCase))?[1];
    }
}
