using Avalonia.Styling;
using Bdziam.UI.Theming.MaterialColors.DynamicColor;

namespace Material3.Tokens;

public class ColorScheme
{
    public enum Contrast
    {
        Reduced,
        Standard,
        Medium,
        High,
    }

    public enum Variant
    {
        Reduced,
        Standard,
        Medium,
        High,
    }

    public Color Primary { get; set; }
    public Color OnPrimary { get; set; }
    public Color PrimaryContainer { get; set; }
    public Color OnPrimaryContainer { get; set; }

    public Color Secondary { get; set; }
    public Color OnSecondary { get; set; }
    public Color SecondaryContainer { get; set; }
    public Color OnSecondaryContainer { get; set; }

    public Color Tertiary { get; set; }
    public Color OnTertiary { get; set; }
    public Color TertiaryContainer { get; set; }
    public Color OnTertiaryContainer { get; set; }

    public Color Error { get; set; }
    public Color OnError { get; set; }
    public Color ErrorContainer { get; set; }
    public Color OnErrorContainer { get; set; }

    public Color Surface { get; set; }
    public Color OnSurface { get; set; }
    public Color SurfaceVariant { get; set; }
    public Color OnSurfaceVariant { get; set; }
    public Color SurfaceContainerHighest { get; set; }
    public Color SurfaceContainerHigh { get; set; }
    public Color SurfaceContainer { get; set; }
    public Color SurfaceContainerLow { get; set; }
    public Color SurfaceContainerLowest { get; set; }
    public Color InverseSurface { get; set; }
    public Color InverseOnSurface { get; set; }
    public Color SurfaceTint { get; set; }

    public Color Outline { get; set; }
    public Color OutlineVariant { get; set; }

    public Color PrimaryFixed { get; set; }
    public Color OnPrimaryFixed { get; set; }
    public Color PrimaryFixedDim { get; set; }
    public Color OnPrimaryFixedVariant { get; set; }
    public Color InversePrimary { get; set; }

    public Color SecondaryFixed { get; set; }
    public Color OnSecondaryFixed { get; set; }
    public Color SecondaryFixedDim { get; set; }
    public Color OnSecondaryFixedVariant { get; set; }

    public Color TertiaryFixed { get; set; }
    public Color OnTertiaryFixed { get; set; }
    public Color TertiaryFixedDim { get; set; }
    public Color OnTertiaryFixedVariant { get; set; }

    public Color Background { get; set; }
    public Color OnBackground { get; set; }
    public Color SurfaceBright { get; set; }
    public Color SurfaceDim { get; set; }
    public Color Scrim { get; set; }
    public Color Shadow { get; set; }

