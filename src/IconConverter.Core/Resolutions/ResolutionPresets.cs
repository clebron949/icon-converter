namespace IconConverter.Core.Resolutions;

public static class ResolutionPresets
{
    public static IReadOnlyList<int> Standard { get; } = [16, 24, 32, 48, 64, 128, 256];
    public static IReadOnlyList<int> HighDpi { get; } = [16, 20, 24, 32, 40, 48, 64, 96, 128, 256];
    public static IReadOnlyList<int> Complete { get; } =
    [16, 20, 24, 32, 40, 48, 64, 72, 80, 96, 128, 256];
}
