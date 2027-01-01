using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace IconConverter.Preview;

public class PreviewSurface : PictureBox
{
    public PreviewSurface()
    {
        ResizeRedraw = true;
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color? Matte { get; set; }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool ActualSize { get; set; }

    protected override void OnPaint(PaintEventArgs e)
    {
        PaintPreview(
            graphics: e.Graphics,
            area: ClientRectangle,
            image: Image,
            background: Matte,
            dark: BackColor.GetBrightness() < 0.5f,
            actualSize: ActualSize
        );

        if (Image == null)
        {
            TextRenderer.DrawText(
                dc: e.Graphics,
                text: Text,
                font: Font,
                bounds: ClientRectangle,
                foreColor: ForeColor,
                flags: TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
            );
        }
    }

    internal static void PaintPreview(
        Graphics graphics,
        Rectangle area,
        Image? image,
        Color? background,
        bool dark,
        bool actualSize
    )
    {
        using var fill = new SolidBrush(
            background ?? (dark ? ColorTranslator.FromHtml("#343C47") : Color.WhiteSmoke)
        );
        graphics.FillRectangle(fill, area);

        if (!background.HasValue)
        {
            DrawCheckerboard(graphics: graphics, area: area, dark: dark);
        }

        if (image == null)
        {
            return;
        }

        float scale = actualSize
            ? 1
            : Math.Min((float)area.Width / image.Width, (float)area.Height / image.Height);
        int width = (int)Math.Round(image.Width * scale);
        int height = (int)Math.Round(image.Height * scale);
        var destination = new Rectangle(
            x: area.Left + (area.Width - width) / 2,
            y: area.Top + (area.Height - height) / 2,
            width: width,
            height: height
        );
        graphics.InterpolationMode =
            scale >= 1 ? InterpolationMode.NearestNeighbor : InterpolationMode.HighQualityBicubic;
        graphics.PixelOffsetMode = PixelOffsetMode.Half;
        graphics.DrawImage(image, destination);
    }

    private static void DrawCheckerboard(Graphics graphics, Rectangle area, bool dark)
    {
        const int logicalSquareSize = 8;
        int square = Math.Max(1, (int)Math.Round(logicalSquareSize * graphics.DpiX / 96f));
        using var brush = new SolidBrush(ColorTranslator.FromHtml(dark ? "#414955" : "#E5E9ED"));
        var state = graphics.Save();
        graphics.SetClip(area, CombineMode.Intersect);

        for (int y = area.Top; y < area.Bottom; y += square)
        {
            bool oddRow = (y - area.Top) / square % 2 == 1;
            int start = area.Left + (oddRow ? square : 0);

            for (int x = start; x < area.Right; x += square * 2)
            {
                graphics.FillRectangle(brush: brush, x: x, y: y, width: square, height: square);
            }
        }

        graphics.Restore(state);
    }
}
