#Requires -Version 7.0
[CmdletBinding(SupportsShouldProcess)]
param(
    [Parameter(Mandatory, ParameterSetName = 'Explicit')]
    [ValidatePattern('\A(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)\z')]
    [string] $Version,

    [Parameter(Mandatory, ParameterSetName = 'Increment')]
    [ValidateSet('Patch', 'Minor', 'Major')]
    [string] $Bump
)

$ErrorActionPreference = 'Stop'

function Invoke-ReleaseCommand {
    # Forward native options such as dotnet's -c without PowerShell parameter binding.
    $command, $arguments = $args
    & $command @arguments
    if ($LASTEXITCODE -ne 0) {
        throw "$command $($args[1]) failed with exit code $LASTEXITCODE."
    }
}

function Watch-ReleaseWorkflow {
    param([string] $Tag, [string] $Commit)

    $deadline = [DateTime]::UtcNow.AddMinutes(2)
    do {
        $fields = 'databaseId,headBranch,url,status,conclusion'
        $json = Invoke-ReleaseCommand gh run list --workflow release.yml --event push --commit $Commit --json $fields
        $run = $json | ConvertFrom-Json | Where-Object headBranch -CEQ $Tag | Select-Object -First 1
        if ($run) {
            Write-Host $run.url
            if ($run.status -ne 'completed') {
                Invoke-ReleaseCommand gh run watch $run.databaseId --exit-status --compact
            } elseif ($run.conclusion -ne 'success') {
                throw "Release workflow ended with $($run.conclusion)."
            }
            return
        }

        Start-Sleep -Seconds 5
    } while ([DateTime]::UtcNow -lt $deadline)

    throw "No push run found for $Tag. Check Actions before manually running release.yml on main with tag $Tag."
}

Push-Location (Split-Path -Parent $PSScriptRoot)
try {
    $project = 'src/IconConverter/IconConverter.csproj'
    $path = (Resolve-Path $project).Path
    $original = [IO.File]::ReadAllText($path)
    $matchesFound = [regex]::Matches($original, '<Version>([0-9]+\.[0-9]+\.[0-9]+)</Version>')
    if ($matchesFound.Count -ne 1) { throw 'Expected one stable project version.' }
    $current = [version]$matchesFound[0].Groups[1].Value

    if ($Bump) {
        $Version = switch ($Bump) {
            'Patch' { "$($current.Major).$($current.Minor).$($current.Build + 1)" }
            'Minor' { "$($current.Major).$($current.Minor + 1).0" }
            'Major' { "$($current.Major + 1).0.0" }
        }
    }

    if ([version]$Version -le $current) { throw "Choose a version newer than $current." }
    $tag = "v$Version"
    $remote = Invoke-ReleaseCommand git remote get-url --push origin
    Write-Host "Icon Converter $current -> $Version ($tag) on $remote"
    if (-not $PSCmdlet.ShouldProcess($remote, "Build, test, commit, push main and publish $tag")) { return }

    if ((Invoke-ReleaseCommand git branch --show-current) -cne 'main') { throw 'Switch to main first.' }
    if (Invoke-ReleaseCommand git status --porcelain) { throw 'Commit or stash local changes first.' }
    if (Invoke-ReleaseCommand git tag --list $tag) { throw "Local tag $tag already exists." }
    Invoke-ReleaseCommand gh auth status --active --hostname github.com
    Invoke-ReleaseCommand git fetch --no-tags origin main
    if ((Invoke-ReleaseCommand git rev-list --count HEAD..FETCH_HEAD) -ne '0') {
        throw 'Integrate the latest origin/main before releasing.'
    }
    if (Invoke-ReleaseCommand git ls-remote --tags origin "refs/tags/$tag") {
        throw "Remote tag $tag already exists."
    }

    $updated = $original.Replace($matchesFound[0].Value, "<Version>$Version</Version>")
    [IO.File]::WriteAllText($path, $updated)
    try {
        Invoke-ReleaseCommand dotnet tool restore
        $sources = (Get-ChildItem src -Recurse -File -Filter *.cs |
            Where-Object FullName -NotMatch '[\\/](bin|obj)[\\/]|\.Designer\.cs$').FullName
        Invoke-ReleaseCommand dotnet csharpier check @sources
        Invoke-ReleaseCommand dotnet build src -c Release
        Invoke-ReleaseCommand dotnet test src -c Release --no-build
        if ([IO.File]::ReadAllText($path) -cne $updated) { throw 'Project changed during validation.' }
        Invoke-ReleaseCommand git commit --only -m "Release $tag" -- $project
    } catch {
        if ([IO.File]::ReadAllText($path) -ceq $updated) {
            [IO.File]::WriteAllText($path, $original)
        }
        throw
    }

    $commit = Invoke-ReleaseCommand git rev-parse HEAD
    Invoke-ReleaseCommand git tag -a $tag -m "Icon Converter $tag" $commit
    Invoke-ReleaseCommand git push origin refs/heads/main
    Invoke-ReleaseCommand git push origin "refs/tags/$tag"
    Write-Host "Pushed $tag at $commit. Monitoring GitHub Actions."
    Watch-ReleaseWorkflow -Tag $tag -Commit $commit
    Invoke-ReleaseCommand gh release view $tag --json url --jq '.url'
} finally {
    Pop-Location
}
