using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace AsistentePC;

// Patitas que salen solo cuando se mueve de puesto
partial class Bubble
{
    Canvas? feet;
    readonly DispatcherTimer stopWalking = new();

    // Camina durante ese tiempo; si ya caminaba, sigue
    void Steps(double ms)
    {
        stopWalking.Stop();
        stopWalking.Interval = TimeSpan.FromMilliseconds(ms);
        stopWalking.Start();
        if (feet != null) return;

        stopWalking.Tick -= HideFeet;
        stopWalking.Tick += HideFeet;
        feet = new Canvas { IsHitTestVisible = false };
        for (int i = 0; i < 2; i++)
        {
            var leg = new Canvas();
            var limb = new Rectangle { Width = 7, Height = 12, RadiusX = 3.5, RadiusY = 3.5, Fill = new SolidColorBrush(Color.FromRgb(38, 110, 160)) };
            var shoe = new Ellipse { Width = 15, Height = 9, Fill = new SolidColorBrush(color) };
            Canvas.SetLeft(shoe, -4); Canvas.SetTop(shoe, 8);
            leg.Children.Add(limb); leg.Children.Add(shoe);
            Canvas.SetLeft(leg, i == 0 ? 28 : 53); Canvas.SetTop(leg, 70);
            var swing = new RotateTransform(0, 3.5, 0);
            leg.RenderTransform = swing;
            // una adelante y la otra atrás
            swing.BeginAnimation(RotateTransform.AngleProperty, new DoubleAnimation(i == 0 ? -28 : 28, i == 0 ? 28 : -28, TimeSpan.FromMilliseconds(180))
            { AutoReverse = true, RepeatBehavior = RepeatBehavior.Forever });
            feet.Children.Add(leg);
        }
        ((Grid)Content).Children.Insert(0, feet); // detrás del cuerpo
    }

    void HideFeet(object? sender = null, EventArgs? e = null)
    {
        stopWalking.Stop();
        if (feet == null) return;
        ((Grid)Content).Children.Remove(feet);
        feet = null;
    }
}
