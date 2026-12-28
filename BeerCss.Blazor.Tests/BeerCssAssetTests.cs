namespace BeerCss.Blazor.Tests;

using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text.Json;
using Xunit;

/// <summary>
/// The BeerCSS files in the package must stay byte-for-byte identical to npm beercss@5.0.3.
/// The manifest records the package version, the npm tarball integrity and the SHA-256 of every
/// shipped file, including the MIT notice.
/// </summary>
public sealed class BeerCssAssetTests
{
    private const string ExpectedIntegrity =
        "sha512-d451Q/em0v+QJdymVPs9RP7tKwJbZiyv8TfvSeNT4ikbz65DJZu/rCwQllA5BHdQyn3g0yMW+QPQSQa2JYAz2A==";

    [Fact]
    public void ManifestPinsTheBeerCssVersion()
    {
        using var manifest = JsonDocument.Parse(File.ReadAllText(ManifestPath));
        var root = manifest.RootElement;

        Assert.Equal("beercss", root.GetProperty("package").GetString());
        Assert.Equal("5.0.3", root.GetProperty("version").GetString());
        Assert.Equal(ExpectedIntegrity, root.GetProperty("tarballIntegrity").GetString());
    }

    [Fact]
    public void EveryShippedAssetMatchesItsManifestHash()
    {
        using var manifest = JsonDocument.Parse(File.ReadAllText(ManifestPath));
        var files = manifest.RootElement.GetProperty("files").EnumerateObject().ToList();

        Assert.Equal(42, files.Count);

        foreach (var file in files)
        {
            var path = Path.Combine(AssetDirectory, file.Name);
            Assert.True(File.Exists(path), $"BeerCSS asset '{file.Name}' is missing.");
            Assert.Equal(file.Value.GetString(), Sha256(path));
        }

        var onDisk = Directory
            .GetFiles(AssetDirectory, "*", SearchOption.AllDirectories)
            .Select(path => Path.GetRelativePath(AssetDirectory, path).Replace('\\', '/'))
            .Order(StringComparer.Ordinal)
            .ToArray();
        var expected = files
            .Select(file => file.Name)
            .Order(StringComparer.Ordinal)
            .ToArray();

        Assert.Equal(expected, onDisk);
    }

    [Fact]
    public void BeerCssNoticeShipsBesideTheAssets()
    {
        var notice = File.ReadAllText(Path.Combine(AssetDirectory, "LICENSE"));

        Assert.Contains("MIT License", notice);
        Assert.Contains("Copyright (c) 2021 Beer css!", notice);
    }

    private static string Sha256(string path)
    {
        using var stream = File.OpenRead(path);
        return Convert.ToHexString(SHA256.HashData(stream)).ToLowerInvariant();
    }

    private static string RepoRoot([CallerFilePath] string sourceFile = "")
    {
        var testDirectory = Path.GetDirectoryName(sourceFile)!;
        return Path.GetFullPath(Path.Combine(testDirectory, ".."));
    }

    private static string ManifestPath => Path.Combine(RepoRoot(), "BeerCss.Blazor", "beer-assets.json");

    private static string AssetDirectory => Path.Combine(RepoRoot(), "BeerCss.Blazor", "wwwroot", "beer");
}
