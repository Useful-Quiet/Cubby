using System;
using System.IO;
class ManagedShortcutsTests
{
    static int checks;
    static void Check(bool value, string label) { if (!value) throw new Exception(label); checks++; }
    static void Main(string[] args)
    {
        string work = Path.Combine(Path.GetFullPath(args[0]), "managed-tests-" + Guid.NewGuid().ToString("N"));
        string original = Path.Combine(work, "original"), store = Path.Combine(work, "managed"), desktop = Path.Combine(work, "desktop");
        Directory.CreateDirectory(original); Directory.CreateDirectory(desktop);
        string app = Path.Combine(original, "App.lnk"); File.WriteAllText(app,"shortcut one");
        string kept = ManagedShortcuts.ImportInto(app,store);
        Check(File.Exists(app),"Import must retain the desktop original");
        Check(ManagedShortcuts.SameBytes(app,kept),"Managed shortcut must match exactly");
        Check(ManagedShortcuts.ImportInto(app,store)==kept,"Repeated import must reuse identical copy");
        File.Delete(app);
        Check(File.ReadAllText(kept)=="shortcut one","Removing original must not break managed copy");
        Check(ManagedShortcuts.ImportInto(kept,store)==kept,"Managed shortcut must not copy itself");
        File.WriteAllText(app,"shortcut two");
        string kept2=ManagedShortcuts.ImportInto(app,store);
        Check(kept2!=kept && File.ReadAllText(kept)=="shortcut one","Same-name import must keep both");
        string url=Path.Combine(original,"Site.url"); File.WriteAllText(url,"[InternetShortcut]\r\nURL=https://example.com\r\n");
        Check(ManagedShortcuts.ImportInto(url,store)!=url,"Internet shortcut file must be copied");
        string document=Path.Combine(original,"Report.txt"); File.WriteAllText(document,"private document");
        Check(ManagedShortcuts.ImportInto(document,store)==document,"Document must stay a reference");
        string exe=Path.Combine(original,"Program.exe"); File.WriteAllText(exe,"not an executable");
        Check(ManagedShortcuts.ImportInto(exe,store)==exe,"Executable must stay a reference");
        Check(ManagedShortcuts.ImportInto("https://example.com",store)=="https://example.com","Web address must stay a reference");
        string folder=Path.Combine(original,"Folder.lnk"); Directory.CreateDirectory(folder);
        Check(ManagedShortcuts.ImportInto(folder,store)==folder,"Directory must stay a reference");
        File.WriteAllText(Path.Combine(desktop,"App.lnk"),"existing desktop shortcut");
        var restored=ManagedShortcuts.RestoreAll(store,desktop);
        Check(restored.Count==3,"Restore must include all managed shortcut files");
        Check(File.ReadAllText(Path.Combine(desktop,"App.lnk"))=="existing desktop shortcut","Restore must not replace desktop collision");
        foreach(var pair in restored) Check(ManagedShortcuts.SameBytes(pair.Key,pair.Value),"Restored bytes must match");
        int count=Directory.GetFiles(desktop).Length;
        ManagedShortcuts.RestoreAll(store,desktop);
        Check(Directory.GetFiles(desktop).Length==count,"Retry must not create duplicate identical shortcuts");
        string blocked=Path.Combine(work,"blocked"); File.WriteAllText(blocked,"not a directory");
        bool failed=false; try { ManagedShortcuts.RestoreAll(store,blocked); } catch(IOException) { failed=true; }
        Check(failed && ManagedShortcuts.List(store).Length==3,"Failed restore must retain every managed copy");
        // A desktop file changed after restoration must prevent deleting its backup.
        File.WriteAllText(restored[kept],"changed after restore");
        ManagedShortcuts.CleanupRestored(store,restored);
        Check(File.Exists(kept),"Changed destination must preserve managed source");
        Check(!File.Exists(kept2),"Verified restored copies can be cleaned up");
        var retry=ManagedShortcuts.RestoreAll(store,desktop);
        ManagedShortcuts.CleanupRestored(store,retry);
        Check(!Directory.Exists(store),"Empty managed folder is removed after verified restoration");
        Console.WriteLine("PASS: " + checks + " checks; no desktop, registry or installation changes. Test data: " + work);
    }
}
