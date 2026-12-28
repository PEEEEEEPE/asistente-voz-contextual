using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;

namespace AsistentePC;

// Fantasmita que vuela y se deshace en humo
class Ghost : Window
{
    [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr h, int i);
    [DllImport("user32.dll")] static extern int SetWindowLong(IntPtr h, int i, int v);

    static TimeSpan Ms(int ms) => TimeSpan.FromMilliseconds(ms);

    public static async Task Play(double fromX, double fromY, double toX, double toY, Action appear)
    {
        var window = new Ghost { Width = 180, Height = 180, WindowStyle = WindowStyle.None, AllowsTransparency = true,
            Background = Brushes.Transparent, Topmost = true, ShowInTaskbar = false, ShowActivated = false,
            Left = fromX - 90, Top = fromY - 90 };
        var canvas = new Canvas();
        window.Content = canvas;

        var ghost = new Canvas { Width = 70, Height = 64, RenderTransformOrigin = new Point(0.5, 0.5) };
        ghost.Children.Add(new System.Windows.Shapes.Path { Fill = Brushes.GhostWhite, Stroke = Brushes.Aqua, StrokeThickness = 2,
            Data = Geometry.Parse("M10,60 L10,30 C10,-6 60,-6 60,30 L60,60 L52,52 L43,60 L35,52 L27,60 L18,52 Z") });
        foreach (var x in new[] { 22, 40 })
        {
            var eye = new Ellipse { Width = 9, Height = 13, Fill = Brushes.Black };
            Canvas.SetLeft(eye, x); Canvas.SetTop(eye, 20);
            ghost.Children.Add(eye);
        }
        Canvas.SetLeft(ghost, 55); Canvas.SetTop(ghost, 58);
        var sway = new RotateTransform();
        var size = new ScaleTransform(1, 1);
        ghost.RenderTransform = new TransformGroup { Children = { size, sway } };
        canvas.Children.Add(ghost);
        window.Show();

        // Toma impulso: se aplasta y se estira
        size.BeginAnimation(ScaleTransform.ScaleYProperty, new DoubleAnimation(0.6, Ms(180)) { AutoReverse = true });
        size.BeginAnimation(ScaleTransform.ScaleXProperty, new DoubleAnimation(1.3, Ms(180)) { AutoReverse = true });
        await Task.Delay(360);

        // 1. Vuela hasta arriba meciéndose
        var ease = new CubicEase { EasingMode = EasingMode.EaseInOut };
        window.BeginAnimation(LeftProperty, new DoubleAnimation(toX - 90, Ms(900)) { EasingFunction = ease });
        window.BeginAnimation(TopProperty, new DoubleAnimation(toY - 90, Ms(900)) { EasingFunction = ease });
        sway.BeginAnimation(RotateTransform.AngleProperty,
            new DoubleAnimation(-18, 18, Ms(225)) { AutoReverse = true, RepeatBehavior = new RepeatBehavior(2) });
        // Deja una estela de luces
        for (int i = 0; i < 14; i++)
        {
            Spark(canvas, 90 + Random.Shared.Next(-18, 18), 112, 0, Random.Shared.Next(30, 60), 6);
            await Task.Delay(64);
        }

        // 2. Se encoge y suelta humo
        size.BeginAnimation(ScaleTransform.ScaleXProperty, new DoubleAnimation(0, Ms(300)));
        size.BeginAnimation(ScaleTransform.ScaleYProperty, new DoubleAnimation(0, Ms(300)));
        // Onda de luz y chispas
        var ring = new Ellipse { Width = 40, Height = 40, Stroke = Brushes.Aqua, StrokeThickness = 3 };
        Canvas.SetLeft(ring, 70); Canvas.SetTop(ring, 70);
        var grow = new ScaleTransform(1, 1, 20, 20);
        ring.RenderTransform = grow;
        canvas.Children.Add(ring);
        grow.BeginAnimation(ScaleTransform.ScaleXProperty, new DoubleAnimation(4.5, Ms(500)));
        grow.BeginAnimation(ScaleTransform.ScaleYProperty, new DoubleAnimation(4.5, Ms(500)));
        ring.BeginAnimation(OpacityProperty, new DoubleAnimation(1, 0, Ms(500)));
        for (int i = 0; i < 12; i++)
            Spark(canvas, 90, 90, Math.Cos(i * Math.PI / 6) * 85, Math.Sin(i * Math.PI / 6) * 70, 5);

        for (int i = 0; i < 10; i++)
        {
            double angle = i * Math.PI / 5, d = Random.Shared.Next(24, 36);
            var puff = new Ellipse { Width = d, Height = d, Fill = new SolidColorBrush(Color.FromRgb(200, 225, 235)) };
            Canvas.SetLeft(puff, 90 - d / 2); Canvas.SetTop(puff, 90 - d / 2);
            var move = new TranslateTransform();
            puff.RenderTransform = move;
            canvas.Children.Add(puff);
            move.BeginAnimation(TranslateTransform.XProperty, new DoubleAnimation(Math.Cos(angle) * 60, Ms(700)));
            move.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(Math.Sin(angle) * 30, Ms(700)));
            puff.BeginAnimation(OpacityProperty, new DoubleAnimation(0.9, 0, Ms(700)));
        }

        // 3. Entre el humo aparece la píldora
        await Task.Delay(250);
        appear();
        window.Topmost = false; window.Topmost = true; // el humo queda encima
        await Task.Delay(500);
        window.Close();
    }

    static void Spark(Canvas canvas, double x, double y, double dx, double dy, double size)
    {
        var dot = new Ellipse { Width = size, Height = size, Fill = Brushes.Aqua };
        Canvas.SetLeft(dot, x - size / 2); Canvas.SetTop(dot, y - size / 2);
        var move = new TranslateTransform();
        dot.RenderTransform = move;
        canvas.Children.Add(dot);
        move.BeginAnimation(TranslateTransform.XProperty, new DoubleAnimation(dx, Ms(550)));
        move.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(dy, Ms(550)));
        dot.BeginAnimation(OpacityProperty, new DoubleAnimation(1, 0, Ms(550)));
    }

    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);
        var h = new WindowInteropHelper(this).Handle;
        SetWindowLong(h, -20, GetWindowLong(h, -20) | 0x08000000 | 0x80 | 0x20); // no estorba los clics
    }
}
