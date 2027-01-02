using System.IO;
using System.Windows.Threading;

namespace AsistentePC;

public partial class MainWindow
{
    static string ManualFile => Path.Combine(Keys.Folder, "sin-actualizar.on");
    int reminders; // avisos pendientes: reiniciar los borraría

    void StartAutoUpdate()
    {
        var timer = new DispatcherTimer { Interval = TimeSpan.FromMinutes(1) };
        timer.Tick += async (_, _) =>
        {
            if (File.Exists(ManualFile)) return;
            // Solo cuando no la estás usando
            if (busy || InGame || IsVisible || Mic.Recording || exam || pomodoro.IsEnabled || reminders > 0)
            {
                timer.Interval = TimeSpan.FromMinutes(5);
                return;
            }
            timer.Interval = TimeSpan.FromHours(4);
            busy = true;
            try { await Update.Run(); }
            catch { } // sin internet o descarga dañada: se intenta después
            finally { busy = false; }
        };
        timer.Start();
    }

    async Task ConnectAi()
    {
        Tell("Crea tu clave en la página de Groq y cópiala: me conecto sola.");
        try { if (await Keys.Connect()) Tell("IA conectada. Tu clave quedó cifrada."); }
        catch (Exception ex) { Tell(Friendly(ex)); }
    }

    // Órdenes de privacidad y configuración. Devuelve true si era una de ellas
    bool Setup(string said)
    {
        switch (said)
        {
            case "conectar ia": _ = ConnectAi(); break;
            case "desconectar ia": Keys.Disconnect(); Tell("IA desconectada y clave borrada."); break;
            case "privacidad": ShowPanel(); Print(Privacy.Summary); pending = null; break;
            case "borrar permisos": Privacy.Forget(); Tell("Listo, volveré a pedir permiso."); break;
            case "no actualizar solo":
                Directory.CreateDirectory(Keys.Folder); File.WriteAllText(ManualFile, "");
                Tell("Solo me actualizaré cuando me lo pidas."); break;
            case "actualizar solo": File.Delete(ManualFile); Tell("Me actualizaré solo."); break;
            default: return false;
        }
        return true;
    }
}
