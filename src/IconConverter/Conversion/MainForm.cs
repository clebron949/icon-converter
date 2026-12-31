using IconConverter.Appearance;
using IconConverter.Core.Conversion;
using IconConverter.Core.Resolutions;
using IconConverter.Preview;
using IconConverter.Settings;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace IconConverter.Conversion;

public partial class MainForm : Form
{
    private readonly IconConversionService _converter;
    private readonly ApplicationSettings _preferences;
    private readonly ILogger<MainForm> _logger;
    private bool _changingPreset;
    private ApplicationTheme _theme = ApplicationTheme.System;
    private bool _dark;

    public MainForm()
        : this(
            converter: new IconConversionService(),
            preferences: new ApplicationSettings(),
            logger: NullLogger<MainForm>.Instance
        ) { }

    internal MainForm(
        IconConversionService converter,
        ApplicationSettings preferences,
        ILogger<MainForm> logger
    )
    {
        _converter = converter;
        _preferences = preferences;
        _logger = logger;
        InitializeComponent();
        var version = typeof(MainForm).Assembly.GetName().Version!;
        Text = $"Icon Converter v{version.ToString(3)}";
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        RestorePreferences();
    }

    protected override void OnSystemColorsChanged(EventArgs e)
    {
        base.OnSystemColorsChanged(e);

        if (IsHandleCreated && Saved_Label != null)
        {
            ApplyTheme();
        }
    }

    private void Settings_Button_Click(object? sender, EventArgs e)
    {
        using var settings = new SettingsForm();
        settings.SelectTheme(_theme);
        settings.ThemeChanged += SettingsForm_ThemeChanged;
        settings.Configure(_preferences, Icon!);
        settings.CheckRequested += SettingsForm_CheckRequested;
        _openSettings = settings;

        if (UpdateBadge_Label.Visible)
        {
            UpdateBanner_TableLayoutPanel.Visible = true;
        }

        RefreshUpdateStatus();
        settings.ShowDialog(this);
        _openSettings = null;
        _preferences.CheckOnStartup = settings.CheckOnStartup;
    }

    private void SettingsForm_ThemeChanged(object? sender, ApplicationTheme theme)
    {
        _theme = theme;
        ApplyTheme();
    }

