using System.Reflection;
using Velopack.Sources;

namespace IconConverter.Updates;

internal static class UpdateSourceFactory
{
    public static IUpdateSource? Create(out bool canDownload)
    {
        canDownload = false;
        var feed = ReadMetadata("UpdateFeedUrl");

        if (string.IsNullOrWhiteSpace(feed))
        {
            return null;
        }

        var provider = ReadMetadata("UpdateProvider") ?? "Nextcloud";
        var address = GetFeedAddress(feed, provider);
        var key = ReadMetadata("LanFeedPublicKey");
        bool https = address.Scheme == Uri.UriSchemeHttps;

        if (provider == "Nextcloud" && !https && !string.IsNullOrEmpty(key))
        {
            canDownload = true;
            return new SignedLanSource(address, key);
        }

        canDownload = https;
        return provider switch
        {
            "Nextcloud" => new SimpleWebSource(address),
            "Https" when https => new SimpleWebSource(address),
            "GitHub" when https => CreateGitHubSource(address),
            _ => throw new InvalidOperationException("Invalid update provider or feed URL."),
        };
    }

    private static GithubSource CreateGitHubSource(Uri address)
    {
        if (!address.IsDefaultPort || address.Host != "github.com" || address.Segments.Length != 3)
        {
            throw new ArgumentException("Use a public GitHub repository URL.", nameof(address));
        }

        string repository = address.AbsoluteUri.TrimEnd('/');
        return new GithubSource(repository, accessToken: null, prerelease: false);
    }

    private static string? ReadMetadata(string key)
    {
        return typeof(UpdateSourceFactory)
            .Assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
            .FirstOrDefault(attribute => attribute.Key == key)
            ?.Value;
    }

    private static Uri GetFeedAddress(string feed, string provider)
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
            provider == "Nextcloud"
            && share >= 0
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
}
