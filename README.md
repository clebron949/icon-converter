# Icon Converter

Icon Converter turns an SVG, PNG or JPEG into one multi-resolution Windows icon. You can check how it looks at each size before assigning it to a Visual Studio project.

## Install on Windows x64

Run `IconConverter-win-Setup.exe` for a per-user installation. For portable use, extract the entire `IconConverter-win-Portable.zip` into a writable folder and run **Icon Converter.exe** at its root. Keep the launcher, updater and `current` directory together. Both packages include the .NET desktop runtime. Obtain the initial installer or ZIP from a trusted source.

## Create a project icon

1. Choose **Open** (Ctrl+O), drop one file onto the window, or **Paste** (Ctrl+V) an image, a copied file or SVG markup.
2. Start with **Standard**. Use **High DPI** for extra intermediate sizes or **Complete** for every available size. Checking individual sizes switches to **Custom**.
3. Choose **Fit** to keep the entire image, **Fill** to crop it to a square, **Stretch** to change its proportions, or **Original** to start at native size. Adjust padding, corners, zoom and position. Select a color to replace the transparent background. **Reset** restores the appearance defaults.
4. Click a preview to inspect it at 1:1 or enlarged. Check the smallest sizes for legibility. If the app warns about enlargement, try an SVG or a larger source image.
5. Choose **Save icon** (Ctrl+S), select a destination ending in `.ico`, and look for the check mark beside **Saved**.

| Preset | Square sizes in pixels |
| --- | --- |
| Standard | 16, 24, 32, 48, 64, 128, 256 |
| High DPI | 16, 20, 24, 32, 40, 48, 64, 96, 128, 256 |
| Complete | 16, 20, 24, 32, 40, 48, 64, 72, 80, 96, 128, 256 |

### Use the ICO in Visual Studio

Save the file as `Resources\App.ico` under the executable project. In the project file, add the following property inside an existing `PropertyGroup`, replacing any previous application icon setting.

```xml
<ApplicationIcon>Resources\App.ico</ApplicationIcon>
```

Rebuild the project and inspect the resulting EXE. The executable icon and a WinForms window icon are separate settings. To change the window too, set the form's **Icon** property in the Designer.

## Settings and updates

Open the gear button or press Ctrl+, to change the theme, see the version, or choose **Check for updates on startup**. Packaged releases check by default. Use **Check for updates** for a manual check. A check alone never installs an update.

Save your work before selecting **Update now**. HTTPS and signed LAN builds download the package and offer three choices.

| Choice | Result |
| --- | --- |
| Yes | Close the app, install the update and restart. |
| No | Keep working and install when the app exits, without restarting. |
| Cancel | Defer installation. Select **Update now** again when ready. |

## Troubleshooting

| Symptom | What to check |
| --- | --- |
| Image fails to open | Use a complete PNG or JPEG up to 64 megapixels. For SVG, supply positive dimensions or a valid viewBox and remove any document type declaration. |
| Save is unavailable | Select at least one size and wait for previews. If rendering fails, reset appearance or reopen the image. |
| Settings cannot be read | Close the app and back up `%LOCALAPPDATA%\IconConverter\settings.json`. Rename it to start with defaults. The app preserves an unreadable file and skips saving preferences that session. |
| Updates are unavailable | Use a packaged release. Check access to the Nextcloud folder from the same network. Check-only HTTP builds can announce updates but cannot install them. |
| Signature verification fails | Keep the installed version. Verify the publishing account and key, then restore the original signed manifest without reformatting it. |

Use **Settings → Open logs folder** for diagnostics. Both installed and portable copies use `%LOCALAPPDATA%\IconConverter` for preferences and its `Logs` subfolder for rolling logs. Preferences include recent input and output folders, window placement, appearance and size selections.

## Build and release

Use PowerShell on Windows x64 with the .NET 11 SDK. Open `src/IconConverter.slnx` for development. Ordinary development builds have no update feed.

The WinForms project owns the UI, settings, file operations and updater. It calls `IconConverter.Core` for decoding, rendering and ICO encoding. `IconConverter.Tests` exercises Core with NUnit. From the repository root, run the following checks before packaging.

```powershell
dotnet tool restore
dotnet build src -c Release
dotnet test src -c Release --no-build
dotnet run --project src/IconConverter -c Release --no-build
```

Set the stable three-part version in `src/IconConverter/IconConverter.csproj`. Run the following from the project root, substituting your Nextcloud public folder link.

```powershell
.\scripts\Publish-Release.ps1 -ShareUrl 'https://cloud.example.com/s/SHARE_TOKEN'
```

The script restores local tools, checks formatting, builds, tests, publishes self-contained Windows x64 binaries and runs Velopack. It checks the full package hash and writes files under `Releases/<provider>/<version>/`. Use a fresh version for each published release. The feed URL is visible in distributed builds. Use a dedicated read-only folder with no password or credentials.

### Choose a distribution

Each build checks one source. Nextcloud is the default and accepts the existing `-ShareUrl` option. To build for a public GitHub repository or an HTTPS folder, use one of these commands.

