using System.Windows.Controls;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace AsistentePC;

// Cuerpo 3D: un cubo redondeado con la pantalla de la carita al frente
static class Body3D
{
    static double Round(double v) => Math.Sign(v) * Math.Pow(Math.Abs(v), 0.45);

    public static Viewport3D Create(Visual screen, out AxisAngleRotation3D turn)
    {
        var body = new MeshGeometry3D();
        const int n = 32, m = 20;
        for (int j = 0; j <= m; j++)
            for (int i = 0; i <= n; i++)
            {
                double u = i * 2 * Math.PI / n - Math.PI, v = j * Math.PI / m - Math.PI / 2;
                body.Positions.Add(new Point3D(Round(Math.Cos(v)) * Round(Math.Cos(u)), 0.95 * Round(Math.Sin(v)),
                    -0.65 * Round(Math.Cos(v)) * Round(Math.Sin(u))));
            }
        for (int j = 0; j < m; j++)
            for (int i = 0; i < n; i++)
            {
                int a = j * (n + 1) + i, b = a + n + 1;
                foreach (var k in new[] { a, a + 1, b + 1, a, b + 1, b }) body.TriangleIndices.Add(k);
            }
        var skin = new MaterialGroup();
        skin.Children.Add(new DiffuseMaterial(new SolidColorBrush(Color.FromRgb(38, 110, 160))));
        skin.Children.Add(new SpecularMaterial(Brushes.White, 40));

        var plate = new MeshGeometry3D
        {
            Positions = new Point3DCollection { new(-0.78, 0.74, 0.68), new(-0.78, -0.74, 0.68), new(0.78, -0.74, 0.68), new(0.78, 0.74, 0.68) },
            TextureCoordinates = new PointCollection { new(0, 0), new(0, 1), new(1, 1), new(1, 0) },
            TriangleIndices = new Int32Collection { 0, 1, 2, 0, 2, 3 }
        };

        var group = new Model3DGroup();
        group.Children.Add(new AmbientLight(Color.FromRgb(110, 110, 120)));
        group.Children.Add(new DirectionalLight(Color.FromRgb(190, 190, 200), new Vector3D(-0.5, -0.6, -1)));
        var mascot = new Model3DGroup();
        mascot.Children.Add(new GeometryModel3D(body, skin));
        var front = new MaterialGroup();
        // Fondo negro con las esquinas redondeadas, igual que la carita (antes sobresalían cuadradas)
        front.Children.Add(new DiffuseMaterial(new DrawingBrush(new GeometryDrawing(Brushes.Black, null,
            new RectangleGeometry(new Rect(0, 0, 66, 66), 20, 20)))));
        front.Children.Add(new EmissiveMaterial(new VisualBrush(screen)));
        mascot.Children.Add(new GeometryModel3D(plate, front));
        turn = new AxisAngleRotation3D(new Vector3D(0, 1, 0), 0);
        mascot.Transform = new RotateTransform3D(turn);
        group.Children.Add(mascot);

        var view = new Viewport3D { Camera = new PerspectiveCamera(new Point3D(0, 0.25, 4.3), new Vector3D(0, -0.06, -1), new Vector3D(0, 1, 0), 36) };
        view.Children.Add(new ModelVisual3D { Content = group });
        return view;
    }
}
