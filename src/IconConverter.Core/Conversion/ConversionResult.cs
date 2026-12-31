using IconConverter.Core.Encoding;

namespace IconConverter.Core.Conversion;

public sealed record IconFrame(int Size, ReadOnlyMemory<byte> Png)
{
    public bool IsUpscaled { get; init; }
}

public sealed class ConversionResult
{
    internal ConversionResult(IconFrame[] frames)
    {
        Frames = Array.AsReadOnly(frames);
    }

    public bool HasUpscalingWarning => Frames.Any(frame => frame.IsUpscaled);

    public IReadOnlyList<IconFrame> Frames { get; }

    public void WriteIcon(Stream destination)
    {
        IcoEncoder.Write(destination, Frames);
    }
}
