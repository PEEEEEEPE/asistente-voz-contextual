using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace AsistentePC;

// Mientras piensa, los ojos y la boca se cambian por un cubo de alambre girando
partial class Bubble
{
    readonly Canvas wire = new() { Width = 56, Height = 56, Visibility = Visibility.Hidden };
    readonly DispatcherTimer spin = new() { Interval = TimeSpan.FromMilliseconds(33) };
    readonly Polygon[] sides = new Polygon[6];
    readonly Line[] edges = new Line[12];
    readonly DateTime born = DateTime.Now;

    // Esquinas: el bit 1 es x, el 2 es y, el 4 es z
    static readonly int[][] Sides = { new[] {0,1,3,2}, new[] {4,5,7,6}, new[] {0,1,5,4}, new[] {2,3,7,6}, new[] {0,2,6,4}, new[] {1,3,7,5} };
    static readonly int[][] Edges = { new[] {0,1}, new[] {2,3}, new[] {4,5}, new[] {6,7}, new[] {0,2}, new[] {1,3},
        new[] {4,6}, new[] {5,7}, new[] {0,4}, new[] {1,5}, new[] {2,6}, new[] {3,7} };

    // Se llama una vez, al crear la pantalla de la carita
    UIElement Screenful()
    {
        for (int i = 0; i < sides.Length; i++)
            wire.Children.Add(sides[i] = new Polygon { Fill = new SolidColorBrush(Color.FromArgb(22, 255, 255, 255)) });
        for (int i = 0; i < edges.Length; i++)
            wire.Children.Add(edges[i] = new Line
            {
                Stroke = new SolidColorBrush(Color.FromRgb(0, 170, 255)), // líneas azules
                StrokeThickness = 1.8, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round
            });
        spin.Tick += (_, _) => Rotate();
        var screen = new Grid();
        screen.Children.Add(face);
        screen.Children.Add(wire);
        return screen;
    }

    public void Thinking(bool on)
    {
        face.Visibility = on ? Visibility.Hidden : Visibility.Visible;
        wire.Visibility = on ? Visibility.Visible : Visibility.Hidden;
        if (on) { Rotate(); spin.Start(); }
        else { spin.Stop(); plate?.UpdateLayout(); } // parado no gasta nada
    }

    void Rotate()
    {
        double t = (DateTime.Now - born).TotalSeconds, a = t * 1.5, b = 0.5 + Math.Sin(t * 0.9) * 0.3;
        var points = new Point[8];
        var depth = new double[8];
        for (int k = 0; k < 8; k++)
        {
            double x = (k & 1) == 0 ? -1 : 1, y = (k & 2) == 0 ? -1 : 1, z = (k & 4) == 0 ? -1 : 1;
            double rx = x * Math.Cos(a) + z * Math.Sin(a), rz = -x * Math.Sin(a) + z * Math.Cos(a);
            double ry = y * Math.Cos(b) - rz * Math.Sin(b);
            depth[k] = y * Math.Sin(b) + rz * Math.Cos(b);
            double size = 13 * 5 / (5 - depth[k]); // lo cercano se ve más grande
            points[k] = new Point(28 + rx * size, 28 + ry * size);
        }
        for (int i = 0; i < 6; i++) sides[i].Points = new PointCollection(Sides[i].Select(k => points[k]));
        for (int i = 0; i < 12; i++)
        {
            Point p = points[Edges[i][0]], q = points[Edges[i][1]];
            edges[i].X1 = p.X; edges[i].Y1 = p.Y; edges[i].X2 = q.X; edges[i].Y2 = q.Y;
            edges[i].Opacity = depth[Edges[i][0]] + depth[Edges[i][1]] > 0 ? 1 : 0.4; // atrás más tenue
        }
        plate?.UpdateLayout();
    }
}