    public static ColorScheme FromDynamicScheme(DynamicScheme scheme)
    {
        return new ColorScheme
        {
            Primary = Color.FromUInt32(scheme.Primary),
            OnPrimary = Color.FromUInt32(scheme.OnPrimary),
            PrimaryContainer = Color.FromUInt32(scheme.PrimaryContainer),
            OnPrimaryContainer = Color.FromUInt32(scheme.OnPrimaryContainer),

            Secondary = Color.FromUInt32(scheme.Secondary),
            OnSecondary = Color.FromUInt32(scheme.OnSecondary),
            SecondaryContainer = Color.FromUInt32(scheme.SecondaryContainer),
            OnSecondaryContainer = Color.FromUInt32(scheme.OnSecondaryContainer),

            Tertiary = Color.FromUInt32(scheme.Tertiary),
            OnTertiary = Color.FromUInt32(scheme.OnTertiary),
            TertiaryContainer = Color.FromUInt32(scheme.TertiaryContainer),
            OnTertiaryContainer = Color.FromUInt32(scheme.OnTertiaryContainer),

            Error = Color.FromUInt32(scheme.Error),
            OnError = Color.FromUInt32(scheme.OnError),
            ErrorContainer = Color.FromUInt32(scheme.ErrorContainer),
            OnErrorContainer = Color.FromUInt32(scheme.OnErrorContainer),

            Surface = Color.FromUInt32(scheme.Surface),
            OnSurface = Color.FromUInt32(scheme.OnSurface),
            SurfaceVariant = Color.FromUInt32(scheme.SurfaceVariant),
            OnSurfaceVariant = Color.FromUInt32(scheme.OnSurfaceVariant),
            SurfaceContainerHighest = Color.FromUInt32(scheme.SurfaceContainerHighest),
            SurfaceContainerHigh = Color.FromUInt32(scheme.SurfaceContainerHigh),
            SurfaceContainer = Color.FromUInt32(scheme.SurfaceContainer),
            SurfaceContainerLow = Color.FromUInt32(scheme.SurfaceContainerLow),
            SurfaceContainerLowest = Color.FromUInt32(scheme.SurfaceContainerLowest),
            InverseSurface = Color.FromUInt32(scheme.InverseSurface),
            InverseOnSurface = Color.FromUInt32(scheme.InverseOnSurface),
            SurfaceTint = Color.FromUInt32(scheme.SurfaceTint),

            Outline = Color.FromUInt32(scheme.Outline),
            OutlineVariant = Color.FromUInt32(scheme.OutlineVariant),

            PrimaryFixed = Color.FromUInt32(scheme.PrimaryFixed),
            OnPrimaryFixed = Color.FromUInt32(scheme.OnPrimaryFixed),
            PrimaryFixedDim = Color.FromUInt32(scheme.PrimaryFixedDim),
            OnPrimaryFixedVariant = Color.FromUInt32(scheme.OnPrimaryFixedVariant),
            InversePrimary = Color.FromUInt32(scheme.InversePrimary),

            SecondaryFixed = Color.FromUInt32(scheme.SecondaryFixed),
            OnSecondaryFixed = Color.FromUInt32(scheme.OnSecondaryFixed),
            SecondaryFixedDim = Color.FromUInt32(scheme.SecondaryFixedDim),
            OnSecondaryFixedVariant = Color.FromUInt32(scheme.OnSecondaryFixedVariant),

            TertiaryFixed = Color.FromUInt32(scheme.TertiaryFixed),
            OnTertiaryFixed = Color.FromUInt32(scheme.OnTertiaryFixed),
            TertiaryFixedDim = Color.FromUInt32(scheme.TertiaryFixedDim),
            OnTertiaryFixedVariant = Color.FromUInt32(scheme.OnTertiaryFixedVariant),

            Background = Color.FromUInt32(scheme.Background),
            OnBackground = Color.FromUInt32(scheme.OnBackground),
            SurfaceBright = Color.FromUInt32(scheme.SurfaceBright),
            SurfaceDim = Color.FromUInt32(scheme.SurfaceDim),
            Scrim = Color.FromUInt32(scheme.Scrim),
            Shadow = Color.FromUInt32(scheme.Shadow),
        };
    }

