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
    readonly System.Windows.Shapes.Path face = new()
    {
        StrokeThickness = 1.8, StrokeLineJoin = PenLineJoin.Round,
        Width = 56, Height = 56
    };
    string current = "normal";
    static readonly Dictionary<string, string> Faces = new()
    {
        ["habla1"] = "M6,22.5 C6,14.52 7.52,13 15.5,13 C23.48,13 25,14.52 25,22.5 C25,30.48 23.48,32 15.5,32 C7.52,32 6,30.48 6,22.5 Z M31,22.5 C31,14.52 32.52,13 40.5,13 C48.48,13 50,14.52 50,22.5 C50,30.48 48.48,32 40.5,32 C32.52,32 31,30.48 31,22.5 Z M22,44.5 C22,39.04 22.96,38 28,38 C33.04,38 34,39.04 34,44.5 C34,49.96 33.04,51 28,51 C22.96,51 22,49.96 22,44.5 Z",
        ["habla2"] = "M6,23 C6,15.44 7.52,14 15.5,14 C23.48,14 25,15.44 25,23 C25,30.56 23.48,32 15.5,32 C7.52,32 6,30.56 6,23 Z M31,23 C31,15.44 32.52,14 40.5,14 C48.48,14 50,15.44 50,23 C50,30.56 48.48,32 40.5,32 C32.52,32 31,30.56 31,23 Z M21,44.5 C21,42.4 22.12,42 28,42 C33.88,42 35,42.4 35,44.5 C35,46.6 33.88,47 28,47 C22.12,47 21,46.6 21,44.5 Z",
        ["amor"] = "M15,31 C3,22 6,12 15,17 C24,12 27,22 15,31 Z M41,31 C29,22 32,12 41,17 C50,12 53,22 41,31 Z M20,39 C24,43 32,43 36,39 C35,51 21,51 20,39 Z",
        ["dormido"] = "M6,25.5 C6,24.24 7.52,24 15.5,24 C23.48,24 25,24.24 25,25.5 C25,26.76 23.48,27 15.5,27 C7.52,27 6,26.76 6,25.5 Z M31,25.5 C31,24.24 32.52,24 40.5,24 C48.48,24 50,24.24 50,25.5 C50,26.76 48.48,27 40.5,27 C32.52,27 31,26.76 31,25.5 Z M25,43.5 C25,40.56 25.48,40 28,40 C30.52,40 31,40.56 31,43.5 C31,46.44 30.52,47 28,47 C25.48,47 25,46.44 25,43.5 Z",
        ["normal"] = "M6,23 C6,15.44 7.52,14 15.5,14 C23.48,14 25,15.44 25,23 C25,30.56 23.48,32 15.5,32 C7.52,32 6,30.56 6,23 Z M31,23 C31,15.44 32.52,14 40.5,14 C48.48,14 50,15.44 50,23 C50,30.56 48.48,32 40.5,32 C32.52,32 31,30.56 31,23 Z M21,41 C25,44 31,44 35,41 C34,49 22,49 21,41 Z",
        ["escucha"] = "M6,22 C6,11.08 7.52,9 15.5,9 C23.48,9 25,11.08 25,22 C25,32.92 23.48,35 15.5,35 C7.52,35 6,32.92 6,22 Z M31,22 C31,11.08 32.52,9 40.5,9 C48.48,9 50,11.08 50,22 C50,32.92 48.48,35 40.5,35 C32.52,35 31,32.92 31,22 Z M23,45 C23,40.8 23.8,40 28,40 C32.2,40 33,40.8 33,45 C33,49.2 32.2,50 28,50 C23.8,50 23,49.2 23,45 Z",
        ["piensa"] = "M6,21 C6,16.8 7.52,16 15.5,16 C23.48,16 25,16.8 25,21 C25,25.2 23.48,26 15.5,26 C7.52,26 6,25.2 6,21 Z M31,19.5 C31,11.52 32.52,10 40.5,10 C48.48,10 50,11.52 50,19.5 C50,27.48 48.48,29 40.5,29 C32.52,29 31,27.48 31,19.5 Z M22,45 C26,43 30,41 36,40 C37,43 37,43 36,43 C31,44 27,46 23,48 Z",
        ["feliz"] = "M6,28 C6,12 25,12 25,28 C21,21 10,21 6,28 Z M31,28 C31,12 50,12 50,28 C46,21 35,21 31,28 Z M18,37 C24,40 32,40 38,37 C36,54 20,54 18,37 Z",
        ["triste"] = "M6,26 C9,24 18,20 25,15 C28,37 5,39 6,26 Z M50,26 C47,24 38,20 31,15 C28,37 51,39 50,26 Z M20,49 C22,38 34,38 36,49 C31,44 25,44 20,49 Z",
        ["mudo"] = "M6,23 C6,21.32 7.52,21 15.5,21 C23.48,21 25,21.32 25,23 C25,24.68 23.48,25 15.5,25 C7.52,25 6,24.68 6,23 Z M31,23 C31,21.32 32.52,21 40.5,21 C48.48,21 50,21.32 50,23 C50,24.68 48.48,25 40.5,25 C32.52,25 31,24.68 31,23 Z M21,43.5 C21,42.24 22.12,42 28,42 C33.88,42 35,42.24 35,43.5 C35,44.76 33.88,45 28,45 C22.12,45 21,44.76 21,43.5 Z",
        ["parpadeo"] = "M6,23 C6,21.32 7.52,21 15.5,21 C23.48,21 25,21.32 25,23 C25,24.68 23.48,25 15.5,25 C7.52,25 6,24.68 6,23 Z M31,23 C31,21.32 32.52,21 40.5,21 C48.48,21 50,21.32 50,23 C50,24.68 48.48,25 40.5,25 C32.52,25 31,24.68 31,23 Z M21,41 C25,44 31,44 35,41 C34,49 22,49 21,41 Z",
    };
    readonly TranslateTransform look = new();

    void Paint()
    {
        face.Fill = Muted ? Brushes.DimGray : new SolidColorBrush(Color.FromRgb(0, 240, 255));
        face.Stroke = Muted ? Brushes.Gray : new SolidColorBrush(Color.FromRgb(0, 176, 188));
    }

    void Glance()
    {
        var move = new System.Windows.Media.Animation.DoubleAnimation(Random.Shared.Next(2) == 0 ? -4 : 4, TimeSpan.FromMilliseconds(220))
        { AutoReverse = true };
        look.BeginAnimation(TranslateTransform.XProperty, move);
    }

    void Draw(string mood) { current = mood; face.Data = Geometry.Parse(Faces[mood]); }
    // Vuelve a la cara normal después de un rato
    readonly System.Windows.Threading.DispatcherTimer rest = new() { Interval = TimeSpan.FromSeconds(3) };
    // Parpadeo cada pocos segundos
    readonly System.Windows.Threading.DispatcherTimer blink = new() { Interval = TimeSpan.FromSeconds(4) };

    readonly System.Windows.Threading.DispatcherTimer talk = new() { Interval = TimeSpan.FromMilliseconds(160) };
    readonly System.Windows.Threading.DispatcherTimer sleep = new() { Interval = TimeSpan.FromMinutes(3) };

    public void Face(string mood)
    {
        sleep.Stop(); sleep.Start();
        rest.Stop();
        Draw(Muted ? "mudo" : mood);
        if (!Muted && mood != "normal") rest.Start();
    }

    public Action Moved = () => { };

    public Bubble(Action open, Action muteChanged)
    {
        Width = Height = 72;
        WindowStyle = WindowStyle.None;
        AllowsTransparency = true;
        Background = Brushes.Transparent;
        Topmost = true;
        ShowInTaskbar = false;
        ShowActivated = false;
        Left = SystemParameters.WorkArea.Right - 96;
        Top = SystemParameters.WorkArea.Bottom - 96;
        Cursor = Cursors.Hand;
        ToolTip = "Clic: hablar. Arrastrar: mover. Clic derecho: silenciar.";

        var circle = new Border
        {
            Width = 66, Height = 66, CornerRadius = new CornerRadius(20), BorderThickness = new Thickness(2.5),
            BorderBrush = Brushes.DeepSkyBlue, Child = face,
            Background = Brushes.Black
        };
        Paint();
        face.Effect = new System.Windows.Media.Effects.DropShadowEffect { Color = Colors.Aqua, BlurRadius = 8, ShadowDepth = 0, Opacity = 0.7 };
        face.RenderTransform = look;
        Draw("normal");
        Content = circle;
        rest.Tick += (_, _) => Face("normal");
        blink.Tick += async (_, _) =>
        {
            if (current != "normal") return;
            if (Random.Shared.Next(3) == 0) Glance(); // a veces mira a un lado
            else
            {
                Draw("parpadeo");
                await Task.Delay(130);
                if (current == "parpadeo") Draw("normal");
            }
        };
        blink.Start();
        sleep.Tick += (_, _) => { sleep.Stop(); if (current == "normal") Draw("dormido"); };
        sleep.Start();
        // Mueve la boca mientras habla
        talk.Tick += (_, _) =>
        {
            if (Voice.Speaking && !Muted) Draw(current == "habla1" ? "habla2" : "habla1");
            else { talk.Stop(); Face("normal"); }
        };
        Voice.Started += () => talk.Start();
        MouseEnter += (_, _) => { if (current == "dormido") Face("normal"); };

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
            Face("normal");
            Paint();
            circle.BorderBrush = Muted ? Brushes.Gray : Brushes.DeepSkyBlue;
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
