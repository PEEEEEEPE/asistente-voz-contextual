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
        clic <x> <y>  |  pulsar <nombre de botón o menú>
        Archivo > Guardar como   (rutas en la app abierta)
        esperar <segundos>
        Encadena con ";" o " y luego ".
        buscar <algo>  |  buscar en youtube <algo>
        subir volumen  |  bajar volumen  |  silenciar
        captura
        revisar whatsapp  |  revisar correo
        leer (lo seleccionado)  |  callar
        minimizar  |  cerrar <ventana, o nada para la actual>
        ia <pedido libre>   (opcional, ver README)
        """;

    static readonly Dictionary<string, string> Aliases = new(StringComparer.OrdinalIgnoreCase)
    {
        ["bloc de notas"] = "notepad", ["block de notas"] = "notepad", ["calculadora"] = "calc", ["explorador"] = "explorer",
        ["paint"] = "mspaint", ["word"] = "winword", ["configuracion"] = "ms-settings:"
    };

    // Si la app no está instalada, se abre su página
    static readonly Dictionary<string, string> Sites = new(StringComparer.OrdinalIgnoreCase)
    {
        ["youtube"] = "https://youtube.com",
        ["gmail"] = "https://mail.google.com",
        ["whatsapp"] = "https://web.whatsapp.com",
        ["netflix"] = "https://netflix.com",
        ["tiktok"] = "https://tiktok.com",
        ["instagram"] = "https://instagram.com",
        ["facebook"] = "https://facebook.com",
        ["drive"] = "https://drive.google.com",
        ["classroom"] = "https://classroom.google.com",
        ["docs"] = "https://docs.google.com",
        ["maps"] = "https://maps.google.com",
        ["traductor"] = "https://translate.google.com",
        ["canva"] = "https://canva.com",
        ["chatgpt"] = "https://chatgpt.com",
        ["claude"] = "https://claude.ai",
        ["gemini"] = "https://gemini.google.com",
        ["github"] = "https://github.com",
        ["wikipedia"] = "https://es.wikipedia.org",
        ["duolingo"] = "https://duolingo.com",
        ["teams"] = "https://teams.microsoft.com",
        ["outlook"] = "https://outlook.live.com",
        ["twitch"] = "https://twitch.tv",
        ["twitter"] = "https://x.com",
        ["pinterest"] = "https://pinterest.com",
        ["spotify"] = "https://open.spotify.com",
        ["discord"] = "https://discord.com/app",
    };

    public static bool IsKnown(string name) => Aliases.ContainsKey(name) || Sites.ContainsKey(name)
        || new[] { "notepad", "calc", "mspaint", "explorer", "chrome", "msedge", "opera", "spotify", "steam",
            "discord", "excel", "powerpoint", "telegram", "zoom" }.Contains(name.ToLower());

    public static async Task Execute(string command)
    {
        var lower = command.ToLower();
        string Arg(int n) => command[n..].Trim();

        if (lower.StartsWith("abrir ")) { await Open(Arg(6)); await Task.Delay(2000); }
        else if (lower.StartsWith("ir a ")) { Focus(Arg(5)); await Task.Delay(400); }
        else if (lower.StartsWith("escribir ")) { Clipboard.SetText(Arg(9)); await Ctrl('V'); }
        else if (lower.StartsWith("copiar ")) Clipboard.SetText(Arg(7));
        else if (lower == "copiar") await Ctrl('C');
        else if (lower == "pegar") await Ctrl('V');
        else if (lower.StartsWith("pegar en ")) { await GoTo(Arg(9)); await Ctrl('V'); }
        else if (lower == "seleccionar todo") await Ctrl('A');
        else if (lower.StartsWith("clic "))
        {
            var p = Arg(5).Split(' ', StringSplitOptions.RemoveEmptyEntries);
            Click(int.Parse(p[0]), int.Parse(p[1]));
        }
        else if (lower.StartsWith("ajustes ")) await Settings(Arg(8).Split('>'));
        else if (lower.StartsWith("pulsar ")) await Ui.Press(Arg(7));
        else if (lower.StartsWith("esperar ")) await Task.Delay(TimeSpan.FromSeconds(int.Parse(Arg(8))));
        else if (lower.StartsWith("buscar seleccion")) { Web(Clipboard.GetText().Trim() + command[16..]); await Task.Delay(2000); }
        else if (lower.StartsWith("buscar ")) { Web(Arg(7)); await Task.Delay(2000); }
        else if (lower == "subir volumen") for (int i = 0; i < 5; i++) Press(0xAF);
        else if (lower == "bajar volumen") for (int i = 0; i < 5; i++) Press(0xAE);
        else if (lower == "silenciar") Press(0xAD);
        else if (lower == "leer")
        {
            Clipboard.Clear();
            await Ctrl('C');
            if (!Clipboard.ContainsText()) throw new ArgumentException("Selecciona primero el mensaje o correo.");
            Voice.Speak(Clipboard.GetText());
        }
        else if (lower == "callar") Voice.Stop();
        else if (lower.StartsWith("mensajes de ")) await Messages.Check(Arg(12));
        else if (lower.StartsWith("revisar "))
            await Pages.Check(lower.Contains("correo") || lower.Contains("gmail") ? "gmail" : "whatsapp");
        else if (lower == "captura") Press(0x5B, 0x2C); // Windows + Impr Pant
        else if (lower == "minimizar") ShowWindow(GetForegroundWindow(), 6);
        else if (lower == "cerrar pestaña") await Ctrl('W');
        else if (lower == "cerrar" || lower.StartsWith("cerrar "))
        {
            if (lower != "cerrar")
            {
                var tabName = Arg(7);
                if (await Background.Run(() => Tabs.Select(tabName))) { await Task.Delay(500); await Ctrl('W'); return; }
                Focus(Arg(7)); await Task.Delay(400);
            }
            var h = GetForegroundWindow();
            if (h != GetShellWindow()) PostMessage(h, 0x10, IntPtr.Zero, IntPtr.Zero); // cerrar como con la X
        }
        else throw new ArgumentException($"No entiendo \"{command}\". Escribe \"ayuda\".");
    }

    // Primero el enlace directo; si la laptop no lo admite, navega como lo harías tú
    static async Task Settings(string[] steps)
    {
        var page = Routes.Page(steps[^1]);
        if (page != null)
            try
            {
                Process.Start(new ProcessStartInfo("ms-settings:" + page) { UseShellExecute = true });
                await Task.Delay(1500);
                return;
            }
            catch (System.ComponentModel.Win32Exception) { }

        Press(0x5B, 0x49); // Windows + I
        await Task.Delay(2500);
        foreach (var step in steps.Skip(1)) await Ui.Press(step.Trim());
    }

    public static void Click(int x, int y)
    {
        SetCursorPos(x, y);
        mouse_event(2, 0, 0, 0, UIntPtr.Zero);
        mouse_event(4, 0, 0, 0, UIntPtr.Zero);
    }

    static async Task Open(string name)
    {
        var file = Aliases.GetValueOrDefault(name);
        if (file == null)
        {
            file = await Background.Run(() => FindApp(name)); // una sola vez
            if (file == null && await Background.Run(() => Tabs.Select(name))) return;
            file ??= await Background.Run(() => FindShortcut(name)) ?? Sites.GetValueOrDefault(name) ?? name;
        }
        try { Process.Start(new ProcessStartInfo(file) { UseShellExecute = true }); }
        catch (System.ComponentModel.Win32Exception) { Web(name); await Task.Delay(1000); }
    }

    // Si no lo encuentra, deja el nombre escrito en el buscador de Windows
    static async Task Search(string name)
    {
        keybd_event(0x5B, 0, 0, UIntPtr.Zero);
        keybd_event(0x53, 0, 0, UIntPtr.Zero); // Windows + S
        keybd_event(0x53, 0, 2, UIntPtr.Zero);
        keybd_event(0x5B, 0, 2, UIntPtr.Zero);
        await Task.Delay(800);
        Clipboard.SetText(name);
        await Ctrl('V');
    }

    // Busca en la misma lista de aplicaciones que muestra Windows
    static string? FindApp(string name)
    {
        if (name.IndexOfAny(new[] { '.', ':', '\\' }) >= 0) return null; // es una web o una ruta
        var words = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        try
        {
            dynamic shell = Activator.CreateInstance(Type.GetTypeFromProgID("Shell.Application")!)!;
            string? best = null;
            int length = int.MaxValue;
            foreach (dynamic app in shell.NameSpace("shell:AppsFolder").Items())
            {
                string title = app.Name;
                if (title.Length < length && words.All(w => title.Contains(w, StringComparison.OrdinalIgnoreCase)))
                {
                    best = @"shell:AppsFolder\" + (string)app.Path;
                    length = title.Length;
                }
            }
            return best;
        }
        catch { return null; } // si la laptop no lo permite, sigue con los accesos directos
    }

    // Busca el programa entre los accesos directos del menú Inicio
    static string? FindShortcut(string name)
    {
        var options = new EnumerationOptions { RecurseSubdirectories = true, IgnoreInaccessible = true };
        return new[] { Environment.SpecialFolder.StartMenu, Environment.SpecialFolder.CommonStartMenu,
                Environment.SpecialFolder.DesktopDirectory, Environment.SpecialFolder.CommonDesktopDirectory }
            .SelectMany(f => Directory.EnumerateFiles(Environment.GetFolderPath(f), "*", options))
            .Where(p => Path.GetExtension(p).ToLower() is ".lnk" or ".url" or ".bat")
            .Where(p => Path.GetFileNameWithoutExtension(p).Contains(name, StringComparison.OrdinalIgnoreCase))
            .OrderBy(p => Path.GetFileNameWithoutExtension(p).Length)
            .FirstOrDefault();
    }

    // Va a la ventana; si no está abierta, abre la app y espera a que aparezca
    public static async Task GoTo(string name)
    {
        try { Focus(name); }
        catch (ArgumentException)
        {
            await Open(name);
            for (int attempt = 0; ; attempt++)
            {
                await Task.Delay(1000);
                try { Focus(name); break; }
                catch (ArgumentException) when (attempt < 7) { }
            }
        }
        await Task.Delay(600);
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

    [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern IntPtr GetShellWindow();
    [DllImport("user32.dll")] static extern bool PostMessage(IntPtr h, uint msg, IntPtr w, IntPtr l);

    public static void Press(params byte[] keys)
    {
        foreach (var k in keys) keybd_event(k, 0, 0, UIntPtr.Zero);
        foreach (var k in keys.Reverse<byte>()) keybd_event(k, 0, 2, UIntPtr.Zero);
    }

    static void Web(string query)
    {
        var url = "https://www.google.com/search?q=";
        var lower = query.ToLower();
        if (lower.StartsWith("en youtube ") || lower.EndsWith(" en youtube"))
        {
            query = lower.StartsWith("en youtube ") ? query[11..] : query[..^11];
            url = "https://www.youtube.com/results?search_query=";
        }
        Process.Start(new ProcessStartInfo(url + Uri.EscapeDataString(query)) { UseShellExecute = true });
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
