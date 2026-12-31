using IconConverter.Settings;
using IconConverter.Updates;
using Velopack;

namespace IconConverter.Conversion;

public partial class MainForm
{
    private SettingsForm? _openSettings;
    private UpdateService? _updates;
    private UpdateInfo? _availableUpdate;
    private bool _checking;
    private Action? _applyOnExit;
    private string _updateStatus = "Updates are unavailable in this build.";

    internal void ApplyScheduledUpdate()
    {
        try
        {
            _applyOnExit?.Invoke();
        }
        catch (Exception exception)
        {
            LogFailure("Apply update", exception);
            MessageBox.Show("The update could not start. Reopen Icon Converter and try again.");
        }
    }

    private async void MainForm_Shown(object? sender, EventArgs e)
    {
        try
        {
            _updates = UpdateService.Create();
        }
        catch (Exception exception)
        {
            LogFailure("Initialize updates", exception);
            return;
        }

        if (_updates == null)
        {
            return;
        }

        _updateStatus = "Ready to check for updates.";

        if (_preferences.CheckOnStartup)
        {
            await CheckForUpdatesAsync();
        }
    }

    private async void SettingsForm_CheckRequested(object? sender, EventArgs e)
    {
        await CheckForUpdatesAsync();
    }

    private void Later_Button_Click(object? sender, EventArgs e)
    {
        UpdateBanner_TableLayoutPanel.Visible = false;
    }

    private void RefreshUpdateStatus()
    {
        string lastCheck = _preferences.LastUpdateCheck?.ToLocalTime().ToString("g") ?? "Never";
        string message = $"{_updateStatus}\nLast successful check: {lastCheck}";
        _openSettings?.ShowUpdateStatus(message, _updates != null && !_checking && !_busy);
    }

    private async Task CheckForUpdatesAsync()
    {
        if (_updates == null || _checking || _busy || _closing)
        {
            return;
        }

        _checking = true;
        _updateStatus = "Checking for updates…";
        RefreshUpdateStatus();
        Update_Button.Enabled = false;

        try
        {
            var update = await _updates.CheckAsync(_shutdown.Token);

            if (_closing)
            {
                return;
            }

            _preferences.LastUpdateCheck = DateTimeOffset.UtcNow;
            _availableUpdate = update;
            UpdateBadge_Label.Visible = update != null;
            UpdateBanner_TableLayoutPanel.Visible = update != null;

            if (update == null)
            {
                _updateStatus = "You have the latest version.";
                return;
            }

            var version = update.TargetFullRelease.Version;
            _updateStatus = _updates.CanDownload
                ? $"Version {version} is available. Close Settings to update."
                : $"Version {version} is available. Downloads require HTTPS.";
            UpdateMessage_Label.Text = _updates.CanDownload
                ? $"Icon Converter v{version} is available."
                : _updateStatus;
            Update_Button.Visible = _updates.CanDownload;
        }
        catch (OperationCanceledException) when (_closing)
        {
            // The form is closing.
        }
        catch (Exception exception)
        {
            LogFailure("Check for updates", exception);
            _updateStatus =
                exception is System.Security.Cryptography.CryptographicException
                    ? "Could not verify the release signature. Update blocked."
                    : "Could not reach the update feed. Try again later.";
        }
        finally
        {
            _checking = false;

            if (!_closing)
            {
                Update_Button.Enabled = !_busy;
                RefreshUpdateStatus();
            }
        }
    }

    private async void Update_Button_Click(object? sender, EventArgs e)
    {
        if (
            _updates == null
            || !_updates.CanDownload
            || _availableUpdate == null
            || _busy
            || _checking
        )
        {
            return;
        }

        SetBusy(busy: true);
        Later_Button.Enabled = false;
        Settings_Button.Enabled = false;
        IProgress<int> progress = new Progress<int>(percent =>
        {
            if (_busy && !_closing)
            {
                UpdateMessage_Label.Text = $"Downloading update… {percent}%";
            }
        });

        try
        {
            await _updates.DownloadAsync(
                update: _availableUpdate,
                progress: progress.Report,
                cancellationToken: _shutdown.Token
            );

            if (_closing)
            {
                return;
            }

            var choice = MessageBox.Show(
                owner: this,
                text: "Restart now to install the update? Your open image will be closed. Choose No to install on exit or Cancel to defer.",
                caption: "Update downloaded",
                buttons: MessageBoxButtons.YesNoCancel,
                icon: MessageBoxIcon.Question,
                defaultButton: MessageBoxDefaultButton.Button3
            );

            if (choice == DialogResult.Cancel)
            {
                UpdateMessage_Label.Text = "Update downloaded. Choose Update now when ready.";
                return;
            }

            bool restart = choice == DialogResult.Yes;
            var service = _updates;
            var update = _availableUpdate;
            _applyOnExit = () => service.ApplyAfterExit(update, restart);
            _updates = null;
            _updateStatus = "Update scheduled on exit.";
            UpdateBadge_Label.Visible = false;
            UpdateBanner_TableLayoutPanel.Visible = false;

            if (restart)
            {
                Close();
            }
        }
        catch (OperationCanceledException) when (_closing)
        {
            // Shutdown canceled the download.
        }
        catch (Exception exception)
        {
            LogFailure("Install update", exception);
            UpdateMessage_Label.Text = "Update failed. Try again later.";
        }
        finally
        {
            SetBusy(busy: false);
            Settings_Button.Enabled = true;
            Later_Button.Enabled = true;
            FinishCloseIfReady();
        }
    }
}
