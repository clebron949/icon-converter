using IconConverter.Core.Conversion;
using SkiaSharp;

namespace IconConverter.Core.Imaging;

internal sealed class ImageRenderer
{
    private readonly ConversionOptions options;

    public ImageRenderer(ConversionOptions options)
    {
        this.options = options;
    }

    public IconFrame Render(SKPicture picture, int size, bool isRaster)
    {
        var info = new SKImageInfo(
            width: size,
            height: size,
            colorType: SKColorType.Rgba8888,
            alphaType: SKAlphaType.Premul
        );
        using var surface = SKSurface.Create(info);
        var canvas = surface.Canvas;
        canvas.Clear(SKColors.Transparent);
        DrawBackground(canvas, size);

        float padding = size * options.PaddingPercent / 100f;
        float available = size - 2 * padding;
        var bounds = picture.CullRect;
        var scale = CalculateScale(bounds, available);
        float centerX = size / 2f + available * options.OffsetXPercent / 100f;
        float centerY = size / 2f + available * options.OffsetYPercent / 100f;

        var viewport = SKRect.Create(size, size);
        viewport.Inflate(-padding, -padding);
        canvas.ClipRect(rect: viewport, operation: SKClipOperation.Intersect, antialias: true);
        canvas.Translate(centerX, centerY);
        canvas.Scale(scale.X, scale.Y);
        canvas.Translate(-bounds.MidX, -bounds.MidY);
        canvas.DrawPicture(picture);

        using var image = surface.Snapshot();
        using var png = image.Encode(SKEncodedImageFormat.Png, 100)
            ?? throw new InvalidOperationException("Unable to encode the icon frame.");

        return new IconFrame(size, png.ToArray())
        {
            IsUpscaled = isRaster && (scale.X > 1 || scale.Y > 1),
        };
    }

    private void DrawBackground(SKCanvas canvas, int size)
    {
        float radius = size * options.CornerRadiusPercent / 100f;

        if (radius > 0)
        {
            using var outline = new SKRoundRect(SKRect.Create(size, size), radius);
            canvas.ClipRoundRect(
                rect: outline,
                operation: SKClipOperation.Intersect,
                antialias: true
            );
        }

        canvas.DrawColor(new SKColor(options.BackgroundArgb));
    }

    private (float X, float Y) CalculateScale(SKRect bounds, float available)
    {
        float horizontal = available / bounds.Width;
        float vertical = available / bounds.Height;
        float fit = Math.Min(horizontal, vertical);
        float fill = Math.Max(horizontal, vertical);
        float zoom = options.ZoomPercent / 100f;

        var (scaleX, scaleY) = options.FitMode switch
        {
            ImageFitMode.Fit => (fit, fit),
            ImageFitMode.Fill => (fill, fill),
            ImageFitMode.Stretch => (horizontal, vertical),
            ImageFitMode.Original => (1f, 1f),
            _ => throw new ArgumentOutOfRangeException(nameof(options.FitMode)),
        };

        return (scaleX * zoom, scaleY * zoom);
    }
}
