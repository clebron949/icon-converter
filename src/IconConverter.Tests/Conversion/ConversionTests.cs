using System.Text;
using IconConverter.Core.Conversion;
using IconConverter.Core.Resolutions;
using SkiaSharp;

namespace IconConverter.Tests.Conversion;

public class ConversionTests
{
    private readonly IconConversionService service = new();

    private static byte[] ReadImage(string name) =>
        File.ReadAllBytes(Path.Combine(TestContext.CurrentContext.TestDirectory, "TestData", name));

    [TestCase("red.svg", 255)]
    [TestCase("red.png", 128)]
    [TestCase("red.jpg", 255)]
    public void DefaultConversionPreservesColorAndCentersImage(string fileName, int alpha)
    {
        var result = service.Convert(ReadImage(fileName));
        Assert.That(
            result.Frames.Select(frame => frame.Size),
            Is.EqualTo(ResolutionPresets.Standard)
        );

        foreach (var frame in result.Frames)
        {
            using var bitmap = SKBitmap.Decode(frame.Png.Span);
            Assert.That(bitmap.Width, Is.EqualTo(frame.Size));
            Assert.That(bitmap.Height, Is.EqualTo(frame.Size));
            var center = bitmap.GetPixel(frame.Size / 2, frame.Size / 2);
            Assert.That(center.Red, Is.GreaterThan(245));
            Assert.That(center.Alpha, Is.EqualTo(alpha));
            Assert.That(bitmap.GetPixel(frame.Size / 2, 0).Alpha, Is.Zero);
        }
    }

    [Test]
    public void IconDirectoryPointsToExactPreviewData()
    {
        int[] sizes = [256, 16, 37];
        var result = service.Convert(ReadImage("red.svg"), new ConversionOptions { Sizes = sizes });
        using var output = new MemoryStream();
        result.WriteIcon(output);
        output.Position = 0;
        using var reader = new BinaryReader(output);
        Assert.That(reader.ReadUInt16(), Is.Zero);
        Assert.That(reader.ReadUInt16(), Is.EqualTo(1));
        Assert.That(reader.ReadUInt16(), Is.EqualTo(sizes.Length));
        int offset = 6 + 16 * sizes.Length;

        foreach (var frame in result.Frames)
        {
            Assert.That(reader.ReadByte(), Is.EqualTo(frame.Size % 256));
            Assert.That(reader.ReadByte(), Is.EqualTo(frame.Size % 256));
            Assert.That(reader.ReadUInt16(), Is.Zero);
            Assert.That(reader.ReadUInt16(), Is.EqualTo(1));
            Assert.That(reader.ReadUInt16(), Is.EqualTo(32));
            Assert.That(reader.ReadInt32(), Is.EqualTo(frame.Png.Length));
            Assert.That(reader.ReadInt32(), Is.EqualTo(offset));
            offset += frame.Png.Length;
        }

        foreach (var frame in result.Frames)
        {
            Assert.That(reader.ReadBytes(frame.Png.Length), Is.EqualTo(frame.Png.ToArray()));
        }

        Assert.That(output.Length, Is.EqualTo(offset));
    }

    [TestCase("<svg>")]
    [TestCase("<html/>")]
    [TestCase("invalid")]
    public void RejectsMalformedOrUnsupportedInput(string text)
    {
        Assert.Throws<InvalidDataException>(() => service.Convert(Encoding.UTF8.GetBytes(text)));
    }

    [TestCase(0)]
    [TestCase(257)]
    [TestCase(16, 16)]
    [TestCase]
    public void RejectsInvalidSizes(params int[] sizes)
    {
        var options = new ConversionOptions { Sizes = sizes };
        Assert.Throws<ArgumentException>(() => service.Convert(ReadImage("red.png"), options));
    }
}
