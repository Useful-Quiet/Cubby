using System;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Text;
using System.Windows.Forms;

class FolderFeatureTests
{
    static int checks;
    static void Check(bool value, string label) { if (!value) throw new Exception(label); checks++; }
    class TestFolder : FolderForm
    {
        public TestFolder(string file, string data) : base("test", file, data) { }
        public void ResizeTo(Size size) { OnResizeBegin(EventArgs.Empty); ClientSize = size; OnResizeEnd(EventArgs.Empty); }
        public void RefreshItems() { typeof(FolderForm).GetMethod("Rebuild", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(this, null); }
        protected override bool ShowWithoutActivation { get { return true; } }
        protected override void OnLoad(EventArgs e) { }
        protected override void OnShown(EventArgs e) { }
    }
    class TestAppearanceDialog : FolderAppearanceDialog
    {
        public TestAppearanceDialog(FolderAppearance value, Func<Bitmap> preview) : base(value,new Size(520,392),preview) { }
        protected override bool ShowWithoutActivation { get { return true; } }
    }
    class TestSettingsCard : SettingsCard
    {
        public TestSettingsCard(FolderForm folder) : base(folder,g=>{}) { }
        protected override bool ShowWithoutActivation { get { return true; } }
        protected override void OnLoad(EventArgs e) { }
        protected override void OnShown(EventArgs e) { }
    }
    static void Snapshot(Form form, string path)
    {
        form.StartPosition=FormStartPosition.Manual;form.Location=new Point(-30000,-30000);
        form.Show();form.Update();
        using(var shot=new Bitmap(form.Width,form.Height)) { form.DrawToBitmap(shot,new Rectangle(Point.Empty,form.Size));shot.Save(path); }
        form.Hide();
    }
    static string Config(string file)
    {
        return (string)typeof(FolderForm).GetMethod("ReadFolderFileConfig", BindingFlags.Static | BindingFlags.NonPublic).Invoke(null, new object[] { file });
    }
    [STAThread]
    static void Main(string[] args)
    {
        Application.EnableVisualStyles(); Theme.Load();
        string work = Path.Combine(Path.GetFullPath(args[0]), "appearance-tests-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(work);
        var options = new FolderAppearance();
        Check(options.Width == 0 && options.Height == 0 && options.IconPng == "", "Old files default to automatic size and live preview");
        options.Read("windowwidth", "2147483647"); options.Read("windowheight", "-99");
        Check(options.Width == 1600 && options.Height == 0, "Out-of-range saved size is bounded");
        options.Read("windowwidth", "invalid"); Check(options.Width == 1600, "Malformed dimensions cannot overwrite a valid size");
        Check(options.WindowSize(new Size(400,400),new Size(500,300),2f)==new Size(500,300),"Saved dimensions fit within the screen at high DPI");
        using(var image = new Bitmap(128,64))
        {
            using(var g=Graphics.FromImage(image))g.Clear(Color.Magenta);
            options.IconPng=FolderAppearance.Encode(image);
        }
        using(var icon=options.CustomIcon(256))
        {
            Check(icon.Width==256 && icon.Height==256,"Custom icon normalized to square canvas");
            Check(icon.GetPixel(128,128).R>240 && icon.GetPixel(128,128).B>240,"Custom icon pixels retained");
            Check(icon.GetPixel(128,0).A==0,"Non-square images retain aspect ratio and transparent padding");
        }
        var serialized=new StringBuilder(); options.Write(serialized);
        var loaded=new FolderAppearance(); foreach(var line in serialized.ToString().Split('\n')){var v=line.TrimEnd('\r');int at=v.IndexOf('=');if(at>=0)loaded.Read(v.Substring(0,at),v.Substring(at+1));}
        Check(loaded.Width==options.Width && loaded.IconPng==options.IconPng,"Size and embedded image round-trip through folder config");
        var copy=options.Copy();copy.IconPng="";Check(options.IconPng!="","Cancelling dialog changes cannot mutate original options");
        loaded.IconPng="invalid base64";Check(loaded.CustomIcon(64)==null,"Malformed icon falls back safely");
        loaded.IconPng=new string('A',512*1024+1);Check(loaded.CustomIcon(64)==null,"Oversized icon config rejected");
        string imagePath=Path.Combine(work,"icon.png");
        using(var image=new Bitmap(24,24))image.Save(imagePath);
        string imageData=FolderAppearance.ReadIconFile(imagePath);File.Delete(imagePath);
        using(var icon=new FolderAppearance { IconPng=imageData }.CustomIcon(48))Check(icon!=null,"Deleting source image does not break saved icon");
        string folder=Path.Combine(work,"One.appfolder"), second=Path.Combine(work,"Two.appfolder");
        FolderForm.WriteFolderFile(folder,new Bitmap(256,256),"title=One\r\n");
        FolderForm.WriteFolderFile(second,new Bitmap(256,256),"title=Two\r\n");
        using(var form=new TestFolder(folder,Path.Combine(work,"data")))
        {
            var chosen=new FolderAppearance { Width=520, Height=392, IconPng=options.IconPng };
            form.ApplyAppearance(chosen);
            Check(form.ClientSize==new Size(520,392),"Applying window size relayouts form");
            Check(Config(folder).Contains("customicon="+chosen.IconPng),"Custom icon stored inside actual .appfolder file");
            using(var stream=File.OpenRead(folder))
            using(var bitmap=new FolderAppearance { IconPng=FolderAppearance.ReadIco(stream) }.CustomIcon(256))Check(bitmap.GetPixel(128,128).R>240 && bitmap.GetPixel(128,128).B>240,"Actual desktop ICO uses custom image instead of item grid");
            using(var stream=typeof(FolderFeatureTests).Assembly.GetManifestResourceStream("CubbyIcon"))
            using(var bitmap=new FolderAppearance { IconPng=FolderAppearance.ReadIco(stream) }.CustomIcon(256))Check(bitmap!=null,"Built-in Cubby icon decodes without .NET large-icon bug");
            Theme.Grid3 = !Theme.Grid3;
            form.ApplyAppearance(chosen);
            Check(Config(folder).Contains("customicon="+chosen.IconPng),"Global preview changes retain custom folder icon");
            for(int i=0;i<20;i++)form.PromoItems.Add(new Item { Path="https://example.com/"+i, Label="Test "+i });
            form.RefreshItems();
            Check(form.ClientSize==new Size(520,392),"Adding items preserves selected window size");
            form.ResizeTo(new Size(240,288));
            Check(form.appearance.Width==240 && form.appearance.Height==288,"Resize grip path saves logical dimensions");
            var panel=(Panel)typeof(FolderForm).GetField("grid",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(form);
            Check(panel.Controls.Count==21 && panel.AutoScrollMinSize.Height>panel.Height,"Narrow folder wraps tiles with vertical scrolling");
            foreach(Control tile in panel.Controls)Check(tile.Right<=panel.Width,"Tiles fit within resized folder width");
            Snapshot(form,Path.Combine(work,"resized-folder.png"));
            using(var dialog=new TestAppearanceDialog(chosen,()=>FolderForm.RenderPreview(form.PromoItems,72)))Snapshot(dialog,Path.Combine(work,"folder-options.png"));
            using(var card=new TestSettingsCard(form))Snapshot(card,Path.Combine(work,"settings.png"));
            using(var reopened=new TestFolder(folder,Path.Combine(work,"data2")))
            {
                Check(reopened.ClientSize==new Size(240,288),"Window size survives reopening");
                Check(reopened.appearance.IconPng==chosen.IconPng,"Custom icon survives reopening");
            }
            form.ApplyAppearance(new FolderAppearance());
            Check(!Config(folder).Contains("customicon="),"Live preview reset removes custom image");
            Check(Config(folder).Contains("windowwidth=0"),"Automatic-size reset persisted");
        }
        using(var independent=new TestFolder(second,Path.Combine(work,"data3")))Check(independent.appearance.Width==0 && independent.appearance.IconPng=="","Folder preferences remain independent");
        Console.WriteLine("PASS: "+checks+" folder appearance checks. Only isolated offscreen test windows were used; no installation changes. Test data: "+work);
    }
}
