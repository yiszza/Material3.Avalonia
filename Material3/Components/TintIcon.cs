using Avalonia.Controls;
using Avalonia.Platform;
using Avalonia.Rendering.SceneGraph;
using Avalonia.Skia;
using Avalonia.Svg.Skia;
using Material3.Primitives;
using SkiaSharp;

namespace Material3.Components;

[StyledProperty("Source", typeof(IconSource))]
[StyledProperty("Fill", typeof(IBrush))]
public partial class TintIcon : Control, IDisposable
{
    private readonly CustomDrawOperation drawOperation;

    public TintIcon()
    {
        this.drawOperation = new CustomDrawOperation();
        this.PropertyChanged += this.OnPropertyChanged;
    }

    public override void Render(DrawingContext context)
    {
        if (this.Source is null)
            return;

        if (this.Source.Kind is IconSource.Kinds.Geometry && this.Source.Value is Geometry geometry)
        {
            if (geometry.Transform is null)
            {
                var scale = Math.Min(
                    this.Bounds.Width / geometry.Bounds.Width,
                    this.Bounds.Height / geometry.Bounds.Height
                );

                var transformGroup = new TransformGroup();

                transformGroup.Children.Add(new ScaleTransform(scale, scale));

                transformGroup.Children.Add(
                    new TranslateTransform(
                        this.Bounds.Width / 2 - geometry.Bounds.Center.X * scale,
                        this.Bounds.Height / 2 - geometry.Bounds.Center.Y * scale
                    )
                );
                geometry.Transform = transformGroup;
                this.Source.Value = geometry;
            }

            context.DrawGeometry(this.Fill, null, geometry);
        }
        else
        {
            context.Custom(this.drawOperation);
        }
    }

    private void OnPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == SourceProperty)
        {
            this.drawOperation.Source = e.NewValue as IconSource;
            this.InvalidateVisual();
        }
        else if (e.Property == BoundsProperty)
        {
            this.drawOperation.Bounds = new Rect(this.Bounds.Size);
            this.InvalidateVisual();
        }
        else if (e.Property == FillProperty)
        {
            //var t = this.Foreground.GetType(); ImmutableSolidColorBrush
            this.drawOperation.TintColor = (this.Fill as ISolidColorBrush)?.Color;
            this.InvalidateVisual();
        }
    }

    public void Dispose()
    {
        this.drawOperation?.Dispose();

        if (this.Source.Kind is IconSource.Kinds.SKImage && this.Source.Value is SKImage image)
        {
            image.Dispose();
        }

        GC.SuppressFinalize(this);
    }

    private class CustomDrawOperation : ICustomDrawOperation
    {
        public Rect Bounds { get; set; } = new();
        public Color? TintColor { get; set; }
        public IconSource? Source { get; set; }

        public void Render(ImmediateDrawingContext context)
        {
            if (this.Source is null || this.TintColor is null)
                return;

            var leaseFeature = context.TryGetFeature<ISkiaSharpApiLeaseFeature>();
            if (leaseFeature != null)
            {
                using (var lease = leaseFeature.Lease())
                {
                    var canvas = lease.SkCanvas;
                    var rect = new Rect(this.Bounds.Size).ToSKRect();

                    using (var paint = new SKPaint())
                    {
                        paint.IsAntialias = true;
                        paint.FilterQuality = SKFilterQuality.High;

                        paint.ColorFilter = SKColorFilter.CreateBlendMode(
                            ((Color)this.TintColor).ToSKColor(),
                            SKBlendMode.SrcIn
                        );

                        if (
                            this.Source.Kind is IconSource.Kinds.SvgSource
                            && this.Source.Value is SvgSource { Picture: SKPicture picture }
                        )
                        {
                            var scaleX = (float)(this.Bounds.Width / picture!.CullRect.Width);
                            var scaleY = (float)(this.Bounds.Height / picture!.CullRect.Height);
                            var scale = scaleX;
                            canvas.Scale(scale, scale);
                            canvas.DrawPicture(picture, paint);
                        }
                        else if (
                            this.Source.Kind is IconSource.Kinds.SKImage
                            && this.Source.Value is SKImage image
                        )
                            canvas.DrawImage(image, rect, paint);
                    }
                }
            }
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }

        public bool Equals(ICustomDrawOperation? other)
        {
            return base.Equals(other);
        }

        public bool HitTest(Point p)
        {
            return false;
        }
    }
}
