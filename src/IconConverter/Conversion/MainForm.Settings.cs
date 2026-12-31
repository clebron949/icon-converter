using IconConverter.Core.Conversion;
using IconConverter.Settings;

namespace IconConverter.Conversion;

public partial class MainForm
{
    private void RestorePreferences()
    {
        _theme = _preferences.Theme;
        ApplyTheme();
        Fit_ComboBox.SelectedItem = _preferences.FitMode.ToString();
        Transparent_CheckBox.Checked = _preferences.Transparent;
        Color_Button.BackColor = Color.FromArgb(_preferences.BackgroundArgb);
        Padding_TrackBar.Value = _preferences.PaddingPercent;
        Corners_TrackBar.Value = _preferences.CornerRadiusPercent;
        Zoom_TrackBar.Value = _preferences.ZoomPercent;
        MoveX_TrackBar.Value = _preferences.OffsetXPercent;
        MoveY_TrackBar.Value = _preferences.OffsetYPercent;
        Preset_ComboBox.SelectedIndex = (int)_preferences.Preset;
        Source_OpenFileDialog.InitialDirectory = ExistingFolder(_preferences.InputDirectory);
        Icon_SaveFileDialog.InitialDirectory = ExistingFolder(_preferences.OutputDirectory);

        if (_preferences.WindowBounds is WindowPlacement placement)
        {
            var bounds = new Rectangle(
                x: placement.X,
                y: placement.Y,
                width: placement.Width,
                height: placement.Height
            );
            var area = Screen.FromRectangle(bounds).WorkingArea;
            int width = Math.Min(area.Width, Math.Max(MinimumSize.Width, bounds.Width));
            int height = Math.Min(area.Height, Math.Max(MinimumSize.Height, bounds.Height));
            int left = Math.Clamp(value: bounds.Left, min: area.Left, max: area.Right - width);
            int top = Math.Clamp(value: bounds.Top, min: area.Top, max: area.Bottom - height);
            Bounds = new Rectangle(x: left, y: top, width: width, height: height);
        }

        if (_preferences.Maximized)
        {
            WindowState = FormWindowState.Maximized;
        }
    }

    private void CapturePreferences()
    {
        _preferences.Theme = _theme;
        _preferences.Preset = (SizePreset)Preset_ComboBox.SelectedIndex;
        _preferences.FitMode = Enum.Parse<ImageFitMode>(Fit_ComboBox.Text);
        _preferences.Transparent = Transparent_CheckBox.Checked;
        _preferences.BackgroundArgb = Color_Button.BackColor.ToArgb();
        _preferences.PaddingPercent = Padding_TrackBar.Value;
        _preferences.CornerRadiusPercent = Corners_TrackBar.Value;
        _preferences.ZoomPercent = Zoom_TrackBar.Value;
        _preferences.OffsetXPercent = MoveX_TrackBar.Value;
        _preferences.OffsetYPercent = MoveY_TrackBar.Value;

        var bounds = WindowState == FormWindowState.Normal ? Bounds : RestoreBounds;
        _preferences.WindowBounds = new WindowPlacement(
            X: bounds.X,
            Y: bounds.Y,
            Width: bounds.Width,
            Height: bounds.Height
        );
        _preferences.Maximized = WindowState == FormWindowState.Maximized;
    }

    private static string ExistingFolder(string? directory)
    {
        if (string.IsNullOrWhiteSpace(directory) || !Path.IsPathFullyQualified(directory))
        {
            return string.Empty;
        }

        return Directory.Exists(directory) ? directory : string.Empty;
    }
}