    private void Preset_ComboBox_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_changingPreset)
        {
            return;
        }

        var sizes = Preset_ComboBox.SelectedIndex switch
        {
            0 => ResolutionPresets.Standard,
            1 => ResolutionPresets.HighDpi,
            2 => ResolutionPresets.Complete,
            3 => _preferences.CustomSizes,
            _ => null,
        };

        if (sizes == null)
        {
            return;
        }

        _changingPreset = true;

        try
        {
            foreach (CheckBox choice in Sizes_TableLayoutPanel.Controls)
            {
                choice.Checked = sizes.Contains(int.Parse(choice.Text));
            }
        }
        finally
        {
            _changingPreset = false;
        }

        RefreshSizes();
    }

    private void Color_Button_Click(object? sender, EventArgs e)
    {
        using var dialog = new ColorDialog { Color = Color_Button.BackColor, FullOpen = true };
        var selection = dialog.ShowDialog(this);

        if (selection == DialogResult.OK)
        {
            Color_Button.BackColor = dialog.Color;
            Transparent_CheckBox.Checked = false;
            QueuePreview();
        }
    }

    private void Reset_Button_Click(object? sender, EventArgs e)
    {
        Fit_ComboBox.SelectedIndex = 0;
        Transparent_CheckBox.Checked = true;
        Color_Button.BackColor = Color.LightBlue;
        Padding_TrackBar.Value = 0;
        Corners_TrackBar.Value = 0;
        Zoom_TrackBar.Value = 100;
        MoveX_TrackBar.Value = 0;
        MoveY_TrackBar.Value = 0;
    }

    private void Size16_CheckBox_CheckedChanged(object? sender, EventArgs e)
    {
        SelectCustomSizes();
    }

    private void Size20_CheckBox_CheckedChanged(object? sender, EventArgs e)
    {
        SelectCustomSizes();
    }

    private void Size24_CheckBox_CheckedChanged(object? sender, EventArgs e)
    {
        SelectCustomSizes();
    }

    private void Size32_CheckBox_CheckedChanged(object? sender, EventArgs e)
    {
        SelectCustomSizes();
    }

    private void Size40_CheckBox_CheckedChanged(object? sender, EventArgs e)
    {
        SelectCustomSizes();
    }

    private void Size48_CheckBox_CheckedChanged(object? sender, EventArgs e)
    {
        SelectCustomSizes();
    }

    private void Size64_CheckBox_CheckedChanged(object? sender, EventArgs e)
    {
        SelectCustomSizes();
    }

    private void Size72_CheckBox_CheckedChanged(object? sender, EventArgs e)
    {
        SelectCustomSizes();
    }

    private void Size80_CheckBox_CheckedChanged(object? sender, EventArgs e)
    {
        SelectCustomSizes();
    }

    private void Size96_CheckBox_CheckedChanged(object? sender, EventArgs e)
    {
        SelectCustomSizes();
    }

    private void Size128_CheckBox_CheckedChanged(object? sender, EventArgs e)
    {
        SelectCustomSizes();
    }

    private void Size256_CheckBox_CheckedChanged(object? sender, EventArgs e)
    {
        SelectCustomSizes();
    }

    private void Padding_TrackBar_ValueChanged(object? sender, EventArgs e)
    {
        PaddingValue_Label.Text = $"{Padding_TrackBar.Value}%";
        QueuePreview();
    }

    private void Corners_TrackBar_ValueChanged(object? sender, EventArgs e)
    {
        CornersValue_Label.Text = $"{Corners_TrackBar.Value}%";
        QueuePreview();
    }

    private void Zoom_TrackBar_ValueChanged(object? sender, EventArgs e)
    {
        ZoomValue_Label.Text = $"{Zoom_TrackBar.Value}%";
        QueuePreview();
    }

    private void MoveX_TrackBar_ValueChanged(object? sender, EventArgs e)
    {
        MoveXValue_Label.Text = $"{MoveX_TrackBar.Value}%";
        QueuePreview();
    }

    private void MoveY_TrackBar_ValueChanged(object? sender, EventArgs e)
    {
        MoveYValue_Label.Text = $"{MoveY_TrackBar.Value}%";
        QueuePreview();
    }

    private void Frames_FlowLayoutPanel_SizeChanged(object? sender, EventArgs e)
    {
        SizeTiles();
    }

    private void Frame_IconPreviewButton_Click(object? sender, EventArgs e)
    {
        if (sender is not IconPreviewButton { Frame: Image frame })
        {
            return;
        }

        using var inspector = new PreviewForm();
        inspector.SetPreview(frame, _dark);
        inspector.ShowDialog(this);
    }

    private void ApplyTheme()
    {
        _dark = ThemeManager.IsDark(_theme);
        ThemeManager.Apply(this, _dark);
        Saved_Label.ForeColor = SystemInformation.HighContrast
            ? SystemColors.WindowText
            : ColorTranslator.FromHtml(_dark ? "#4ADE80" : "#15803D");
    }

    private void SetStatus(string message, bool saved = false)
    {
        Status_Label.Text = message;
        Saved_Label.Visible = saved;
    }

    private void SelectCustomSizes()
    {
        if (_changingPreset)
        {
            return;
        }

        _changingPreset = true;
        Preset_ComboBox.SelectedIndex = (int)SizePreset.Custom;
        _changingPreset = false;
        RefreshSizes();
    }

    private void RefreshSizes()
    {
        _sizes = Sizes_TableLayoutPanel
            .Controls.OfType<CheckBox>()
            .Where(choice => choice.Checked)
            .Select(choice => int.Parse(choice.Text))
            .Order()
            .ToArray();

        if (Preset_ComboBox.SelectedIndex == (int)SizePreset.Custom)
        {
            _preferences.CustomSizes = _sizes;
        }

        var panel = Frames_FlowLayoutPanel;
        panel.SuspendLayout();

        try
        {
            while (panel.Controls.Count > 0)
            {
                panel.Controls[0].Dispose();
            }

            foreach (int size in _sizes)
            {
                var tile = new IconPreviewButton(size) { Enabled = false };
                tile.Click += Frame_IconPreviewButton_Click;
                ThemeManager.Apply(tile, _dark);
                panel.Controls.Add(tile);
            }

            SizeTiles();
        }
        finally
        {
            panel.ResumeLayout();
        }

        var message = _sizes.Length switch
        {
            0 => "Select at least one icon size.",
            1 => "1 size selected",
            _ => $"{_sizes.Length} sizes selected",
        };

        SetStatus(message);

        InspectHint_Label.Text = "Previews appear after an image is loaded.";
        QueuePreview();
    }

    private void SizeTiles()
    {
        var panel = Frames_FlowLayoutPanel;
        int available = panel.Width - SystemInformation.VerticalScrollBarWidth;

        foreach (Control tile in panel.Controls)
        {
            tile.Width = Math.Max(1, available / 2 - tile.Margin.Horizontal);
            tile.Height = LogicalToDeviceUnits(110);
        }
    }
}
