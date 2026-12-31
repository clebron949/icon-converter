using System.Text;
using IconConverter.Core.Conversion;

namespace IconConverter.Tests.Conversion;

[TestFixture]
public class ConversionFailureTests
{
    private readonly IconConversionService service = new();

    [Test]
    public void Convert_OversizedPngHeader_RejectsBeforePixelDecode()
    {
        // Arrange
        var directory = Path.Combine(TestContext.CurrentContext.TestDirectory, "TestData");
        var source = File.ReadAllBytes(Path.Combine(directory, "red.png"));
        // A valid 8001 x 8000 RGBA header, including its CRC, with the original small pixel payload.
        byte[] oversizedHeader =
        [
            73,
            72,
            68,
            82,
            0,
            0,
            31,
            65,
            0,
            0,
            31,
            64,
            8,
            6,
            0,
            0,
            0,
            233,
            51,
            198,
            202,
        ];
        oversizedHeader.CopyTo(source, 12);

        // Act
        Action convert = () => service.Convert(source: source);

        // Assert
        Assert.That(
            convert,
            Throws.TypeOf<InvalidDataException>().With.Message.Contains("64 megapixel")
        );
    }

    [TestCase("red.png", 8)]
    [TestCase("red.png", 120)]
    [TestCase("red.jpg", 2)]
    [TestCase("red.jpg", 630)]
    public void Convert_TruncatedRaster_RejectsIncompleteImage(string fileName, int retainedBytes)
    {
        // Arrange
        var directory = Path.Combine(TestContext.CurrentContext.TestDirectory, "TestData");
        var source = File.ReadAllBytes(Path.Combine(directory, fileName));
        var truncated = source[..retainedBytes];

        // Act
        Action convert = () => service.Convert(source: truncated);

        // Assert
        Assert.That(convert, Throws.TypeOf<InvalidDataException>());
    }

    [TestCase("32px", "16px")]
    [TestCase("100%", "100%")]
    public void Convert_ValidSvgDimensions_RendersContent(string width, string height)
    {
        // Arrange
        var source = Encoding.UTF8.GetBytes(
            $"""
            <svg xmlns="http://www.w3.org/2000/svg" width="{width}" height="{height}" viewBox="0 0 32 16">
                <rect width="32" height="16" fill="red"/>
            </svg>
            """
        );

        // Act
        var result = service.Convert(source: source);

        // Assert
        using var bitmap = SkiaSharp.SKBitmap.Decode(result.Frames[0].Png.Span);
        Assert.That(bitmap.GetPixel(8, 8), Is.EqualTo(SkiaSharp.SKColors.Red));
    }

    [TestCase("")]
    [TestCase("<!DOCTYPE svg><svg width='16' height='16'/>")]
    [TestCase("<svg width='0px' height='32'/>")]
    [TestCase("<svg width='32' height='-5'/>")]
    [TestCase("<svg xmlns='http://www.w3.org/2000/svg' width='0' height='0'/>")]
    public void Convert_InvalidDocument_RejectsInput(string text)
    {
        // Arrange
        var source = Encoding.UTF8.GetBytes(text);

        // Act
        Action convert = () => service.Convert(source: source);

        // Assert
        Assert.That(convert, Throws.TypeOf<InvalidDataException>());
    }

    [Test]
    public void Convert_AlreadyCancelled_StopsBeforeDecoding()
    {
        // Arrange
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        // Act
        Action convert = () => service.Convert(source: [], cancellationToken: cancellation.Token);

        // Assert
        var exception = Assert.Throws<OperationCanceledException>(convert);
        Assert.That(exception!.CancellationToken, Is.EqualTo(cancellation.Token));
    }

    [Test]
    public void Convert_NullSource_IdentifiesMissingArgument()
    {
        // Arrange
        byte[]? source = null;

        // Act
        Action convert = () => service.Convert(source: source!);

        // Assert
        var exception = Assert.Throws<ArgumentNullException>(convert);
        Assert.That(exception!.ParamName, Is.EqualTo("source"));
    }

    [TestCase(float.NaN)]
    [TestCase(float.PositiveInfinity)]
    [TestCase(1001f)]
    public void Convert_InvalidZoom_IdentifiesSetting(float zoom)
    {
        // Arrange
        var options = new ConversionOptions { ZoomPercent = zoom };

        // Act
        Action convert = () => service.Convert(source: [], options: options);

        // Assert
        var exception = Assert.Throws<ArgumentOutOfRangeException>(convert);
        Assert.That(exception!.ParamName, Is.EqualTo(nameof(ConversionOptions.ZoomPercent)));
    }
}
