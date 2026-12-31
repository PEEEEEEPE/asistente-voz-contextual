using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Media3D;

namespace AsistentePC;

// Un cubo 3D gira sobre la mascota mientras piensa la respuesta
partial class Bubble
{
    ThinkingCube? cube;
    bool thinking, following;

    public void Thinking(bool on)
    {
        thinking = on;
        if (!following)
        {
            following = true;
            LocationChanged += (_, _) => PlaceCube();
            IsVisibleChanged += (_, _) => { if (!IsVisible) cube?.Hide(); else if (thinking) Thinking(true); };
        }
        if (!on || !IsVisible) { cube?.Close(); cube = null; return; } // cerrado no gasta nada
        cube ??= new ThinkingCube(color);
        PlaceCube();
        cube.Show();
    }

    void PlaceCube()
    {
        if (cube == null) return;
        cube.Left = Left + 44 - cube.Width / 2;
        // arriba de la cabeza; si no cabe, abajo
        cube.Top = Top - cube.Height + 8 >= SystemParameters.WorkArea.Top ? Top - cube.Height + 8 : Top + 80;
    }
}

class ThinkingCube : Window
{
    [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr h, int i);
    [DllImport("user32.dll")] static extern int SetWindowLong(IntPtr h, int i, int v);

    public ThinkingCube(Color tone)
    {
        Width = Height = 56;
        WindowStyle = WindowStyle.None; AllowsTransparency = true; Background = Brushes.Transparent;
        Topmost = true; ShowInTaskbar = false; ShowActivated = false;

        var scene = new Model3DGroup();
        scene.Children.Add(new AmbientLight(Color.FromRgb(90, 90, 90)));
        scene.Children.Add(new DirectionalLight(Color.FromRgb(200, 200, 200), new Vector3D(-0.5, -0.7, -1)));
        var box = new Model3DGroup();
        var material = new DiffuseMaterial(new SolidColorBrush(tone));
        // Seis caras: cada una es un cuadrado con sus esquinas en orden
        int[][] faces = { new[] {4,5,7,6}, new[] {1,0,2,3}, new[] {5,1,3,7}, new[] {0,4,6,2}, new[] {6,7,3,2}, new[] {0,1,5,4} };
        foreach (var face in faces)
        {
            var mesh = new MeshGeometry3D();
            foreach (var k in face)
                mesh.Positions.Add(new Point3D((k & 1) == 0 ? -1 : 1, (k & 2) == 0 ? -1 : 1, (k & 4) == 0 ? -1 : 1));
            foreach (var i in new[] { 0, 1, 2, 0, 2, 3 }) mesh.TriangleIndices.Add(i);
            box.Children.Add(new GeometryModel3D(mesh, material));
        }
        var spin = new AxisAngleRotation3D(new Vector3D(0, 1, 0), 0);
        var tumble = new AxisAngleRotation3D(new Vector3D(1, 0, 1), 0);
        box.Transform = new Transform3DGroup { Children = { new RotateTransform3D(tumble), new RotateTransform3D(spin) } };
        scene.Children.Add(box);
        var view = new Viewport3D { Camera = new PerspectiveCamera(new Point3D(0, 0, 8), new Vector3D(0, 0, -1), new Vector3D(0, 1, 0), 32) };
        view.Children.Add(new ModelVisual3D { Content = scene });
        Content = view;

        spin.BeginAnimation(AxisAngleRotation3D.AngleProperty,
            new DoubleAnimation(0, 360, TimeSpan.FromSeconds(1.8)) { RepeatBehavior = RepeatBehavior.Forever });
        tumble.BeginAnimation(AxisAngleRotation3D.AngleProperty,
            new DoubleAnimation(0, 360, TimeSpan.FromSeconds(3)) { RepeatBehavior = RepeatBehavior.Forever });
    }

    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);
        var h = new WindowInteropHelper(this).Handle;
        SetWindowLong(h, -20, GetWindowLong(h, -20) | 0x08000000 | 0x80 | 0x20); // no estorba los clics
    }
}
