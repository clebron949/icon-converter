using IconConverter.Core.Conversion;
using IconConverter.Preview;

namespace IconConverter.Conversion;

public partial class MainForm
{
    private int[] _sizes = [];
    private IconSource? _source;
    private ConversionResult? _result;
    private CancellationTokenSource? _renderCancellation;
    private Task _renderTask = Task.CompletedTask;
    private bool _closing;
    private bool _busy;

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        _closing = true;
        _shutdown.Cancel();
        Preview_Timer.Stop();
        _renderCancellation?.Cancel();
        e.Cancel = _busy || !_renderTask.IsCompleted;

        if (e.Cancel)
        {
            Enabled = false;
        }
    }

    private void MainForm_FormClosed(object? sender, FormClosedEventArgs e)
    {
        CapturePreferences();
        _shutdown.Dispose();
        _source?.Dispose();
        Source_PreviewSurface.Image?.Dispose();
    }

    private void Fit_ComboBox_SelectedIndexChanged(object? sender, EventArgs e)
    {
        QueuePreview();
    }

    private void Transparent_CheckBox_CheckedChanged(object? sender, EventArgs e)
    {
        QueuePreview();
    }

    private async void Preview_Timer_Tick(object? sender, EventArgs e)
    {
        if (_busy || !_renderTask.IsCompleted)
        {
            return;
        }

        Preview_Timer.Stop();

        if (_source == null || _closing || _sizes.Length == 0)
        {
            return;
        }

        _renderTask = RenderAsync(_source);
        await _renderTask;
        FinishCloseIfReady();
    }

    private void FinishCloseIfReady()
    {
        if (_closing && !_busy && _renderTask.IsCompleted && !IsDisposed)
        {
            Close();
        }
    }

    private void QueuePreview()
    {
        Preview_Timer.Stop();
        _renderCancellation?.Cancel();
        _result = null;
        Save_Button.Enabled = false;
        Frames_FlowLayoutPanel.Enabled = false;

        if (_source == null || _closing || _busy)
        {
            return;
        }

        if (_sizes.Length == 0)
        {
            SetStatus("Select at least one icon size.");
            InspectHint_Label.Text = Status_Label.Text;
            return;
        }

        SetStatus("Updating previews…");
        Preview_Timer.Start();
    }

    private ConversionOptions ReadOptions()
    {
        return new ConversionOptions
        {
            Sizes = _sizes,
            FitMode = Enum.Parse<ImageFitMode>(Fit_ComboBox.Text),
            BackgroundArgb = Transparent_CheckBox.Checked
                ? 0
                : unchecked((uint)Color_Button.BackColor.ToArgb()),
            PaddingPercent = Padding_TrackBar.Value,
            CornerRadiusPercent = Corners_TrackBar.Value,
            ZoomPercent = Zoom_TrackBar.Value,
            OffsetXPercent = MoveX_TrackBar.Value,
            OffsetYPercent = MoveY_TrackBar.Value,
        };
    }

    private async Task RenderAsync(IconSource source)
    {
        using var cancellation = new CancellationTokenSource();
        _renderCancellation = cancellation;
        var token = cancellation.Token;

        try
        {
            var options = ReadOptions();
            var result = await Task.Run(() => source.Render(options, token), token);

            if (token.IsCancellationRequested)
            {
                return;
            }

            for (int index = 0; index < result.Frames.Count; index++)
            {
                var tile = (IconPreviewButton)Frames_FlowLayoutPanel.Controls[index];
                tile.SetFrame(DecodePreview(result.Frames[index].Png.ToArray()));
            }

            string frameCount =
                result.Frames.Count == 1 ? "1 size" : $"{result.Frames.Count} sizes";
            _result = result;
            Frames_FlowLayoutPanel.Enabled = true;
            Save_Button.Enabled = !_busy;
            InspectHint_Label.Text = "Select a size to inspect it at 1:1 or enlarged.";
            SetStatus(
                result.HasUpscalingWarning
                    ? "Warning: Some sizes enlarge the source and may appear blurry."
                    : $"{_outputName}  ·  {frameCount}  ·  32-bit"
            );
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
            // A newer selection or shutdown superseded this render.
        }
        catch (Exception exception)
        {
            if (!token.IsCancellationRequested)
            {
                LogFailure("Render preview", exception);
                SetStatus("Preview failed. Reset appearance or choose another image.");
            }
        }
        finally
        {
            _renderCancellation = null;
        }
    }

    private static Bitmap DecodePreview(byte[] png)
    {
        using var stream = new MemoryStream(png, writable: false);
        using var image = Image.FromStream(stream);
        return new Bitmap(image);
    }
}
