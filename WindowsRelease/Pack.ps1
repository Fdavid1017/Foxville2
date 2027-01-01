#requires -Version 7.0
[CmdletBinding()]
param(
    [Parameter(Mandatory)]
    [ValidatePattern('\A(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)\z')]
    [string] $Version,

    [Parameter(Mandatory)]
    [string] $SigningKeyPath,

    [switch] $LocalTest,

    [switch] $NoRestore,

    [ValidatePattern('\Ahttps://github\.com/[A-Za-z0-9_-]+/[A-Za-z0-9_.-]+\z')]
    [string] $UpdateRepository = 'https://github.com/Fdavid1017/Foxville2'
)

$ErrorActionPreference = 'Stop'
$windowsBuilds = Join-Path (Split-Path $PSScriptRoot -Parent) 'Builds/Windows'
$export = Join-Path $windowsBuilds $Version
$buildStamp = Join-Path $export 'foxville-build-version.txt'
if ((!(Test-Path -LiteralPath $buildStamp -PathType Leaf)) -or (Get-Content -LiteralPath $buildStamp -Raw).Trim() -cne $Version) {
    throw "Create the Unity Windows export for version $Version first."
}
foreach ($required in 'Foxville.exe', 'Foxville_Data', 'UnityPlayer.dll') {
    if (!(Test-Path -LiteralPath (Join-Path $export $required))) {
        throw "The Unity export is missing $required."
    }
}

$packageId = if ($LocalTest) { 'Foxville.LocalTest' } else { 'Foxville' }
$title = if ($LocalTest) { 'Foxville Release Test' } else { 'Foxville' }
$releaseFolder = if ($LocalTest) { 'TestReleases' } else { 'Releases' }
$releaseParent = Join-Path $windowsBuilds $releaseFolder
$release = Join-Path $releaseParent $Version
if (Test-Path -LiteralPath $release) {
    throw "A package for this version already exists in $release."
}

$vpk = Join-Path $windowsBuilds '.tools/vpk.exe'
if (!(Test-Path -LiteralPath $vpk -PathType Leaf)) {
    throw 'Install vpk 1.2.161 into Builds/Windows/.tools as documented in WindowsRelease/README.md.'
}
$cliHelp = & $vpk --help
if ($LASTEXITCODE -ne 0 -or -not ($cliHelp -match 'Velopack CLI 1\.2\.161,')) {
    throw 'Expected vpk 1.2.161.'
}

$stage = Join-Path $windowsBuilds ('.pack-' + [Guid]::NewGuid().ToString('N'))
$payload = Join-Path $stage 'payload'
$packageOutput = Join-Path $stage 'release'
$publicKey = Join-Path $stage 'publisher.pem'
$key = [System.Security.Cryptography.RSA]::Create()
try {
    $key.ImportFromPem([IO.File]::ReadAllText((Resolve-Path -LiteralPath $SigningKeyPath).Path))
    if ($key.KeySize -lt 3072) {
        throw 'Use an RSA signing key of at least 3072 bits.'
    }
    $sha256 = [System.Security.Cryptography.HashAlgorithmName]::SHA256
    $pss = [System.Security.Cryptography.RSASignaturePadding]::Pss
    $null = $key.SignData([byte[]]@(1), $sha256, $pss)

    $null = New-Item -ItemType Directory -Path $payload, $packageOutput
    [IO.File]::WriteAllText($publicKey, $key.ExportSubjectPublicKeyInfoPem())
    $isTest = $LocalTest.IsPresent.ToString().ToLowerInvariant()
    $publishArgs = @(
        'publish', (Join-Path $PSScriptRoot 'FoxvilleLauncher.csproj'), '--configuration', 'Release', '--output', $payload,
        "-p:Version=$Version", "-p:PublisherKeyFile=$publicKey", "-p:FoxvilleLocalTest=$isTest", "-p:UpdateRepository=$UpdateRepository"
    )
    if ($NoRestore) {
        $publishArgs += '--no-restore'
    }
    dotnet @publishArgs
    if ($LASTEXITCODE -ne 0) {
        throw 'The Foxville launcher build failed.'
    }

    Get-ChildItem -LiteralPath $export -Force |
        Where-Object { $_.Name -notlike '*_DoNotShip' } |
        Copy-Item -Destination $payload -Recurse -Force

    & $vpk --skip-updates pack --packId $packageId --packTitle $title --packVersion $Version `
        --packDir $payload --outputDir $packageOutput --mainExe FoxvilleLauncher.exe --runtime win-x64 `
        --channel win --delta None
    if ($LASTEXITCODE -ne 0) {
        throw 'Velopack did not create the release.'
    }

    $packageName = "$packageId-$Version-full.nupkg"
    $package = Get-Item -LiteralPath (Join-Path $packageOutput $packageName)
    $hash = (Get-FileHash -LiteralPath $package.FullName -Algorithm SHA256).Hash
    $size = $package.Length.ToString([Globalization.CultureInfo]::InvariantCulture)
    $index = Get-Content -LiteralPath (Join-Path $packageOutput 'releases.win.json') -Raw | ConvertFrom-Json
    $asset = $index.Assets | Where-Object { $_.FileName -ceq $packageName }
    if (!$asset -or $asset.PackageId -cne $packageId -or $asset.Version -cne $Version -or $asset.SHA256 -cne $hash -or $asset.Size -ne $package.Length) {
        throw 'The Velopack feed does not match the generated package.'
    }
    $message = "Foxville release signature v1`n$packageId`n$Version`n$packageName`n$size`n$hash`n"
    $signature = $key.SignData([Text.Encoding]::UTF8.GetBytes($message), $sha256, $pss)
    [IO.File]::WriteAllBytes((Join-Path $packageOutput "$packageName.sig"), $signature)

    $null = New-Item -ItemType Directory -Path $releaseParent -Force
    Move-Item -LiteralPath $packageOutput -Destination $release
    Write-Output $release
}
finally {
    $key.Dispose()
    if (Test-Path -LiteralPath $stage) {
        $resolvedStage = (Resolve-Path -LiteralPath $stage).Path
        $resolvedBuilds = (Resolve-Path -LiteralPath $windowsBuilds).Path
        if ((Split-Path $resolvedStage -Parent) -eq $resolvedBuilds -and (Split-Path $resolvedStage -Leaf) -like '.pack-*') {
            Remove-Item -LiteralPath $resolvedStage -Recurse -Force
        }
    }
}