    public static ColorScheme GetDefaultScheme(ThemeVariant themeVariant)
    {
        if (themeVariant == ThemeVariant.Dark)
        {
            return new ColorScheme
            {
                Primary = Color.Parse("#D0BCFF"),
                OnPrimary = Color.Parse("#381E72"),
                PrimaryContainer = Color.Parse("#4F378B"),
                OnPrimaryContainer = Color.Parse("#EADDFF"),

                Secondary = Color.Parse("#CCC2DC"),
                OnSecondary = Color.Parse("#332D41"),
                SecondaryContainer = Color.Parse("#4A4458"),
                OnSecondaryContainer = Color.Parse("#E8DEF8"),

                Tertiary = Color.Parse("#EFB8C8"),
                OnTertiary = Color.Parse("#492532"),
                TertiaryContainer = Color.Parse("#633B48"),
                OnTertiaryContainer = Color.Parse("#FFD8E4"),

                Error = Color.Parse("#F2B8B5"),
                OnError = Color.Parse("#601410"),
                ErrorContainer = Color.Parse("#8C1D18"),
                OnErrorContainer = Color.Parse("#F9DEDC"),

                Surface = Color.Parse("#141218"),
                OnSurface = Color.Parse("#E6E0E9"),
                SurfaceVariant = Color.Parse("#49454F"),
                OnSurfaceVariant = Color.Parse("#CAC4D0"),
                SurfaceContainerHighest = Color.Parse("#36343B"),
                SurfaceContainerHigh = Color.Parse("#2B2930"),
                SurfaceContainer = Color.Parse("#211F26"),
                SurfaceContainerLow = Color.Parse("#1D1B20"),
                SurfaceContainerLowest = Color.Parse("#0F0D13"),
                InverseSurface = Color.Parse("#E6E0E9"),
                InverseOnSurface = Color.Parse("#322F35"),
                SurfaceTint = Color.Parse("#D0BCFF"),

                Outline = Color.Parse("#938F99"),
                OutlineVariant = Color.Parse("#49454F"),

                PrimaryFixed = Color.Parse("#EADDFF"),
                OnPrimaryFixed = Color.Parse("#21005D"),
                PrimaryFixedDim = Color.Parse("#D0BCFF"),
                OnPrimaryFixedVariant = Color.Parse("#4F378B"),
                InversePrimary = Color.Parse("#6750A4"),

                SecondaryFixed = Color.Parse("#E8DEF8"),
                OnSecondaryFixed = Color.Parse("#1D192B"),
                SecondaryFixedDim = Color.Parse("#CCC2DC"),
                OnSecondaryFixedVariant = Color.Parse("#4A4458"),

                TertiaryFixed = Color.Parse("#FFD8E4"),
                OnTertiaryFixed = Color.Parse("#31111D"),
                TertiaryFixedDim = Color.Parse("#EFB8C8"),
                OnTertiaryFixedVariant = Color.Parse("#633B48"),

                Background = Color.Parse("#141218"),
                OnBackground = Color.Parse("#E6E0E9"),
                SurfaceBright = Color.Parse("#3B383E"),
                SurfaceDim = Color.Parse("#141218"),
                Scrim = Color.Parse("#000000"),
                Shadow = Color.Parse("#000000"),
            };
        }
        else
        {
            return new ColorScheme
            {
                Primary = Color.Parse("#6750A4"),
                OnPrimary = Color.Parse("#FFFFFF"),
                PrimaryContainer = Color.Parse("#EADDFF"),
                OnPrimaryContainer = Color.Parse("#4F378B"),

                Secondary = Color.Parse("#625B71"),
                OnSecondary = Color.Parse("#FFFFFF"),
                SecondaryContainer = Color.Parse("#E8DEF8"),
                OnSecondaryContainer = Color.Parse("#4A4458"),

                Tertiary = Color.Parse("#7D5260"),
                OnTertiary = Color.Parse("#FFFFFF"),
                TertiaryContainer = Color.Parse("#FFD8E4"),
                OnTertiaryContainer = Color.Parse("#633B48"),

                Error = Color.Parse("#B3261E"),
                OnError = Color.Parse("#FFFFFF"),
                ErrorContainer = Color.Parse("#F9DEDC"),
                OnErrorContainer = Color.Parse("#8C1D18"),

                Surface = Color.Parse("#FEF7FF"),
                OnSurface = Color.Parse("#1D1B20"),
                SurfaceVariant = Color.Parse("#E7E0EC"),
                OnSurfaceVariant = Color.Parse("#49454F"),
                SurfaceContainerHighest = Color.Parse("#E6E0E9"),
                SurfaceContainerHigh = Color.Parse("#ECE6F0"),
                SurfaceContainer = Color.Parse("#F3EDF7"),
                SurfaceContainerLow = Color.Parse("#F7F2FA"),
                SurfaceContainerLowest = Color.Parse("#FFFFFF"),
                InverseSurface = Color.Parse("#322F35"),
                InverseOnSurface = Color.Parse("#F5EFF7"),
                SurfaceTint = Color.Parse("#6750A4"),

                Outline = Color.Parse("#79747E"),
                OutlineVariant = Color.Parse("#CAC4D0"),

                PrimaryFixed = Color.Parse("#CAC4D0"),
                OnPrimaryFixed = Color.Parse("#21005D"),
                PrimaryFixedDim = Color.Parse("#D0BCFF"),
                OnPrimaryFixedVariant = Color.Parse("#4F378B"),
                InversePrimary = Color.Parse("#D0BCFF"),

                SecondaryFixed = Color.Parse("#E8DEF8"),
                OnSecondaryFixed = Color.Parse("#1D192B"),
                SecondaryFixedDim = Color.Parse("#CCC2DC"),
                OnSecondaryFixedVariant = Color.Parse("#4A4458"),

                TertiaryFixed = Color.Parse("#FFD8E4"),
                OnTertiaryFixed = Color.Parse("#31111D"),
                TertiaryFixedDim = Color.Parse("#EFB8C8"),
                OnTertiaryFixedVariant = Color.Parse("#633B48"),

                Background = Color.Parse("#FEF7FF"),
                OnBackground = Color.Parse("#1D1B20"),
                SurfaceBright = Color.Parse("#FEF7FF"),
                SurfaceDim = Color.Parse("#DED8E1"),
                Scrim = Color.Parse("#000000"),
                Shadow = Color.Parse("#000000"),
            };
        }
    }

