using IconConverter.Appearance;

namespace IconConverter.Preview;

public partial class PreviewForm : Form
{
    public PreviewForm()
    {
        InitializeComponent();
        Background_ComboBox.SelectedIndex = 0;
    }

    internal void SetPreview(Image frame, bool dark)
    {
        Text = $"{frame.Width} × {frame.Height} pixels";
        Image_PreviewSurface.Image = frame;
        ThemeManager.Apply(this, dark);
    }

    private void Zoom_Button_Click(object? sender, EventArgs e)
    {
        Image_PreviewSurface.ActualSize = !Image_PreviewSurface.ActualSize;
        Zoom_Button.Text = Image_PreviewSurface.ActualSize ? "Enlarge" : "Actual size";
        Image_PreviewSurface.Invalidate();
    }

    private void Background_ComboBox_SelectedIndexChanged(object? sender, EventArgs e)
    {
        Image_PreviewSurface.Matte = Background_ComboBox.SelectedIndex switch
        {
            1 => Color.White,
            2 => Color.Black,
            _ => null,
        };
        Image_PreviewSurface.Invalidate();
    }
}
