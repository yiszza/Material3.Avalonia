using Avalonia.Media.Immutable;
using Avalonia.Rendering.Composition;

namespace Material3.Interactions;

internal sealed class Ripple
{
    private static int id = 0;
    public int Id { get; private set; }
    public Point Center { get; set; }
    public double MaxRadius { get; set; }
    public double Progress { get; set; } = 0d;

    public Ripple()
    {
        this.Id = id++;
    }
}

internal enum PointerState
{
    Exited,
    Entered,
    Pressed,
    Released,
}

internal class StatelayerHandler : CompositionCustomVisualHandler, IDisposable
{
    internal record UpdateProgress(int Id, double Progress);

    internal record UpdateState(PointerState Value);

    internal record UpdatePropertys(Color Color, CornerRadius CornerRadius);

    private Color color = Colors.Transparent;

    private RoundedRect clip = default;

    private PointerState pointerState = PointerState.Exited;

    private readonly SortedDictionary<int, Ripple> ripples = [];

    public override void OnRender(ImmediateDrawingContext drawingContext)
    {
        drawingContext.PushClip(this.clip);
        var list = this.ripples.Values.ToList();

        if (
            this.pointerState is PointerState.Entered
            || this.pointerState is PointerState.Released
                && (list.Count == 0 || list[^1].Progress >= 1)
        )
        {
            var brush = new ImmutableSolidColorBrush(this.color, 0.08d);
            drawingContext.FillRectangle(brush, this.GetRenderBounds());
        }

        if (list.Count > 0)
        {
            foreach (var ripple in this.ripples.Values.ToList()[..^1])
            {
                var brush = new ImmutableSolidColorBrush(
                    this.color,
                    0.10d - 0.06d * ripple.Progress
                );
                var radius = ripple.Progress * ripple.MaxRadius;
                drawingContext.DrawEllipse(brush, null, ripple.Center, radius, radius);

                if (ripple.Progress >= 1)
                {
                    this.ripples.Remove(ripple.Id);
                }
            }

            {
                var ripple = list[^1];
                if (ripple.Progress >= 1 && this.pointerState is not PointerState.Pressed)
                {
                    return;
                }
                var brush = new ImmutableSolidColorBrush(this.color, 0.10d * ripple.Progress);
                var radius = ripple.Progress * ripple.MaxRadius;
                drawingContext.DrawEllipse(brush, null, ripple.Center, radius, radius);
            }
        }
    }

    public override void OnMessage(object message)
    {
        if (message is Ripple ripple)
        {
            this.ripples.Add(ripple.Id, ripple);
        }
        else if (message is UpdateProgress updateProgress)
        {
            this.ripples[updateProgress.Id].Progress = updateProgress.Progress;
        }
        else if (message is UpdateState updateState)
        {
            this.pointerState = updateState.Value;
        }
        else if (message is UpdatePropertys updateProperty)
        {
            this.color = updateProperty.Color;
            var radii = updateProperty.CornerRadius;
            this.clip = new RoundedRect(
                this.GetRenderBounds(),
                radii.TopLeft,
                radii.TopRight,
                radii.BottomRight,
                radii.BottomLeft
            );
        }
        this.Invalidate();
    }

    internal static double GetMaxRadius(Rect bounds, Point center)
    {
        var corners = new[]
        {
            new Point(0, 0),
            new Point(bounds.Width, 0),
            new Point(0, bounds.Height),
            new Point(bounds.Width, bounds.Height),
        };
        return corners
            .Select(c => Math.Sqrt(Math.Pow(c.X - center.X, 2) + Math.Pow(c.Y - center.Y, 2)))
            .Max();
    }

    internal static double Ease(double progress)
    {
        var f = progress - 1d;
        return f * f * f + 1d;
    }

    public void Dispose()
    {
        this.ripples.Clear();
    }
}
