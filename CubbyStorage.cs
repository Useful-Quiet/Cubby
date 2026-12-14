using System;
using System.IO;

static class CubbyStorage
{
    public static string ConfigDirectory { get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Cubby"); } }
    // Copy only the requested legacy configuration. Never move or overwrite it.
    public static void CopyLegacyConfig(string id, string target)
    {
        CopyLegacyConfigFrom(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Prysm Folder"), id, target);
    }
    internal static void CopyLegacyConfigFrom(string legacy, string id, string target)
    {
        if (Path.GetFileName(id) != id) return;
        string source = Path.Combine(legacy, id + ".txt");
        if (!File.Exists(target) && File.Exists(source)) File.Copy(source, target, false);
    }
}
