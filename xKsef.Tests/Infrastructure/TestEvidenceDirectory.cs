namespace xKsef.Tests.Infrastructure;

internal static class TestEvidenceDirectory
{
    internal static string RepositoryRoot
    {
        get
        {
            var root = new DirectoryInfo(AppContext.BaseDirectory);
            while (root is not null && !File.Exists(Path.Combine(root.FullName, "XKsef.slnx"))) root = root.Parent;
            return root?.FullName ?? throw new InvalidOperationException("Repository root required for test evidence.");
        }
    }
    internal static string For(string package)
    {
        if (package is not ("stage6b-implementation" or "stage6d-implementation")) throw new ArgumentException("Unknown evidence package.");
        var allowed = Path.GetFullPath(Path.Combine(RepositoryRoot, "artifacts")) + Path.DirectorySeparatorChar;
        var configured = Environment.GetEnvironmentVariable("XKSEF_TEST_EVIDENCE_ROOT");
        var root = string.IsNullOrEmpty(configured) ? allowed : Path.GetFullPath(configured) + Path.DirectorySeparatorChar;
        if (!root.StartsWith(allowed, StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("Test evidence must stay within repository artifacts.");
        var directory = Path.Combine(root, package); Directory.CreateDirectory(directory); return directory;
    }
}
