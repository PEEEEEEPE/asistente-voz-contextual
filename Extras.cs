using System.Diagnostics;
using System.IO;
using System.Windows;

namespace AsistentePC;

public partial class MainWindow
{
    // Respuestas y utilidades sin internet. Devuelve true si la orden era de estas
    bool Extra(string text, string said)
    {
        var answer = Lumi.Reply(text);
        if (answer == null)
            switch (said)
            {
                case "sugerencia" or "reportar un error":
                    Process.Start(new ProcessStartInfo("https://github.com/PEEEEEEPE/asistente-voz-contextual/issues/new") { UseShellExecute = true });
                    answer = "Cuéntanos tu idea en la página que abrí.";
                    break;
                case "panel" or "abre el panel" or "abrir panel" or "abre lumi":
                    OpenHub();
                    return true;
                case "deshacer" or "deshaz":
                    answer = Undo.Last();
                    break;
                case "compartir lumi":
                    Clipboard.SetText("Prueba a Lumi, un asistente para Windows: https://github.com/PEEEEEEPE/asistente-voz-contextual/releases/latest");
                    answer = "Copié el enlace. Pégalo donde quieras compartirme.";
                    break;
                case "cuenta las palabras" or "contar palabras" or "cuantas palabras son" or "cuántas palabras son":
                    var copied = Clipboard.ContainsText() ? Clipboard.GetText() : "";
                    var words = copied.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length;
                    answer = words > 0 ? $"Son {words} palabras." : "Primero copia el texto con Ctrl+C.";
                    break;
                case "mis apuntes" or "abre mis apuntes":
                    var notes = Path.Combine(AppContext.BaseDirectory, "apuntes.txt");
                    if (!File.Exists(notes)) { answer = "Aún no tienes apuntes. Selecciona un texto y di: anota esto."; break; }
                    Process.Start("notepad.exe", $"\"{notes}\"");
                    answer = "Abrí tus apuntes.";
                    break;
                default: return false;
            }
        Tell(answer);
        bubble.Face("feliz");
        return true;
    }

    // Ctrl+Alt+L: esconde o muestra la mascota
    void ToggleMascot()
    {
        if (InGame) return;
        if (bubble.IsVisible) { Mic.Cancel(); fan.Hide(); hub?.Hide(); Hide(); bubble.Hide(); }
        else bubble.Show();
    }
}
