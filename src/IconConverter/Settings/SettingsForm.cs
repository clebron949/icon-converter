using System.Diagnostics;
using IconConverter.Appearance;

namespace IconConverter.Settings;

public partial class SettingsForm : Form
{
    public SettingsForm()
    {
        InitializeComponent();
        Theme_ComboBox.Items.AddRange(Enum.GetNames<ApplicationTheme>());
    }

    internal event EventHandler? CheckRequested;

    internal bool CheckOnStartup => Startup_CheckBox.Checked;

    internal void Configure(ApplicationSettings preferences, Icon icon)
    {
        Startup_CheckBox.Checked = preferences.CheckOnStartup;
        Product_PictureBox.Image = icon.ToBitmap();
        var version = typeof(SettingsForm).Assembly.GetName().Version!;
        Product_Label.Text =
            $"Icon Converter v{version.ToString(3)}\nChris Lebron\nGot Your Software LLC";
    }

    internal void ShowUpdateStatus(string message, bool canCheck)
    {
        UpdateStatus_Label.Text = message;
        Check_Button.Enabled = canCheck;
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        Product_PictureBox.Image?.Dispose();
        base.OnFormClosed(e);
    }

    private void Check_Button_Click(object? sender, EventArgs e)
    {
        CheckRequested?.Invoke(this, EventArgs.Empty);
    }

    private void Logs_Button_Click(object? sender, EventArgs e)
    {
        var local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        string logs = Path.Combine(path1: local, path2: "IconConverter", path3: "Logs");

        try
        {
            if (string.IsNullOrEmpty(local) || !Directory.Exists(logs))
            {
                throw new DirectoryNotFoundException();
            }

            using var process = Process.Start(
                new ProcessStartInfo(logs) { UseShellExecute = true }
            );
        }
        catch (Exception exception)
            when (exception is IOException or System.ComponentModel.Win32Exception)
        {
            MessageBox.Show(this, "The logs folder is unavailable.");
        }
    }

    internal event EventHandler<ApplicationTheme>? ThemeChanged;

    internal void SelectTheme(ApplicationTheme theme)
    {
        Theme_ComboBox.SelectedItem = theme.ToString();
    }

    private void Theme_ComboBox_SelectedIndexChanged(object? sender, EventArgs e)
    {
        var theme = Enum.Parse<ApplicationTheme>(Theme_ComboBox.Text);
        ThemeManager.Apply(this, ThemeManager.IsDark(theme));
        ThemeChanged?.Invoke(this, theme);
    }
}
