namespace IconConverter.Settings;

partial class SettingsForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        Settings_TableLayoutPanel = new TableLayoutPanel();
        Appearance_Label = new Label();
        Theme_Label = new Label();
        Theme_ComboBox = new ComboBox();
        Close_Button = new Button();
        Updates_Label = new Label();
        Startup_CheckBox = new CheckBox();
        Check_Button = new Button();
        UpdateStatus_Label = new Label();
        About_Label = new Label();
        Product_Label = new Label();
        Product_PictureBox = new PictureBox();
        Logs_Button = new Button();
        ((System.ComponentModel.ISupportInitialize)Product_PictureBox).BeginInit();
        Settings_TableLayoutPanel.SuspendLayout();
        SuspendLayout();

        // Settings_TableLayoutPanel
        Settings_TableLayoutPanel.Name = "Settings_TableLayoutPanel";
        Settings_TableLayoutPanel.Dock = DockStyle.Fill;
        Settings_TableLayoutPanel.Padding = new Padding(20, 12, 20, 16);
        Settings_TableLayoutPanel.ColumnCount = 2;
        Settings_TableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
        Settings_TableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
        Settings_TableLayoutPanel.RowCount = 9;
        Settings_TableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        Settings_TableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        Settings_TableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        Settings_TableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        Settings_TableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        Settings_TableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
        Settings_TableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        Settings_TableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));
        Settings_TableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        Settings_TableLayoutPanel.Controls.Add(Appearance_Label, 0, 0);
        Settings_TableLayoutPanel.SetColumnSpan(Appearance_Label, 2);
        Settings_TableLayoutPanel.Controls.Add(Theme_Label, 0, 1);
        Settings_TableLayoutPanel.Controls.Add(Theme_ComboBox, 1, 1);
        Settings_TableLayoutPanel.Controls.Add(Updates_Label, 0, 2);
        Settings_TableLayoutPanel.Controls.Add(Startup_CheckBox, 0, 3);
        Settings_TableLayoutPanel.SetColumnSpan(Startup_CheckBox, 2);
        Settings_TableLayoutPanel.Controls.Add(Check_Button, 0, 4);
        Settings_TableLayoutPanel.Controls.Add(UpdateStatus_Label, 0, 5);
        Settings_TableLayoutPanel.SetColumnSpan(UpdateStatus_Label, 2);
        Settings_TableLayoutPanel.Controls.Add(About_Label, 0, 6);
        Settings_TableLayoutPanel.Controls.Add(Product_PictureBox, 0, 7);
        Settings_TableLayoutPanel.Controls.Add(Product_Label, 1, 7);
        Settings_TableLayoutPanel.Controls.Add(Logs_Button, 0, 8);
        Settings_TableLayoutPanel.Controls.Add(Close_Button, 1, 8);

        Updates_Label.Name = "Updates_Label";
        Updates_Label.Text = "Updates";
        Updates_Label.Dock = DockStyle.Fill;
        Updates_Label.Font = new Font("Segoe UI Semibold", 12F);
        Updates_Label.TextAlign = ContentAlignment.MiddleLeft;
        Startup_CheckBox.Name = "Startup_CheckBox";
        Startup_CheckBox.Text = "Check for updates on startup";
        Startup_CheckBox.Dock = DockStyle.Fill;
        Startup_CheckBox.TabIndex = 3;
        Check_Button.Name = "Check_Button";
        Check_Button.Text = "Check for updates";
        Check_Button.Anchor = AnchorStyles.Left;
        Check_Button.Size = new Size(164, 34);
        Check_Button.FlatStyle = FlatStyle.Flat;
        Check_Button.TabIndex = 4;
        Check_Button.Click += Check_Button_Click;
        UpdateStatus_Label.Name = "UpdateStatus_Label";
        UpdateStatus_Label.Dock = DockStyle.Fill;
        UpdateStatus_Label.LiveSetting = System.Windows.Forms.Automation.AutomationLiveSetting.Polite;
        About_Label.Name = "About_Label";
        About_Label.Dock = DockStyle.Fill;
        About_Label.Font = new Font("Segoe UI Semibold", 12F);
        About_Label.Text = "About";
        About_Label.TextAlign = ContentAlignment.MiddleLeft;
        Product_PictureBox.Name = "Product_PictureBox";
        Product_PictureBox.Anchor = AnchorStyles.Left;
        Product_PictureBox.Size = new Size(64, 64);
        Product_PictureBox.SizeMode = PictureBoxSizeMode.Zoom;
        Product_PictureBox.TabStop = false;
        Product_Label.Name = "Product_Label";
        Product_Label.Dock = DockStyle.Fill;
        Product_Label.TextAlign = ContentAlignment.MiddleLeft;
        Logs_Button.Name = "Logs_Button";
        Logs_Button.Text = "Open logs folder";
        Logs_Button.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        Logs_Button.Size = new Size(164, 34);
        Logs_Button.FlatStyle = FlatStyle.Flat;
        Logs_Button.TabIndex = 5;
        Logs_Button.Click += Logs_Button_Click;

        // Appearance_Label
        Appearance_Label.Name = "Appearance_Label";
        Appearance_Label.Dock = DockStyle.Fill;
        Appearance_Label.Font = new Font("Segoe UI Semibold", 12F);
        Appearance_Label.Text = "Appearance";
        Appearance_Label.TextAlign = ContentAlignment.MiddleLeft;
        Appearance_Label.TabIndex = 0;

        // Theme_Label
        Theme_Label.Name = "Theme_Label";
        Theme_Label.Dock = DockStyle.Fill;
        Theme_Label.Text = "&Theme";
        Theme_Label.TextAlign = ContentAlignment.MiddleLeft;
        Theme_Label.TabIndex = 1;

        // Theme_ComboBox
        Theme_ComboBox.Name = "Theme_ComboBox";
        Theme_ComboBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        Theme_ComboBox.AccessibleName = "Theme";
        Theme_ComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        Theme_ComboBox.FlatStyle = FlatStyle.Flat;
        Theme_ComboBox.TabIndex = 2;
        Theme_ComboBox.SelectedIndexChanged += Theme_ComboBox_SelectedIndexChanged;

        // Close_Button
        Close_Button.Name = "Close_Button";
        Close_Button.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        Close_Button.DialogResult = DialogResult.Cancel;
        Close_Button.FlatStyle = FlatStyle.Flat;
        Close_Button.Size = new Size(96, 34);
        Close_Button.Text = "&Close";
        Close_Button.TabIndex = 6;

        // SettingsForm
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        CancelButton = Close_Button;
        ClientSize = new Size(478, 482);
        Controls.Add(Settings_TableLayoutPanel);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "SettingsForm";
        ShowInTaskbar = false;
        ShowIcon = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Settings";
        ((System.ComponentModel.ISupportInitialize)Product_PictureBox).EndInit();
        Settings_TableLayoutPanel.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel Settings_TableLayoutPanel;
    private Label Appearance_Label;
    private Label Theme_Label;
    private ComboBox Theme_ComboBox;
    private Label Updates_Label;
    private CheckBox Startup_CheckBox;
    private Button Check_Button;
    private Label UpdateStatus_Label;
    private Label About_Label;
    private PictureBox Product_PictureBox;
    private Label Product_Label;
    private Button Logs_Button;
    private Button Close_Button;
}

