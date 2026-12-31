using IconConverter.Preview;

namespace IconConverter.Preview;

partial class PreviewForm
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
        Inspector_TableLayoutPanel = new TableLayoutPanel();
        Image_PreviewSurface = new PreviewSurface();
        Zoom_Button = new Button();
        Background_ComboBox = new ComboBox();
        Inspector_TableLayoutPanel.SuspendLayout();
        SuspendLayout();

        // Inspector_TableLayoutPanel
        Inspector_TableLayoutPanel.Name = "Inspector_TableLayoutPanel";
        Inspector_TableLayoutPanel.Dock = DockStyle.Fill;
        Inspector_TableLayoutPanel.Margin = new Padding(0);
        Inspector_TableLayoutPanel.TabIndex = 0;
        Inspector_TableLayoutPanel.ColumnCount = 2;
        Inspector_TableLayoutPanel.RowCount = 2;
        Inspector_TableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        Inspector_TableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 146F));
        Inspector_TableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        Inspector_TableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        Inspector_TableLayoutPanel.Padding = new Padding(16);
        Controls.Add(Inspector_TableLayoutPanel);

        // Image_PreviewSurface
        Image_PreviewSurface.Name = "Image_PreviewSurface";
        Image_PreviewSurface.Dock = DockStyle.Fill;
        Image_PreviewSurface.Margin = new Padding(0);
        Image_PreviewSurface.TabIndex = 0;
        Image_PreviewSurface.AccessibleName = "Icon preview";
        Inspector_TableLayoutPanel.Controls.Add(Image_PreviewSurface, 0, 0);
        Inspector_TableLayoutPanel.SetColumnSpan(Image_PreviewSurface, 2);

        // Zoom_Button
        Zoom_Button.Name = "Zoom_Button";
        Zoom_Button.Dock = DockStyle.Fill;
        Zoom_Button.Margin = new Padding(0);
        Zoom_Button.TabIndex = 1;
        Zoom_Button.Text = "Actual size";
        Zoom_Button.FlatStyle = FlatStyle.Flat;
        Zoom_Button.Margin = new Padding(3, 4, 3, 4);
        Zoom_Button.Click += Zoom_Button_Click;
        Inspector_TableLayoutPanel.Controls.Add(Zoom_Button, 0, 1);

        // Background_ComboBox
        Background_ComboBox.Name = "Background_ComboBox";
        Background_ComboBox.Margin = new Padding(0);
        Background_ComboBox.TabIndex = 2;
        Background_ComboBox.FlatStyle = FlatStyle.Flat;
        Background_ComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        Background_ComboBox.Dock = DockStyle.None;
        Background_ComboBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        Background_ComboBox.AccessibleName = "Background";
        Background_ComboBox.Items.AddRange(new object[] { "Checkerboard", "White", "Black" });
        Background_ComboBox.SelectedIndexChanged += Background_ComboBox_SelectedIndexChanged;
        Inspector_TableLayoutPanel.Controls.Add(Background_ComboBox, 1, 1);

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(440, 470);
        MinimumSize = new Size(380, 430);
        Name = "PreviewForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "IconConverter";
        Inspector_TableLayoutPanel.ResumeLayout(false);
        Inspector_TableLayoutPanel.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel Inspector_TableLayoutPanel;
    private PreviewSurface Image_PreviewSurface;
    private Button Zoom_Button;
    private ComboBox Background_ComboBox;
}

