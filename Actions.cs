using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;

namespace AsistentePC;

static class Actions
{
    [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
    [DllImport("user32.dll")] static extern bool ShowWindow(IntPtr h, int cmd);
    [DllImport("user32.dll")] static extern bool IsIconic(IntPtr h);
    [DllImport("user32.dll")] static extern bool SetCursorPos(int x, int y);
    [DllImport("user32.dll")] static extern void mouse_event(uint f, int x, int y, uint d, UIntPtr e);
    [DllImport("user32.dll")] static extern void keybd_event(byte vk, byte scan, uint f, UIntPtr e);

    public const string Help = """
        abrir <programa, carpeta o web>
        ir a <parte del título de una ventana>
        escribir <texto>
        copiar <texto>      (guarda ese texto)
        copiar              (copia lo seleccionado)
        seleccionar todo
        pegar  |  pegar en <ventana>
        clic <x> <y>
        esperar <segundos>
        Encadena con ";" o " y luego ".
        ia <pedido libre>   (opcional, ver README)
        """;

    static readonly Dictionary<string, string> Aliases = new(StringComparer.OrdinalIgnoreCase)
    {
        ["bloc de notas"] = "notepad", ["block de notas"] = "notepad", ["calculadora"] = "calc", ["explorador"] = "explorer",
        ["paint"] = "mspaint", ["word"] = "winword", ["configuracion"] = "ms-settings:"
    };

    public static async Task Execute(string command)
    {
        var lower = command.ToLower();
        string Arg(int n) => command[n..].Trim();

        if (lower.StartsWith("abrir ")) { Open(Arg(6)); await Task.Delay(2000); }
        else if (lower.StartsWith("ir a ")) { Focus(Arg(5)); await Task.Delay(400); }
        else if (lower.StartsWith("escribir ")) { Clipboard.SetText(Arg(9)); await Ctrl('V'); }
        else if (lower.StartsWith("copiar ")) Clipboard.SetText(Arg(7));
        else if (lower == "copiar") await Ctrl('C');
        else if (lower == "pegar") await Ctrl('V');
        else if (lower.StartsWith("pegar en ")) { Focus(Arg(9)); await Task.Delay(400); await Ctrl('V'); }
        else if (lower == "seleccionar todo") await Ctrl('A');
        else if (lower.StartsWith("clic "))
        {
            var p = Arg(5).Split(' ', StringSplitOptions.RemoveEmptyEntries);
            SetCursorPos(int.Parse(p[0]), int.Parse(p[1]));
            mouse_event(2, 0, 0, 0, UIntPtr.Zero);
            mouse_event(4, 0, 0, 0, UIntPtr.Zero);
        }
        else if (lower.StartsWith("esperar ")) await Task.Delay(TimeSpan.FromSeconds(int.Parse(Arg(8))));
        else throw new ArgumentException($"No entiendo \"{command}\". Escribe \"ayuda\".");
    }

    static void Open(string name)
    {
        var file = Aliases.GetValueOrDefault(name) ?? FindShortcut(name) ?? name;
        Process.Start(new ProcessStartInfo(file) { UseShellExecute = true });
    }

    // Busca el programa entre los accesos directos del menú Inicio
    static string? FindShortcut(string name)
    {
        var options = new EnumerationOptions { RecurseSubdirectories = true, IgnoreInaccessible = true };
        return new[] { Environment.SpecialFolder.StartMenu, Environment.SpecialFolder.CommonStartMenu }
            .SelectMany(f => Directory.EnumerateFiles(Environment.GetFolderPath(f), "*.lnk", options))
            .Where(p => Path.GetFileNameWithoutExtension(p).Contains(name, StringComparison.OrdinalIgnoreCase))
            .OrderBy(p => Path.GetFileNameWithoutExtension(p).Length)
            .FirstOrDefault();
    }

    static void Focus(string title)
    {
        var window = Process.GetProcesses()
            .FirstOrDefault(p => p.MainWindowTitle.Contains(title, StringComparison.OrdinalIgnoreCase))
            ?? throw new ArgumentException($"No hay una ventana abierta con \"{title}\".");
        var h = window.MainWindowHandle;
        if (IsIconic(h)) ShowWindow(h, 9);
        SetForegroundWindow(h);
    }

    static async Task Ctrl(char key)
    {
        keybd_event(0x11, 0, 0, UIntPtr.Zero);
        keybd_event((byte)key, 0, 0, UIntPtr.Zero);
        keybd_event((byte)key, 0, 2, UIntPtr.Zero);
        keybd_event(0x11, 0, 2, UIntPtr.Zero);
        await Task.Delay(200);
    }
}
