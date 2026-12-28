using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;

namespace AsistentePC;

// Menú en abanico alrededor de la burbuja
class Fan : Window
{
    [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr h, int index);
    [DllImport("user32.dll")] static extern int SetWindowLong(IntPtr h, int index, int value);

    const double R = 160, Inner = 52, Outer = 150;
    readonly Canvas canvas = new();
    readonly (string Icon, string Text, Action Run)[] items;
    static readonly Brush Cyan = new SolidColorBrush(Color.FromRgb(79, 227, 255));

    public Fan(params (string, string, Action)[] options)
    {
        items = options;
        Width = Height = R * 2;
        WindowStyle = WindowStyle.None;
        AllowsTransparency = true;
        Background = Brushes.Transparent; // lo transparente deja pasar los clics
        Topmost = true;
        ShowInTaskbar = false;
        ShowActivated = false;
        Content = canvas;
    }

    public void Toggle(double centerX, double centerY)
    {
        if (IsVisible) { Hide(); return; }
        Left = centerX - R;
        Top = centerY - R;
        // Se abre hacia donde haya espacio en la pantalla
        var area = SystemParameters.WorkArea;
        bool right = centerX - R < area.Left, down = centerY - R < area.Top;
        double start = right ? (down ? 0 : 270) : (down ? 90 : 180);

        canvas.Children.Clear();
        double step = 90.0 / items.Length;
        for (int i = 0; i < items.Length; i++) Add(i, start + i * step + 1, step - 2);
        Show();
    }

    static Point Polar(double radius, double degrees)
    {
        double a = degrees * Math.PI / 180;
        return new Point(R + radius * Math.Cos(a), R + radius * Math.Sin(a));
    }

    void Add(int i, double from, double sweep)
    {
        var figure = new PathFigure { StartPoint = Polar(Inner, from), IsClosed = true };
        figure.Segments.Add(new LineSegment(Polar(Outer, from), true));
        figure.Segments.Add(new ArcSegment(Polar(Outer, from + sweep), new Size(Outer, Outer), 0, false, SweepDirection.Clockwise, true));
        figure.Segments.Add(new LineSegment(Polar(Inner, from + sweep), true));
        figure.Segments.Add(new ArcSegment(Polar(Inner, from), new Size(Inner, Inner), 0, false, SweepDirection.Counterclockwise, true));

        var fill = new SolidColorBrush(Color.FromArgb(235, 16, 34, 48));
        var shape = new System.Windows.Shapes.Path { Data = new PathGeometry(new[] { figure }), Fill = fill, Stroke = Cyan, StrokeThickness = 1.5 };

        var label = new StackPanel { Width = 48, IsHitTestVisible = false };
        label.Children.Add(new TextBlock { Text = items[i].Icon, FontFamily = new FontFamily("Segoe MDL2 Assets"), FontSize = 18,
            Foreground = Brushes.White, HorizontalAlignment = HorizontalAlignment.Center });
        label.Children.Add(new TextBlock { Text = items[i].Text, FontSize = 9, Foreground = Brushes.White,
            HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 2, 0, 0) });
        var middle = Polar(108, from + sweep / 2);
        Canvas.SetLeft(label, middle.X - 24);
        Canvas.SetTop(label, middle.Y - 16);

        var turn = new RotateTransform(-i * 90.0 / items.Length, R, R);
        var grow = new ScaleTransform(0.3, 0.3, R, R);
        var piece = new Canvas { Cursor = Cursors.Hand, Opacity = 0, RenderTransform = new TransformGroup { Children = { grow, turn } } };
        piece.Children.Add(shape);
        piece.Children.Add(label);
        piece.MouseEnter += (_, _) => fill.Color = Color.FromArgb(245, 28, 82, 104);
        piece.MouseLeave += (_, _) => fill.Color = Color.FromArgb(235, 16, 34, 48);
        piece.MouseLeftButtonUp += (_, _) => { Hide(); items[i].Run(); };
        canvas.Children.Add(piece);

        DoubleAnimation Move(double to) => new(to, TimeSpan.FromMilliseconds(320))
        {
            BeginTime = TimeSpan.FromMilliseconds(i * 70),
            EasingFunction = new BackEase { Amplitude = 0.4, EasingMode = EasingMode.EaseOut }
        };
        turn.BeginAnimation(RotateTransform.AngleProperty, Move(0));
        grow.BeginAnimation(ScaleTransform.ScaleXProperty, Move(1));
        grow.BeginAnimation(ScaleTransform.ScaleYProperty, Move(1));
        piece.BeginAnimation(OpacityProperty, Move(1));
    }

    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);
        var h = new WindowInteropHelper(this).Handle;
        SetWindowLong(h, -20, GetWindowLong(h, -20) | 0x08000000 | 0x80);
    }
}
