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
        string moveDesktop=Path.Combine(work,"move-desktop"),moveStore=Path.Combine(work,"move-store"),recoveryRoot=Path.Combine(work,"recovery");
        Directory.CreateDirectory(moveDesktop);
        string moving=Path.Combine(moveDesktop,"Moved.lnk");File.WriteAllText(moving,"moved shortcut");
        string managed=ManagedShortcuts.ImportInto(moving,moveStore);
        Check(!ManagedShortcuts.CompleteMove(moving,managed,new[]{moveDesktop},new[]{moveStore},()=>false)&&File.Exists(moving),"Failed Cubby save cannot remove the original shortcut");
        var recovery=new ShortcutRecovery(recoveryRoot,new[]{moveStore},new[]{moveDesktop});
        string cubby=Path.Combine(moveDesktop,"Games.appfolder"),id=ShortcutRecovery.IdFor(cubby);File.WriteAllText(cubby,"fixture");
        recovery.Remember(id,cubby,new[]{managed,document});
        Check(recovery.Read(id).Shortcuts.Length==1,"Recovery records include only managed shortcuts");
        Check(ManagedShortcuts.CompleteMove(moving,managed,new[]{moveDesktop},new[]{moveStore},()=>File.Exists(cubby)&&recovery.Read(id).Shortcuts.Length==1),"Verified and journaled desktop shortcut moves by default");
        Check(!File.Exists(moving)&&File.Exists(managed),"Move consumes original and keeps independent backup");
        string outside=Path.Combine(original,"Outside.lnk");File.WriteAllText(outside,"outside shortcut");string outsideCopy=ManagedShortcuts.ImportInto(outside,moveStore);
        Check(!ManagedShortcuts.CompleteMove(outside,outsideCopy,new[]{moveDesktop},new[]{moveStore},()=>true)&&File.Exists(outside),"Start-menu/non-desktop originals are never consumed");
        string changed=Path.Combine(moveDesktop,"Changed.url");File.WriteAllText(changed,"old");string changedCopy=ManagedShortcuts.ImportInto(changed,moveStore);File.WriteAllText(changed,"new");
        bool refused=false;try{ManagedShortcuts.CompleteMove(changed,changedCopy,new[]{moveDesktop},new[]{moveStore},()=>true);}catch(IOException){refused=true;}
        Check(refused&&File.Exists(changed),"Shortcut modified during import remains on desktop");
        string missingBackup=Path.Combine(moveDesktop,"Missing.lnk");File.WriteAllText(missingBackup,"keep me");
        refused=false;try{ManagedShortcuts.CompleteMove(missingBackup,Path.Combine(moveStore,"missing.lnk"),new[]{moveDesktop},new[]{moveStore},()=>true);}catch(IOException){refused=true;}
        Check(refused&&File.Exists(missingBackup),"Missing managed backup cannot cause source deletion");
        File.Delete(cubby);
        var afterRestart=new ShortcutRecovery(recoveryRoot,new[]{moveStore},new[]{moveDesktop});
        afterRestart.Restore(afterRestart.Read(id));
        Check(File.Exists(moving)&&ManagedShortcuts.SameBytes(moving,managed),"Persistent record restores shortcut after Cubby deletion and process restart");
        Check(File.Exists(managed),"Deletion recovery retains shared managed backups for other Cubbies");
        File.Delete(moving);afterRestart.Restore(afterRestart.Read(id));
        Check(!File.Exists(moving),"Completed recovery does not keep recreating intentionally removed desktop icons");
        File.WriteAllText(cubby,"restored Cubby");recovery.Remember(id,cubby,new[]{managed});
        File.WriteAllText(moving,"existing different shortcut");recovery.Restore(recovery.Read(id));
        Check(File.ReadAllText(moving)=="existing different shortcut"&&File.Exists(Path.Combine(moveDesktop,"Moved (2).lnk")),"Deletion restoration preserves conflicting desktop shortcuts");
        string shared=Path.Combine(moveDesktop,"Other.appfolder");File.WriteAllText(shared,"other");recovery.Remember(ShortcutRecovery.IdFor(shared),shared,new[]{managed});
        recovery.Remember(id,cubby,new string[0]);
        Check(recovery.Read(id).Shortcuts.Length==0,"Snapshot updates remove entries no longer in the Cubby");
        Check(recovery.Read(ShortcutRecovery.IdFor(shared)).Shortcuts.Length==1,"Changing one Cubby does not change another's recovery record");
        string unavailable=Path.Combine(work,"offline-desktop");Directory.CreateDirectory(unavailable);
        var offline=new ShortcutRecovery(Path.Combine(work,"offline-records"),new[]{moveStore},new[]{unavailable});
        string offCubby=Path.Combine(unavailable,"Offline.appfolder");offline.Remember(id,offCubby,new[]{managed});Directory.Delete(unavailable);
        refused=false;try{offline.Restore(offline.Read(id));}catch(IOException){refused=true;}
        Check(refused&&!offline.Read(id).Restored&&File.Exists(managed),"Unavailable desktop retains pending recovery and every backup");
        refused=false;try{recovery.Read("../escape");}catch(IOException){refused=true;}
        Check(refused,"Recovery identities cannot escape their storage directory");
        Console.WriteLine("PASS: " + checks + " checks; no desktop, registry or installation changes. Test data: " + work);
    }
}
