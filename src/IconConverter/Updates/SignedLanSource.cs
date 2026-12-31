using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Velopack;
using Velopack.Logging;
using Velopack.Sources;

namespace IconConverter.Updates;

internal sealed class SignedLanSource : SimpleWebSource
{
    private static readonly HttpClient Client = new(
        new HttpClientHandler { AllowAutoRedirect = false, UseProxy = false }
    )
    {
        Timeout = TimeSpan.FromSeconds(15),
        MaxResponseContentBufferSize = 1024 * 1024,
    };

    private readonly Uri _manifest;
    private readonly byte[] _publicKey;

    public SignedLanSource(Uri address, string publicKey)
        : base(baseUri: address)
    {
        var host = IPAddress.Parse(address.Host);
        bool privateNetwork =
            IPNetwork.Parse("192.168.0.0/16").Contains(host)
            || IPNetwork.Parse("10.0.0.0/8").Contains(host)
            || IPNetwork.Parse("172.16.0.0/12").Contains(host);

        if (!privateNetwork)
        {
            throw new ArgumentException(
                "LAN updates require a private IPv4 address.",
                nameof(address)
            );
        }

        _manifest = new Uri(address, "releases.win.json");
        _publicKey = Convert.FromBase64String(publicKey);
    }

    public override async Task<VelopackAssetFeed> GetReleaseFeed(
        IVelopackLogger logger,
        string? appId,
        string? channel,
        Guid? stagingId,
        VelopackAsset? latestLocalRelease
    )
    {
        byte[] manifest = await Client
            .GetByteArrayAsync(_manifest)
            .ConfigureAwait(continueOnCapturedContext: false);
        using var document = JsonDocument.Parse(manifest);
        return VerifyFeed(document.RootElement);
    }

    private VelopackAssetFeed VerifyFeed(JsonElement document)
    {
        if (
            !document.TryGetProperty("Signature", out var signature)
            || !signature.TryGetBytesFromBase64(out var bytes)
        )
        {
            throw new CryptographicException("Missing release signature.");
        }

        // Only pass the authenticated asset list to Velopack.
        string assets = document.GetProperty("Assets").GetRawText();
        using var verifier = ECDsa.Create();
        verifier.ImportSubjectPublicKeyInfo(_publicKey, out _);
        bool valid = verifier.VerifyData(
            data: Encoding.UTF8.GetBytes(assets),
            signature: bytes,
            hashAlgorithm: HashAlgorithmName.SHA256
        );

        if (!valid)
        {
            throw new CryptographicException("Invalid release signature.");
        }

        return VelopackAssetFeed.FromJson("{\"Assets\":" + assets + "}");
    }
}
