using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace MusicEdge.Controls;

/// <summary>Shared brushed-metal face for the panel and rail buttons.</summary>
public static class SpunMetal
{
    public static ImageBrush Face { get; } = CreateFace();

    private static ImageBrush CreateFace()
    {
        // Sample a lathe finish in polar coordinates once, including the chamfer.
        const int size = 192;
        var pixels = new byte[size * size * 4];
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            double u = (x + .5) / (size / 2d) - 1, v = (y + .5) / (size / 2d) - 1;
            double radius = Math.Sqrt(u * u + v * v);
            double angle = Math.Atan2(v, u) + .45;
            double reflection = Math.Cos(2 * angle);
            double gloss = Math.Pow(.5 + .5 * reflection, 7);
            double grooves = Math.Cos(radius * 194) * 4 + Math.Cos(radius * 126) * 3;
            double light = radius switch
            {
                > .976 => 150 - 95 * v,
                > .936 => 193 - 59 * reflection - 20 * v,
                > .915 => 127 + 35 * reflection,
                _ => 211 + 20 * reflection + 24 * gloss + grooves - 12 * v
            };
            int offset = (y * size + x) * 4;
            pixels[offset] = (byte)Math.Clamp(light - 19, 0, 255);
            pixels[offset + 1] = (byte)Math.Clamp(light, 0, 255);
            pixels[offset + 2] = (byte)Math.Clamp(light + 13, 0, 255);
            pixels[offset + 3] = 255;
        }

        var bitmap = BitmapSource.Create(size, size, 96, 96, PixelFormats.Bgr32, null, pixels, size * 4);
        bitmap.Freeze();
        var brush = new ImageBrush(bitmap);
        brush.Freeze();
        return brush;
    }
}
