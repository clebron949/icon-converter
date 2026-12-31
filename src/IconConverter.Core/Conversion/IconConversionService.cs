namespace IconConverter.Core.Conversion;

public sealed class IconConversionService
{
    public ConversionResult Convert(
        byte[] source,
        ConversionOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(source);
        cancellationToken.ThrowIfCancellationRequested();

        options ??= new ConversionOptions();
        var sizes = options.ValidateAndGetSizes();
        using var image = Load(source);
        return image.Render(options: options, sizes: sizes, cancellationToken: cancellationToken);
    }

    public IconSource Load(byte[] source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return new IconSource(source);
    }
}
