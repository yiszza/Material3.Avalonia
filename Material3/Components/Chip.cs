using System;
using System.Collections.Generic;
using System.Text;
using Avalonia.Controls;
using Material3.Primitives;
using Material3.Tokens;

namespace Material3.Components;

[StyledProperty("Variant", typeof(Variants), Variants.Assist)]
[StyledProperty("Elevation", typeof(Elevations), Elevations.Level0)]
[StyledProperty("ElevationColor", typeof(Color))]
[StyledProperty("StateLayerColor", typeof(Color))]
[StyledProperty("LeadingIconSource", typeof(IconSource))]
[StyledProperty("LeadingIconBrush", typeof(IBrush))]
[StyledProperty("TrailingIconSource", typeof(IconSource))]
[StyledProperty("TrailingIconBrush", typeof(IBrush))]
public partial class Chip : Avalonia.Controls.Primitives.ToggleButton
{
    public enum Variants
    {
        Assist,
        AssistElevated,
        Filter,
        FilterElevated,
        Input,
        Suggestion,
        SuggestionElevated,
    }

    protected override void Toggle()
    {
        if (this.Variant is Variants.Filter or Variants.FilterElevated or Variants.Input)
        {
            base.Toggle();
        }
    }
}
