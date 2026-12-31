using System.Reflection;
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
        var feed = typeof(UpdateService)
            .Assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
            .FirstOrDefault(attribute => attribute.Key == "UpdateFeedUrl")
            ?.Value;

        if (string.IsNullOrWhiteSpace(feed))
        {
            return null;
        }

        var address = GetFeedAddress(feed);
        var publicKey = typeof(UpdateService)
            .Assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
            .FirstOrDefault(attribute => attribute.Key == "LanFeedPublicKey")
            ?.Value;
        bool signedLan = address.Scheme == Uri.UriSchemeHttp && !string.IsNullOrEmpty(publicKey);
        var manager = signedLan
            ? new UpdateManager(source: new SignedLanSource(address, publicKey!))
            : new UpdateManager(urlOrPath: address.AbsoluteUri);

        return manager.IsInstalled
            ? new UpdateService(manager, signedLan || address.Scheme == Uri.UriSchemeHttps)
            : null;
    }

    internal static Uri GetFeedAddress(string feed)
    {
        bool parsed = Uri.TryCreate(
            uriString: feed,
            uriKind: UriKind.Absolute,
            result: out var address
        );

        if (
            !parsed
            || address == null
            || (address.Scheme != Uri.UriSchemeHttps && address.Scheme != Uri.UriSchemeHttp)
            || address.UserInfo.Length != 0
            || address.Query.Length != 0
            || address.Fragment.Length != 0
        )
        {
            throw new ArgumentException(
                "Use a web folder URL without credentials, query or fragment.",
                nameof(feed)
            );
        }

        string path = address.AbsoluteUri.TrimEnd('/');
        int share = path.LastIndexOf("/s/", StringComparison.Ordinal);

        if (
            share >= 0
            && !address.AbsolutePath.Contains("/public.php/dav/files/", StringComparison.Ordinal)
        )
        {
            string token = path[(share + 3)..];

            if (token.Contains('/'))
            {
                throw new ArgumentException(
                    "Use the share root for the release folder.",
                    nameof(feed)
                );
            }

            string root = path[..share];

            if (root.EndsWith("/index.php", StringComparison.OrdinalIgnoreCase))
            {
                root = root[..^"/index.php".Length];
            }

            path = $"{root}/public.php/dav/files/{token}";
        }

        return new Uri(path + "/");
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
