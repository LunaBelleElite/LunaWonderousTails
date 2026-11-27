namespace LunaWonderousTails.Core.Tests;

/// <summary>
/// 2026-11-25 decision: the overlay makes NO native writes to game memory. An earlier version created an
/// AtkTextNode through the game allocator and crashed the game on destroy. This is a text guard over the
/// plugin source tree; it cannot see a write spelled some other way, so it backs review, not replaces it.
/// </summary>
public class NoNativeWritesTests
{
    private static readonly string[] Forbidden =
    [
        "CreateAtk",
        "ExpandNodeListSize",
        "UpdateDrawNodeList",
        "->Destroy",
        ".Destroy(",
        "SetText(",
        "->SetText",
        "ToggleVisibility",
        "SetPositionFloat",
        "ResizeNodeForCurrentText",
        "GetUISpace",
        "IMemorySpace",
    ];

    [Fact]
    public void Plugin_source_contains_no_native_write_tokens()
    {
        var files = PluginSourceFiles();
        Assert.NotEmpty(files);

        var hits = new List<string>();
        foreach (var file in files)
        {
            var text = File.ReadAllText(file);
            foreach (var token in Forbidden)
            {
                if (text.Contains(token, StringComparison.Ordinal))
                    hits.Add($"{Path.GetRelativePath(RepoRoot(), file)} contains '{token}'");
            }
        }

        Assert.True(hits.Count == 0, "Native-write tokens found:" + Environment.NewLine + string.Join(Environment.NewLine, hits));
    }

    [Fact]
    public void Scan_covers_the_real_plugin_tree()
    {
        var names = PluginSourceFiles().Select(Path.GetFileName).ToList();
        Assert.Contains("Plugin.cs", names);
        Assert.Contains("BookReader.cs", names);
    }

    private static List<string> PluginSourceFiles()
    {
        var root = Path.Combine(RepoRoot(), "src", "LunaWonderousTails");
        var sep = Path.DirectorySeparatorChar;
        return Directory.EnumerateFiles(root, "*.cs", SearchOption.AllDirectories)
            .Where(f => !f.Contains($"{sep}bin{sep}") && !f.Contains($"{sep}obj{sep}"))
            .ToList();
    }

    private static string RepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null)
        {
            if (dir.GetFiles("*.sln").Length > 0 && Directory.Exists(Path.Combine(dir.FullName, "src")))
                return dir.FullName;
            dir = dir.Parent;
        }

        throw new InvalidOperationException("Repo root (folder with a .sln and src/) not found above " + AppContext.BaseDirectory);
    }
}
