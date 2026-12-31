using System.Drawing.Imaging;
using System.Text;
using IconConverter.Core.Conversion;
using IconConverter.Preview;
using Microsoft.Extensions.Logging;

namespace IconConverter.Conversion;

public partial class MainForm
{
    private readonly CancellationTokenSource _shutdown = new();
    private string _outputName = "Icon.ico";
    private string? _sourcePath;

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        switch (keyData)
        {
            case Keys.Control | Keys.Oemcomma:
                Settings_Button.PerformClick();
                return true;

            case Keys.Control | Keys.O:
                Open_Button.PerformClick();
                return true;

            case Keys.Control | Keys.V:
                Paste_Button.PerformClick();
                return true;

            case Keys.Control | Keys.S:
                Save_Button.PerformClick();
                return true;

            default:
                return base.ProcessCmdKey(ref msg, keyData);
        }
    }

    private async void Open_Button_Click(object? sender, EventArgs e)
    {
        var selection = Source_OpenFileDialog.ShowDialog(this);

        if (selection == DialogResult.OK)
        {
            await LoadAsync(Source_OpenFileDialog.FileName);
        }
    }

    private async void Paste_Button_Click(object? sender, EventArgs e)
    {
        await LoadAsync(null);
    }

    private void MainForm_DragEnter(object? sender, DragEventArgs e)
    {
        bool acceptsFile =
            !_busy && e.Data?.GetData(DataFormats.FileDrop) is string[] { Length: 1 };
        e.Effect = acceptsFile ? DragDropEffects.Copy : DragDropEffects.None;
    }

    private async void MainForm_DragDrop(object? sender, DragEventArgs e)
    {
        if (e.Data?.GetData(DataFormats.FileDrop) is string[] { Length: 1 } files)
        {
            await LoadAsync(files[0]);
        }
    }

    private async Task LoadAsync(string? path)
    {
        if (_busy || _closing)
        {
            return;
        }

        SetBusy(busy: true);
        QueuePreview();
        SetStatus("Loading image…");
        IconSource? candidate = null;

        try
        {
            await _renderTask;
            var token = _shutdown.Token;
            token.ThrowIfCancellationRequested();

            if (path == null && Clipboard.ContainsFileDropList())
            {
                var files = Clipboard.GetFileDropList();

                if (files.Count != 1)
                {
                    throw new InvalidDataException("Copy one image file at a time.");
                }

                path = files[0];
            }

            byte[] bytes =
                path == null ? ReadClipboardImage() : await File.ReadAllBytesAsync(path, token);
            candidate = await Task.Run(() => _converter.Load(bytes), token);
            var preview = await Task.Run(candidate.CreatePreview, token);

            if (_closing)
            {
                return;
            }

            var bitmap = DecodePreview(preview);

            foreach (IconPreviewButton tile in Frames_FlowLayoutPanel.Controls)
            {
                tile.SetFrame(null);
            }

            var previous = Source_PreviewSurface.Image;
            Source_PreviewSurface.Image = bitmap;
            previous?.Dispose();
            _source?.Dispose();
            _source = candidate;
            candidate = null;
            _sourcePath = path;

            if (path != null)
            {
                _preferences.InputDirectory = Path.GetDirectoryName(path);
                Source_OpenFileDialog.InitialDirectory = _preferences.InputDirectory;
            }

            _logger.LogInformation(
                message: "Loaded {Format} image ({Width} × {Height})",
                args: [_source.Format, _source.Width, _source.Height]
            );
            _outputName =
                path == null ? "Clipboard.ico" : Path.GetFileNameWithoutExtension(path) + ".ico";
            FileName_Label.Text = path == null ? "Clipboard image" : Path.GetFileName(path);
            Details_Label.Text =
                $"{_source.Width:0.##} × {_source.Height:0.##} · {_source.Format} · {bytes.Length / 1024d:0.##} KB";
        }
        catch (OperationCanceledException) when (_closing)
        {
            // Shutdown owns the remaining cleanup.
        }
        catch (Exception exception)
        {
            ReportFailure("Could not load the image", exception);
        }
        finally
        {
            candidate?.Dispose();
            SetBusy(busy: false);
            QueuePreview();
            FinishCloseIfReady();
        }
    }

    private static byte[] ReadClipboardImage()
    {
        if (Clipboard.TryGetData("PNG", out MemoryStream? png))
        {
            using (png)
            {
                return png.ToArray();
            }
        }

        using var image = Clipboard.GetImage();

        if (image != null)
        {
            using var encoded = new MemoryStream();
            image.Save(encoded, ImageFormat.Png);
            return encoded.ToArray();
        }

        var text = Clipboard.GetText().TrimStart();

        if (
            text.StartsWith("<svg", StringComparison.Ordinal)
            || text.StartsWith("<?xml", StringComparison.Ordinal)
        )
        {
            return Encoding.UTF8.GetBytes(text);
        }

        throw new InvalidDataException("Copy an image, a single image file, or SVG markup first.");
    }

    private async void Save_Button_Click(object? sender, EventArgs e)
    {
        if (_result == null || _busy || _closing)
        {
            return;
        }

        Icon_SaveFileDialog.FileName = _outputName;
        var selection = Icon_SaveFileDialog.ShowDialog(this);

        if (selection != DialogResult.OK)
        {
            if (Saved_Label.Visible)
            {
                SetStatus("Save canceled.");
            }

            return;
        }

        var destination = Icon_SaveFileDialog.FileName;

        if (
            !string.Equals(
                a: Path.GetExtension(destination),
                b: ".ico",
                comparisonType: StringComparison.OrdinalIgnoreCase
            )
            || string.Equals(
                a: destination,
                b: _sourcePath,
                comparisonType: StringComparison.OrdinalIgnoreCase
            )
        )
        {
            SetStatus("Choose a new file with an .ico extension.");
            return;
        }

        SetBusy(busy: true);
        SetStatus("Saving icon…");

        try
        {
            await IconFileWriter.SaveAsync(destination, _result);
            _preferences.OutputDirectory = Path.GetDirectoryName(destination);
            Icon_SaveFileDialog.InitialDirectory = _preferences.OutputDirectory;
            _logger.LogInformation("Saved icon with {FrameCount} frames", _result.Frames.Count);
            SetStatus($"Saved {Path.GetFileName(destination)}", saved: true);
        }
        catch (Exception exception)
        {
            ReportFailure("Could not save the icon", exception);
        }
        finally
        {
            SetBusy(busy: false);
            FinishCloseIfReady();
        }
    }

    private void SetBusy(bool busy)
    {
        _busy = busy;
        Update_Button.Enabled = !busy && !_checking;
        Open_Button.Enabled = !busy;
        Paste_Button.Enabled = !busy;
        Settings_TableLayoutPanel.Enabled = !busy;
        Save_Button.Enabled = !busy && _result != null;
        UseWaitCursor = busy;
    }

    private void LogFailure(string operation, Exception exception)
    {
        var trace = new System.Diagnostics.StackTrace(exception, fNeedFileInfo: false);
        _logger.LogError(
            message: "{Operation} failed: {ExceptionType} ({ErrorCode}) at {Stack}",
            args: [operation, exception.GetType().Name, exception.HResult, trace.ToString()]
        );
    }

    private void ReportFailure(string operation, Exception exception)
    {
        LogFailure(operation, exception);

        if (!_closing)
        {
            string message = exception switch
            {
                InvalidDataException => exception.Message,
                UnauthorizedAccessException =>
                    "Access denied. Choose a location you have permission to use.",
                FileNotFoundException => "The file is no longer available. Select another image.",
                IOException =>
                    "Check that the file is available, the folder is writable and there is enough free space.",
                System.Runtime.InteropServices.ExternalException =>
                    "The image or clipboard is unavailable. Try again.",
                _ => "Try again with a different image or destination.",
            };

            SetStatus(operation);
            MessageBox.Show(
                owner: this,
                text: message,
                caption: operation,
                buttons: MessageBoxButtons.OK,
                icon: MessageBoxIcon.Warning
            );
        }
    }
}
