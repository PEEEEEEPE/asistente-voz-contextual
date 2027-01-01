using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;

namespace AsistentePC;

public partial class MainWindow
{
    [StructLayout(LayoutKind.Sequential)]
    struct Power { public byte Line, Flag, Percent, Status; public int Life, FullLife; }
    [DllImport("kernel32.dll")] static extern bool GetSystemPowerStatus(out Power power);

    // Respuestas y utilidades sin internet. Devuelve true si la orden era de estas
    bool Extra(string text, string said)
    {
        var answer = Lumi.Reply(text);
        if (answer == null)
            switch (said)
            {
                case "bateria" or "cuanta bateria tengo" or "batería" or "cuánta batería tengo":
                    answer = GetSystemPowerStatus(out var p) && p.Percent <= 100
                        ? $"Tienes {p.Percent} % de batería." : "No detecto batería en esta PC.";
                    break;
                case "cuanto espacio tengo" or "cuánto espacio tengo":
                    var drive = new DriveInfo(Path.GetPathRoot(Environment.SystemDirectory)!);
                    answer = $"Quedan {drive.AvailableFreeSpace / 1_073_741_824} GB libres.";
                    break;
                case "crea una contraseña" or "nueva contraseña":
                    Clipboard.SetText(Lumi.Password());
                    answer = "Creé una contraseña segura y la copié. Pégala con Ctrl+V.";
                    break;
                case "sugerencia" or "reportar un error":
                    Process.Start(new ProcessStartInfo("https://github.com/PEEEEEEPE/asistente-voz-contextual/issues/new") { UseShellExecute = true });
                    answer = "Cuéntanos tu idea en la página que abrí.";
                    break;
                case "compartir lumi":
                    Clipboard.SetText("Prueba a Lumi, un asistente para Windows: https://github.com/PEEEEEEPE/asistente-voz-contextual/releases/latest");
                    answer = "Copié el enlace. Pégalo donde quieras compartirme.";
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
        if (bubble.IsVisible) { Mic.Cancel(); fan.Hide(); studyPanel?.Hide(); Hide(); bubble.Hide(); }
        else bubble.Show();
    }
}
