using Material3.Primitives;
using Material3.Tokens;

namespace Material3.Components;

[StyledProperty("Variant", typeof(Variants), Variants.Filled)]
[StyledProperty("Size", typeof(ButtonSizes), ButtonSizes.Small)]
[StyledProperty("Shape", typeof(ButtonShapes), ButtonShapes.Round)]
[StyledProperty("Elevation", typeof(Elevations), Elevations.Level0)]
[StyledProperty("ElevationColor", typeof(Color))]
[StyledProperty("StateLayerColor", typeof(Color))]
[StyledProperty("IconSource", typeof(IconSource))]
public partial class ToggleButton : Avalonia.Controls.Primitives.ToggleButton
{
    public enum Variants
    {
        Elevated,
        Filled,
        Tonal,
        Outlined,
    }
}
