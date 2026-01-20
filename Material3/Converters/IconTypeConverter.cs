using System.ComponentModel;
using System.Globalization;
using Avalonia.Markup.Xaml;
using Avalonia.Platform;
using Avalonia.Svg.Skia;
using Material3.Primitives;
using SkiaSharp;

namespace Material3.Converters;

public class IconSourceTypeConverter : TypeConverter
{
    public override bool CanConvertFrom(ITypeDescriptorContext? context, Type sourceType)
    {
        return sourceType == typeof(string);
    }

    public override object? ConvertFrom(
        ITypeDescriptorContext? context,
        CultureInfo? culture,
        object value
    )
    {
        if (value is string v)
        {
            var baseUri = (context?.GetService(typeof(IUriContext)) as IUriContext)?.BaseUri;
            return IconSource.Load(v, baseUri);
        }

        return null;
    }
}
