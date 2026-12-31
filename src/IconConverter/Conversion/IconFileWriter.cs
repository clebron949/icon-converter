using IconConverter.Core.Conversion;

namespace IconConverter.Conversion;

internal static class IconFileWriter
{
    internal static async Task SaveAsync(string destination, ConversionResult result)
    {
        using var content = new MemoryStream();
        result.WriteIcon(content);

        // Replace the target only after a complete write in the same directory.
        string directory = Path.GetDirectoryName(destination)!;
        string temporary = Path.Combine(directory, Path.GetRandomFileName());

        try
        {
            await File.WriteAllBytesAsync(path: temporary, bytes: content.ToArray());
            File.Move(sourceFileName: temporary, destFileName: destination, overwrite: true);
        }
        finally
        {
            File.Delete(temporary);
        }
    }
}
