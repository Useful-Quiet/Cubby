using System;
using System.Drawing;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

static class CategoryIcons
{
    public static readonly string[] Names = { "Games", "Productivity", "Social", "System", "Media", "Creative", "Development", "Utilities" };
    public static string Read(string name)
    {
        using(var stream=typeof(CategoryIcons).Assembly.GetManifestResourceStream("CategoryPng."+name))
        {
            if(stream==null)throw new IOException("Missing Cubby category image: "+name);
            using(var image=Image.FromStream(stream))return FolderAppearance.Encode(image);
        }
    }
    static Dictionary<string,string> legacyImages;
    public static string Upgrade(string data)
    {
        if(string.IsNullOrEmpty(data))return data;
        if(legacyImages==null)
        {
            var images=new Dictionary<string,string>(StringComparer.Ordinal);
            foreach(var name in Names)
                using(var stream=typeof(CategoryIcons).Assembly.GetManifestResourceStream("Category."+name))
                    images[FolderAppearance.ReadIco(stream,256)]=Read(name);
            legacyImages=images;
        }
        string upgraded;return legacyImages.TryGetValue(data,out upgraded)?upgraded:data;
    }
    public static void Install(string directory)
    {
        Directory.CreateDirectory(directory);
        foreach(var name in Names)
            using(var input=typeof(CategoryIcons).Assembly.GetManifestResourceStream("Category."+name))
            using(var output=File.Create(Path.Combine(directory,name+".ico")))
            { if(input==null)throw new IOException("Missing category icon: "+name);input.CopyTo(output); }
    }
}

class CategoryIconPicker : Form
{
    public string SelectedIcon { get; private set; }
    public CategoryIconPicker(string selected)
    {
        Text="Cubby category icons";BackColor=Theme.Panel;ForeColor=Theme.Fg;
        Font=Theme.UiFont(9f);FormBorderStyle=FormBorderStyle.FixedDialog;
        MaximizeBox=false;MinimizeBox=false;ShowInTaskbar=false;StartPosition=FormStartPosition.CenterParent;
        AutoScaleMode=AutoScaleMode.Dpi;ClientSize=new Size(536,352);
        var label=new Label { Text="Choose a folder icon",AutoSize=true,Location=new Point(16,12) };Controls.Add(label);
        for(int i=0;i<CategoryIcons.Names.Length;i++)
        {
            string name=CategoryIcons.Names[i],data=CategoryIcons.Read(name);
            var icon=new FolderAppearance { IconPng=data }.CustomIcon(80);
            var button=new Button { Text=name,Image=icon,TextImageRelation=TextImageRelation.ImageAboveText,
                FlatStyle=FlatStyle.Flat,BackColor=Theme.Panel,ForeColor=Theme.Fg,AccessibleName=name+" folder icon",
                Location=new Point(16+(i%4)*130,42+(i/4)*132),Size=new Size(114,120),TabIndex=i };
            button.FlatAppearance.BorderColor=data==selected?Theme.Accent:Theme.Rim;
            button.Click+=(s,e)=>{SelectedIcon=data;DialogResult=DialogResult.OK;Close();};
            button.Disposed+=(s,e)=>icon.Dispose();Controls.Add(button);
        }
        var cancel=new Button { Text="Cancel",DialogResult=DialogResult.Cancel,Location=new Point(424,312),Size=new Size(96,28) };
        Controls.Add(cancel);CancelButton=cancel;
    }
}
