namespace IconConverter.Appearance;

internal enum ApplicationTheme
{
    System,
    Light,
    Dark,
}

internal static class ThemeManager
{
    public static bool IsDark(ApplicationTheme theme)
    {
        return theme == ApplicationTheme.System
            ? Application.SystemColorMode == SystemColorMode.Dark
            : theme == ApplicationTheme.Dark;
    }

    private static void ApplySystemColors(Control control)
    {
        control.ForeColor = SystemColors.WindowText;

        if (control.Name != "Color_Button")
        {
            control.BackColor = SystemColors.Window;
        }

        if (control is Button button)
        {
            button.FlatAppearance.BorderColor = SystemColors.WindowText;
            button.FlatAppearance.MouseOverBackColor = SystemColors.Window;
        }

        foreach (Control child in control.Controls)
        {
            ApplySystemColors(child);
        }
    }

    public static void Apply(Control control, bool dark)
    {
        if (SystemInformation.HighContrast)
        {
            ApplySystemColors(control);
            return;
        }

        Color surface = dark ? ColorTranslator.FromHtml("#252C36") : Color.White;
        Color chrome = dark
            ? ColorTranslator.FromHtml("#181E27")
            : ColorTranslator.FromHtml("#F3F5F8");
        Color border = dark
            ? ColorTranslator.FromHtml("#485463")
            : ColorTranslator.FromHtml("#D9E0E6");
        bool isBar = control.Name is "Header_TableLayoutPanel" or "Footer_TableLayoutPanel";
        control.ForeColor = dark ? Color.WhiteSmoke : ColorTranslator.FromHtml("#172333");

        if (control.Name != "Color_Button")
        {
            control.BackColor = control.Name switch
            {
                "Workspace_TableLayoutPanel" => border,
                "Save_Button" => ColorTranslator.FromHtml("#0969AC"),
                "Settings_Button" => chrome,
                "UpdateBanner_TableLayoutPanel" => dark
                    ? ColorTranslator.FromHtml("#143957")
                    : Color.AliceBlue,
                _ when isBar => chrome,
                _ when control is Label or TrackBar => control.Parent?.BackColor ?? surface,
                _ => surface,
            };
        }

        if (control is Button button)
        {
            button.FlatAppearance.BorderColor = border;
            button.FlatAppearance.MouseOverBackColor = dark ? Color.SteelBlue : Color.AliceBlue;
        }

        if (control.Name == "UpdateBadge_Label")
        {
            control.ForeColor = dark ? Color.LightSkyBlue : ColorTranslator.FromHtml("#0969AC");
        }

        if (control is Button { Name: "Save_Button" } saveButton)
        {
            saveButton.ForeColor = Color.White;
            saveButton.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml("#07548A");
        }

        foreach (Control child in control.Controls)
        {
            Apply(child, dark);
        }
    }
}
