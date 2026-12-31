using System.Xml;
using System.Xml.Linq;
using SkiaSharp;
using Svg.Skia;

namespace IconConverter.Core.Imaging;

internal static class ImageLoader
{
    public static SKPicture Load(byte[] source, out bool isRaster)
    {
        ReadOnlySpan<byte> bytes = source;

        isRaster =
            bytes.StartsWith(new byte[] { 0x89, 0x50, 0x4e, 0x47 })
            || bytes.StartsWith(new byte[] { 0xff, 0xd8 });

        if (isRaster)
        {
            return LoadRaster(source);
        }

        return LoadSvg(source);
    }

    private static SKPicture LoadRaster(byte[] source)
    {
        using var codec = SKCodec.Create(new SKMemoryStream(source))
            ?? throw new InvalidDataException("Invalid PNG or JPEG header.");
        var info = codec.Info;

        if ((long)info.Width * info.Height > 64_000_000)
        {
            throw new InvalidDataException("The image exceeds the 64 megapixel limit.");
        }

        using var bitmap = new SKBitmap(
            info.Width,
            info.Height,
            SKColorType.Rgba8888,
            SKAlphaType.Premul
        );

        if (codec.GetPixels(bitmap.Info, bitmap.GetPixels()) != SKCodecResult.Success)
        {
            throw new InvalidDataException("The PNG or JPEG is incomplete or corrupt.");
        }

        using var recorder = new SKPictureRecorder();
        var canvas = recorder.BeginRecording(SKRect.Create(info.Width, info.Height));
        using var image = SKImage.FromBitmap(bitmap);
        canvas.DrawImage(image, 0, 0, new SKSamplingOptions(SKCubicResampler.Mitchell));

        return recorder.EndRecording();
    }

    private static SKPicture LoadSvg(byte[] source)
    {
        try
        {
            using var stream = new MemoryStream(source, writable: false);

            using var reader = XmlReader.Create(
                stream,
                new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null }
            );

            var document = XDocument.Load(reader, LoadOptions.PreserveWhitespace);

            if (document.Root?.Name.LocalName != "svg")
            {
                throw new InvalidDataException("Choose an SVG, PNG or JPEG image.");
            }

            using var svg = new SKSvg();
            svg.Settings.EnableJavaScript = false;
            using var svgReader = document.CreateReader();
            var picture = svg.Load(svgReader)
                ?? throw new InvalidDataException("Unable to render SVG.");
            // Svg.Skia can substitute a default viewport for explicitly empty dimensions.
            var root = document.Root;
            bool invalidWidth =
                root.Attribute("width") != null && svg.SourceDocument?.Width.Value <= 0;
            bool invalidHeight =
                root.Attribute("height") != null && svg.SourceDocument?.Height.Value <= 0;

            if (invalidWidth || invalidHeight)
            {
                throw new InvalidDataException("Explicit SVG dimensions must be positive.");
            }

            var bounds = picture.CullRect;

            if (bounds.IsEmpty || !float.IsFinite(bounds.Width) || !float.IsFinite(bounds.Height))
            {
                throw new InvalidDataException("The SVG needs valid dimensions or a viewBox.");
            }

            // Retain the vector commands independently of the SVG document lifetime.
            using var recorder = new SKPictureRecorder();
            recorder.BeginRecording(bounds).DrawPicture(picture);

            return recorder.EndRecording();
        }
        catch (XmlException exception)
        {
            throw new InvalidDataException("Invalid SVG or unsupported image format.", exception);
        }
    }
}
