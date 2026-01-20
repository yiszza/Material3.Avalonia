using System;
using System.Collections.Generic;
using System.Text;
using Material3.Primitives;
using Material3.Tokens;

namespace Material3.Components;

[StyledProperty("Variant", typeof(Variants), Variants.Filled)]
[StyledProperty("WidthVariant", typeof(WidthVariants), WidthVariants.Default)]
[StyledProperty("Size", typeof(ButtonSizes), ButtonSizes.Small)]
[StyledProperty("Shape", typeof(ButtonShapes), ButtonShapes.Round)]
[StyledProperty("Elevation", typeof(Elevations), Elevations.Level0)]
[StyledProperty("ElevationColor", typeof(Color))]
[StyledProperty("StateLayerColor", typeof(Color))]
[StyledProperty("IconSource", typeof(IconSource))]
public partial class IconButton : Avalonia.Controls.Button
{
    public enum Variants
    {
        Filled,
        Tonal,
        Outlined,
        Standard,
    }

    public enum WidthVariants
    {
        Default,
        Narrow,
        Wide,
    }
}
