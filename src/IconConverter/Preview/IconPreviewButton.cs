namespace IconConverter.Preview;

internal sealed class IconPreviewButton : Button
{
    private readonly string _caption;

    public IconPreviewButton(int pixels)
    {
        _caption = $"{pixels} × {pixels}";
        AccessibleName = $"Inspect {_caption} pixels";
        FlatStyle = FlatStyle.Flat;
        TextAlign = ContentAlignment.BottomCenter;
        UseVisualStyleBackColor = false;
    }

    [System.ComponentModel.DesignerSerializationVisibility(
        System.ComponentModel.DesignerSerializationVisibility.Hidden
    )]
    internal Image? Frame { get; private set; }

    internal void SetFrame(Image? frame)
    {
        Frame?.Dispose();
        Frame = frame;
        Enabled = frame != null;
        Invalidate();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            Frame?.Dispose();
            Frame = null;
        }

        base.Dispose(disposing);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        int inset = LogicalToDeviceUnits(4);
        var area = Rectangle.Inflate(rect: ClientRectangle, x: -inset, y: -inset);
        area.Height -= Font.Height + inset;
        var label = new Rectangle(x: 0, y: area.Bottom, width: Width, height: Font.Height + inset);
        TextRenderer.DrawText(
            dc: e.Graphics,
            text: _caption,
            font: Font,
            bounds: label,
            foreColor: ForeColor,
            flags: TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
        );
        bool fits = Frame != null && Frame.Width <= Math.Min(area.Width, area.Height);
        PreviewSurface.PaintPreview(
            graphics: e.Graphics,
            area: area,
            image: Frame,
            background: null,
            dark: BackColor.GetBrightness() < 0.5f,
            actualSize: fits
        );
    }
}
