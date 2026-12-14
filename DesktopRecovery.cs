using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Win32.SafeHandles;

static class DesktopRecovery
{
    static readonly string[] desktops={Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),Environment.GetFolderPath(Environment.SpecialFolder.CommonDesktopDirectory)};
    static readonly ShortcutRecovery ledger=new ShortcutRecovery(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Cubby","Recovery"),new[]{ManagedShortcuts.Root,ManagedShortcuts.LegacyRoot},desktops);
    static readonly Dictionary<string,FileStream> handles=new Dictionary<string,FileStream>();
    static readonly Dictionary<string,DateTime> missing=new Dictionary<string,DateTime>();
    static readonly Dictionary<string,DateTime> stamps=new Dictionary<string,DateTime>();
    static bool paused;
    public static void Pause(){paused=true;foreach(var handle in handles.Values)handle.Dispose();handles.Clear();}
    public static void Remember(string id,string file,IEnumerable<string> shortcuts){ledger.Remember(id,file,shortcuts);}
    static void Track(ShortcutRecovery.Entry entry)
    {
        if(!File.Exists(entry.Folder))return;
        DateTime stamp=File.GetLastWriteTimeUtc(entry.Folder),old;
        if(handles.ContainsKey(entry.Id)&&stamps.TryGetValue(entry.Id,out old)&&old==stamp)return;
        FileStream previous;if(handles.TryGetValue(entry.Id,out previous))previous.Dispose();
        handles[entry.Id]=new FileStream(entry.Folder,FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete);
        stamps[entry.Id]=stamp;
    }
    static string CurrentPath(string id)
    {
        FileStream handle;if(!handles.TryGetValue(id,out handle))return null;
        return PathForHandle(handle);
    }
    internal static string PathForHandle(FileStream handle)
    {
        var buffer=new StringBuilder(32768);
        uint count=GetFinalPathNameByHandle(handle.SafeFileHandle,buffer,(uint)buffer.Capacity,0);
        if(count==0||count>=buffer.Capacity)return null;
        string value=buffer.ToString();if(value.StartsWith(@"\\?\UNC\",StringComparison.OrdinalIgnoreCase))return @"\\"+value.Substring(8);
        return value.StartsWith(@"\\?\")?value.Substring(4):value;
    }
    internal static bool TryRecover(ShortcutRecovery recovery,ShortcutRecovery.Entry entry,string current,TimeSpan missingFor)
    {
        if(entry.Restored||File.Exists(entry.Folder))return false;
        bool recycled=current!=null&&current.IndexOf(@"\$Recycle.Bin\",StringComparison.OrdinalIgnoreCase)>=0;
        if(!recycled&&current!=null&&File.Exists(current))
        {entry.Folder=current;entry.Desktop=recovery.DesktopFor(current)??"";recovery.Write(entry);return false;}
        if(string.IsNullOrEmpty(entry.Desktop)||!Directory.Exists(entry.Desktop)||missingFor<TimeSpan.FromSeconds(4))return false;
        recovery.Restore(entry);return true;
    }
    public static void Sync()
    {
        if(paused)return;
        try
        {
            // First find existing/renamed Cubbies; missing-file recovery runs afterwards.
            foreach(var desktop in desktops)
            {
                if(string.IsNullOrEmpty(desktop)||!Directory.Exists(desktop))continue;
                foreach(var file in Directory.GetFiles(desktop,"*.appfolder"))
                {
                    try
                    {
                        string config=FolderForm.ReadFolderFileConfig(file),id=null;var paths=new List<string>();
                        foreach(var line in config.Split(new[]{'\r','\n'},StringSplitOptions.RemoveEmptyEntries))
                        {
                            if(line.StartsWith("recoveryid="))id=line.Substring(11);
                            if(line.StartsWith("item=")){string value=line.Substring(5);int at=value.IndexOf('|');paths.Add(at<0?value:value.Substring(0,at));}
                        }
                        if(config.Length==0)continue;
                        if(string.IsNullOrEmpty(id))id=ShortcutRecovery.IdFor(file);
                        ledger.Remember(id,file,paths);Track(ledger.Read(id));missing.Remove(id);
                    }
                    catch(Exception ex){HoverWatcher.Log("recovery snapshot: "+ex.Message);}
                }
            }
            foreach(var entry in ledger.Entries())
            {
                if(entry.Restored)continue;
                if(File.Exists(entry.Folder)){Track(entry);continue;}
                // Open file handles follow rename/move operations, including Recycle Bin moves.
                string current=CurrentPath(entry.Id);
                DateTime since;if(!missing.TryGetValue(entry.Id,out since)){missing[entry.Id]=DateTime.UtcNow;since=DateTime.UtcNow;}
                try
                {
                    if(TryRecover(ledger,entry,current,DateTime.UtcNow-since))
                    {
                        missing.Remove(entry.Id);FileStream retired;if(handles.TryGetValue(entry.Id,out retired)){retired.Dispose();handles.Remove(entry.Id);stamps.Remove(entry.Id);}
                        HoverWatcher.CloseDeletedFolder(entry.Folder);
                        HoverWatcher.Log("restored shortcuts after desktop Cubby deletion: "+entry.Folder);
                    }
                }
                catch(Exception ex){missing[entry.Id]=DateTime.UtcNow.AddSeconds(26);HoverWatcher.Log("shortcut recovery pending: "+ex.Message);}

            }
        }
        catch(Exception ex){HoverWatcher.Log("desktop shortcut recovery: "+ex.Message);}
    }
    [DllImport("kernel32.dll",CharSet=CharSet.Unicode,SetLastError=true)]static extern uint GetFinalPathNameByHandle(SafeFileHandle file,StringBuilder path,uint length,uint flags);
}
