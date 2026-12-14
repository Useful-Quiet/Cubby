using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;

static class DesktopTransfer
{
    internal static string Export(string source,string label,string desktop)
    {
        if(!Directory.Exists(desktop))throw new IOException("Your desktop is unavailable.");
        if(File.Exists(source)&&ManagedShortcuts.IsShortcut(source))return CopyVerified(source,desktop);
        bool web=Native.IsUrl(source);
        if(!web&&!File.Exists(source)&&!Directory.Exists(source))throw new IOException("The item's target is missing. It was kept in Cubby.");
        string work=Path.Combine(Path.GetTempPath(),"CubbyDesktopExport",Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(work);
        string temporary=Path.Combine(work,FolderForm.SafeFileName(string.IsNullOrWhiteSpace(label)?"Shortcut":label)+(web?".url":".lnk"));
        try
        {
            if(web)
            {
                if(source.IndexOfAny(new[]{'\r','\n'})>=0)throw new IOException("Invalid website address.");
                File.WriteAllText(temporary,"[InternetShortcut]\r\nURL="+source+"\r\n",Encoding.UTF8);
            }
            else CreateLink(temporary,Path.GetFullPath(source));
            return CopyVerified(temporary,desktop);
        }
        finally
        {
            if(File.Exists(temporary))File.Delete(temporary);
            if(Directory.GetFileSystemEntries(work).Length==0)Directory.Delete(work);
        }
    }
    static string CopyVerified(string source,string desktop)
    {
        string destination=ManagedShortcuts.CopyUnique(source,desktop);
        if(!ManagedShortcuts.SameBytes(source,destination))throw new IOException("Desktop shortcut verification failed. The Cubby item was kept.");
        return destination;
    }
    static void CreateLink(string file,string target)
    {
        object shell=null,link=null;
        try
        {
            var type=Type.GetTypeFromProgID("WScript.Shell");shell=Activator.CreateInstance(type);
            link=type.InvokeMember("CreateShortcut",BindingFlags.InvokeMethod,null,shell,new object[]{file});
            var linkType=link.GetType();
            linkType.InvokeMember("TargetPath",BindingFlags.SetProperty,null,link,new object[]{target});
            linkType.InvokeMember("Save",BindingFlags.InvokeMethod,null,link,null);
            string saved=(string)linkType.InvokeMember("TargetPath",BindingFlags.GetProperty,null,link,null);
            if(!string.Equals(saved,target,StringComparison.OrdinalIgnoreCase)||!File.Exists(file))throw new IOException("Could not verify the desktop shortcut target.");
        }
        finally
        {
            if(link!=null&&Marshal.IsComObject(link))Marshal.FinalReleaseComObject(link);
            if(shell!=null&&Marshal.IsComObject(shell))Marshal.FinalReleaseComObject(shell);
        }
    }
}
