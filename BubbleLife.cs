using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Animation;
using System.Windows.Media.Media3D;
using System.Windows.Threading;

namespace AsistentePC;

// La vida de la mascota. Solo se mueve a ratos, para gastar poco
partial class Bubble
{
    public Func<bool> CanPlay = () => false;

    void StartLife()
    {
        var life = new DispatcherTimer { Interval = TimeSpan.FromSeconds(12) };
        life.Tick += (_, _) =>
        {
            life.Interval = TimeSpan.FromSeconds(Random.Shared.Next(10, 30));
            if (!IsVisible || Muted || IsMouseOver || !CanPlay()) return;
            switch (Random.Shared.Next(5))
            {
                case 0: case 1: Walk(); break;
                case 2: Jump(); break;
                case 3: Turn(-35, 35, 700, true); break;          // mira a los lados
                default: Face("dormido"); Jump(6); break;          // bosteza
            }
        };
        life.Start();
        // Si la tocas, se queda quieta
        PreviewMouseLeftButtonDown += (_, _) => Stay();
    }

    void Stay()
    {
        double x = Left, y = Top;
        BeginAnimation(LeftProperty, null); BeginAnimation(TopProperty, null);
        Left = x; Top = y;
        HideFeet();
    }

    void Turn(double from, double to, int ms, bool back)
    {
        turn.BeginAnimation(AxisAngleRotation3D.AngleProperty, new DoubleAnimation(from, to, TimeSpan.FromMilliseconds(ms))
        { AutoReverse = back, FillBehavior = FillBehavior.Stop });
    }

    void Jump(double height = 45)
    {
        BeginAnimation(TopProperty, new DoubleAnimation(Top, Top - height, TimeSpan.FromMilliseconds(330))
        { AutoReverse = true, FillBehavior = FillBehavior.Stop, EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut } });
        if (height > 20 && Random.Shared.Next(2) == 0) Turn(0, 360, 660, false);
    }

    void Walk()
    {
        var area = SystemParameters.WorkArea;
        double from = Left, to = Math.Clamp(from + Random.Shared.Next(-350, 350), area.Left, area.Right - Width);
        if (Math.Abs(to - from) < 60) return;
        int ms = (int)(Math.Abs(to - from) * 9);
        double side = to > from ? 40 : -40; // gira hacia donde camina
        var look = new DoubleAnimationUsingKeyFrames { Duration = TimeSpan.FromMilliseconds(ms), FillBehavior = FillBehavior.Stop };
        look.KeyFrames.Add(new LinearDoubleKeyFrame(side, KeyTime.FromPercent(0.12)));
        look.KeyFrames.Add(new LinearDoubleKeyFrame(side, KeyTime.FromPercent(0.88)));
        look.KeyFrames.Add(new LinearDoubleKeyFrame(0, KeyTime.FromPercent(1)));
        turn.BeginAnimation(AxisAngleRotation3D.AngleProperty, look);
        Left = to;
        BeginAnimation(LeftProperty, new DoubleAnimation(from, to, TimeSpan.FromMilliseconds(ms)) { FillBehavior = FillBehavior.Stop });
        Steps(ms);
        // pasitos
        BeginAnimation(TopProperty, new DoubleAnimation(Top, Top - 7, TimeSpan.FromMilliseconds(180))
        { AutoReverse = true, RepeatBehavior = new RepeatBehavior(TimeSpan.FromMilliseconds(ms)), FillBehavior = FillBehavior.Stop });
    }
}
