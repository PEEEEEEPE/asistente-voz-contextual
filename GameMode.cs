using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Threading;

namespace AsistentePC;

public partial class MainWindow
{
    [StructLayout(LayoutKind.Sequential)] struct WinRect { public int Left, Top, Right, Bottom; }
    [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h, out WinRect r);
    [DllImport("user32.dll")] static extern int GetSystemMetrics(int i);
    [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr h, int i);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetClassName(IntPtr h, StringBuilder name, int max);
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);

    GamePill? pill;
    bool changing;
    bool InGame => pill?.IsVisible == true;

    void StartGameWatch()
    {
        var watch = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2) };
        watch.Tick += async (_, _) =>
        {
            var window = GetForegroundWindow();
            GetWindowThreadProcessId(window, out var pid);
            if (pid == Environment.ProcessId) return; // tocar la píldora no cambia nada
            bool full = IsFullScreen(window);
            if (changing || full == InGame) return;
            if (full)
            {
                pill ??= new GamePill(() => { target = GetForegroundWindow(); _ = Listen(); });
                fan.Hide(); studyPanel?.Hide(); bubble.Hide();
                changing = true;
                try
                {
                    await Ghost.Play(bubble.Left + 44, bubble.Top + 44,
                        System.Windows.SystemParameters.PrimaryScreenWidth / 2, 18, pill.Enter);
                }
                finally { changing = false; }
            }
            else
            {
                // De regreso: el fantasmita baja y vuelve a ser el cuadrito
                changing = true;
                pill!.Leave();
                try
                {
                    await Ghost.Play(System.Windows.SystemParameters.PrimaryScreenWidth / 2, 18,
                        bubble.Left + 44, bubble.Top + 44, () => { bubble.Show(); bubble.Face("feliz"); });
                }
                finally { changing = false; }
            }
        };
        watch.Start();
    }

    // Pantalla completa: cubre todo el monitor principal y no tiene barra de título
    static bool IsFullScreen(IntPtr window)
    {
        var name = new StringBuilder(64);
        GetClassName(window, name, 64);
        if (window == IntPtr.Zero || name.ToString() is "Progman" or "WorkerW") return false;
        if ((GetWindowLong(window, -16) & 0x00C00000) == 0x00C00000) return false;
        return GetWindowRect(window, out var r) && r.Left <= 0 && r.Top <= 0
            && r.Right >= GetSystemMetrics(0) && r.Bottom >= GetSystemMetrics(1);
    }
}
