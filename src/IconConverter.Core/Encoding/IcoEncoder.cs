using IconConverter.Core.Conversion;

namespace IconConverter.Core.Encoding;

internal static class IcoEncoder
{
    public static void Write(Stream destination, IReadOnlyList<IconFrame> frames)
    {
        using var writer = new BinaryWriter(
            destination,
            System.Text.Encoding.UTF8,
            leaveOpen: true
        );

        writer.Write((ushort)0);
        writer.Write((ushort)1);
        writer.Write((ushort)frames.Count);

        // Offsets are relative to the ICO header, including all directory entries.
        int offset = 6 + 16 * frames.Count;

        foreach (var frame in frames)
        {
            byte dimension = frame.Size == 256 ? (byte)0 : (byte)frame.Size;
            writer.Write(dimension);
            writer.Write(dimension);
            writer.Write((byte)0); // True color
            writer.Write((byte)0); // Reserved
            writer.Write((ushort)1);
            writer.Write((ushort)32);
            writer.Write(frame.Png.Length);
            writer.Write(offset);
            offset += frame.Png.Length;
        }

        foreach (var frame in frames)
        {
            writer.Write(frame.Png.Span);
        }
    }
}
