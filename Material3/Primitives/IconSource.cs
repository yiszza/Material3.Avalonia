using System.ComponentModel;
using Avalonia.Platform;
using Avalonia.Svg.Skia;
using Material3.Converters;
using SkiaSharp;
using static Material3.Primitives.IconSource;

namespace Material3.Primitives;

[TypeConverter(typeof(IconSourceTypeConverter))]
public class IconSource(object value, Kinds type)
{
    public enum Kinds
    {
        SvgSource,
        SKImage,
        Geometry,
    }

    public object Value { set; get; } = value;
    public Kinds Kind { get; set; } = type;

    public static IconSource? Load(string path, Uri? baseUri)
    {
        try
        {
            if (path.EndsWith(".svg", StringComparison.OrdinalIgnoreCase))
            {
                return new IconSource(SvgSource.Load(path, baseUri), Kinds.SvgSource);
            }
            else if (
                path.EndsWith(".png", StringComparison.OrdinalIgnoreCase)
                || path.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase)
                || path.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase)
                || path.EndsWith(".bmp", StringComparison.OrdinalIgnoreCase)
                || path.EndsWith(".webp", StringComparison.OrdinalIgnoreCase)
            )
            {
                var uri = path.StartsWith('/')
                    ? new Uri(path, UriKind.Relative)
                    : new Uri(path, UriKind.RelativeOrAbsolute);

                var bitmap =
                    uri.IsAbsoluteUri && uri.IsFile
                        ? SKImage.FromEncodedData(uri.AbsolutePath)
                        : SKImage.FromEncodedData(AssetLoader.Open(uri, baseUri));

                return new IconSource(bitmap, Kinds.SKImage);
            }
            else if (
                path.Length > 0
                && char.IsLetter(path[0])
                && !path.Contains('/')
                && !path.Contains('\\')
            )
            {
                return new IconSource(Geometry.Parse(path), Kinds.Geometry);
            }
        }
        catch { }

        return null;
    }
}
