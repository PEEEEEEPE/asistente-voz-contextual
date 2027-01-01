using System.IO;
using System.Windows;

namespace AsistentePC;

// Antes de mandar tu pantalla o tus mensajes a internet, pide permiso
static class Privacy
{
    public static bool Allow(string url, string what)
    {
        if (Uri.TryCreate(url, UriKind.Absolute, out var address) && address.IsLoopback) return true; // IA local: no sale de la PC
        var host = address?.Host ?? url;
        var file = Path.Combine(Keys.Folder, "permisos.txt");
        var permit = what + " -> " + host;
        if (File.Exists(file) && File.ReadLines(file).Contains(permit)) return true;
        var answer = MessageBox.Show(
            $"Para responder, voy a enviar {what} a {host}.\n\nPuede incluir datos privados. ¿Lo permites?\n(Se recuerda tu \"Sí\". Para quitarlo, di \"borrar permisos\".)",
            "Permiso", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No);
        if (answer != MessageBoxResult.Yes) return false;
        Directory.CreateDirectory(Keys.Folder);
        File.AppendAllText(file, permit + "\n");
        return true;
    }

    public static void Forget() => File.Delete(Path.Combine(Keys.Folder, "permisos.txt"));

    public const string Summary = """
        TU PRIVACIDAD
          · Tu voz se envía a Groq solo si conectaste la IA.
          · Pantalla y mensajes: pido permiso antes de enviarlos.
          · Preguntas a la IA: incluyen el título de la ventana activa.
          · "pásate a mi teléfono" usa el servicio ntfy.sh.
          · Tu clave se guarda cifrada en tu usuario de Windows.
        """;
}
