# Foxville Windows-kiadások

A Windows x64 telepítő a Start menü és az asztal Foxville parancsikonjáról indítható. Az indító frissítést keres, megjeleníti a letöltés folyamatát, majd elindítja a játékot. A **Skip and play** gomb, a sikertelen frissítés és a négy másodperces ellenőrzési időkorlát esetén a telepített verzió indul el. Az indító a játék futásáig foglalja az indítási zárat.

## Export és csomagolás

Futtasd PowerShell 7-ben a projekt gyökeréből. Szükséges a .NET 10 SDK és a projektben rögzített Unity-verzió. A játékos gépén az indító a csomagolt .NET-futtatókörnyezetet használja.

```powershell
dotnet tool install vpk --version 1.2.161 --tool-path ./Builds/Windows/.tools

$unity = 'C:/Program Files/Unity/Hub/Editor/6000.2.12f1/Editor/Unity.exe'
& $unity -batchmode -quit -projectPath "$PWD" -buildTarget Win64 `
    -executeMethod FoxvilleWindowsBuild.BuildFromCommandLine -foxvilleVersion 1.0.0 `
    -logFile "$PWD/Logs/windows-1.0.0.log"
```

Batch exporthoz zárd be a projektet a Unity Editorban, vagy használj külön munkapéldányt. A build az engedélyezett jeleneteket és az eredeti cég- és terméknevet használja. Az export helye `Builds/Windows/<verzió>`. A csomagoló az export során írt verzióbélyeget egyezteti a kapott verzióval.

A kiadói RSA-kulcsot egyszer hozd létre. A privát kulcsot hozzáférés-védett helyen, a repón kívül őrizd. Minden későbbi éles csomaghoz ugyanazt a kulcsot használd.

```powershell
$releaseKey = 'C:/path/to/secure/location/foxville-release-key.pem'
if (Test-Path -LiteralPath $releaseKey) { throw 'A signing key already exists.' }
$rsa = [System.Security.Cryptography.RSA]::Create(3072)
try { [IO.File]::WriteAllText($releaseKey, $rsa.ExportPkcs8PrivateKeyPem()) }
finally { $rsa.Dispose() }

./WindowsRelease/Pack.ps1 -Version 1.0.0 -SigningKeyPath $releaseKey
```

A `Builds/Windows/Releases/1.0.0` mappából töltsd fel ugyanabba a GitHub Release-be a `*-Setup.exe`, `releases.win.json`, `*-full.nupkg` és `*-full.nupkg.sig` fájlokat. A tag legyen `v1.0.0`, a release típusa normál GitHub-kiadás. Az anonim letöltéshez nyilvánosan elérhető GitHub-repó kell. A csomag alapértelmezett forrása a `Fdavid1017/Foxville2` Releases oldala. A feltöltést a fejlesztői GitHub-fiókból végezd. [Velopack frissítési források](https://docs.velopack.io/integrating/update-sources)

Hibás kiadás esetén új, magasabb verziószámmal készíts javítást. Ellenőrizd, hogy a hibás és a korábbi kiadás mentéseit is betölti.

## Helyi elfogadási próba

Exportáld mindkét Unity-verziót, majd csomagold őket külön tesztkulccsal egy Windows-gépen.

```powershell
$testKey = "$PWD/Builds/Windows/.local-test-key.pem"
if (!(Test-Path -LiteralPath $testKey)) {
    $rsa = [System.Security.Cryptography.RSA]::Create(3072)
    try { [IO.File]::WriteAllText($testKey, $rsa.ExportPkcs8PrivateKeyPem()) }
    finally { $rsa.Dispose() }
}
./WindowsRelease/Pack.ps1 -Version 1.0.0 -SigningKeyPath $testKey -LocalTest
./WindowsRelease/Pack.ps1 -Version 1.0.1 -SigningKeyPath $testKey -LocalTest
```

1. Tiszta Windows tesztgépen indítsd az 1.0.0 telepítőjét a `Builds/Windows/TestReleases/1.0.0` mappából. Készíts felismerhető mentést.
2. Futó játék mellett másold az 1.0.1 mappából a `releases.win.json`, `*-full.nupkg` és `*-full.nupkg.sig` fájlokat a tesztgép `%LocalAppData%\FoxvilleReleaseTestFeed` mappájába. Próbáld újra a parancsikont, ellenőrizd, hogy a játék tovább fut, és az alkalmazás verziója marad 1.0.0.
3. Zárd be a játékot. Nevezd át ideiglenesen a feed mappáját, majd ellenőrizd, hogy a parancsikonról az 1.0.0 indul. Állítsd helyre a mappát.
4. Próbáld a kihagyást és külön a sérült csomagot egy frissítési kísérletnél. Sérült csomaghoz cseréld a tesztfeed `*.nupkg` fájlját hibás tartalomra, az index és az aláírás maradjon meg. Mindkét esetben az 1.0.0 induljon el.
5. Helyezd vissza az eredeti csomagot. A parancsikonról az 1.0.1 induljon, és töltse be az előző mentést. Az indító- és telepítőnapló helyét a Velopack dokumentáció tartalmazza. [Velopack naplók](https://docs.velopack.io/troubleshooting/debugging)

A helyi csomagazonosító `Foxville.LocalTest`. A két helyi kiadás ugyanazt a mentési útvonalat használja, mint az éles játék, ezért végezd a próbát elkülönített Windows-környezetben. A tesztfeed helyét a helyi változatban a `FOXVILLE_TEST_FEED` környezeti változóval is megadhatod.

## Letöltés hitelesítése

Az indítóba a kiadói publikus kulcs kerül. A csomagoló azonosítót, verziót, fájlnevet, méretet és SHA-256-összeget köt a csomaghoz RSA-PSS/SHA-256 aláírással. Az indító ellenőrzi az aláírást, majd a letöltött vagy gyorsítótárazott teljes csomag egyezését a hitelesített metaadatokkal. Hiányzó vagy hibás aláírásnál a telepített verzió indul. [Microsoft RSA aláírás-ellenőrzés](https://learn.microsoft.com/en-us/dotnet/api/system.security.cryptography.rsa.verifydata) · [Velopack csomagellenőrzés](https://github.com/velopack/velopack/blob/1.2.161/src/lib-csharp/UpdateManager.cs#L428-L455)

A Windows-telepítő és az EXE Authenticode-aláírás nélkül kerül kiadásra. A Windows SmartScreen figyelmeztethet az első futtatáskor. A csomag saját aláírása az első, megbízható forrásból letöltött telepítőbe ágyazott publikus kulcstól kezdve hitelesíti a frissítéseket. [Velopack kódaláírás](https://docs.velopack.io/packaging/signing)
