# Select one update source per distribution.
[CmdletBinding()]
param(
    [Parameter(Mandatory)]
    [Alias('ShareUrl')]
    [uri] $FeedUrl,
    [ValidateSet('Nextcloud', 'GitHub', 'Https')]
    [string] $Provider = 'Nextcloud',
    [switch] $AllowHttpChecks,
    [switch] $SignedLanUpdates
)

$ErrorActionPreference = 'Stop'
$Provider = @{'nextcloud'='Nextcloud'; 'github'='GitHub'; 'https'='Https'}[$Provider]
if (-not $FeedUrl.IsAbsoluteUri -or !$FeedUrl.Host -or $FeedUrl.UserInfo -or $FeedUrl.Query -or $FeedUrl.Fragment) {
    throw 'Use an absolute feed URL without credentials, query or fragment.'
}
if ($Provider -ne 'Nextcloud' -and ($FeedUrl.Scheme -ne 'https' -or $AllowHttpChecks -or $SignedLanUpdates)) {
    throw 'GitHub and generic web feeds require HTTPS without LAN switches.'
}
if ($Provider -eq 'GitHub' -and $FeedUrl.AbsoluteUri -notmatch '^https://github\.com/[\w-]+/[\w.-]+/?$') {
    throw 'Use https://github.com/OWNER/REPOSITORY for a public repository.'
}
if ($Provider -eq 'Nextcloud' -and $FeedUrl.AbsolutePath -notmatch '/(s|public\.php/dav/files)/[a-zA-Z0-9_-]+/?$') {
    throw 'Supply a public Nextcloud folder share URL without credentials or query parameters.'
}
$publicKey = ''
$keyName = 'GotYourSoftware.IconConverter.LanFeed.v1'
if ($SignedLanUpdates) {
    if ($AllowHttpChecks -or $FeedUrl.Scheme -ne 'http' -or
        $FeedUrl.HostNameType -ne 'IPv4' -or $FeedUrl.Host -notmatch '^(10\.|192\.168\.|172\.(1[6-9]|2[0-9]|3[01])\.)') {
        throw 'Use -SignedLanUpdates alone with an HTTP share on a private IPv4 address.'
    }
    if ($PSVersionTable.PSVersion.Major -lt 7) { throw 'Signed LAN releases require PowerShell 7 on Windows.' }
    if (-not [Security.Cryptography.CngKey]::Exists($keyName)) {
        $created = [Security.Cryptography.CngKey]::Create([Security.Cryptography.CngAlgorithm]::ECDsaP256, $keyName)
        $created.Dispose()
        Write-Host "Created Windows user signing key $keyName. Keep using this account and machine for updates."
    }
    $key = [Security.Cryptography.CngKey]::Open($keyName)
    $signer = [Security.Cryptography.ECDsaCng]::new($key)
    $key.Dispose()
    $publicKey = [Convert]::ToBase64String($signer.ExportSubjectPublicKeyInfo())
} elseif ($FeedUrl.Scheme -ne 'https') {
    if ($FeedUrl.Scheme -ne 'http' -or -not $AllowHttpChecks) {
        throw 'Use HTTPS or specify -AllowHttpChecks for a check-only HTTP build.'
    }
    Write-Warning 'HTTP test build. In-app downloads and installation are disabled.'
}

function Invoke-ReleaseDotNet {
    & dotnet @args
    if ($LASTEXITCODE -ne 0) { throw "dotnet $($args[0]) failed with exit code $LASTEXITCODE." }
}

Push-Location (Split-Path -Parent $PSScriptRoot)
try {
    $project = 'src/IconConverter/IconConverter.csproj'
    $version = (Invoke-ReleaseDotNet msbuild $project '-getProperty:Version' | Select-Object -Last 1).Trim()
    if ($version -notmatch '^\d+\.\d+\.\d+$') { throw 'Use a major.minor.patch project version.' }
    $runtime = 'win-x64'
    $output = Join-Path $PWD "Releases/$Provider/$version"
    $publish = Join-Path $PWD "src/IconConverter/bin/pack/$([guid]::NewGuid())"
    if (Test-Path -LiteralPath $output) { throw "Already exists: $output. Use a new version or archive the previous output." }

    Invoke-ReleaseDotNet tool restore
    $sources = (Get-ChildItem src -Recurse -File -Filter *.cs | Where-Object FullName -NotMatch '[\\/](bin|obj)[\\/]|\.Designer\.cs$').FullName
    Invoke-ReleaseDotNet csharpier check @sources
    Invoke-ReleaseDotNet build src -c Release
    Invoke-ReleaseDotNet test src -c Release --no-build
    Invoke-ReleaseDotNet publish $project -c Release -r $runtime --self-contained true -o $publish "-p:UpdateProvider=$Provider" "-p:UpdateFeedUrl=$($FeedUrl.AbsoluteUri)" "-p:LanFeedPublicKey=$publicKey"
    Invoke-ReleaseDotNet vpk pack --runtime $runtime --packId IconConverter --packVersion $version --packDir $publish --mainExe IconConverter.exe --packTitle 'Icon Converter' --packAuthors 'Got Your Software LLC' --icon src/IconConverter/Resources/IconConverter.ico --outputDir $output
    $feed = Get-Content -LiteralPath (Join-Path $output 'releases.win.json') -Raw | ConvertFrom-Json
    $package = $feed.Assets | Where-Object { $_.Type -eq 'Full' -and $_.Version -eq $version }
    if (-not $package) { throw 'Missing full package in the release feed.' }
    $hash = Get-FileHash -LiteralPath (Join-Path $output $package.FileName) -Algorithm SHA256
    if ($hash.Hash -ne $package.SHA256) { throw 'Release package checksum mismatch.' }
    if ($SignedLanUpdates) {
        $manifest = Join-Path $output 'releases.win.json'
        $document = [System.Text.Json.JsonDocument]::Parse([IO.File]::ReadAllText($manifest), [System.Text.Json.JsonDocumentOptions]::new())
        try {
            $assets = $document.RootElement.GetProperty('Assets').GetRawText()
            $signature = $signer.SignData([Text.Encoding]::UTF8.GetBytes($assets), [Security.Cryptography.HashAlgorithmName]::SHA256)
            $signed = '{"Assets":' + $assets + ',"Signature":"' + [Convert]::ToBase64String($signature) + '"}'
            [IO.File]::WriteAllText($manifest, $signed)
        }
        finally {
            $document.Dispose()
        }
    }
    Write-Host "Release files: $output"
    Write-Host "Upload $($package.FileName), the setup EXE and portable ZIP first. Upload releases.win.json last."
}
finally {
    if ($SignedLanUpdates) { $signer.Dispose() }
    Pop-Location
}
