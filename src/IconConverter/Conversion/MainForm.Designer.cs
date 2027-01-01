using IconConverter.Preview;

namespace IconConverter.Conversion;

partial class MainForm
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
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
        Preview_Timer = new System.Windows.Forms.Timer(components);
        Preview_Timer.Interval = 150;
        Preview_Timer.Tick += Preview_Timer_Tick;
        Source_OpenFileDialog = new OpenFileDialog();
        Source_OpenFileDialog.Filter = "Images (*.svg;*.png;*.jpg;*.jpeg)|*.svg;*.png;*.jpg;*.jpeg";
        Source_OpenFileDialog.Title = "Open image";
        Icon_SaveFileDialog = new SaveFileDialog();
        Icon_SaveFileDialog.DefaultExt = "ico";
        Icon_SaveFileDialog.Filter = "Windows icon (*.ico)|*.ico";
        Icon_SaveFileDialog.Title = "Save icon";
        Icon_SaveFileDialog.OverwritePrompt = true;
        components.Add(Source_OpenFileDialog);
        components.Add(Icon_SaveFileDialog);
        Window_TableLayoutPanel = new TableLayoutPanel();
        Header_TableLayoutPanel = new TableLayoutPanel();
        ApplicationName_Label = new Label();
        Settings_Button = new Button();
        UpdateBadge_Label = new Label();
        UpdateBanner_TableLayoutPanel = new TableLayoutPanel();
        UpdateMessage_Label = new Label();
        Update_Button = new Button();
        Later_Button = new Button();
        Settings_ToolTip = new ToolTip(components);
        Workspace_TableLayoutPanel = new TableLayoutPanel();
        Source_TableLayoutPanel = new TableLayoutPanel();
        SourceHeading_Label = new Label();
        Source_PreviewSurface = new PreviewSurface();
        FileName_Label = new Label();
        Details_Label = new Label();
        Open_Button = new Button();
        Paste_Button = new Button();
        DropHint_Label = new Label();
        Settings_TableLayoutPanel = new TableLayoutPanel();
        SizesHeading_Label = new Label();
        Preset_TableLayoutPanel = new TableLayoutPanel();
        Preset_Label = new Label();
        Preset_ComboBox = new ComboBox();
        Sizes_TableLayoutPanel = new TableLayoutPanel();
        Size16_CheckBox = new CheckBox();
        Size20_CheckBox = new CheckBox();
        Size24_CheckBox = new CheckBox();
        Size32_CheckBox = new CheckBox();
        Size40_CheckBox = new CheckBox();
        Size48_CheckBox = new CheckBox();
        Size64_CheckBox = new CheckBox();
        Size72_CheckBox = new CheckBox();
        Size80_CheckBox = new CheckBox();
        Size96_CheckBox = new CheckBox();
        Size128_CheckBox = new CheckBox();
        Size256_CheckBox = new CheckBox();
        Appearance_TableLayoutPanel = new TableLayoutPanel();
        Appearance_Label = new Label();
        Reset_Button = new Button();
        Fit_TableLayoutPanel = new TableLayoutPanel();
        Fit_Label = new Label();
        Fit_ComboBox = new ComboBox();
        Background_TableLayoutPanel = new TableLayoutPanel();
        Transparent_CheckBox = new CheckBox();
        Color_Button = new Button();
        Adjustments_TableLayoutPanel = new TableLayoutPanel();
        Padding_Label = new Label();
        Padding_TrackBar = new TrackBar();
        PaddingValue_Label = new Label();
        Corners_Label = new Label();
        Corners_TrackBar = new TrackBar();
        CornersValue_Label = new Label();
        Zoom_Label = new Label();
        Zoom_TrackBar = new TrackBar();
        ZoomValue_Label = new Label();
        MoveX_Label = new Label();
        MoveX_TrackBar = new TrackBar();
        MoveXValue_Label = new Label();
        MoveY_Label = new Label();
        MoveY_TrackBar = new TrackBar();
        MoveYValue_Label = new Label();
        Previews_TableLayoutPanel = new TableLayoutPanel();
        PreviewHeading_Label = new Label();
        Frames_FlowLayoutPanel = new FlowLayoutPanel();
        InspectHint_Label = new Label();
        Footer_TableLayoutPanel = new TableLayoutPanel();
        Saved_Label = new Label();
        Status_Label = new Label();
        Save_Button = new Button();
        Window_TableLayoutPanel.SuspendLayout();
        Header_TableLayoutPanel.SuspendLayout();
        UpdateBanner_TableLayoutPanel.SuspendLayout();
        Workspace_TableLayoutPanel.SuspendLayout();
        Source_TableLayoutPanel.SuspendLayout();
        Settings_TableLayoutPanel.SuspendLayout();
        Preset_TableLayoutPanel.SuspendLayout();
        Sizes_TableLayoutPanel.SuspendLayout();
        Appearance_TableLayoutPanel.SuspendLayout();
        Fit_TableLayoutPanel.SuspendLayout();
        Background_TableLayoutPanel.SuspendLayout();
        Adjustments_TableLayoutPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)Padding_TrackBar).BeginInit();
        ((System.ComponentModel.ISupportInitialize)Corners_TrackBar).BeginInit();
        ((System.ComponentModel.ISupportInitialize)Zoom_TrackBar).BeginInit();
        ((System.ComponentModel.ISupportInitialize)MoveX_TrackBar).BeginInit();
        ((System.ComponentModel.ISupportInitialize)MoveY_TrackBar).BeginInit();
        Previews_TableLayoutPanel.SuspendLayout();
        Frames_FlowLayoutPanel.SuspendLayout();
        Footer_TableLayoutPanel.SuspendLayout();
        SuspendLayout();

        // Window_TableLayoutPanel
        Window_TableLayoutPanel.Name = "Window_TableLayoutPanel";
        Window_TableLayoutPanel.Dock = DockStyle.Fill;
        Window_TableLayoutPanel.Margin = new Padding(0);
        Window_TableLayoutPanel.TabIndex = 0;
        Window_TableLayoutPanel.ColumnCount = 1;
        Window_TableLayoutPanel.RowCount = 4;
        Window_TableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        Window_TableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
        Window_TableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        Window_TableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        Window_TableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
        Controls.Add(Window_TableLayoutPanel);

        // Header_TableLayoutPanel
        Header_TableLayoutPanel.Name = "Header_TableLayoutPanel";
        Header_TableLayoutPanel.Dock = DockStyle.Fill;
        Header_TableLayoutPanel.Margin = new Padding(0);
        Header_TableLayoutPanel.TabIndex = 0;
        Header_TableLayoutPanel.ColumnCount = 3;
        Header_TableLayoutPanel.RowCount = 1;
        Header_TableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        Header_TableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        Header_TableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40F));
        Header_TableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        Header_TableLayoutPanel.Padding = new Padding(18, 0, 18, 0);
        Window_TableLayoutPanel.Controls.Add(Header_TableLayoutPanel, 0, 0);

        // ApplicationName_Label
        ApplicationName_Label.Name = "ApplicationName_Label";
        ApplicationName_Label.Dock = DockStyle.Fill;
        ApplicationName_Label.Margin = new Padding(0);
        ApplicationName_Label.TabIndex = 0;
        ApplicationName_Label.Text = "Icon Converter";
        ApplicationName_Label.TextAlign = ContentAlignment.MiddleLeft;
        ApplicationName_Label.AutoEllipsis = true;
        ApplicationName_Label.Font = new Font("Segoe UI Semibold", 12F);
        Header_TableLayoutPanel.Controls.Add(ApplicationName_Label, 0, 0);

        // Settings_Button
        Settings_Button.Name = "Settings_Button";
        Settings_Button.Dock = DockStyle.Fill;
        Settings_Button.Margin = new Padding(0, 7, 0, 7);
        Settings_Button.TabIndex = 1;
        Settings_Button.AccessibleName = "Settings";
        Settings_Button.FlatStyle = FlatStyle.Flat;
        Settings_Button.FlatAppearance.BorderSize = 0;
        Settings_Button.Font = new Font("Segoe MDL2 Assets", 15F);
        Settings_Button.Text = "\uE713";
        Settings_ToolTip.SetToolTip(Settings_Button, "Settings (Ctrl+,)");
        Settings_Button.Click += Settings_Button_Click;
        Header_TableLayoutPanel.Controls.Add(Settings_Button, 2, 0);

        UpdateBadge_Label.Name = "UpdateBadge_Label";
        UpdateBadge_Label.AutoSize = true;
        UpdateBadge_Label.Anchor = AnchorStyles.Right;
        UpdateBadge_Label.Text = "● Update";
        UpdateBadge_Label.Visible = false;
        Header_TableLayoutPanel.Controls.Add(UpdateBadge_Label, 1, 0);

        UpdateBanner_TableLayoutPanel.Name = "UpdateBanner_TableLayoutPanel";
        UpdateBanner_TableLayoutPanel.Size = new Size(0, 44);
        UpdateBanner_TableLayoutPanel.AutoSize = true;
        UpdateBanner_TableLayoutPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        UpdateBanner_TableLayoutPanel.Dock = DockStyle.Fill;
        UpdateBanner_TableLayoutPanel.Margin = new Padding(0);
        UpdateBanner_TableLayoutPanel.Padding = new Padding(16, 4, 16, 4);
        UpdateBanner_TableLayoutPanel.ColumnCount = 3;
        UpdateBanner_TableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        UpdateBanner_TableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        UpdateBanner_TableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        UpdateBanner_TableLayoutPanel.RowCount = 1;
        UpdateBanner_TableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        UpdateBanner_TableLayoutPanel.Visible = false;
        UpdateMessage_Label.Name = "UpdateMessage_Label";
        UpdateMessage_Label.Dock = DockStyle.Fill;
        UpdateMessage_Label.TextAlign = ContentAlignment.MiddleLeft;
        UpdateMessage_Label.LiveSetting = System.Windows.Forms.Automation.AutomationLiveSetting.Polite;
        Update_Button.Name = "Update_Button";
        Update_Button.Text = "Update now";
        Update_Button.Size = new Size(124, 32);
        Update_Button.FlatStyle = FlatStyle.Flat;
        Update_Button.Padding = new Padding(8, 3, 8, 3);
        Update_Button.Click += Update_Button_Click;
        Later_Button.Name = "Later_Button";
        Later_Button.Text = "Later";
        Later_Button.Size = new Size(80, 32);
        Later_Button.FlatStyle = FlatStyle.Flat;
        Later_Button.Padding = new Padding(8, 3, 8, 3);
        Later_Button.TabIndex = 1;
        Later_Button.Click += Later_Button_Click;
        UpdateBanner_TableLayoutPanel.Controls.Add(UpdateMessage_Label, 0, 0);
        UpdateBanner_TableLayoutPanel.Controls.Add(Update_Button, 1, 0);
        UpdateBanner_TableLayoutPanel.Controls.Add(Later_Button, 2, 0);
        Window_TableLayoutPanel.Controls.Add(UpdateBanner_TableLayoutPanel, 0, 1);

        // Workspace_TableLayoutPanel
        Workspace_TableLayoutPanel.Name = "Workspace_TableLayoutPanel";
        Workspace_TableLayoutPanel.Dock = DockStyle.Fill;
        Workspace_TableLayoutPanel.Margin = new Padding(0);
        Workspace_TableLayoutPanel.TabIndex = 1;
        Workspace_TableLayoutPanel.ColumnCount = 3;
        Workspace_TableLayoutPanel.RowCount = 1;
        Workspace_TableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 31F));
        Workspace_TableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 37F));
        Workspace_TableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
        Workspace_TableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        Workspace_TableLayoutPanel.Padding = new Padding(0, 1, 0, 1);
        Window_TableLayoutPanel.Controls.Add(Workspace_TableLayoutPanel, 0, 2);

        // Source_TableLayoutPanel
        Source_TableLayoutPanel.Name = "Source_TableLayoutPanel";
        Source_TableLayoutPanel.Dock = DockStyle.Fill;
        Source_TableLayoutPanel.Margin = new Padding(0);
        Source_TableLayoutPanel.TabIndex = 0;
        Source_TableLayoutPanel.ColumnCount = 2;
        Source_TableLayoutPanel.RowCount = 6;
        Source_TableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        Source_TableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        Source_TableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        Source_TableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        Source_TableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        Source_TableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
        Source_TableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
        Source_TableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        Source_TableLayoutPanel.Padding = new Padding(16);
        Workspace_TableLayoutPanel.Controls.Add(Source_TableLayoutPanel, 0, 0);

        // SourceHeading_Label
        SourceHeading_Label.Name = "SourceHeading_Label";
        SourceHeading_Label.Dock = DockStyle.Fill;
        SourceHeading_Label.Margin = new Padding(0);
        SourceHeading_Label.TabIndex = 0;
        SourceHeading_Label.Text = "Source image";
        SourceHeading_Label.TextAlign = ContentAlignment.MiddleLeft;
        SourceHeading_Label.AutoEllipsis = true;
        SourceHeading_Label.Font = new Font("Segoe UI Semibold", 12F);
        Source_TableLayoutPanel.Controls.Add(SourceHeading_Label, 0, 0);
        Source_TableLayoutPanel.SetColumnSpan(SourceHeading_Label, 2);

        // Source_PreviewSurface
        Source_PreviewSurface.Name = "Source_PreviewSurface";
        Source_PreviewSurface.Dock = DockStyle.Fill;
        Source_PreviewSurface.Margin = new Padding(0);
        Source_PreviewSurface.TabIndex = 1;
        Source_PreviewSurface.AccessibleName = "Source image";
        Source_PreviewSurface.Text = "No image selected";
        Source_TableLayoutPanel.Controls.Add(Source_PreviewSurface, 0, 1);
        Source_TableLayoutPanel.SetColumnSpan(Source_PreviewSurface, 2);

        // FileName_Label
        FileName_Label.Name = "FileName_Label";
        FileName_Label.Dock = DockStyle.Fill;
        FileName_Label.Margin = new Padding(0);
        FileName_Label.TabIndex = 2;
        FileName_Label.Text = "No file selected";
        FileName_Label.TextAlign = ContentAlignment.MiddleLeft;
        FileName_Label.AutoEllipsis = true;
        Source_TableLayoutPanel.Controls.Add(FileName_Label, 0, 2);
        Source_TableLayoutPanel.SetColumnSpan(FileName_Label, 2);

        // Details_Label
        Details_Label.Name = "Details_Label";
        Details_Label.Dock = DockStyle.Fill;
        Details_Label.Margin = new Padding(0);
        Details_Label.TabIndex = 3;
        Details_Label.Text = "SVG, PNG or JPEG";
        Details_Label.TextAlign = ContentAlignment.MiddleLeft;
        Details_Label.AutoEllipsis = true;
        Source_TableLayoutPanel.Controls.Add(Details_Label, 0, 3);
        Source_TableLayoutPanel.SetColumnSpan(Details_Label, 2);

        // Open_Button
        Open_Button.Name = "Open_Button";
        Open_Button.Dock = DockStyle.Fill;
        Open_Button.Margin = new Padding(0);
        Open_Button.TabIndex = 4;
        Open_Button.Text = "&Open…";
        Open_Button.FlatStyle = FlatStyle.Flat;
        Open_Button.Margin = new Padding(3, 4, 3, 4);
        Settings_ToolTip.SetToolTip(Open_Button, "Open image (Ctrl+O)");
        Open_Button.Click += Open_Button_Click;
        Source_TableLayoutPanel.Controls.Add(Open_Button, 0, 4);

        // Paste_Button
        Paste_Button.Name = "Paste_Button";
        Paste_Button.Dock = DockStyle.Fill;
        Paste_Button.Margin = new Padding(0);
        Paste_Button.TabIndex = 5;
        Paste_Button.Text = "&Paste";
        Paste_Button.FlatStyle = FlatStyle.Flat;
        Paste_Button.Margin = new Padding(3, 4, 3, 4);
        Settings_ToolTip.SetToolTip(Paste_Button, "Paste image (Ctrl+V)");
        Paste_Button.Click += Paste_Button_Click;
        Source_TableLayoutPanel.Controls.Add(Paste_Button, 1, 4);

        // DropHint_Label
        DropHint_Label.Name = "DropHint_Label";
        DropHint_Label.Dock = DockStyle.Fill;
        DropHint_Label.Margin = new Padding(0);
        DropHint_Label.TabIndex = 6;
        DropHint_Label.Text = "Drop an image here or paste with Ctrl+V.";
        DropHint_Label.TextAlign = ContentAlignment.MiddleLeft;
        DropHint_Label.AutoEllipsis = true;
        Source_TableLayoutPanel.Controls.Add(DropHint_Label, 0, 5);
        Source_TableLayoutPanel.SetColumnSpan(DropHint_Label, 2);

        // Settings_TableLayoutPanel
        Settings_TableLayoutPanel.Name = "Settings_TableLayoutPanel";
        Settings_TableLayoutPanel.Dock = DockStyle.Fill;
        Settings_TableLayoutPanel.Margin = new Padding(0);
        Settings_TableLayoutPanel.TabIndex = 1;
        Settings_TableLayoutPanel.ColumnCount = 1;
        Settings_TableLayoutPanel.RowCount = 7;
        Settings_TableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        Settings_TableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        Settings_TableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        Settings_TableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 104F));
        Settings_TableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        Settings_TableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        Settings_TableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        Settings_TableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        Settings_TableLayoutPanel.Padding = new Padding(16);
        Settings_TableLayoutPanel.Margin = new Padding(1, 0, 1, 0);
        Workspace_TableLayoutPanel.Controls.Add(Settings_TableLayoutPanel, 1, 0);

        // SizesHeading_Label
        SizesHeading_Label.Name = "SizesHeading_Label";
        SizesHeading_Label.Dock = DockStyle.Fill;
        SizesHeading_Label.Margin = new Padding(0);
        SizesHeading_Label.TabIndex = 0;
        SizesHeading_Label.Text = "Icon sizes";
        SizesHeading_Label.TextAlign = ContentAlignment.MiddleLeft;
        SizesHeading_Label.AutoEllipsis = true;
        SizesHeading_Label.Font = new Font("Segoe UI Semibold", 12F);
        Settings_TableLayoutPanel.Controls.Add(SizesHeading_Label, 0, 0);

        // Preset_TableLayoutPanel
        Preset_TableLayoutPanel.Name = "Preset_TableLayoutPanel";
        Preset_TableLayoutPanel.Dock = DockStyle.Fill;
        Preset_TableLayoutPanel.Margin = new Padding(0);
        Preset_TableLayoutPanel.TabIndex = 1;
        Preset_TableLayoutPanel.ColumnCount = 2;
        Preset_TableLayoutPanel.RowCount = 1;
        Preset_TableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
        Preset_TableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
        Preset_TableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        Settings_TableLayoutPanel.Controls.Add(Preset_TableLayoutPanel, 0, 1);

        // Preset_Label
        Preset_Label.Name = "Preset_Label";
        Preset_Label.Dock = DockStyle.Fill;
        Preset_Label.Margin = new Padding(0);
        Preset_Label.TabIndex = 0;
        Preset_Label.Text = "Preset";
        Preset_Label.TextAlign = ContentAlignment.MiddleLeft;
        Preset_Label.AutoEllipsis = true;
        Preset_TableLayoutPanel.Controls.Add(Preset_Label, 0, 0);

        // Preset_ComboBox
        Preset_ComboBox.Name = "Preset_ComboBox";
        Preset_ComboBox.Margin = new Padding(0);
        Preset_ComboBox.TabIndex = 1;
        Preset_ComboBox.FlatStyle = FlatStyle.Flat;
        Preset_ComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        Preset_ComboBox.Dock = DockStyle.None;
        Preset_ComboBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        Preset_ComboBox.AccessibleName = "Preset";
        Preset_ComboBox.Items.AddRange(new object[] { "Standard", "High DPI", "Complete", "Custom" });
        Preset_ComboBox.SelectedIndexChanged += Preset_ComboBox_SelectedIndexChanged;
        Preset_TableLayoutPanel.Controls.Add(Preset_ComboBox, 1, 0);

        // Sizes_TableLayoutPanel
        Sizes_TableLayoutPanel.Name = "Sizes_TableLayoutPanel";
        Sizes_TableLayoutPanel.Dock = DockStyle.Fill;
        Sizes_TableLayoutPanel.Margin = new Padding(0);
        Sizes_TableLayoutPanel.TabIndex = 2;
        Sizes_TableLayoutPanel.ColumnCount = 4;
        Sizes_TableLayoutPanel.RowCount = 3;
        Sizes_TableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        Sizes_TableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        Sizes_TableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        Sizes_TableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        Sizes_TableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 33F));
        Sizes_TableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 33F));
        Sizes_TableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 34F));
        Settings_TableLayoutPanel.Controls.Add(Sizes_TableLayoutPanel, 0, 2);

        // Size16_CheckBox
        Size16_CheckBox.Name = "Size16_CheckBox";
        Size16_CheckBox.Dock = DockStyle.Fill;
        Size16_CheckBox.Margin = new Padding(0);
        Size16_CheckBox.TabIndex = 0;
        Size16_CheckBox.Text = "16";
        Size16_CheckBox.AccessibleName = "16 pixels";
        Size16_CheckBox.CheckedChanged += Size16_CheckBox_CheckedChanged;
        Sizes_TableLayoutPanel.Controls.Add(Size16_CheckBox, 0, 0);

        // Size20_CheckBox
        Size20_CheckBox.Name = "Size20_CheckBox";
        Size20_CheckBox.Dock = DockStyle.Fill;
        Size20_CheckBox.Margin = new Padding(0);
        Size20_CheckBox.TabIndex = 1;
        Size20_CheckBox.Text = "20";
        Size20_CheckBox.AccessibleName = "20 pixels";
        Size20_CheckBox.CheckedChanged += Size20_CheckBox_CheckedChanged;
        Sizes_TableLayoutPanel.Controls.Add(Size20_CheckBox, 1, 0);

        // Size24_CheckBox
        Size24_CheckBox.Name = "Size24_CheckBox";
        Size24_CheckBox.Dock = DockStyle.Fill;
        Size24_CheckBox.Margin = new Padding(0);
        Size24_CheckBox.TabIndex = 2;
        Size24_CheckBox.Text = "24";
        Size24_CheckBox.AccessibleName = "24 pixels";
        Size24_CheckBox.CheckedChanged += Size24_CheckBox_CheckedChanged;
        Sizes_TableLayoutPanel.Controls.Add(Size24_CheckBox, 2, 0);

        // Size32_CheckBox
        Size32_CheckBox.Name = "Size32_CheckBox";
        Size32_CheckBox.Dock = DockStyle.Fill;
        Size32_CheckBox.Margin = new Padding(0);
        Size32_CheckBox.TabIndex = 3;
        Size32_CheckBox.Text = "32";
        Size32_CheckBox.AccessibleName = "32 pixels";
        Size32_CheckBox.CheckedChanged += Size32_CheckBox_CheckedChanged;
        Sizes_TableLayoutPanel.Controls.Add(Size32_CheckBox, 3, 0);

        // Size40_CheckBox
        Size40_CheckBox.Name = "Size40_CheckBox";
        Size40_CheckBox.Dock = DockStyle.Fill;
        Size40_CheckBox.Margin = new Padding(0);
        Size40_CheckBox.TabIndex = 4;
        Size40_CheckBox.Text = "40";
        Size40_CheckBox.AccessibleName = "40 pixels";
        Size40_CheckBox.CheckedChanged += Size40_CheckBox_CheckedChanged;
        Sizes_TableLayoutPanel.Controls.Add(Size40_CheckBox, 0, 1);

        // Size48_CheckBox
        Size48_CheckBox.Name = "Size48_CheckBox";
        Size48_CheckBox.Dock = DockStyle.Fill;
        Size48_CheckBox.Margin = new Padding(0);
        Size48_CheckBox.TabIndex = 5;
        Size48_CheckBox.Text = "48";
        Size48_CheckBox.AccessibleName = "48 pixels";
        Size48_CheckBox.CheckedChanged += Size48_CheckBox_CheckedChanged;
        Sizes_TableLayoutPanel.Controls.Add(Size48_CheckBox, 1, 1);

        // Size64_CheckBox
        Size64_CheckBox.Name = "Size64_CheckBox";
        Size64_CheckBox.Dock = DockStyle.Fill;
        Size64_CheckBox.Margin = new Padding(0);
        Size64_CheckBox.TabIndex = 6;
        Size64_CheckBox.Text = "64";
        Size64_CheckBox.AccessibleName = "64 pixels";
        Size64_CheckBox.CheckedChanged += Size64_CheckBox_CheckedChanged;
        Sizes_TableLayoutPanel.Controls.Add(Size64_CheckBox, 2, 1);

        // Size72_CheckBox
        Size72_CheckBox.Name = "Size72_CheckBox";
        Size72_CheckBox.Dock = DockStyle.Fill;
        Size72_CheckBox.Margin = new Padding(0);
        Size72_CheckBox.TabIndex = 7;
        Size72_CheckBox.Text = "72";
        Size72_CheckBox.AccessibleName = "72 pixels";
        Size72_CheckBox.CheckedChanged += Size72_CheckBox_CheckedChanged;
        Sizes_TableLayoutPanel.Controls.Add(Size72_CheckBox, 3, 1);

        // Size80_CheckBox
        Size80_CheckBox.Name = "Size80_CheckBox";
        Size80_CheckBox.Dock = DockStyle.Fill;
        Size80_CheckBox.Margin = new Padding(0);
        Size80_CheckBox.TabIndex = 8;
        Size80_CheckBox.Text = "80";
        Size80_CheckBox.AccessibleName = "80 pixels";
        Size80_CheckBox.CheckedChanged += Size80_CheckBox_CheckedChanged;
        Sizes_TableLayoutPanel.Controls.Add(Size80_CheckBox, 0, 2);

        // Size96_CheckBox
        Size96_CheckBox.Name = "Size96_CheckBox";
        Size96_CheckBox.Dock = DockStyle.Fill;
        Size96_CheckBox.Margin = new Padding(0);
        Size96_CheckBox.TabIndex = 9;
        Size96_CheckBox.Text = "96";
        Size96_CheckBox.AccessibleName = "96 pixels";
        Size96_CheckBox.CheckedChanged += Size96_CheckBox_CheckedChanged;
        Sizes_TableLayoutPanel.Controls.Add(Size96_CheckBox, 1, 2);

        // Size128_CheckBox
        Size128_CheckBox.Name = "Size128_CheckBox";
        Size128_CheckBox.Dock = DockStyle.Fill;
        Size128_CheckBox.Margin = new Padding(0);
        Size128_CheckBox.TabIndex = 10;
        Size128_CheckBox.Text = "128";
        Size128_CheckBox.AccessibleName = "128 pixels";
        Size128_CheckBox.CheckedChanged += Size128_CheckBox_CheckedChanged;
        Sizes_TableLayoutPanel.Controls.Add(Size128_CheckBox, 2, 2);

        // Size256_CheckBox
        Size256_CheckBox.Name = "Size256_CheckBox";
        Size256_CheckBox.Dock = DockStyle.Fill;
        Size256_CheckBox.Margin = new Padding(0);
        Size256_CheckBox.TabIndex = 11;
        Size256_CheckBox.Text = "256";
        Size256_CheckBox.AccessibleName = "256 pixels";
        Size256_CheckBox.CheckedChanged += Size256_CheckBox_CheckedChanged;
        Sizes_TableLayoutPanel.Controls.Add(Size256_CheckBox, 3, 2);

        // Appearance_TableLayoutPanel
        Appearance_TableLayoutPanel.Name = "Appearance_TableLayoutPanel";
        Appearance_TableLayoutPanel.Dock = DockStyle.Fill;
        Appearance_TableLayoutPanel.Margin = new Padding(0);
        Appearance_TableLayoutPanel.TabIndex = 3;
        Appearance_TableLayoutPanel.ColumnCount = 2;
        Appearance_TableLayoutPanel.RowCount = 1;
        Appearance_TableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        Appearance_TableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 76F));
        Appearance_TableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        Settings_TableLayoutPanel.Controls.Add(Appearance_TableLayoutPanel, 0, 3);

        // Appearance_Label
        Appearance_Label.Name = "Appearance_Label";
        Appearance_Label.Dock = DockStyle.Fill;
        Appearance_Label.Margin = new Padding(0);
        Appearance_Label.TabIndex = 0;
        Appearance_Label.Text = "Appearance";
        Appearance_Label.TextAlign = ContentAlignment.MiddleLeft;
        Appearance_Label.AutoEllipsis = true;
        Appearance_Label.Font = new Font("Segoe UI Semibold", 12F);
        Appearance_TableLayoutPanel.Controls.Add(Appearance_Label, 0, 0);

        // Reset_Button
        Reset_Button.Name = "Reset_Button";
        Reset_Button.Dock = DockStyle.Fill;
        Reset_Button.Margin = new Padding(0);
        Reset_Button.TabIndex = 1;
        Reset_Button.Text = "&Reset";
        Reset_Button.FlatStyle = FlatStyle.Flat;
        Reset_Button.Margin = new Padding(3, 4, 3, 4);
        Reset_Button.Click += Reset_Button_Click;
        Appearance_TableLayoutPanel.Controls.Add(Reset_Button, 1, 0);

        // Fit_TableLayoutPanel
        Fit_TableLayoutPanel.Name = "Fit_TableLayoutPanel";
        Fit_TableLayoutPanel.Dock = DockStyle.Fill;
        Fit_TableLayoutPanel.Margin = new Padding(0);
        Fit_TableLayoutPanel.TabIndex = 4;
        Fit_TableLayoutPanel.ColumnCount = 2;
        Fit_TableLayoutPanel.RowCount = 1;
        Fit_TableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
        Fit_TableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
        Fit_TableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        Settings_TableLayoutPanel.Controls.Add(Fit_TableLayoutPanel, 0, 4);

        // Fit_Label
        Fit_Label.Name = "Fit_Label";
        Fit_Label.Dock = DockStyle.Fill;
        Fit_Label.Margin = new Padding(0);
        Fit_Label.TabIndex = 0;
        Fit_Label.Text = "Fit mode";
        Fit_Label.TextAlign = ContentAlignment.MiddleLeft;
        Fit_Label.AutoEllipsis = true;
        Fit_TableLayoutPanel.Controls.Add(Fit_Label, 0, 0);

        // Fit_ComboBox
        Fit_ComboBox.SelectedIndexChanged += Fit_ComboBox_SelectedIndexChanged;
        Fit_ComboBox.Name = "Fit_ComboBox";
        Fit_ComboBox.Margin = new Padding(0);
        Fit_ComboBox.TabIndex = 1;
        Fit_ComboBox.FlatStyle = FlatStyle.Flat;
        Fit_ComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        Fit_ComboBox.Dock = DockStyle.None;
        Fit_ComboBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        Fit_ComboBox.AccessibleName = "Fit";
        Fit_ComboBox.Items.AddRange(new object[] { "Fit", "Fill", "Stretch", "Original" });
        Fit_TableLayoutPanel.Controls.Add(Fit_ComboBox, 1, 0);

        // Background_TableLayoutPanel
        Background_TableLayoutPanel.Name = "Background_TableLayoutPanel";
        Background_TableLayoutPanel.Dock = DockStyle.Fill;
        Background_TableLayoutPanel.Margin = new Padding(0);
        Background_TableLayoutPanel.TabIndex = 5;
        Background_TableLayoutPanel.ColumnCount = 2;
        Background_TableLayoutPanel.RowCount = 1;
        Background_TableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        Background_TableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 56F));
        Background_TableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        Settings_TableLayoutPanel.Controls.Add(Background_TableLayoutPanel, 0, 5);

        // Transparent_CheckBox
        Transparent_CheckBox.Name = "Transparent_CheckBox";
        Transparent_CheckBox.Dock = DockStyle.Fill;
        Transparent_CheckBox.Margin = new Padding(0);
        Transparent_CheckBox.TabIndex = 0;
        Transparent_CheckBox.Text = "Transparent background";
        Transparent_CheckBox.Checked = true;
        Transparent_CheckBox.CheckedChanged += Transparent_CheckBox_CheckedChanged;
        Background_TableLayoutPanel.Controls.Add(Transparent_CheckBox, 0, 0);

        // Color_Button
        Color_Button.Name = "Color_Button";
        Color_Button.Dock = DockStyle.Fill;
        Color_Button.Margin = new Padding(0);
        Color_Button.TabIndex = 1;
        Color_Button.Text = "";
        Color_Button.FlatStyle = FlatStyle.Flat;
        Color_Button.Margin = new Padding(3, 4, 3, 4);
        Color_Button.AccessibleName = "Choose background color";
        Color_Button.BackColor = Color.LightBlue;
        Color_Button.UseVisualStyleBackColor = false;
        Color_Button.Click += Color_Button_Click;
        Background_TableLayoutPanel.Controls.Add(Color_Button, 1, 0);

        // Adjustments_TableLayoutPanel
        Adjustments_TableLayoutPanel.Name = "Adjustments_TableLayoutPanel";
        Adjustments_TableLayoutPanel.Dock = DockStyle.Fill;
        Adjustments_TableLayoutPanel.Margin = new Padding(0);
        Adjustments_TableLayoutPanel.TabIndex = 6;
        Adjustments_TableLayoutPanel.ColumnCount = 3;
        Adjustments_TableLayoutPanel.RowCount = 5;
        Adjustments_TableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 72F));
        Adjustments_TableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        Adjustments_TableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 54F));
        Adjustments_TableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
        Adjustments_TableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
        Adjustments_TableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
        Adjustments_TableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
        Adjustments_TableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
        Settings_TableLayoutPanel.Controls.Add(Adjustments_TableLayoutPanel, 0, 6);

        // Padding_Label
        Padding_Label.Name = "Padding_Label";
        Padding_Label.Dock = DockStyle.Fill;
        Padding_Label.Margin = new Padding(0);
        Padding_Label.TabIndex = 0;
        Padding_Label.Text = "Padding";
        Padding_Label.TextAlign = ContentAlignment.MiddleLeft;
        Padding_Label.AutoEllipsis = true;
        Adjustments_TableLayoutPanel.Controls.Add(Padding_Label, 0, 0);

        // Padding_TrackBar
        Padding_TrackBar.Name = "Padding_TrackBar";
        Padding_TrackBar.Dock = DockStyle.Fill;
        Padding_TrackBar.Margin = new Padding(0);
        Padding_TrackBar.TabIndex = 1;
        Padding_TrackBar.AccessibleName = "Padding percent";
        Padding_TrackBar.AutoSize = false;
        Padding_TrackBar.TickStyle = TickStyle.None;
        Padding_TrackBar.Minimum = 0;
        Padding_TrackBar.Maximum = 49;
        Padding_TrackBar.Value = 0;
        Padding_TrackBar.ValueChanged += Padding_TrackBar_ValueChanged;
        Adjustments_TableLayoutPanel.Controls.Add(Padding_TrackBar, 1, 0);

        // PaddingValue_Label
        PaddingValue_Label.Name = "PaddingValue_Label";
        PaddingValue_Label.Dock = DockStyle.Fill;
        PaddingValue_Label.Margin = new Padding(0);
        PaddingValue_Label.TabIndex = 2;
        PaddingValue_Label.Text = "0%";
        PaddingValue_Label.TextAlign = ContentAlignment.MiddleLeft;
        PaddingValue_Label.AutoEllipsis = true;
        PaddingValue_Label.TextAlign = ContentAlignment.MiddleRight;
        Adjustments_TableLayoutPanel.Controls.Add(PaddingValue_Label, 2, 0);

        // Corners_Label
        Corners_Label.Name = "Corners_Label";
        Corners_Label.Dock = DockStyle.Fill;
        Corners_Label.Margin = new Padding(0);
        Corners_Label.TabIndex = 3;
        Corners_Label.Text = "Corners";
        Corners_Label.TextAlign = ContentAlignment.MiddleLeft;
        Corners_Label.AutoEllipsis = true;
        Adjustments_TableLayoutPanel.Controls.Add(Corners_Label, 0, 1);

        // Corners_TrackBar
        Corners_TrackBar.Name = "Corners_TrackBar";
        Corners_TrackBar.Dock = DockStyle.Fill;
        Corners_TrackBar.Margin = new Padding(0);
        Corners_TrackBar.TabIndex = 4;
        Corners_TrackBar.AccessibleName = "Corners percent";
        Corners_TrackBar.AutoSize = false;
        Corners_TrackBar.TickStyle = TickStyle.None;
        Corners_TrackBar.Minimum = 0;
        Corners_TrackBar.Maximum = 50;
        Corners_TrackBar.Value = 0;
        Corners_TrackBar.ValueChanged += Corners_TrackBar_ValueChanged;
        Adjustments_TableLayoutPanel.Controls.Add(Corners_TrackBar, 1, 1);

        // CornersValue_Label
        CornersValue_Label.Name = "CornersValue_Label";
        CornersValue_Label.Dock = DockStyle.Fill;
        CornersValue_Label.Margin = new Padding(0);
        CornersValue_Label.TabIndex = 5;
        CornersValue_Label.Text = "0%";
        CornersValue_Label.TextAlign = ContentAlignment.MiddleLeft;
        CornersValue_Label.AutoEllipsis = true;
        CornersValue_Label.TextAlign = ContentAlignment.MiddleRight;
        Adjustments_TableLayoutPanel.Controls.Add(CornersValue_Label, 2, 1);

        // Zoom_Label
        Zoom_Label.Name = "Zoom_Label";
        Zoom_Label.Dock = DockStyle.Fill;
        Zoom_Label.Margin = new Padding(0);
        Zoom_Label.TabIndex = 6;
        Zoom_Label.Text = "Zoom";
        Zoom_Label.TextAlign = ContentAlignment.MiddleLeft;
        Zoom_Label.AutoEllipsis = true;
        Adjustments_TableLayoutPanel.Controls.Add(Zoom_Label, 0, 2);

        // Zoom_TrackBar
        Zoom_TrackBar.Name = "Zoom_TrackBar";
        Zoom_TrackBar.Dock = DockStyle.Fill;
        Zoom_TrackBar.Margin = new Padding(0);
        Zoom_TrackBar.TabIndex = 7;
        Zoom_TrackBar.AccessibleName = "Zoom percent";
        Zoom_TrackBar.AutoSize = false;
        Zoom_TrackBar.TickStyle = TickStyle.None;
        Zoom_TrackBar.Minimum = 1;
        Zoom_TrackBar.Maximum = 1000;
        Zoom_TrackBar.Value = 100;
        Zoom_TrackBar.ValueChanged += Zoom_TrackBar_ValueChanged;
        Adjustments_TableLayoutPanel.Controls.Add(Zoom_TrackBar, 1, 2);

        // ZoomValue_Label
        ZoomValue_Label.Name = "ZoomValue_Label";
        ZoomValue_Label.Dock = DockStyle.Fill;
        ZoomValue_Label.Margin = new Padding(0);
        ZoomValue_Label.TabIndex = 8;
        ZoomValue_Label.Text = "100%";
        ZoomValue_Label.TextAlign = ContentAlignment.MiddleLeft;
        ZoomValue_Label.AutoEllipsis = true;
        ZoomValue_Label.TextAlign = ContentAlignment.MiddleRight;
        Adjustments_TableLayoutPanel.Controls.Add(ZoomValue_Label, 2, 2);

        // MoveX_Label
        MoveX_Label.Name = "MoveX_Label";
        MoveX_Label.Dock = DockStyle.Fill;
        MoveX_Label.Margin = new Padding(0);
        MoveX_Label.TabIndex = 9;
        MoveX_Label.Text = "Move X";
        MoveX_Label.TextAlign = ContentAlignment.MiddleLeft;
        MoveX_Label.AutoEllipsis = true;
        Adjustments_TableLayoutPanel.Controls.Add(MoveX_Label, 0, 3);

        // MoveX_TrackBar
        MoveX_TrackBar.Name = "MoveX_TrackBar";
        MoveX_TrackBar.Dock = DockStyle.Fill;
        MoveX_TrackBar.Margin = new Padding(0);
        MoveX_TrackBar.TabIndex = 10;
        MoveX_TrackBar.AccessibleName = "Move X percent";
        MoveX_TrackBar.AutoSize = false;
        MoveX_TrackBar.TickStyle = TickStyle.None;
        MoveX_TrackBar.Minimum = -100;
        MoveX_TrackBar.Maximum = 100;
        MoveX_TrackBar.Value = 0;
        MoveX_TrackBar.ValueChanged += MoveX_TrackBar_ValueChanged;
        Adjustments_TableLayoutPanel.Controls.Add(MoveX_TrackBar, 1, 3);

        // MoveXValue_Label
        MoveXValue_Label.Name = "MoveXValue_Label";
        MoveXValue_Label.Dock = DockStyle.Fill;
        MoveXValue_Label.Margin = new Padding(0);
        MoveXValue_Label.TabIndex = 11;
        MoveXValue_Label.Text = "0%";
        MoveXValue_Label.TextAlign = ContentAlignment.MiddleLeft;
        MoveXValue_Label.AutoEllipsis = true;
        MoveXValue_Label.TextAlign = ContentAlignment.MiddleRight;
        Adjustments_TableLayoutPanel.Controls.Add(MoveXValue_Label, 2, 3);

        // MoveY_Label
        MoveY_Label.Name = "MoveY_Label";
        MoveY_Label.Dock = DockStyle.Fill;
        MoveY_Label.Margin = new Padding(0);
        MoveY_Label.TabIndex = 12;
        MoveY_Label.Text = "Move Y";
        MoveY_Label.TextAlign = ContentAlignment.MiddleLeft;
        MoveY_Label.AutoEllipsis = true;
        Adjustments_TableLayoutPanel.Controls.Add(MoveY_Label, 0, 4);

        // MoveY_TrackBar
        MoveY_TrackBar.Name = "MoveY_TrackBar";
        MoveY_TrackBar.Dock = DockStyle.Fill;
        MoveY_TrackBar.Margin = new Padding(0);
        MoveY_TrackBar.TabIndex = 13;
        MoveY_TrackBar.AccessibleName = "Move Y percent";
        MoveY_TrackBar.AutoSize = false;
        MoveY_TrackBar.TickStyle = TickStyle.None;
        MoveY_TrackBar.Minimum = -100;
        MoveY_TrackBar.Maximum = 100;
        MoveY_TrackBar.Value = 0;
        MoveY_TrackBar.ValueChanged += MoveY_TrackBar_ValueChanged;
        Adjustments_TableLayoutPanel.Controls.Add(MoveY_TrackBar, 1, 4);

        // MoveYValue_Label
        MoveYValue_Label.Name = "MoveYValue_Label";
        MoveYValue_Label.Dock = DockStyle.Fill;
        MoveYValue_Label.Margin = new Padding(0);
        MoveYValue_Label.TabIndex = 14;
        MoveYValue_Label.Text = "0%";
        MoveYValue_Label.TextAlign = ContentAlignment.MiddleLeft;
        MoveYValue_Label.AutoEllipsis = true;
        MoveYValue_Label.TextAlign = ContentAlignment.MiddleRight;
        Adjustments_TableLayoutPanel.Controls.Add(MoveYValue_Label, 2, 4);

        // Previews_TableLayoutPanel
        Previews_TableLayoutPanel.Name = "Previews_TableLayoutPanel";
        Previews_TableLayoutPanel.Dock = DockStyle.Fill;
        Previews_TableLayoutPanel.Margin = new Padding(0);
        Previews_TableLayoutPanel.TabIndex = 2;
        Previews_TableLayoutPanel.ColumnCount = 1;
        Previews_TableLayoutPanel.RowCount = 3;
        Previews_TableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        Previews_TableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        Previews_TableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        Previews_TableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        Previews_TableLayoutPanel.Padding = new Padding(16);
        Workspace_TableLayoutPanel.Controls.Add(Previews_TableLayoutPanel, 2, 0);

        // PreviewHeading_Label
        PreviewHeading_Label.Name = "PreviewHeading_Label";
        PreviewHeading_Label.Dock = DockStyle.Fill;
        PreviewHeading_Label.Margin = new Padding(0);
        PreviewHeading_Label.TabIndex = 0;
        PreviewHeading_Label.Text = "Icon previews";
        PreviewHeading_Label.TextAlign = ContentAlignment.MiddleLeft;
        PreviewHeading_Label.AutoEllipsis = true;
        PreviewHeading_Label.Font = new Font("Segoe UI Semibold", 12F);
        Previews_TableLayoutPanel.Controls.Add(PreviewHeading_Label, 0, 0);

        // Frames_FlowLayoutPanel
        Frames_FlowLayoutPanel.Name = "Frames_FlowLayoutPanel";
        Frames_FlowLayoutPanel.Dock = DockStyle.Fill;
        Frames_FlowLayoutPanel.Margin = new Padding(0);
        Frames_FlowLayoutPanel.TabIndex = 1;
        Frames_FlowLayoutPanel.AutoScroll = true;
        Frames_FlowLayoutPanel.AccessibleName = "Selected icon sizes";
        Frames_FlowLayoutPanel.SizeChanged += Frames_FlowLayoutPanel_SizeChanged;
        Previews_TableLayoutPanel.Controls.Add(Frames_FlowLayoutPanel, 0, 1);

        // InspectHint_Label
        InspectHint_Label.Name = "InspectHint_Label";
        InspectHint_Label.Dock = DockStyle.Fill;
        InspectHint_Label.Margin = new Padding(0);
        InspectHint_Label.TabIndex = 2;
        InspectHint_Label.Text = "Select a size to inspect the preview.";
        InspectHint_Label.TextAlign = ContentAlignment.MiddleLeft;
        InspectHint_Label.AutoEllipsis = true;
        Previews_TableLayoutPanel.Controls.Add(InspectHint_Label, 0, 2);

        // Footer_TableLayoutPanel
        Footer_TableLayoutPanel.Name = "Footer_TableLayoutPanel";
        Footer_TableLayoutPanel.Dock = DockStyle.Fill;
        Footer_TableLayoutPanel.Margin = new Padding(0);
        Footer_TableLayoutPanel.TabIndex = 2;
        Footer_TableLayoutPanel.ColumnCount = 3;
        Footer_TableLayoutPanel.RowCount = 1;
        Footer_TableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        Footer_TableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        Footer_TableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 148F));
        Footer_TableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        Footer_TableLayoutPanel.Padding = new Padding(18, 6, 16, 6);
        Window_TableLayoutPanel.Controls.Add(Footer_TableLayoutPanel, 0, 3);

        // Saved_Label
        Saved_Label.Name = "Saved_Label";
        Saved_Label.AutoSize = true;
        Saved_Label.Anchor = AnchorStyles.Left;
        Saved_Label.Margin = new Padding(0, 0, 6, 0);
        Saved_Label.Font = new Font("Segoe MDL2 Assets", 15F);
        Saved_Label.Text = "\uE73E";
        Saved_Label.AccessibleName = "Save successful";
        Saved_Label.Visible = false;
        Footer_TableLayoutPanel.Controls.Add(Saved_Label, 0, 0);

        // Status_Label
        Status_Label.Name = "Status_Label";
        Status_Label.Dock = DockStyle.Fill;
        Status_Label.Margin = new Padding(0);
        Status_Label.TabIndex = 0;
        Status_Label.Text = "";
        Status_Label.TextAlign = ContentAlignment.MiddleLeft;
        Status_Label.AutoEllipsis = true;
        Status_Label.UseMnemonic = false;
        Status_Label.LiveSetting = System.Windows.Forms.Automation.AutomationLiveSetting.Polite;
        Footer_TableLayoutPanel.Controls.Add(Status_Label, 1, 0);

        // Save_Button
        Save_Button.Name = "Save_Button";
        Save_Button.Dock = DockStyle.Fill;
        Save_Button.Margin = new Padding(0);
        Save_Button.TabIndex = 1;
        Save_Button.Text = "&Save icon…";
        Save_Button.FlatStyle = FlatStyle.Flat;
        Save_Button.Margin = new Padding(3, 4, 3, 4);
        Save_Button.Enabled = false;
        Settings_ToolTip.SetToolTip(Save_Button, "Save icon (Ctrl+S)");
        Save_Button.Click += Save_Button_Click;
        Footer_TableLayoutPanel.Controls.Add(Save_Button, 2, 0);

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(1100, 710);
        MinimumSize = new Size(940, 680);
        Name = "MainForm";
        AllowDrop = true;
        DragEnter += MainForm_DragEnter;
        DragDrop += MainForm_DragDrop;
        Shown += MainForm_Shown;
        FormClosing += MainForm_FormClosing;
        FormClosed += MainForm_FormClosed;
        StartPosition = FormStartPosition.CenterScreen;
        Icon = (Icon)resources.GetObject("$this.Icon");
        Text = "Icon Converter";
        Footer_TableLayoutPanel.ResumeLayout(false);
        Footer_TableLayoutPanel.PerformLayout();
        Frames_FlowLayoutPanel.ResumeLayout(false);
        Frames_FlowLayoutPanel.PerformLayout();
        Previews_TableLayoutPanel.ResumeLayout(false);
        Previews_TableLayoutPanel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)MoveY_TrackBar).EndInit();
        ((System.ComponentModel.ISupportInitialize)MoveX_TrackBar).EndInit();
        ((System.ComponentModel.ISupportInitialize)Zoom_TrackBar).EndInit();
        ((System.ComponentModel.ISupportInitialize)Corners_TrackBar).EndInit();
        ((System.ComponentModel.ISupportInitialize)Padding_TrackBar).EndInit();
        Adjustments_TableLayoutPanel.ResumeLayout(false);
        Adjustments_TableLayoutPanel.PerformLayout();
        Background_TableLayoutPanel.ResumeLayout(false);
        Background_TableLayoutPanel.PerformLayout();
        Fit_TableLayoutPanel.ResumeLayout(false);
        Fit_TableLayoutPanel.PerformLayout();
        Appearance_TableLayoutPanel.ResumeLayout(false);
        Appearance_TableLayoutPanel.PerformLayout();
        Sizes_TableLayoutPanel.ResumeLayout(false);
        Sizes_TableLayoutPanel.PerformLayout();
        Preset_TableLayoutPanel.ResumeLayout(false);
        Preset_TableLayoutPanel.PerformLayout();
        Settings_TableLayoutPanel.ResumeLayout(false);
        Settings_TableLayoutPanel.PerformLayout();
        Source_TableLayoutPanel.ResumeLayout(false);
        Source_TableLayoutPanel.PerformLayout();
        Workspace_TableLayoutPanel.ResumeLayout(false);
        Workspace_TableLayoutPanel.PerformLayout();
        UpdateBanner_TableLayoutPanel.ResumeLayout(false);
        UpdateBanner_TableLayoutPanel.PerformLayout();
        Header_TableLayoutPanel.ResumeLayout(false);
        Header_TableLayoutPanel.PerformLayout();
        Window_TableLayoutPanel.ResumeLayout(false);
        Window_TableLayoutPanel.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel Window_TableLayoutPanel;
    private TableLayoutPanel Header_TableLayoutPanel;
    private Label ApplicationName_Label;
    private Label UpdateBadge_Label;
    private TableLayoutPanel UpdateBanner_TableLayoutPanel;
    private Label UpdateMessage_Label;
    private Button Update_Button;
    private Button Later_Button;
    private Button Settings_Button;
    private ToolTip Settings_ToolTip;
    private TableLayoutPanel Workspace_TableLayoutPanel;
    private TableLayoutPanel Source_TableLayoutPanel;
    private Label SourceHeading_Label;
    private PreviewSurface Source_PreviewSurface;
    private Label FileName_Label;
    private Label Details_Label;
    private Button Open_Button;
    private Button Paste_Button;
    private Label DropHint_Label;
    private TableLayoutPanel Settings_TableLayoutPanel;
    private Label SizesHeading_Label;
    private TableLayoutPanel Preset_TableLayoutPanel;
    private Label Preset_Label;
    private ComboBox Preset_ComboBox;
    private TableLayoutPanel Sizes_TableLayoutPanel;
    private CheckBox Size16_CheckBox;
    private CheckBox Size20_CheckBox;
    private CheckBox Size24_CheckBox;
    private CheckBox Size32_CheckBox;
    private CheckBox Size40_CheckBox;
    private CheckBox Size48_CheckBox;
    private CheckBox Size64_CheckBox;
    private CheckBox Size72_CheckBox;
    private CheckBox Size80_CheckBox;
    private CheckBox Size96_CheckBox;
    private CheckBox Size128_CheckBox;
    private CheckBox Size256_CheckBox;
    private TableLayoutPanel Appearance_TableLayoutPanel;
    private Label Appearance_Label;
    private Button Reset_Button;
    private TableLayoutPanel Fit_TableLayoutPanel;
    private Label Fit_Label;
    private ComboBox Fit_ComboBox;
    private TableLayoutPanel Background_TableLayoutPanel;
    private CheckBox Transparent_CheckBox;
    private Button Color_Button;
    private TableLayoutPanel Adjustments_TableLayoutPanel;
    private Label Padding_Label;
    private TrackBar Padding_TrackBar;
    private Label PaddingValue_Label;
    private Label Corners_Label;
    private TrackBar Corners_TrackBar;
    private Label CornersValue_Label;
    private Label Zoom_Label;
    private TrackBar Zoom_TrackBar;
    private Label ZoomValue_Label;
    private Label MoveX_Label;
    private TrackBar MoveX_TrackBar;
    private Label MoveXValue_Label;
    private Label MoveY_Label;
    private TrackBar MoveY_TrackBar;
    private Label MoveYValue_Label;
    private TableLayoutPanel Previews_TableLayoutPanel;
    private Label PreviewHeading_Label;
    private FlowLayoutPanel Frames_FlowLayoutPanel;
    private Label InspectHint_Label;
    private TableLayoutPanel Footer_TableLayoutPanel;
    private Label Saved_Label;
    private Label Status_Label;
    private Button Save_Button;
    private System.Windows.Forms.Timer Preview_Timer;
    private OpenFileDialog Source_OpenFileDialog;
    private SaveFileDialog Icon_SaveFileDialog;
}







