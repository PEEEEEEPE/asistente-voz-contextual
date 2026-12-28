using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace AsistentePC;

// Píldora del modo juego: anillo, "AI" y ondas de voz
class GamePill : Window
{
    [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr h, int i);
    [DllImport("user32.dll")] static extern int SetWindowLong(IntPtr h, int i, int v);

    static readonly Brush Green = new SolidColorBrush(Color.FromRgb(56, 230, 165));
    readonly Border pill;
    readonly List<ScaleTransform> bars = new();
    readonly DispatcherTimer wave = new() { Interval = TimeSpan.FromMilliseconds(100) };

    public GamePill(Action talk)
    {
        Width = 230; Height = 60;
        WindowStyle = WindowStyle.None; AllowsTransparency = true; Background = Brushes.Transparent;
        Topmost = true; ShowInTaskbar = false; ShowActivated = false;

        var row = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center };
        row.Children.Add(new Ellipse { Width = 26, Height = 26, Stroke = Green, StrokeThickness = 3.5 });
        row.Children.Add(new TextBlock { Text = "● AI", Foreground = Brushes.White, FontSize = 12,
            VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(12, 0, 12, 0) });
        foreach (var height in new double[] { 6, 12, 8, 18, 26, 14, 8, 16, 10, 5 })
        {
            var scale = new ScaleTransform(1, 0.35);
            bars.Add(scale);
            row.Children.Add(new Rectangle { Width = 3, Height = height, Fill = Green, RadiusX = 1.5, RadiusY = 1.5,
                Margin = new Thickness(1.5, 0, 1.5, 0), RenderTransform = scale, RenderTransformOrigin = new Point(0.5, 0.5),
                VerticalAlignment = VerticalAlignment.Center });
        }
        pill = new Border { Width = 210, Height = 46, CornerRadius = new CornerRadius(23), Child = row, Opacity = 0.92,
            Background = new SolidColorBrush(Color.FromRgb(10, 12, 16)), BorderThickness = new Thickness(1.5),
            BorderBrush = Brushes.DimGray, RenderTransformOrigin = new Point(0.5, 0.5) };
        Content = pill;
        pill.MouseLeftButtonUp += (_, _) => talk();

        // Las ondas solo se mueven al escuchar o hablar
        wave.Tick += (_, _) =>
        {
            bool active = Mic.Recording || Voice.Speaking;
            foreach (var bar in bars) bar.ScaleY = active ? 0.3 + Random.Shared.NextDouble() : 0.35;
        };
    }

    // Baja desde arriba y se estira
    public void Enter()
    {
        Left = (SystemParameters.PrimaryScreenWidth - Width) / 2;
        Top = 4;
        var slide = new TranslateTransform(0, -70);
        var stretch = new ScaleTransform(0.2, 1);
        pill.RenderTransform = new TransformGroup { Children = { stretch, slide } };
        Show();
        wave.Start();
        slide.BeginAnimation(TranslateTransform.YProperty,
            new DoubleAnimation(0, TimeSpan.FromMilliseconds(450)) { EasingFunction = new BackEase { Amplitude = 0.6 } });
        stretch.BeginAnimation(ScaleTransform.ScaleXProperty,
            new DoubleAnimation(1, TimeSpan.FromMilliseconds(600)) { BeginTime = TimeSpan.FromMilliseconds(250),
                EasingFunction = new ElasticEase { Oscillations = 1, Springiness = 5 } });
    }

    public void Leave() { wave.Stop(); Hide(); }

    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);
        var h = new WindowInteropHelper(this).Handle;
        SetWindowLong(h, -20, GetWindowLong(h, -20) | 0x08000000 | 0x80);
    }
}
