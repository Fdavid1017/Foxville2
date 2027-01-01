using System.Globalization;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using Velopack;
using Velopack.Locators;
using Velopack.Logging;
using Velopack.Sources;

namespace Foxville.Launcher;

internal sealed class ReleaseManager() : UpdateManager(CreateSource())
{
#if FOXVILLE_LOCAL_TEST
    private const string PackageId = "Foxville.LocalTest";
    private static readonly string FeedDirectory = Environment.GetEnvironmentVariable("FOXVILLE_TEST_FEED")
        ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "FoxvilleReleaseTestFeed");

    private static IUpdateSource CreateSource() => new LocalTestSource(new DirectoryInfo(FeedDirectory));

    private sealed class LocalTestSource(DirectoryInfo directory) : SimpleFileSource(directory)
    {
        public override async Task DownloadReleaseEntry(IVelopackLogger logger, VelopackAsset asset,
            string destination, Action<int> progress, CancellationToken token = default)
        {
            await using var input = File.OpenRead(Path.Combine(BaseDirectory.FullName, asset.FileName));
            await using var output = File.Create(destination);
            byte[] buffer = new byte[128 * 1024];
            int count;
            while ((count = await input.ReadAsync(buffer, token).ConfigureAwait(false)) > 0)
            {
                await output.WriteAsync(buffer.AsMemory(0, count), token).ConfigureAwait(false);
                progress((int)(input.Position * 100 / input.Length));
            }
        }
    }
#else
    private const string PackageId = "Foxville";
    private static readonly string Repository = typeof(ReleaseManager).Assembly
        .GetCustomAttributes<AssemblyMetadataAttribute>().Single(entry => entry.Key == "UpdateRepository").Value!;
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(15) };

    private static IUpdateSource CreateSource() => new GithubSource(Repository, accessToken: null, prerelease: false);
#endif

    internal async Task PrepareAsync(UpdateInfo update, IProgress<int> progress, CancellationToken token)
    {
        VelopackAsset asset = update.TargetFullRelease;
        await VerifySignatureAsync(asset, token).ConfigureAwait(false);

        string path = Path.Combine(Locator.PackagesDir!, asset.FileName);
        if (File.Exists(path))
        {
            if (await HasExpectedHashAsync(path, asset, token).ConfigureAwait(false))
                return;

            File.Delete(path);
            throw new InvalidDataException("The cached Foxville update package failed its integrity check.");
        }

        // Full packages let Velopack check the signed feed hash before replacing Update.exe.
        await DownloadUpdatesAsync(new UpdateInfo(asset, false), progress.Report, token).ConfigureAwait(false);
    }

    private static async Task VerifySignatureAsync(VelopackAsset asset, CancellationToken token)
    {
        string version = asset.Version.ToString();
        string expectedName = $"{PackageId}-{version}-full.nupkg";
        if (asset.PackageId != PackageId || asset.Type != VelopackAssetType.Full || asset.FileName != expectedName
            || !Version.TryParse(version, out Version? parsed) || parsed.Build < 0 || parsed.Revision >= 0
            || asset.Size <= 0 || asset.SHA256 is not { Length: 64 } || !asset.SHA256.All(Uri.IsHexDigit))
            throw new InvalidDataException("Invalid Foxville update metadata.");

        using Stream publicKey = typeof(ReleaseManager).Assembly.GetManifestResourceStream("Foxville.PublisherKey.pem")
            ?? throw new InvalidOperationException("The Foxville publisher key is missing.");
        using var keyReader = new StreamReader(publicKey);
        using var key = RSA.Create();
        key.ImportFromPem(keyReader.ReadToEnd());

#if FOXVILLE_LOCAL_TEST
        await using Stream signature = File.OpenRead(Path.Combine(FeedDirectory, expectedName + ".sig"));
#else
        string signatureUrl = $"{Repository}/releases/download/v{version}/{expectedName}.sig";
        await using Stream signature = await Http.GetStreamAsync(signatureUrl, token).ConfigureAwait(false);
#endif
        byte[] bytes = new byte[key.KeySize / 8];
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(token);
        timeout.CancelAfter(TimeSpan.FromSeconds(15));
        await signature.ReadExactlyAsync(bytes, timeout.Token).ConfigureAwait(false);
        if (await signature.ReadAsync(new byte[1], timeout.Token).ConfigureAwait(false) != 0)
            throw new InvalidDataException("Invalid Foxville signature length.");

        string message = string.Create(CultureInfo.InvariantCulture,
            $"Foxville release signature v1\n{PackageId}\n{version}\n{expectedName}\n{asset.Size}\n{asset.SHA256.ToUpperInvariant()}\n");
        if (!key.VerifyData(Encoding.UTF8.GetBytes(message), bytes, HashAlgorithmName.SHA256, RSASignaturePadding.Pss))
            throw new InvalidDataException("The Foxville update signature is invalid.");
    }

    private static async Task<bool> HasExpectedHashAsync(string path, VelopackAsset asset, CancellationToken token)
    {
        await using var package = File.OpenRead(path);
        if (package.Length != asset.Size)
            return false;

        byte[] hash = await SHA256.HashDataAsync(package, token).ConfigureAwait(false);
        return Convert.ToHexString(hash).Equals(asset.SHA256, StringComparison.OrdinalIgnoreCase);
    }
}
