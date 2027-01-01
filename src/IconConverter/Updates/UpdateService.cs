using Velopack;

namespace IconConverter.Updates;

internal sealed class UpdateService
{
    private readonly UpdateManager _manager;

    internal UpdateService(UpdateManager manager, bool canDownload)
    {
        _manager = manager;
        CanDownload = canDownload;
    }

    public bool CanDownload { get; }

    public static UpdateService? Create()
    {
        var source = UpdateSourceFactory.Create(out bool canDownload);

        if (source == null)
        {
            return null;
        }

        var manager = new UpdateManager(source);
        return manager.IsInstalled ? new UpdateService(manager, canDownload) : null;
    }

    public async Task<UpdateInfo?> CheckAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return await _manager
            .CheckForUpdatesAsync()
            .WaitAsync(TimeSpan.FromSeconds(20), cancellationToken)
            .ConfigureAwait(continueOnCapturedContext: false);
    }

    public Task DownloadAsync(
        UpdateInfo update,
        Action<int> progress,
        CancellationToken cancellationToken
    )
    {
        EnsureSecureFeed();
        return _manager.DownloadUpdatesAsync(
            updates: update,
            progress: progress,
            cancelToken: cancellationToken
        );
    }

    public void ApplyAfterExit(UpdateInfo update, bool restart)
    {
        EnsureSecureFeed();
        _manager.WaitExitThenApplyUpdates(
            toApply: update.TargetFullRelease,
            silent: false,
            restart: restart
        );
    }

    private void EnsureSecureFeed()
    {
        if (!CanDownload)
        {
            throw new InvalidOperationException("Downloads require HTTPS or a signed LAN feed.");
        }
    }
}
