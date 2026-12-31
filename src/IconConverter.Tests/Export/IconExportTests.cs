using IconConverter.Core.Conversion;
using IconConverter.Core.Resolutions;
using SkiaSharp;

namespace IconConverter.Tests.Export;

[TestFixture]
public class IconExportTests
{
    private readonly IconConversionService service = new();

    private static byte[] ReadSource(string fileName)
    {
        var directory = Path.Combine(TestContext.CurrentContext.TestDirectory, "TestData");
        return File.ReadAllBytes(Path.Combine(directory, fileName));
    }

    private static IEnumerable<TestCaseData> Presets()
    {
        yield return new TestCaseData(
            ResolutionPresets.Standard,
            new[] { 16, 24, 32, 48, 64, 128, 256 }
        ).SetName("StandardIcon");
        yield return new TestCaseData(
            ResolutionPresets.HighDpi,
            new[] { 16, 20, 24, 32, 40, 48, 64, 96, 128, 256 }
        ).SetName("HighDpiIcon");
        yield return new TestCaseData(
            ResolutionPresets.Complete,
            new[] { 16, 20, 24, 32, 40, 48, 64, 72, 80, 96, 128, 256 }
        ).SetName("CompleteIcon");
    }

    [TestCaseSource(nameof(Presets))]
    public void WriteIcon_Preset_ContainsEveryRequestedImage(
        IReadOnlyList<int> preset,
        int[] expectedSizes
    )
    {
        // Arrange
        var options = new ConversionOptions { Sizes = preset };
        var result = service.Convert(source: ReadSource("red.png"), options: options);
        using var output = new MemoryStream();

        // Act
        result.WriteIcon(output);

        // Assert
        output.Position = 0;
        using var reader = new BinaryReader(output);
        Assert.That(reader.ReadUInt32(), Is.EqualTo(0x00010000));
        Assert.That(reader.ReadUInt16(), Is.EqualTo(expectedSizes.Length));

        foreach (int size in expectedSizes)
        {
            Assert.That(reader.ReadByte(), Is.EqualTo(size % 256));
            Assert.That(reader.ReadByte(), Is.EqualTo(size % 256));
            reader.ReadBytes(6);
            int length = reader.ReadInt32();
            int offset = reader.ReadInt32();
            var payload = output.GetBuffer().AsSpan(offset, length);
            using var bitmap = SKBitmap.Decode(payload);
            Assert.That(bitmap.Width, Is.EqualTo(size));
            Assert.That(bitmap.Height, Is.EqualTo(size));
            Assert.That(bitmap.GetPixel(size / 2, size / 2).Alpha, Is.EqualTo(128));
            Assert.That(bitmap.GetPixel(0, 0).Alpha, Is.Zero);
        }
    }

    [Test]
    public void WriteIcon_FileDestination_CallerCanReopenExclusivelyAfterClosing()
    {
        // Arrange
        var result = service.Convert(source: ReadSource("red.svg"));
        string path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.ico");

        try
        {
            // Act
            using (var output = File.Create(path))
            {
                result.WriteIcon(output);
                Assert.That(output.CanWrite, Is.True);
            }

            // Assert
            using var reopened = File.Open(
                path: path,
                mode: FileMode.Open,
                access: FileAccess.Read,
                share: FileShare.None
            );
            using var bitmap = SKBitmap.Decode(reopened);
            Assert.That(bitmap.GetPixel(128, 128), Is.EqualTo(SKColors.Red));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [TestCase(1)]
    [TestCase(255)]
    [TestCase(256)]
    public void WriteIcon_SingleFrame_DecodesAsIcon(int size)
    {
        // Arrange
        var options = new ConversionOptions { Sizes = [size], FitMode = ImageFitMode.Stretch };
        var result = service.Convert(source: ReadSource("red.svg"), options: options);
        using var output = new MemoryStream();

        // Act
        result.WriteIcon(output);

        // Assert
        using var codec = SKCodec.Create(new SKMemoryStream(output.ToArray()));
        Assert.That(codec.EncodedFormat, Is.EqualTo(SKEncodedImageFormat.Ico));
        Assert.That(codec.Info.Width, Is.EqualTo(size));
        Assert.That(codec.Info.Height, Is.EqualTo(size));
        using var bitmap = SKBitmap.Decode(codec);
        Assert.That(bitmap.GetPixel(0, 0), Is.EqualTo(SKColors.Red));
    }

    [Test]
    public void WriteIcon_InsufficientCapacity_PropagatesFailureAndAllowsRetry()
    {
        // Arrange
        var result = service.Convert(source: ReadSource("red.jpg"));
        using var limited = new MemoryStream(new byte[32]);
        using var retry = new MemoryStream();

        // Act
        Action export = () => result.WriteIcon(limited);

        // Assert
        Assert.That(export, Throws.TypeOf<NotSupportedException>());
        Assert.That(limited.CanWrite, Is.True);
        result.WriteIcon(retry);
        using var bitmap = SKBitmap.Decode(retry.ToArray());
        Assert.That(bitmap.Width, Is.EqualTo(256));
    }

    [Test]
    public void WriteIcon_RepeatedConversions_PreservesEarlierOutputAndStreamOwnership()
    {
        // Arrange
        var original = service.Convert(source: ReadSource("red.png"));
        using var expected = new MemoryStream();
        original.WriteIcon(expected);
        var replacement = ReadSource("red.jpg");
        using var output = new MemoryStream();

        // Act
        for (int index = 0; index < 10; index++)
        {
            service.Convert(source: replacement);
        }

        original.WriteIcon(output);

        // Assert
        Assert.That(output.CanWrite, Is.True);
        Assert.That(output.Position, Is.EqualTo(expected.Length));
        Assert.That(output.ToArray(), Is.EqualTo(expected.ToArray()));
    }
}
