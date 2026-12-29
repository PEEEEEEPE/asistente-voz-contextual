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

        // Fantasma con volumen, de perfil: la cara va hacia donde vuela
        var ghost = new Canvas { Width = 76, Height = 68, RenderTransformOrigin = new Point(0.5, 0.5),
            Effect = new System.Windows.Media.Effects.DropShadowEffect { Color = Colors.Aqua, BlurRadius = 16, ShadowDepth = 0 } };
        var light = new RadialGradientBrush { GradientOrigin = new Point(0.68, 0.25), Center = new Point(0.6, 0.38), RadiusX = 0.75, RadiusY = 0.75 };
        light.GradientStops.Add(new GradientStop(Colors.White, 0));
        light.GradientStops.Add(new GradientStop(Color.FromRgb(190, 235, 245), 0.55));
        light.GradientStops.Add(new GradientStop(Color.FromRgb(70, 130, 170), 1));
        ghost.Children.Add(new System.Windows.Shapes.Path { Fill = light, Data = Geometry.Parse("M18,58 C0,66 4,50 15,42 C14,16 28,2 46,2 C65,2 74,18 73,36 C72,54 66,68 56,60 C52,70 43,70 39,60 C33,70 23,68 18,58 Z") });
        void Dot(double x, double y, double w, double h, Brush fill)
        {
            var e = new Ellipse { Width = w, Height = h, Fill = fill };
            Canvas.SetLeft(e, x); Canvas.SetTop(e, y);
            ghost.Children.Add(e);
        }
        Dot(52, 20, 9, 15, Brushes.Black); Dot(66, 21, 5, 13, Brushes.Black);   // el ojo lejano se ve más angosto
        Dot(56, 22, 3, 4, Brushes.White); Dot(68, 23, 2, 3, Brushes.White);
        Dot(36, 8, 14, 8, new SolidColorBrush(Color.FromArgb(200, 255, 255, 255))); // brillo
        Dot(34, 40, 17, 11, new SolidColorBrush(Color.FromRgb(160, 215, 232)));      // manita
        bool left = toX < fromX;
        var flip = new ScaleTransform(left ? -1 : 1, 1);
        Canvas.SetLeft(ghost, 55); Canvas.SetTop(ghost, 58);
        var sway = new RotateTransform();
        var size = new ScaleTransform(1, 1);
        ghost.RenderTransform = new TransformGroup { Children = { size, flip, sway } };
        double lean = (left ? 30 : -30) * (toY > fromY ? -1 : 1); // hacia donde vuela
        sway.Angle = lean;
        canvas.Children.Add(ghost);
        window.Show();
        var pop = new BackEase { Amplitude = 0.8 };
        size.BeginAnimation(ScaleTransform.ScaleXProperty, new DoubleAnimation(0, 1, Ms(280)) { EasingFunction = pop });
        size.BeginAnimation(ScaleTransform.ScaleYProperty, new DoubleAnimation(0, 1, Ms(280)) { EasingFunction = pop });
        await Task.Delay(280);

        // Toma impulso: se aplasta y se estira
        size.BeginAnimation(ScaleTransform.ScaleYProperty, new DoubleAnimation(0.6, Ms(180)) { AutoReverse = true });
        size.BeginAnimation(ScaleTransform.ScaleXProperty, new DoubleAnimation(1.3, Ms(180)) { AutoReverse = true });
        await Task.Delay(360);

        // 1. Vuela hasta arriba meciéndose
        window.BeginAnimation(LeftProperty, new DoubleAnimation(toX - 90, Ms(900)) { EasingFunction = new SineEase { EasingMode = EasingMode.EaseIn } });
        window.BeginAnimation(TopProperty, new DoubleAnimation(toY - 90, Ms(900)) { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut } });
        sway.BeginAnimation(RotateTransform.AngleProperty,
            new DoubleAnimation(lean - 10, lean + 10, Ms(225)) { AutoReverse = true, RepeatBehavior = new RepeatBehavior(2) });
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
