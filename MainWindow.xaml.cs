using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;

namespace AsistentePC;

public partial class MainWindow : Window
{
    [DllImport("user32.dll")] static extern bool RegisterHotKey(IntPtr h, int id, uint mod, uint vk);
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();

    IntPtr target;               // ventana donde estabas al pulsar el atajo
    List<string>? pending;       // plan de la IA esperando confirmación
    bool busy;

    public MainWindow()
    {
        // Sin aceleración por GPU: esta interfaz es simple y así usa menos memoria
        System.Windows.Media.RenderOptions.ProcessRenderMode = RenderMode.SoftwareOnly;
        InitializeComponent();
        Print("Listo. Escribe \"ayuda\" para ver los comandos.");
        Loaded += (_, _) => Input.Focus();
    }

    [DllImport("psapi.dll")] static extern bool EmptyWorkingSet(IntPtr process);

    // Al minimizar, libera memoria que no está usando
    protected override void OnStateChanged(EventArgs e)
    {
        base.OnStateChanged(e);
        if (WindowState != WindowState.Minimized) return;
        GC.Collect();
        using var me = System.Diagnostics.Process.GetCurrentProcess();
        EmptyWorkingSet(me.Handle);
    }

    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);
        var handle = new WindowInteropHelper(this).Handle;
        HwndSource.FromHwnd(handle).AddHook(Hook);
        // 3 = Ctrl + Alt, 0x20 = Espacio
        if (!RegisterHotKey(handle, 1, 3, 0x20)) Print("El atajo Ctrl+Alt+Espacio ya lo usa otra app.");
    }

    IntPtr Hook(IntPtr h, int msg, IntPtr w, IntPtr l, ref bool handled)
    {
        if (msg == 0x0312) // WM_HOTKEY
        {
            var current = GetForegroundWindow();
            if (current != h) target = current;
            WindowState = WindowState.Normal;
            Activate();
            Input.Focus();
            handled = true;
        }
        return IntPtr.Zero;
    }

    void Print(string text) { Log.AppendText(text + "\n"); Log.ScrollToEnd(); }
    void Drag(object s, MouseButtonEventArgs e) => DragMove();
    void CloseApp(object s, RoutedEventArgs e) => Close();
    void MinimizeApp(object s, RoutedEventArgs e) => WindowState = WindowState.Minimized;

    async void InputKey(object s, KeyEventArgs e)
    {
        if (e.Key != Key.Enter || busy) return;
        var text = Input.Text.Trim();
        if (text.Length == 0) return;
        Input.Clear();
        Print("> " + text);
        busy = true;
        try
        {
            if (pending != null)
            {
                var plan = pending;
                pending = null;
                if (text.ToLower() is "si" or "sí") await Run(plan);
                else Print("Plan cancelado.");
            }
            else if (text.ToLower() == "ayuda") Print(Actions.Help);
            else if (text.StartsWith("ia ", StringComparison.OrdinalIgnoreCase)) await AskAi(text[3..]);
            else
            {
                var commands = Words.Understand(text);
                try { await Run(commands); }
                // Si un pedido suelto no se entiende, lo interpreta la IA
                catch (Exception ex) when (commands.Count == 1 && Environment.GetEnvironmentVariable("AI_MODEL") != null)
                {
                    Print("No salió directo: " + ex.Message);
                    await AskAi(text);
                }
            }
        }
        catch (Exception ex) { Print("Error: " + ex.Message); }
        finally { busy = false; }
    }

    async Task AskAi(string request)
    {
        Print("Pensando...");
        var plan = await Ai.Plan(request);
        Print("La IA propone:\n  " + string.Join("\n  ", plan) + "\n¿Ejecutar? (si / no)");
        pending = plan;
    }

    async Task Run(List<string> commands)
    {
        if (target != IntPtr.Zero) Actions.SetForegroundWindow(target);
        WindowState = WindowState.Minimized;
        target = IntPtr.Zero;
        try
        {
            await Task.Delay(400);
            foreach (var c in commands)
            {
                await Actions.Execute(c);
                Print("Hecho: " + c);
            }
        }
        catch
        {
            WindowState = WindowState.Normal;
            throw;
        }
    }
}
