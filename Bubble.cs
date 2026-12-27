using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;

namespace AsistentePC;

// Burbuja flotante: arrastrar = mover, clic = hablar, clic derecho = silenciar
class Bubble : Window
{
    [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr h, int index);
    [DllImport("user32.dll")] static extern int SetWindowLong(IntPtr h, int index, int value);

    public bool Muted { get; private set; }

    public Action ToggleMute { get; }
    public Action Moved = () => { };

    public Bubble(Action open, Action muteChanged)
    {
        Width = Height = 56;
        WindowStyle = WindowStyle.None;
        AllowsTransparency = true;
        Background = Brushes.Transparent;
        Topmost = true;
        ShowInTaskbar = false;
        ShowActivated = false;
        Left = SystemParameters.WorkArea.Right - 80;
        Top = SystemParameters.WorkArea.Bottom - 80;
        Cursor = Cursors.Hand;
        ToolTip = "Clic: hablar. Arrastrar: mover. Clic derecho: silenciar.";

        var label = new TextBlock { Text = "✦", FontSize = 18, FontWeight = FontWeights.Bold,
            Foreground = Brushes.Cyan, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
        var circle = new Border { CornerRadius = new CornerRadius(28), BorderThickness = new Thickness(3),
            BorderBrush = Brushes.DeepSkyBlue, Background = new SolidColorBrush(Color.FromRgb(13, 8, 33)), Child = label };
        Content = circle;

        Point start = default;
        bool moved = false;
        MouseLeftButtonDown += (_, e) => { start = e.GetPosition(this); moved = false; CaptureMouse(); };
        MouseMove += (_, e) =>
        {
            if (!IsMouseCaptured) return;
            var delta = e.GetPosition(this) - start;
            if (!moved && delta.Length < 5) return;
            moved = true;
            Moved();
            Left += delta.X;
            Top += delta.Y;
        };
        MouseLeftButtonUp += (_, _) => { if (!IsMouseCaptured) return; ReleaseMouseCapture(); if (!moved) open(); };
        ToggleMute = () =>
        {
            Muted = !Muted;
            label.Text = Muted ? "OFF" : "✦";
            label.Foreground = circle.BorderBrush = Muted ? Brushes.Gray : Brushes.Cyan;
            muteChanged();
        };
        MouseRightButtonUp += (_, _) => ToggleMute();
    }

    // No roba el foco: así sabe en qué ventana estabas
    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);
        var h = new WindowInteropHelper(this).Handle;
        SetWindowLong(h, -20, GetWindowLong(h, -20) | 0x08000000 | 0x80);
    }
}
