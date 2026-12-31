using IconConverter.Core.Resolutions;

namespace IconConverter.Core.Conversion;

public enum ImageFitMode
{
    Fit,
    Fill,
    Stretch,
    Original,
}

public sealed record ConversionOptions
{
    public IReadOnlyList<int> Sizes { get; init; } = ResolutionPresets.Standard;

    public ImageFitMode FitMode { get; init; } = ImageFitMode.Fit;
    public uint BackgroundArgb { get; init; }
    public float PaddingPercent { get; init; }
    public float CornerRadiusPercent { get; init; }
    public float ZoomPercent { get; init; } = 100;

    // Offsets are percentages of the padded area. Positive values move right and down.
    public float OffsetXPercent { get; init; }
    public float OffsetYPercent { get; init; }

    internal int[] ValidateAndGetSizes()
    {
        if (!Enum.IsDefined(FitMode))
        {
            throw new ArgumentOutOfRangeException(nameof(FitMode));
        }

        if (PaddingPercent is not (>= 0 and < 50))
        {
            throw new ArgumentOutOfRangeException(nameof(PaddingPercent));
        }

        if (CornerRadiusPercent is not (>= 0 and <= 50))
        {
            throw new ArgumentOutOfRangeException(nameof(CornerRadiusPercent));
        }

        if (ZoomPercent is not (> 0 and <= 1000))
        {
            throw new ArgumentOutOfRangeException(nameof(ZoomPercent));
        }

        if (OffsetXPercent is not (>= -100 and <= 100))
        {
            throw new ArgumentOutOfRangeException(nameof(OffsetXPercent));
        }

        if (OffsetYPercent is not (>= -100 and <= 100))
        {
            throw new ArgumentOutOfRangeException(nameof(OffsetYPercent));
        }

        ArgumentNullException.ThrowIfNull(Sizes);
        var sizes = Sizes.ToArray();

        if (sizes.Length == 0 || sizes.Any(size => size is < 1 or > 256))
        {
            throw new ArgumentException(
                "Select at least one size between 1 and 256 pixels.",
                nameof(Sizes)
            );
        }

        if (sizes.Distinct().Count() != sizes.Length)
        {
            throw new ArgumentException("Each icon size must be unique.", nameof(Sizes));
        }

        return sizes;
    }
}
