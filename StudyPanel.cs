using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Interop;
using System.Windows.Media;

namespace AsistentePC;

// Panel aparte con las herramientas de estudio. No roba el foco: tu selección se conserva
class StudyPanel : Window
{
    [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr h, int i);
    [DllImport("user32.dll")] static extern int SetWindowLong(IntPtr h, int i, int v);

    public StudyPanel(Action<string> run)
    {
        Width = 300; SizeToContent = SizeToContent.Height;
        WindowStyle = WindowStyle.None; ResizeMode = ResizeMode.NoResize;
        Topmost = true; ShowInTaskbar = false; ShowActivated = false;
        Background = new SolidColorBrush(Color.FromRgb(13, 8, 33));
        var grid = new UniformGrid { Columns = 2, Margin = new Thickness(8) };
        foreach (var (label, command) in new[]
        {
            ("Modo estudio", "modo estudio"), ("Terminar", "termina"),
            ("Avisar en 10 min", "avisame en 10 minutos"), ("Avisar en 30 min", "avisame en 30 minutos"),
            ("Resumir", "resume esto"), ("Explicar", "explica esto"),
            ("Corregir ortografía", "corrige esto"), ("Mejorar redacción", "mejora esto"),
            ("Traducir a inglés", "traduce esto al inglés"), ("Anotar", "anota esto"),
            ("Mis apuntes", "mis apuntes"), ("Mis tareas", "mis tareas"),
            ("Examen de práctica", "examen"), ("¿Qué me toca hoy?", "que me toca hoy"),
            ("Editar horario", "editar horario"), ("Cerrar", "")
        })
        {
            var button = new Button { Content = label, Margin = new Thickness(4), Padding = new Thickness(6, 8, 6, 8),
                Background = new SolidColorBrush(Color.FromRgb(16, 34, 48)), Foreground = Brushes.White, BorderBrush = Brushes.DeepSkyBlue };
            button.Click += (_, _) => { if (command == "") Hide(); else run(command); };
            grid.Children.Add(button);
        }
        Content = new Border { BorderBrush = Brushes.DeepSkyBlue, BorderThickness = new Thickness(2), Child = grid };
        Loaded += (_, _) => { var a = SystemParameters.WorkArea; Left = a.Right - ActualWidth - 120; Top = a.Bottom - ActualHeight - 20; };
    }

    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);
        var h = new WindowInteropHelper(this).Handle;
        SetWindowLong(h, -20, GetWindowLong(h, -20) | 0x08000000 | 0x80);
    }
}
