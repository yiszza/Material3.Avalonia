using Material3.Primitives;
using Material3.Tokens;

namespace Material3.Components;

[StyledProperty("Variant", typeof(IconButton.Variants), IconButton.Variants.Filled)]
[StyledProperty("WidthVariant", typeof(IconButton.WidthVariants), IconButton.WidthVariants.Default)]
[StyledProperty("Size", typeof(ButtonSizes), ButtonSizes.Small)]
[StyledProperty("Shape", typeof(ButtonShapes), ButtonShapes.Round)]
[StyledProperty("Elevation", typeof(Elevations), Elevations.Level0)]
[StyledProperty("ElevationColor", typeof(Color))]
[StyledProperty("StateLayerColor", typeof(Color))]
[StyledProperty("IconSource", typeof(IconSource))]
public partial class IconToggleButton : Avalonia.Controls.Primitives.ToggleButton { }
