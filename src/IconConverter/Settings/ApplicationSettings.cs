using IconConverter.Appearance;
using IconConverter.Core.Conversion;
using IconConverter.Core.Resolutions;

namespace IconConverter.Settings;

internal enum SizePreset
{
    Standard,
    HighDpi,
    Complete,
    Custom,
}

internal sealed record WindowPlacement(int X, int Y, int Width, int Height);

internal sealed class ApplicationSettings
{
    public const int CurrentVersion = 1;

    public int ConfigurationVersion { get; init; } = CurrentVersion;
    public bool CheckOnStartup { get; set; } = true;
    public DateTimeOffset? LastUpdateCheck { get; set; }
    public ApplicationTheme Theme { get; set; }
    public SizePreset Preset { get; set; }
    public int[] CustomSizes { get; set; } = ResolutionPresets.Standard.ToArray();
    public ImageFitMode FitMode { get; set; }
    public bool Transparent { get; set; } = true;
    public int BackgroundArgb { get; set; } = Color.LightBlue.ToArgb();
    public int PaddingPercent { get; set; }
    public int CornerRadiusPercent { get; set; }
    public int ZoomPercent { get; set; } = 100;
    public int OffsetXPercent { get; set; }
    public int OffsetYPercent { get; set; }
    public string? InputDirectory { get; set; }
    public string? OutputDirectory { get; set; }
    public WindowPlacement? WindowBounds { get; set; }
    public bool Maximized { get; set; }

    public void Validate()
    {
        if (ConfigurationVersion != CurrentVersion)
        {
            throw new NotSupportedException("Unsupported settings version.");
        }

        if (!Enum.IsDefined(Theme) || !Enum.IsDefined(Preset) || !Enum.IsDefined(FitMode))
        {
            throw new InvalidDataException("Unknown theme, preset or fit mode.");
        }

        if (
            CustomSizes == null
            || CustomSizes.Distinct().Count() != CustomSizes.Length
            || CustomSizes.Except(ResolutionPresets.Complete).Any()
        )
        {
            throw new InvalidDataException("Invalid custom icon sizes.");
        }

        if (
            PaddingPercent is < 0 or > 49
            || CornerRadiusPercent is < 0 or > 50
            || ZoomPercent is < 1 or > 1000
            || OffsetXPercent is < -100 or > 100
            || OffsetYPercent is < -100 or > 100
            || Color.FromArgb(BackgroundArgb).A != 255
        )
        {
            throw new InvalidDataException("Invalid image adjustments.");
        }

        if (
            WindowBounds is WindowPlacement bounds
            && (
                bounds.Width <= 0
                || bounds.Height <= 0
                || (long)bounds.X + bounds.Width > int.MaxValue
                || (long)bounds.Y + bounds.Height > int.MaxValue
            )
        )
        {
            throw new InvalidDataException("Invalid window bounds.");
        }
    }
}
