namespace Material3.Tokens;

public enum Elevations
{
    Level0,
    Level1,
    Level2,
    Level3,
    Level4,
    Level5,
}

internal static class ElevationExtension
{
    internal static double GetOpacity(this Elevations elevation)
    {
        return elevation switch
        {
            //https://github.com/flutter/flutter/blob/master/packages/flutter/lib/src/material/elevation_overlay.dart#L165
            Elevations.Level0 => 0d,
            Elevations.Level1 => 0.05d,
            Elevations.Level2 => 0.08d,
            Elevations.Level3 => 0.11d,
            Elevations.Level4 => 0.12d,
            Elevations.Level5 => 0.14d,
            _ => 0d,
        };
    }
}
