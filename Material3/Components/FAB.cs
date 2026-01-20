using System;
using System.Collections.Generic;
using System.Text;
using Material3.Primitives;
using Material3.Tokens;

namespace Material3.Components;

[StyledProperty("Size", typeof(Sizes), Sizes.Small)]
[StyledProperty("Variant", typeof(Variants), Variants.Primary)]
[StyledProperty("IconSource", typeof(IconSource))]
[StyledProperty("Elevation", typeof(Elevations))]
[StyledProperty("ElevationColor", typeof(Color))]
[StyledProperty("StateLayerColor", typeof(Color))]
public partial class FAB : Avalonia.Controls.Button
{
    public enum Sizes
    {
        Small,
        Medium,
        Large,
    }

    public enum Variants
    {
        Primary,
        Secondary,
        Tertiary,
        TonalPrimary,
        TonalSecondary,
        TonalTertiary,
    }
}
