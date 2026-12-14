using System;
using System.Collections.Generic;
using System.IO;

// Independent copies of shortcut files only. Documents, directories, executables
// and web addresses remain references. This directory is outside the install folder.
static class ManagedShortcuts
{
    public static string Root
    {
        get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Cubby", "ManagedShortcuts"); }
    }

    public static string LegacyRoot { get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Prysm Folder", "ManagedShortcuts"); } }
    public static string StorageLocations { get { return Root + (Directory.Exists(LegacyRoot) ? "\n" + LegacyRoot : ""); } }
    public static bool HasStoredShortcuts() { return List(Root).Length > 0 || List(LegacyRoot).Length > 0; }
    public static Dictionary<string,string> RestoreAllRoots(string desktop)
    {
        var all = RestoreAll(Root, desktop);
        foreach (var pair in RestoreAll(LegacyRoot, desktop)) all.Add(pair.Key, pair.Value);
        return all;
    }
    public static void CleanupAllRoots(Dictionary<string,string> restored)
    {
        foreach (var root in new[] { Root, LegacyRoot })
        {
            var subset = new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
            foreach (var pair in restored)
                if (string.Equals(Path.GetDirectoryName(pair.Key), root, StringComparison.OrdinalIgnoreCase)) subset.Add(pair.Key, pair.Value);
            CleanupRestored(root, subset);
        }
    }

    internal static bool IsShortcut(string path)
    {
        string ext = Path.GetExtension(path);
        return string.Equals(ext, ".lnk", StringComparison.OrdinalIgnoreCase) || string.Equals(ext, ".url", StringComparison.OrdinalIgnoreCase);
    }

    static void RejectReparse(string path)
    {
        if ((File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0)
            throw new IOException("A shortcut storage path is a link or junction: " + path);
    }

    public static bool SameBytes(string a, string b)
    {
        if (!File.Exists(a) || !File.Exists(b)) return false;
        using (var x = File.OpenRead(a))
        using (var y = File.OpenRead(b))
        {
            if (x.Length != y.Length) return false;
            int c;
            while ((c = x.ReadByte()) != -1) if (c != y.ReadByte()) return false;
            return true;
        }
    }

    // Copy without replacing an existing file. Identical copies can be reused;
    // different same-named shortcuts get " (2)", " (3)", etc.
    internal static string CopyUnique(string source, string directory)
    {
        Directory.CreateDirectory(directory);
        RejectReparse(directory);
        string name = Path.GetFileNameWithoutExtension(source), ext = Path.GetExtension(source);
        for (int n = 1; ; n++)
        {
            string target = Path.Combine(directory, name + (n == 1 ? "" : " (" + n + ")") + ext);
            if (File.Exists(target))
            {
                RejectReparse(target);
                if (SameBytes(source, target)) return target;
                continue;
            }
            if (Directory.Exists(target)) continue;
            // A CreateNew handle prevents collisions from overwriting anything.
            // A failed copy removes only the partial file created by this call.
            using (var input = File.OpenRead(source))
            {
                FileStream output;
                try { output = new FileStream(target, FileMode.CreateNew, FileAccess.Write, FileShare.None); }
                catch (IOException) { if (File.Exists(target) || Directory.Exists(target)) continue; throw; }
                try { using (output) { input.CopyTo(output); output.Flush(true); } }
                catch { try { File.Delete(target); } catch { } throw; }
            }
            return target;
        }
    }

    public static string Import(string source) { return ImportInto(source, Root); }

    public static string ImportInto(string source, string directory)
    {
        if (string.IsNullOrEmpty(source) || source.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
            source.StartsWith("https://", StringComparison.OrdinalIgnoreCase) || !IsShortcut(source) || !File.Exists(source)) return source;
        string full = Path.GetFullPath(source), root = Path.GetFullPath(directory).TrimEnd(Path.DirectorySeparatorChar);
        RejectReparse(full);
        if (string.Equals(Path.GetDirectoryName(full), root, StringComparison.OrdinalIgnoreCase))
        {
            RejectReparse(root);
            return full;
        }
        return CopyUnique(full, root);
    }

    // Only an explicit desktop drop may consume an original. Parsing old Cubby
    // contents and Add apps never delete their source shortcuts.
    internal static bool CompleteMove(string source,string managed,string[] desktops,string[] roots,Func<bool> committed)
    {
        if(string.IsNullOrEmpty(source)||!IsShortcut(source)||!File.Exists(source))return false;
        string full=Path.GetFullPath(source),copy=Path.GetFullPath(managed);
        if(string.Equals(full,copy,StringComparison.OrdinalIgnoreCase))return false;
        bool desktop=false,owned=false;
        foreach(var path in desktops)if(string.Equals(Path.GetDirectoryName(full),path,StringComparison.OrdinalIgnoreCase))desktop=true;
        foreach(var path in roots)if(string.Equals(Path.GetDirectoryName(copy),path,StringComparison.OrdinalIgnoreCase))owned=true;
        if(!desktop||!owned||!committed())return false;
        RejectReparse(full);RejectReparse(copy);
        if(!SameBytes(full,copy))throw new IOException("The shortcut changed during the move; its original was kept.");
        // Hold a handle that denies writes while deleting the verified original.
        using(var backup=new FileStream(copy,FileMode.Open,FileAccess.Read,FileShare.Read))
        using(var locked=new FileStream(full,FileMode.Open,FileAccess.Read,FileShare.Read|FileShare.Delete))
        {
            if(!SameBytes(full,copy))throw new IOException("Shortcut verification failed; the original was kept.");
            File.Delete(full);
        }
        return true;
    }

    public static string[] List(string root)
    {
        if (!Directory.Exists(root)) return new string[0];
        RejectReparse(root);
        var files = new List<string>();
        foreach (var file in Directory.GetFiles(root)) if (IsShortcut(file)) { RejectReparse(file); files.Add(file); }
        return files.ToArray();
    }

    // No managed copy is deleted until every shortcut has been restored.
    public static Dictionary<string, string> RestoreAll(string root, string desktop)
    {
        var restored = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var file in List(root))
        {
            string destination=CopyUnique(file,desktop);
            if(!SameBytes(file,destination))throw new IOException("Restored shortcut verification failed: "+file);
            restored.Add(file,destination);
        }
        return restored;
    }

    // Verify the restored data before deleting each managed copy. Never delete
    // recursively: unexpected/new files or changed copies are left intact.
    public static void CleanupRestored(string root, Dictionary<string, string> restored)
    {
        string fullRoot = Path.GetFullPath(root).TrimEnd(Path.DirectorySeparatorChar);
        if (!Directory.Exists(fullRoot)) return;
        RejectReparse(fullRoot);
        foreach (var pair in restored)
        {
            if (!string.Equals(Path.GetDirectoryName(Path.GetFullPath(pair.Key)), fullRoot, StringComparison.OrdinalIgnoreCase))
                throw new IOException("Refusing to remove a shortcut outside managed storage.");
            if (!File.Exists(pair.Key)) continue;
            RejectReparse(pair.Key);
            RejectReparse(pair.Value);
            if (SameBytes(pair.Key, pair.Value)) File.Delete(pair.Key);
        }
        if (Directory.GetFileSystemEntries(fullRoot).Length == 0) Directory.Delete(fullRoot);
    }
}
