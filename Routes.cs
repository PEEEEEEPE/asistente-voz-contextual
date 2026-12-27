namespace AsistentePC;

// Convierte "Configuración → Hora e idioma → Idioma y región" en la página de Windows
static class Routes
{
    // Para agregar una: nombre sin tildes = página ms-settings
    static readonly Dictionary<string, string> Pages = new()
    {
        ["idioma y region"] = "regionlanguage", ["fecha y hora"] = "dateandtime",
        ["voz"] = "speech", ["escritura"] = "typing", ["pantalla"] = "display",
        ["sonido"] = "sound", ["bluetooth"] = "bluetooth", ["wi-fi"] = "network-wifi",
        ["wifi"] = "network-wifi", ["red e internet"] = "network-status",
        ["fondo"] = "personalization-background", ["colores"] = "colors",
        ["personalizacion"] = "personalization", ["barra de tareas"] = "taskbar",
        ["aplicaciones instaladas"] = "appsfeatures", ["aplicaciones predeterminadas"] = "defaultapps",
        ["inicio"] = "startupapps", ["notificaciones"] = "notifications",
        ["almacenamiento"] = "storagesense", ["energia"] = "powersleep",
        ["microfono"] = "privacy-microphone", ["windows update"] = "windowsupdate",
        ["acerca de"] = "about", ["mouse"] = "mousetouchpad"
    };

    static string Plain(string s) => s.ToLowerInvariant().Trim(' ', '.', '!')
        .Replace('á', 'a').Replace('é', 'e').Replace('í', 'i').Replace('ó', 'o').Replace('ú', 'u');

    // Devuelve null si el texto no es una ruta. Varias rutas se separan con ";"
    public static List<string>? Commands(string text)
    {
        if (!text.Contains('→') && !text.Contains('>')) return null;
        // No confundir texto para escribir o buscar con una ruta
        if (System.Text.RegularExpressions.Regex.IsMatch(Plain(text), @"^(escrib|copia|busca|pon|anota|ia )")) return null;
        var commands = new List<string>();
        foreach (var route in text.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var steps = route.Split(new[] { '→', '>' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (steps.Length == 0) continue;
            if (Plain(steps[0]).EndsWith("configuracion"))
                commands.Add("abrir ms-settings:" + Pages.GetValueOrDefault(Plain(steps[^1]), ""));
            else commands.AddRange(steps.Select(s => "pulsar " + s));
        }
        return commands;
    }
}
