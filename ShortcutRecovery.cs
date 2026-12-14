using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;

// Durable snapshots live outside the app installation and survive deletion/recycle.
// Managed copies are retained after restoration; uninstall performs verified cleanup.
sealed class ShortcutRecovery
{
    internal sealed class Entry
    {
        public string Id, Folder, Desktop;
        public string[] Shortcuts;
        public bool Restored;
    }
    readonly string root;
    readonly string[] managedRoots, desktops;
    public ShortcutRecovery(string root, string[] managedRoots, string[] desktops)
    { this.root=root;this.managedRoots=managedRoots;this.desktops=desktops; }
    internal static string IdFor(string folder)
    {
        using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(Path.GetFullPath(folder).ToUpperInvariant()))).Replace("-","").ToLowerInvariant();
    }
    string StatePath(string id)
    {
        if(string.IsNullOrEmpty(id)||id.Length>64)throw new IOException("Invalid recovery identifier.");
        foreach(char c in id)if(!Uri.IsHexDigit(c))throw new IOException("Invalid recovery identifier.");
        return Path.Combine(root,id+".state");
    }
    internal string DesktopFor(string folder)
    {
        string parent=Path.GetDirectoryName(Path.GetFullPath(folder));
        foreach(var desktop in desktops)if(string.Equals(parent,desktop,StringComparison.OrdinalIgnoreCase))return desktop;
        return null;
    }
    internal bool IsManaged(string file)
    {
        if(string.IsNullOrEmpty(file)||!ManagedShortcuts.IsShortcut(file))return false;
        string parent=Path.GetDirectoryName(Path.GetFullPath(file));
        foreach(var managed in managedRoots)if(string.Equals(parent,Path.GetFullPath(managed).TrimEnd(Path.DirectorySeparatorChar),StringComparison.OrdinalIgnoreCase))return true;
        return false;
    }
    internal Entry Read(string id)
    {
        using(var reader=new BinaryReader(File.OpenRead(StatePath(id))))
        {
            if(reader.ReadInt32()!=1)throw new IOException("Unknown recovery record version.");
            var value=new Entry { Id=id,Folder=reader.ReadString(),Desktop=reader.ReadString(),Restored=reader.ReadBoolean() };
            int count=reader.ReadInt32();if(count<0||count>10000)throw new IOException("Invalid shortcut count.");
            value.Shortcuts=new string[count];for(int i=0;i<count;i++)value.Shortcuts[i]=reader.ReadString();return value;
        }
    }
    internal List<Entry> Entries()
    {
        var result=new List<Entry>();if(!Directory.Exists(root))return result;
        foreach(var file in Directory.GetFiles(root,"*.state"))result.Add(Read(Path.GetFileNameWithoutExtension(file)));
        return result;
    }
    internal void Write(Entry value)
    {
        Directory.CreateDirectory(root);
        string target=StatePath(value.Id),temp=target+"."+Guid.NewGuid().ToString("N")+".tmp";
        try
        {
            using(var stream=new FileStream(temp,FileMode.CreateNew,FileAccess.Write,FileShare.None))
            {
                using(var writer=new BinaryWriter(stream,Encoding.UTF8,true))
                { writer.Write(1);writer.Write(value.Folder);writer.Write(value.Desktop??"");writer.Write(value.Restored);writer.Write(value.Shortcuts.Length);foreach(var item in value.Shortcuts)writer.Write(item);writer.Flush(); }
                stream.Flush(true);
            }
            if(File.Exists(target))File.Replace(temp,target,null);else File.Move(temp,target);
        }
        finally { if(File.Exists(temp))File.Delete(temp); }
    }
    internal void Remember(string id,string folder,IEnumerable<string> paths)
    {
        string desktop=DesktopFor(folder);
        if(desktop==null)return;
        var shortcuts=new List<string>();
        foreach(var path in paths)if(IsManaged(path)&&!shortcuts.Contains(path))shortcuts.Add(path);
        if(File.Exists(StatePath(id)))
        {
            var previous=Read(id);
            bool same=string.Equals(previous.Folder,folder,StringComparison.OrdinalIgnoreCase)&&!previous.Restored&&previous.Shortcuts.Length==shortcuts.Count;
            if(same){for(int i=0;i<shortcuts.Count;i++)if(!string.Equals(previous.Shortcuts[i],shortcuts[i],StringComparison.OrdinalIgnoreCase)){same=false;break;}}
            if(same)return;
            if(!string.Equals(previous.Folder,folder,StringComparison.OrdinalIgnoreCase)&&File.Exists(previous.Folder))
                throw new IOException("Two Cubby files share the same recovery identity. Keep the desktop original until this is resolved.");
        }
        Write(new Entry { Id=id,Folder=Path.GetFullPath(folder),Desktop=desktop,Shortcuts=shortcuts.ToArray() });
    }
    internal void Restore(Entry entry)
    {
        if(entry.Restored||string.IsNullOrEmpty(entry.Desktop))return;
        bool known=false;foreach(var desktop in desktops)if(string.Equals(entry.Desktop,desktop,StringComparison.OrdinalIgnoreCase))known=true;
        if(!known||!Directory.Exists(entry.Desktop))throw new IOException("The original desktop is unavailable; shortcut backups were retained.");
        foreach(var source in entry.Shortcuts)
        {
            if(!IsManaged(source)||!File.Exists(source))throw new IOException("A managed shortcut is missing; recovery remains pending: "+source);
            string destination=ManagedShortcuts.CopyUnique(source,entry.Desktop);
            if(!ManagedShortcuts.SameBytes(source,destination))throw new IOException("Restored shortcut verification failed.");
        }
        entry.Restored=true;Write(entry);
    }
}
