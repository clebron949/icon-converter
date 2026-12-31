using IconConverter.Core.Imaging;
using SkiaSharp;

namespace IconConverter.Core.Conversion;

/// <summary>Owns a decoded image. Finish rendering before disposing this instance.</summary>
public sealed class IconSource : IDisposable
{
    private readonly SKPicture _picture;
    private readonly bool _isRaster;
    private bool _disposed;

    internal IconSource(byte[] source)
    {
        _picture = ImageLoader.Load(source, out _isRaster);
        Width = _picture.CullRect.Width;
        Height = _picture.CullRect.Height;
        Format = _isRaster ? (source[0] == 0xff ? "JPEG" : "PNG") : "SVG";
    }

    public float Width { get; }
    public float Height { get; }
    public string Format { get; }

    public byte[] CreatePreview()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        const int maxPixels = 768;
        float scale = maxPixels / Math.Max(Width, Height);

        if (_isRaster)
        {
            scale = Math.Min(1, scale);
        }

        int width = Math.Max(1, (int)Math.Round(Width * scale));
        int height = Math.Max(1, (int)Math.Round(Height * scale));
        var info = new SKImageInfo(
            width: width,
            height: height,
            colorType: SKColorType.Rgba8888,
            alphaType: SKAlphaType.Premul
        );
        using var surface = SKSurface.Create(info);
        var canvas = surface.Canvas;
        canvas.Clear(SKColors.Transparent);
        canvas.Scale(scale);
        canvas.Translate(-_picture.CullRect.Left, -_picture.CullRect.Top);
        canvas.DrawPicture(_picture);
        using var image = surface.Snapshot();
        using var png = image.Encode(SKEncodedImageFormat.Png, 100)
            ?? throw new InvalidOperationException("Unable to create the source preview.");

        return png.ToArray();
    }

    public ConversionResult Render(
        ConversionOptions options,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(options);
        return Render(
            options: options,
            sizes: options.ValidateAndGetSizes(),
            cancellationToken: cancellationToken
        );
    }

    internal ConversionResult Render(
        ConversionOptions options,
        int[] sizes,
        CancellationToken cancellationToken
    )
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        var renderer = new ImageRenderer(options);
        var frames = new IconFrame[sizes.Length];

        for (int index = 0; index < sizes.Length; index++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            frames[index] = renderer.Render(
                picture: _picture,
                size: sizes[index],
                isRaster: _isRaster
            );
        }

        cancellationToken.ThrowIfCancellationRequested();
        return new ConversionResult(frames);
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            _disposed = true;
            _picture.Dispose();
        }
    }
}
