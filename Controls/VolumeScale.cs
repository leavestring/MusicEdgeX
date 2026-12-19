using System.Windows;
using System.Windows.Media;

namespace MusicEdge.Controls;

/// <summary>Graduations behind the native slider thumb. The slider handles input and accessibility.</summary>
public sealed class VolumeScale : FrameworkElement
{
    public static readonly DependencyProperty LevelProperty = DependencyProperty.Register(
        nameof(Level), typeof(double), typeof(VolumeScale),
        new FrameworkPropertyMetadata(0d, FrameworkPropertyMetadataOptions.AffectsRender));

    public double Level { get => (double)GetValue(LevelProperty); set => SetValue(LevelProperty, value); }

    private static readonly Pen Active = Tick(Color.FromRgb(228, 212, 186));
    private static readonly Pen Inactive = Tick(Color.FromRgb(83, 88, 99));

    private static Pen Tick(Color color)
    {
        var pen = new Pen(new SolidColorBrush(color), 1.35) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round };
        pen.Freeze();
        return pen;
    }

    protected override void OnRender(DrawingContext dc)
    {
        double mid = ActualHeight / 2;
        for (int i = 0; i <= 50; i++)
        {
            double x = ActualWidth * i / 50;
            double h = i % 5 == 0 ? 5 : 2.5;
            dc.DrawLine(i * 2 < Level ? Active : Inactive, new Point(x, mid - h), new Point(x, mid + h));
        }
    }
}
