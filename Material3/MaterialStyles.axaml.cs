using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Styling;
using Bdziam.UI.Theming.MaterialColors.ColorSpace;
using Bdziam.UI.Theming.MaterialColors.DynamicColor;
using Bdziam.UI.Theming.MaterialColors.Scheme;
using Material3.Tokens;

namespace Material3;

[StyledProperty("SeedColor", typeof(Color?))]
[StyledProperty("SchemeContrast", typeof(ColorScheme.Contrast), ColorScheme.Contrast.Standard)]
[StyledProperty("SchemeVariant", typeof(DynamicSchemeVariant), DynamicSchemeVariant.TonalSpot)]
public partial class MaterialStyles : Styles
{
    public MaterialStyles()
    {
        AvaloniaXamlLoader.Load(this);
        this.UpdateColorScheme();

        this.PropertyChanged += this.OnPropertyChanged;
        Application.Current!.ActualThemeVariantChanged += this.OnThemeVariantChanged;
    }

    private void OnPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (
            e.Property == SeedColorProperty
            || e.Property == SchemeContrastProperty
            || e.Property == SchemeVariantProperty
        )
        {
            this.UpdateColorScheme();
        }
    }

    private void OnThemeVariantChanged(object? sender, System.EventArgs e)
    {
        this.UpdateColorScheme();
    }

    private void UpdateColorScheme()
    {
        if (this.Resources.MergedDictionaries[0] is ResourceDictionary res)
        {
            var scheme =
                this.SeedColor != null
                    ? ColorScheme.FromDynamicScheme(
                        DynamicSchemeMap.GetDynamicScheme(
                            Hct.FromInt(((Color)this.SeedColor).ToUInt32()),
                            Application.Current!.ActualThemeVariant == ThemeVariant.Dark,
                            ColorScheme.GetContrastValue(this.SchemeContrast),
                            this.SchemeVariant
                        )
                    )
                    : ColorScheme.GetDefaultScheme(Application.Current!.ActualThemeVariant);

            var tokens = scheme.GetProperties();
            foreach (var token in tokens)
            {
                res[$"{token.Key}Color"] = token.Value;
            }
        }
    }
}
