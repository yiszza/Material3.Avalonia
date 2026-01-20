using Material3.Primitives;
using Material3.Tokens;

namespace Material3.Components;

[StyledProperty("Size", typeof(FAB.Sizes), FAB.Sizes.Small)]
[StyledProperty("Variant", typeof(FAB.Variants), FAB.Variants.Primary)]
[StyledProperty("IconSource", typeof(IconSource))]
[StyledProperty("Elevation", typeof(Elevations))]
[StyledProperty("ElevationColor", typeof(Color))]
[StyledProperty("StateLayerColor", typeof(Color))]
public partial class ExtendedFAB : Avalonia.Controls.Button { }