```powershell
.\scripts\Publish-Release.ps1 -Provider GitHub -FeedUrl https://github.com/clebron949/icon-converter
.\scripts\Publish-Release.ps1 -Provider Https -FeedUrl https://downloads.example.com/icons/
```

For HTTPS hosting, copy the full package, installer and ZIP into the feed folder, then replace `releases.win.json` last. Keep each provider's files separate. Existing Nextcloud installations continue checking Nextcloud. To switch providers, install the destination build manually. The builds share an application ID and are intended as alternatives on a given machine.

### Publish a public GitHub release

Use PowerShell 7 with Git, the .NET 11 SDK and an authenticated GitHub CLI (`gh auth login`). Commit the changes you want to ship on `main` and start with a clean working tree. Leave the project version unchanged. Preview the next tag, then choose **one** release command.

```powershell
.\scripts\New-Release.ps1 -Bump Patch -WhatIf

# Choose one of these alternatives
.\scripts\New-Release.ps1 -Bump Patch
.\scripts\New-Release.ps1 -Bump Minor
.\scripts\New-Release.ps1 -Bump Major
.\scripts\New-Release.ps1 -Version 1.2.0
```

From 1.1.1, these increments produce 1.1.2, 1.2.0 and 2.0.0 respectively. Enter an explicit version without the `v` prefix. `-WhatIf` only previews the version and destination. A real run checks the branch, working tree and tags, updates the project version, checks formatting, builds and runs tests. It commits only the version change, pushes all pending commits on `main`, pushes an annotated tag, then monitors GitHub Actions and prints the release URL.

If local validation fails, the script restores the version unless the project file changed during the run. After a successful commit, a push or workflow failure leaves the commit and any created tag intact. Check Git and Actions before retrying. Avoid bumping the version a second time for the same release.

#### Manual publishing and recovery

Push a stable tag such as `v1.1.0` on a commit containing the release workflow and matching project version. GitHub Actions runs the release script on Windows and publishes the installer, portable ZIP, full package and manifest to that tag's release. The workflow needs permission to write repository contents. Only the publishing step receives the GitHub token. The desktop app reads public releases anonymously.

The workflow runs on new `v*` tag pushes and accepts only stable versions such as `v1.1.0`. If a push creates no run, open **Actions → Publish Windows release → Run workflow**, select `main` and enter the existing tag. The workflow builds the tagged source. It does not move the tag or overwrite an existing release.

Verify the four assets on the release page and check for updates from an earlier GitHub build. Publish Nextcloud and HTTPS distributions separately.

### Signed LAN updates

For an HTTP share on a private IPv4 address, use PowerShell 7 on Windows and choose one mode. `-AllowHttpChecks` only enables notifications. To enable user-approved downloads and installation, sign the feed on every release.

```powershell
.\scripts\Publish-Release.ps1 -ShareUrl 'http://192.168.1.103:7080/s/SHARE_TOKEN' -SignedLanUpdates
```

The first signed build creates a persistent Windows user key named `GotYourSoftware.IconConverter.LanFeed.v1`. Build subsequent releases under the same account on the same machine. Only the public key is embedded in the application. Losing or replacing the key requires a trusted manual installation to establish the new key.

Install the first signed-feed build from your trusted local release folder. Older check-only versions cannot install it automatically. HTTP leaves traffic visible and allows replay of older signed feeds. The app verifies the signed asset list before accepting updates and Velopack verifies the package checksum. The installer and portable ZIP have no Windows code signature. Prefer HTTPS when available.

## Manual Nextcloud upload

1. Upload the full `.nupkg`, setup EXE and portable ZIP directly into the shared folder, keeping their filenames. Leave older versioned packages in place.
2. Upload or replace `releases.win.json` **last**. The modern Nextcloud public WebDAV endpoint must serve this file and the package at `/public.php/dav/files/SHARE_TOKEN/`.
3. For signed LAN updates, preserve the exact contents of the generated manifest. Check from the previous release to verify the update is offered.

## Release verification

- On a clean Windows x64 VM without the .NET desktop runtime or SDK, try the installer and portable ZIP separately. Confirm each launches without a runtime installation prompt and shows the expected version.
- Open an SVG, PNG and JPEG. Check the smallest and largest previews, export an ICO, then rebuild a sample Windows project with that icon. Inspect the EXE icon.
- Change the theme and size preset, close and reopen the app, and confirm the preferences survived. Disconnect the network and verify conversion still works.
- From the previous packaged version, check for updates, confirm the banner and badge, then update and restart. Verify the new version, retained preferences and a subsequent **You have the latest version** result. Repeat with **No** to verify installation on exit.

## C# agent configuration

- GitHub Copilot: `.github/copilot-instructions.md` and `.github/instructions/*.instructions.md`.
- Codex: `AGENTS.md` and `.agents/skills/<name>/SKILL.md`.
- Skill discovery and targeted instructions depend on the agent version and settings. These files do not install an agent or enforce compiler rules.

Start a fresh agent session and ask which instructions it received. Check Copilot references when available. Ask Codex to use `$csharp-clean-code` or `$csharp-code-review` if supported. If automatic skill discovery is unavailable, explicitly ask the agent to read the corresponding SKILL.md.

Apply WinForms guidance to the desktop project. Keep the Core library independent of the user interface.
