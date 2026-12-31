using System.Text;
using IconConverter.Core.Conversion;
using SkiaSharp;

namespace IconConverter.Tests.Conversion;

public class CustomizationTests
{
    private readonly IconConversionService service = new();
    private static readonly byte[] StripedSvg = Encoding.UTF8.GetBytes(
        """
        <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 80 40">
            <rect width="80" height="40" fill="red"/>
            <rect width="20" height="40" fill="blue"/>
        </svg>
        """
    );

    private SKBitmap Render(ConversionOptions options)
    {
        var result = service.Convert(source: StripedSvg, options: options with { Sizes = [100] });
        return SKBitmap.Decode(result.Frames.Single().Png.Span);
    }

    [TestCase(ImageFitMode.Fit, false, true)]
    [TestCase(ImageFitMode.Fill, true, false)]
    [TestCase(ImageFitMode.Stretch, true, true)]
    [TestCase(ImageFitMode.Original, false, false)]
    public void LayoutControlsCroppingAndScaling(ImageFitMode mode, bool coversTop, bool blueAtLeft)
    {
        using var bitmap = Render(new ConversionOptions { FitMode = mode });
        Assert.That(bitmap.GetPixel(50, 5).Alpha > 0, Is.EqualTo(coversTop));
        Assert.That(bitmap.GetPixel(5, 50).Blue > 0, Is.EqualTo(blueAtLeft));
        Assert.That(bitmap.GetPixel(50, 50), Is.EqualTo(SKColors.Red));

        if (mode == ImageFitMode.Original)
        {
            Assert.That(bitmap.GetPixel(9, 50).Alpha, Is.Zero);
            Assert.That(bitmap.GetPixel(10, 50), Is.EqualTo(SKColors.Blue));
        }
    }

    [Test]
    public void ZoomAndOffsetsMoveContentWithinPaddedArea()
    {
        using var bitmap = Render(
            new ConversionOptions
            {
                FitMode = ImageFitMode.Stretch,
                PaddingPercent = 10,
                ZoomPercent = 50,
                OffsetXPercent = 25,
                OffsetYPercent = -25,
            }
        );

        Assert.That(bitmap.GetPixel(49, 25).Alpha, Is.Zero);
        Assert.That(bitmap.GetPixel(51, 25), Is.EqualTo(SKColors.Blue));
        Assert.That(bitmap.GetPixel(75, 49), Is.EqualTo(SKColors.Red));
        Assert.That(bitmap.GetPixel(75, 51).Alpha, Is.Zero);
    }

    [Test]
    public void RoundedBackgroundRemainsVisibleInPaddingWhenZoomed()
    {
        using var bitmap = Render(
            new ConversionOptions
            {
                BackgroundArgb = 0xff00ff00,
                CornerRadiusPercent = 25,
                PaddingPercent = 10,
                ZoomPercent = 200,
            }
        );

        Assert.That(bitmap.GetPixel(0, 0).Alpha, Is.Zero);
        Assert.That(bitmap.GetPixel(50, 9), Is.EqualTo(SKColors.Lime));
        Assert.That(bitmap.GetPixel(50, 11), Is.EqualTo(SKColors.Red));
    }

    [Test]
    public void RoundedCornersClipTheForegroundAtEveryResolution()
    {
        var options = new ConversionOptions
        {
            Sizes = [16, 256],
            FitMode = ImageFitMode.Stretch,
            CornerRadiusPercent = 50,
        };
        var result = service.Convert(source: StripedSvg, options: options);

        foreach (var frame in result.Frames)
        {
            using var bitmap = SKBitmap.Decode(frame.Png.Span);
            Assert.That(bitmap.GetPixel(0, 0).Alpha, Is.Zero);
            Assert.That(bitmap.GetPixel(frame.Size / 2, frame.Size / 2), Is.EqualTo(SKColors.Red));
        }
    }

    [TestCase("red.png", ImageFitMode.Fit, 100, false, true)]
    [TestCase("red.jpg", ImageFitMode.Fill, 100, true, true)]
    [TestCase("red.jpg", ImageFitMode.Stretch, 100, true, true)]
    [TestCase("red.jpg", ImageFitMode.Original, 100, false, false)]
    [TestCase("red.png", ImageFitMode.Fit, 50, false, false)]
    [TestCase("red.svg", ImageFitMode.Fill, 200, false, false)]
    public void WarningsReflectActualRasterScaling(
        string fileName,
        ImageFitMode mode,
        float zoom,
        bool firstWarning,
        bool secondWarning
    )
    {
        var directory = Path.Combine(TestContext.CurrentContext.TestDirectory, "TestData");
        var source = File.ReadAllBytes(Path.Combine(directory, fileName));
        var options = new ConversionOptions
        {
            Sizes = [80, 160],
            FitMode = mode,
            ZoomPercent = zoom,
        };
        var result = service.Convert(source: source, options: options);

        Assert.That(result.Frames[0].IsUpscaled, Is.EqualTo(firstWarning));
        Assert.That(result.Frames[1].IsUpscaled, Is.EqualTo(secondWarning));
        Assert.That(result.HasUpscalingWarning, Is.EqualTo(firstWarning || secondWarning));
    }

    [Test]
    public void InvalidSettingsAreRejectedBeforeRendering()
    {
        ConversionOptions[] invalidOptions =
        [
            new() { PaddingPercent = 50 },
            new() { CornerRadiusPercent = -1 },
            new() { ZoomPercent = 0 },
            new() { OffsetXPercent = float.NaN },
            new() { OffsetYPercent = 101 },
            new() { FitMode = (ImageFitMode)99 },
        ];

        foreach (var options in invalidOptions)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                service.Convert(source: StripedSvg, options: options)
            );
        }
    }
}