    public Dictionary<string, Color> GetProperties()
    {
        return new Dictionary<string, Color>
        {
            { nameof(this.Primary), this.Primary },
            { nameof(this.OnPrimary), this.OnPrimary },
            { nameof(this.PrimaryContainer), this.PrimaryContainer },
            { nameof(this.OnPrimaryContainer), this.OnPrimaryContainer },
            { nameof(this.Secondary), this.Secondary },
            { nameof(this.OnSecondary), this.OnSecondary },
            { nameof(this.SecondaryContainer), this.SecondaryContainer },
            { nameof(this.OnSecondaryContainer), this.OnSecondaryContainer },
            { nameof(this.Tertiary), this.Tertiary },
            { nameof(this.OnTertiary), this.OnTertiary },
            { nameof(this.TertiaryContainer), this.TertiaryContainer },
            { nameof(this.OnTertiaryContainer), this.OnTertiaryContainer },
            { nameof(this.Error), this.Error },
            { nameof(this.OnError), this.OnError },
            { nameof(this.ErrorContainer), this.ErrorContainer },
            { nameof(this.OnErrorContainer), this.OnErrorContainer },
            { nameof(this.Surface), this.Surface },
            { nameof(this.OnSurface), this.OnSurface },
            { nameof(this.SurfaceVariant), this.SurfaceVariant },
            { nameof(this.OnSurfaceVariant), this.OnSurfaceVariant },
            { nameof(this.SurfaceContainerHighest), this.SurfaceContainerHighest },
            { nameof(this.SurfaceContainerHigh), this.SurfaceContainerHigh },
            { nameof(this.SurfaceContainer), this.SurfaceContainer },
            { nameof(this.SurfaceContainerLow), this.SurfaceContainerLow },
            { nameof(this.SurfaceContainerLowest), this.SurfaceContainerLowest },
            { nameof(this.InverseSurface), this.InverseSurface },
            { nameof(this.InverseOnSurface), this.InverseOnSurface },
            { nameof(this.SurfaceTint), this.SurfaceTint },
            { nameof(this.Outline), this.Outline },
            { nameof(this.OutlineVariant), this.OutlineVariant },
            { nameof(this.PrimaryFixed), this.PrimaryFixed },
            { nameof(this.OnPrimaryFixed), this.OnPrimaryFixed },
            { nameof(this.PrimaryFixedDim), this.PrimaryFixedDim },
            { nameof(this.OnPrimaryFixedVariant), this.OnPrimaryFixedVariant },
            { nameof(this.InversePrimary), this.InversePrimary },
            { nameof(this.SecondaryFixed), this.SecondaryFixed },
            { nameof(this.OnSecondaryFixed), this.OnSecondaryFixed },
            { nameof(this.SecondaryFixedDim), this.SecondaryFixedDim },
            { nameof(this.OnSecondaryFixedVariant), this.OnSecondaryFixedVariant },
            { nameof(this.TertiaryFixed), this.TertiaryFixed },
            { nameof(this.OnTertiaryFixed), this.OnTertiaryFixed },
            { nameof(this.TertiaryFixedDim), this.TertiaryFixedDim },
            { nameof(this.OnTertiaryFixedVariant), this.OnTertiaryFixedVariant },
            { nameof(this.Background), this.Background },
            { nameof(this.OnBackground), this.OnBackground },
            { nameof(this.SurfaceBright), this.SurfaceBright },
            { nameof(this.SurfaceDim), this.SurfaceDim },
            { nameof(this.Scrim), this.Scrim },
            { nameof(this.Shadow), this.Shadow },
        };
    }

    public static double GetContrastValue(Contrast contrast)
    {
        return contrast switch
        {
            Contrast.Reduced => -1.0d,
            Contrast.Standard => 0d,
            Contrast.Medium => 0.5d,
            Contrast.High => 1.0d,
            _ => 0d,
        };
    }
}
