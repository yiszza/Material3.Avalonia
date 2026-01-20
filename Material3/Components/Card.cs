using System;
using System.Collections.Generic;
using System.Text;
using Avalonia.Controls;
using Material3.Tokens;

namespace Material3.Components;

[StyledProperty("Variant", typeof(Variants), Variants.Filled)]
[StyledProperty("Elevation", typeof(Elevations), Elevations.Level0)]
[StyledProperty("ElevationColor", typeof(Color))]
[StyledProperty("StateLayerColor", typeof(Color))]
public partial class Card : ContentControl
{
    public enum Variants
    {
        Elevated,
        Filled,
        Outlined,
    }
}
