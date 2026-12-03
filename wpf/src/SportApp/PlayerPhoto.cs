using System.IO;
using System.Windows.Media.Imaging;

namespace Roster;

internal static class PlayerPhoto
{
    public static BitmapSource? Decode(byte[]? bytes)
    {
        if (bytes is null || bytes.Length == 0) return null;
        using var input = new MemoryStream(bytes, writable: false);
        var image = new BitmapImage();
        image.BeginInit();
        image.CacheOption = BitmapCacheOption.OnLoad;
        image.DecodePixelWidth = 480;
        image.StreamSource = input;
        image.EndInit();
        image.Freeze();
        return image;
    }
}
