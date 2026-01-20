using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Rendering.Composition;
using Avalonia.Threading;
using Material3.Interactions;
using Material3.Tokens;

namespace Material3.Primitives;

[StyledProperty("Elevation", typeof(Elevations), Elevations.Level0)]
[StyledProperty("ElevationColor", typeof(Color))]
[StyledProperty("StateColor", typeof(Color))]
[StyledProperty("CornerRadius", typeof(CornerRadius))]
public partial class StateLayer : Control, IDisposable
{
    private RoundedRect clip = new();
    private readonly SolidColorBrush brush = new(Colors.Transparent, 0d);

    private StatelayerHandler? stateLayerHandler;
    private CompositionCustomVisual? stateLayerVisual;

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == ElevationProperty)
        {
            this.brush.Opacity = this.Elevation.GetOpacity();
            this.InvalidateVisual();
        }
        else if (change.Property == ElevationColorProperty)
        {
            this.brush.Color = this.ElevationColor;
            this.InvalidateVisual();
        }
        else if (change.Property == BoundsProperty || change.Property == CornerRadiusProperty)
        {
            if (change.Property == BoundsProperty)
            {
                var size = new Vector(this.Bounds.Width, this.Bounds.Height);
                this.stateLayerVisual!.Size = size;
            }

            this.stateLayerVisual?.SendHandlerMessage(
                new StatelayerHandler.UpdatePropertys(this.StateColor, this.CornerRadius)
            );

            this.clip = new RoundedRect(
                this.Bounds,
                this.CornerRadius.TopLeft,
                this.CornerRadius.TopRight,
                this.CornerRadius.BottomRight,
                this.CornerRadius.BottomLeft
            );
            this.InvalidateVisual();
        }
    }

    public override void Render(DrawingContext context)
    {
        context.PushClip(this.clip);
        context.FillRectangle(this.brush, this.Bounds);
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);

        if (ElementComposition.GetElementVisual(this)?.Compositor is Compositor compositor)
        {
            this.stateLayerHandler = new StatelayerHandler();
            this.stateLayerVisual = compositor.CreateCustomVisual(this.stateLayerHandler);
            ElementComposition.SetElementChildVisual(this, this.stateLayerVisual);

            this.stateLayerVisual?.SendHandlerMessage(
                new StatelayerHandler.UpdatePropertys(this.StateColor, this.CornerRadius)
            );
        }
    }

    protected override void OnPointerEntered(PointerEventArgs e)
    {
        base.OnPointerEntered(e);

        this.stateLayerVisual?.SendHandlerMessage(
            new StatelayerHandler.UpdateState(PointerState.Entered)
        );
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);

        this.stateLayerVisual?.SendHandlerMessage(
            new StatelayerHandler.UpdateState(PointerState.Pressed)
        );

        var center = e.GetPosition(this);
        var ripple = new Ripple
        {
            Center = center,
            MaxRadius = StatelayerHandler.GetMaxRadius(this.Bounds, center),
        };
        this.stateLayerVisual?.SendHandlerMessage(ripple);

        var id = ripple.Id;
        var start = DateTime.UtcNow;
        var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16) };
        timer.Tick += (_, __) =>
        {
            var elapsed = DateTime.UtcNow - start;
            var progress = StatelayerHandler.Ease(Math.Min(1.0, elapsed.TotalMilliseconds / 350));
            this.stateLayerVisual?.SendHandlerMessage(
                new StatelayerHandler.UpdateProgress(id, progress)
            );

            if (progress >= 1)
            {
                timer.Stop();
            }
        };
        timer.Start();
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);

        this.stateLayerVisual?.SendHandlerMessage(
            new StatelayerHandler.UpdateState(PointerState.Released)
        );
    }

    protected override void OnPointerExited(PointerEventArgs e)
    {
        base.OnPointerExited(e);

        this.stateLayerVisual?.SendHandlerMessage(
            new StatelayerHandler.UpdateState(PointerState.Exited)
        );
    }

    public void Dispose()
    {
        this.stateLayerHandler?.Dispose();
        ElementComposition.SetElementChildVisual(this, null);
        GC.SuppressFinalize(this);
    }
}
