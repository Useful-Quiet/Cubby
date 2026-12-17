using System;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Text;
using System.Windows.Forms;

class FolderFeatureTests
{
    sealed class UpdateRequestProbe : GitHubUpdater.Client
    {
        public System.Net.HttpWebRequest Request(string url) { return (System.Net.HttpWebRequest)GetWebRequest(new Uri(url)); }
    }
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
    class TestSettingsCard : SettingsCard
    {
        public TestSettingsCard(FolderForm folder, bool thisCubby = false) : base(folder,g=>{},thisCubby) { }
        protected override bool ShowWithoutActivation { get { return true; } }
        protected override void OnLoad(EventArgs e) { }
        protected override void OnShown(EventArgs e) { }
        public void Pick(int key) { typeof(SettingsCard).GetMethod("Choose",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(this,new object[]{key}); }
    }
    class TestDesktop : Form { protected override bool ShowWithoutActivation { get { return true; } } }
    [System.Runtime.InteropServices.DllImport("user32.dll")] static extern IntPtr GetParent(IntPtr handle);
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
        Application.EnableVisualStyles(); Theme.Apply(false, false);
        var prefs = new System.Collections.Generic.Dictionary<string,int> { { "Glass", 1 }, { "Animations", 0 }, { "SharpCorners", 1 } };
        Func<string,int,int> read = (key, fallback) => prefs.ContainsKey(key) ? prefs[key] : fallback;
        Action<string,int> write = (key, value) => prefs[key] = value;
        Check(!Settings.ResolveGlass(read, write) && prefs["Glass"] == 0, "Existing glass preference migrates to solid");
        Check(prefs["GlassBeforeSolidMigration"] == 1 && prefs["Animations"] == 0 && prefs["SharpCorners"] == 1, "Migration retains old glass choice and unrelated settings");
        Check(!Settings.ResolveGlass(read, (key,value) => { throw new Exception("Repeated migration write"); }), "Migration is idempotent");
        prefs.Clear();
        Check(!Settings.ResolveGlass(read, write) && prefs["Glass"] == 0, "New users default to solid");
        Theme.Apply(false, true); Check(!Theme.Glass && Theme.Bg == Theme.Panel, "Dark theme rejects glass requests");
        Theme.Apply(true, true); Check(!Theme.Glass && Theme.Bg == Theme.Panel, "Light theme rejects glass requests");
        Theme.Apply(false, false);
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
        options.TileSize=3;options.TileX=41;options.TileY=82;options.PreviewColumns=3;
        serialized.Clear();options.Write(serialized);var tiled=new FolderAppearance();
        foreach(var line in serialized.ToString().Split('\n')){var v=line.TrimEnd('\r');int at=v.IndexOf('=');if(at>=0)tiled.Read(v.Substring(0,at),v.Substring(at+1));}
        Check(tiled.TileSize==3&&tiled.TileX==41&&tiled.TileY==82&&tiled.PreviewColumns==3,"Closed tile size, position and preview grid round-trip");
        Check(tiled.Copy().TileSize==3&&tiled.Copy().PreviewColumns==3,"Editing preferences preserves tile and preview settings");
        tiled.Read("tilesize","500");Check(tiled.TileSize==0,"Invalid tile footprint safely falls back to normal icon");
        Check(DesktopTiles.TileDimensions(2,new Size(80,96))==new Size(160,182),"2 by 2 closed tile has proportional image and caption regions");
        Check(DesktopTiles.TileDimensions(3,new Size(80,96))==new Size(240,274),"3 by 3 closed tile keeps the same image to caption ratio");
        Check(Path.GetFileName(Installer.Dir)=="Cubby" && Path.GetFileName(CubbyStorage.ConfigDirectory)=="Cubby" && Path.GetFileName(Path.GetDirectoryName(ManagedShortcuts.Root))=="Cubby","New install, settings and managed storage directories use Cubby");
        string legacy=Path.Combine(work,"legacy"), migrated=Path.Combine(work,"migrated.txt");Directory.CreateDirectory(legacy);
        File.WriteAllText(Path.Combine(legacy,"old.txt"),"title=Legacy");
        CubbyStorage.CopyLegacyConfigFrom(legacy,"old",migrated);
        Check(File.ReadAllText(migrated)=="title=Legacy" && File.Exists(Path.Combine(legacy,"old.txt")),"Legacy configuration copied without deleting original");
        File.WriteAllText(migrated,"title=New");CubbyStorage.CopyLegacyConfigFrom(legacy,"old",migrated);
        Check(File.ReadAllText(migrated)=="title=New","Migration never overwrites current settings");
        string installedIcons=Path.Combine(work,"installed-icons");CategoryIcons.Install(installedIcons);
        foreach(var name in CategoryIcons.Names)
        {
            using(var stream=File.OpenRead(Path.Combine(installedIcons,name+".ico")))
                using(var installed=new FolderAppearance { IconPng=FolderAppearance.ReadIco(stream) }.CustomIcon(256))
                    Check(installed!=null,"Installed category ICO decodes: "+name);
            using(var stream=typeof(CategoryIcons).Assembly.GetManifestResourceStream("Category."+name))
                Check(CategoryIcons.Upgrade(FolderAppearance.ReadIco(stream,256))==CategoryIcons.Read(name),"Legacy category artwork upgrades to original high resolution: "+name);
            using(var stream=new MemoryStream(Convert.FromBase64String(CategoryIcons.Read(name))))
            using(var png=Image.FromStream(stream))Check(png.Width==512,"Category source retains 512-pixel artwork: "+name);
        }
        using(var picker=new CategoryIconPicker(CategoryIcons.Read("Games")))
        {
            Snapshot(picker,Path.Combine(work,"category-picker.png"));
            picker.Show();
            foreach(Control control in picker.Controls)if(control is Button && control.Text=="Social")((Button)control).PerformClick();
            Check(picker.SelectedIcon==CategoryIcons.Read("Social"),"Category gallery selects the chosen embedded artwork");
        }
        using(var solid=new Bitmap(64,64))
        {
            using(var g=Graphics.FromImage(solid))g.Clear(Color.Magenta);
            var apps=new System.Collections.Generic.List<Item>();for(int i=0;i<9;i++)apps.Add(new Item { Icon=solid });
            foreach(int columns in new[]{2,3})
            using(var preview=FolderForm.RenderPreview(apps,256,columns))
            {
                int left=256,right=-1,top=256,bottom=-1,area=0;
                for(int y=0;y<256;y++)for(int x=0;x<256;x++)
                { var c=preview.GetPixel(x,y);if(c.R>240&&c.B>240&&c.G<16){left=Math.Min(left,x);right=Math.Max(right,x);top=Math.Min(top,y);bottom=Math.Max(bottom,y);area++;} }
                Check(Math.Abs(left-18)<=1&&Math.Abs(top-18)<=1&&Math.Abs(right-237)<=1&&Math.Abs(bottom-237)<=1,"Both preview grids use the same tight outer envelope: "+columns);
                Check(area>40000&&area<44000,"Both grids devote consistent area to app icons: "+columns);
                preview.Save(Path.Combine(work,"preview-"+columns+".png"));
            }
        }
        Check(DesktopTiles.ClampPosition(new Point(1000,-12),new Size(240,288),new Size(800,600))==new Point(560,0),"Tile dragging cannot place it outside desktop bounds");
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
            chosen.TileSize=2;chosen.PreviewColumns=3;form.ApplyAppearance(chosen);
            DesktopTiles.SavePosition(folder,new Point(17,31));
            var savedTile=DesktopTiles.Read(folder);
            Check(savedTile.TileSize==2&&savedTile.TileX==17&&savedTile.TileY==31,"Dragged tile position persists in the existing folder file");
            Check(savedTile.IconPng==chosen.IconPng&&Config(folder).Contains("windowwidth=520"),"Moving the closed tile retains its icon and open-window dimensions");
            Check((File.GetAttributes(folder)&FileAttributes.Hidden)==0,"Large tile never hides the original folder file");
            using(var host=new TestDesktop { StartPosition=FormStartPosition.Manual,Location=new Point(-30000,-30000),ClientSize=new Size(800,600),ShowInTaskbar=false })
            {
                host.Show();
                using(var tile=new DesktopTile(host.Handle,folder,savedTile,true))
                {
                    tile.Show();tile.Update();
                    Check(GetParent(tile.Handle)==host.Handle&&!tile.TopLevel,"Large tile is a child of its desktop surface, not a floating topmost window");
                    Check(tile.Width>=144&&tile.Height>=144,"Closed tile actually renders larger than a standard icon");
                    using(var shot=new Bitmap(tile.Width,tile.Height)){tile.DrawToBitmap(shot,new Rectangle(Point.Empty,tile.Size));shot.Save(Path.Combine(work,"closed-tile.png"));}
                }
                foreach(int footprint in new[]{2,3})foreach(int columns in new[]{2,3})
                {
                    var fixture=new FolderAppearance { TileSize=footprint,PreviewColumns=columns };
                    using(var preview=FolderForm.RenderPreview(new System.Collections.Generic.List<Item>(),256,columns))FolderForm.WriteFolderFile(folder,preview,"tilesize="+footprint+"\r\npreviewcolumns="+columns+"\r\n");
                    using(var tile=new DesktopTile(host.Handle,folder,fixture,true))
                    using(var shot=new Bitmap(tile.Width,tile.Height))
                    { tile.Show();tile.DrawToBitmap(shot,new Rectangle(Point.Empty,tile.Size));shot.Save(Path.Combine(work,"tile-"+footprint+"-grid-"+columns+".png")); }
                }
            }
            form.ApplyAppearance(chosen);
            using(var card=new TestSettingsCard(form,true))
            {
                card.Pick(13);Check(form.appearance.PreviewColumns==2,"Unified settings change the per-folder preview grid");
                card.Pick(21);Check(!string.IsNullOrEmpty(form.appearance.IconPng),"Unified settings choose the embedded Cubby icon");
                card.Pick(20);Check(form.appearance.IconPng=="","Unified settings restore the live preview");
                card.Pick(32);Check(form.appearance.Width==552,"Unified settings adjust open window dimensions");
                card.Pick(30);Check(form.appearance.Width==0&&form.appearance.Height==0,"Unified settings restore automatic open-window sizing");
            }
            form.ApplyAppearance(chosen);
            for(int i=0;i<20;i++)form.PromoItems.Add(new Item { Path="https://example.com/"+i, Label="Test "+i });
            form.RefreshItems();
            Check(form.ClientSize==new Size(520,392),"Adding items preserves selected window size");
            form.ResizeTo(new Size(240,288));
            Check(form.appearance.Width==240 && form.appearance.Height==288,"Resize grip path saves logical dimensions");
            var panel=(Panel)typeof(FolderForm).GetField("grid",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(form);
            Check(panel.Controls.Count==21 && panel.AutoScrollMinSize.Height>panel.Height,"Narrow folder wraps tiles with vertical scrolling");
            foreach(Control tile in panel.Controls)Check(tile.Right<=panel.Width,"Tiles fit within resized folder width");
            Snapshot(form,Path.Combine(work,"resized-folder.png"));
            using(var card=new TestSettingsCard(form,true))Snapshot(card,Path.Combine(work,"folder-options.png"));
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
        // Reproduce the logged failure: a queued settings action after its folder closed.
        string beforeClosed=Config(second);
        using(var closed=new TestFolder(second,Path.Combine(work,"closed-data")))
        using(var card=new TestSettingsCard(closed,true))
        {
            closed.Dispose();closed.ApplyAppearance(new FolderAppearance { Width=800 });card.Pick(32);
            Check(Config(second)==beforeClosed,"Late settings action on disposed folder is harmless and cannot rewrite its file");
        }
        using(var alive=new TestFolder(second,Path.Combine(work,"modal-data")))
        {
            var card=new TestSettingsCard(alive,true);alive.HoldSettings(true);card.Dispose();
            typeof(SettingsCard).GetMethod("FinishPicking",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(card,null);
            Check(!(bool)typeof(FolderForm).GetField("busy",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(alive),"Closing settings while picker returns releases click-away protection");
        }
        using(var popup=new TestDesktop { StartPosition=FormStartPosition.Manual,Location=new Point(-30000,-30000) })
        using(var glass=new TestDesktop { StartPosition=FormStartPosition.Manual,Location=new Point(-30000,-30000) })
        {
            popup.Show();glass.Show();bool picking=true;
            using(var watcher=new PopupDismissal(popup,()=>glass,()=>!picking))
            {
                Check(!PopupDismissal.ShouldDismiss(popup,glass,popup.Handle),"Popup retains focus on its own window");
                Check(!PopupDismissal.ShouldDismiss(popup,glass,glass.Handle),"Popup retains focus on its glass layer");
                Check(!PopupDismissal.ShouldDismiss(popup,glass,IntPtr.Zero),"Transient foreground changes do not prematurely close popup");
                watcher.Check(new IntPtr(12345));Check(!popup.IsDisposed,"Modal image selection suppresses click-away dismissal");
                picking=false;watcher.Check(new IntPtr(12345));Check(popup.IsDisposed,"Clicking another application dismisses popup even if ActiveForm is stale");
            }
        }
        string highResFile=Path.Combine(work,"high-res.appfolder");
        using(var fine=new Bitmap(512,512))
        {
            for(int y=0;y<512;y++)for(int x=0;x<512;x++)fine.SetPixel(x,y,(x+y)%2==0?Color.White:Color.Black);
            var sharp=new FolderAppearance { IconPng=FolderAppearance.Encode(fine),TileSize=3 };
            Check(CategoryIcons.Upgrade(sharp.IconPng)==sharp.IconPng,"Custom artwork is never replaced during category upgrade");
            using(var stream=new MemoryStream(Convert.FromBase64String(sharp.IconPng)))
            using(var png=Image.FromStream(stream))Check(png.Width==512,"Embedded custom artwork preserves full 512-pixel resolution");
            var config=new StringBuilder();sharp.Write(config);
            using(var red=new Bitmap(256,256)){using(var g=Graphics.FromImage(red))g.Clear(Color.Red);FolderForm.WriteFolderFile(highResFile,red,config.ToString());}
            var saved=DesktopTiles.Read(highResFile);
            using(var rendered=DesktopTile.LoadImage(highResFile,saved))
            {
                Check(rendered.GetPixel(100,100).R>240 && rendered.GetPixel(101,100).R<16,"Large tile uses original sharp pixels instead of enlarging desktop ICO");
            }
        }
        using(var independent=new TestFolder(second,Path.Combine(work,"data3")))Check(independent.appearance.Width==0 && independent.appearance.IconPng=="","Folder preferences remain independent");
        string recoveryDesktop=Path.Combine(work,"observed-desktop"),recoveryStore=Path.Combine(work,"observed-managed"),recoveryRecords=Path.Combine(work,"observed-records");
        Directory.CreateDirectory(recoveryDesktop);Directory.CreateDirectory(recoveryStore);
        string recoveryShortcut=Path.Combine(recoveryStore,"Game.lnk");File.WriteAllText(recoveryShortcut,"test shortcut");
        string observed=Path.Combine(recoveryDesktop,"Observed.appfolder");File.WriteAllText(observed,"test Cubby");
        var journal=new ShortcutRecovery(recoveryRecords,new[]{recoveryStore},new[]{recoveryDesktop});string journalId=ShortcutRecovery.IdFor(observed);
        journal.Remember(journalId,observed,new[]{recoveryShortcut});
        using(var tracked=new FileStream(observed,FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete))
        {
            string renamed=Path.Combine(recoveryDesktop,"Renamed.appfolder");File.Move(observed,renamed);
            string found=DesktopRecovery.PathForHandle(tracked);
            Check(string.Equals(found,renamed,StringComparison.OrdinalIgnoreCase),"Native tracking follows a desktop Cubby rename");
            Check(!DesktopRecovery.TryRecover(journal,journal.Read(journalId),found,TimeSpan.FromSeconds(10))&&!File.Exists(Path.Combine(recoveryDesktop,"Game.lnk")),"Rename updates recovery location without restoring shortcuts");
            string moved=Path.Combine(work,"Moved-off-desktop.appfolder");File.Move(renamed,moved);found=DesktopRecovery.PathForHandle(tracked);
            Check(!DesktopRecovery.TryRecover(journal,journal.Read(journalId),found,TimeSpan.FromSeconds(10))&&journal.Read(journalId).Desktop=="","Moving a Cubby off desktop does not trigger deletion recovery");
            File.Move(moved,observed);journal.Remember(journalId,observed,new[]{recoveryShortcut});
            File.Delete(observed);
            Check(!DesktopRecovery.TryRecover(journal,journal.Read(journalId),null,TimeSpan.FromSeconds(1)),"Brief missing files during save/replace do not restore shortcuts");
            Check(DesktopRecovery.TryRecover(journal,journal.Read(journalId),null,TimeSpan.FromSeconds(5))&&File.Exists(Path.Combine(recoveryDesktop,"Game.lnk")),"Permanent desktop deletion restores shortcut after grace period");
        }
        File.WriteAllText(observed,"new Cubby");journal.Remember(journalId,observed,new[]{recoveryShortcut});
        string recycleFolder=Path.Combine(work,"$Recycle.Bin","fixture");Directory.CreateDirectory(recycleFolder);string recycled=Path.Combine(recycleFolder,"recycled.appfolder");File.Move(observed,recycled);
        Check(DesktopRecovery.TryRecover(journal,journal.Read(journalId),recycled,TimeSpan.FromSeconds(5)),"A Recycle Bin move restores shortcuts even though the Cubby bytes still exist");
        using(var client=new UpdateRequestProbe())
        {
            foreach(string url in new[]{"https://api.github.com/repositories/1495425085","https://api.github.com/repos/Useful-Quiet/Cubby/releases/latest","https://github.com/Useful-Quiet/Cubby/releases/download/v0.5.6/Cubby-0.5.6.zip"})
            {
                // Each request must be independent of headers left on the reusable client.
                client.Headers.Clear();
                var request=client.Request(url);
                Check(request.UserAgent=="Cubby/"+typeof(GitHubUpdater).Assembly.GetName().Version,"Updater User-Agent applied to successive actual request "+url);
                Check(request.Accept=="application/vnd.github+json","Updater Accept applied to successive actual request "+url);
                Check(request.Timeout==20000,"Updater preserves timeout on successive request "+url);
                request.Abort();
            }
        }
        string releaseVersion=Assembly.GetExecutingAssembly().GetName().Version.ToString(3);
        var serializer=new System.Web.Script.Serialization.JavaScriptSerializer();
        Func<byte[],string> digest=bytes=>{using(var sha=System.Security.Cryptography.SHA256.Create())return "sha256:"+BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-","").ToLowerInvariant();};
        byte[] updateZip;
        using(var zipBytes=new MemoryStream())
        {
            using(var zip=new System.IO.Compression.ZipArchive(zipBytes,System.IO.Compression.ZipArchiveMode.Create,true))
            { var entry=zip.CreateEntry("Cubby-"+releaseVersion+"/Cubby.exe");using(var target=entry.Open())using(var input=File.OpenRead(Assembly.GetExecutingAssembly().Location))input.CopyTo(target);var ignored=zip.CreateEntry("../../ignored.txt");using(var writer=new StreamWriter(ignored.Open()))writer.Write("must not extract"); }
            updateZip=zipBytes.ToArray();
        }
        var release=new GitHubUpdater.Release { tag_name="v"+releaseVersion,assets=new[]{new GitHubUpdater.Asset { name="Cubby-"+releaseVersion+".zip",browser_download_url="https://github.com/dlee0864/Cubby/releases/download/v"+releaseVersion+"/Cubby-"+releaseVersion+".zip",digest=digest(updateZip),size=updateZip.Length }} };
        var update=GitHubUpdater.Parse(serializer.Serialize(release),new Version(0,4,2,0));
        Check(update!=null&&update.Version==new Version(releaseVersion),"Updater accepts newer release in the user's repository");
        Check(GitHubUpdater.Parse(serializer.Serialize(release),Assembly.GetExecutingAssembly().GetName().Version)==null,"Updater never downgrades or reinstalls the same version");
        release.prerelease=true;Check(GitHubUpdater.Parse(serializer.Serialize(release),new Version(0,4,2,0))==null,"Updater skips prereleases");release.prerelease=false;
        release.assets[0].browser_download_url="https://github.com/someone/Other/releases/download/v0.5.0/Cubby-0.5.0.zip";
        bool updateRejected=false;try{GitHubUpdater.Parse(serializer.Serialize(release),new Version(0,4,2,0));}catch(IOException){updateRejected=true;}
        Check(updateRejected,"Updater rejects assets outside the specified repository");
        release.assets[0].browser_download_url="https://github.com/dlee0864/Cubby/releases/download/v"+releaseVersion+"/Cubby-"+releaseVersion+".zip";
        update=GitHubUpdater.Parse(serializer.Serialize(release),new Version(0,4,2,0));
        foreach(string repository in new[]{GitHubUpdater.Repository,GitHubUpdater.DestinationRepository})
        {
            Check(GitHubUpdater.ValidateIdentity("{\"id\":1495425085,\"full_name\":\""+repository+"\"}")==repository,"Stable repository identity accepts "+repository);
            release.assets[0].browser_download_url="https://github.com/"+repository+"/releases/download/v"+releaseVersion+"/Cubby-"+releaseVersion+".zip";
            Check(GitHubUpdater.Parse(serializer.Serialize(release),new Version(0,4,2,0))!=null,"Updater accepts authorized migration asset "+repository);
        }
        foreach(string identity in new[]{"{\"id\":1,\"full_name\":\"dlee0864/Cubby\"}","{\"id\":1495425085,\"full_name\":\"someone/Cubby\"}"})
        {
            bool rejected=false;try{GitHubUpdater.ValidateIdentity(identity);}catch(IOException){rejected=true;}Check(rejected,"Updater rejects unexpected repository identity");
        }
        string validUrl=release.assets[0].browser_download_url;
        foreach(string invalidUrl in new[]{validUrl.Replace("https:","http:"),validUrl.Replace("github.com/","github.com.evil/"),validUrl.Replace("github.com/","github.com:444/"),validUrl.Replace("github.com/","user@github.com/"),validUrl.Replace("/Cubby/","/Cubby-other/"),validUrl+"?other=1",validUrl+"#fragment"})
        {
            release.assets[0].browser_download_url=invalidUrl;
            bool rejected=false;try{GitHubUpdater.Parse(serializer.Serialize(release),new Version(0,4,2,0));}catch(IOException){rejected=true;}Check(rejected,"Updater rejects unauthorized URL "+invalidUrl);
        }
        release.assets[0].browser_download_url=validUrl;
        foreach(string invalidDigest in new[]{"sha256:bad",new string('z',71),"sha256:"+new string('z',64)})
        {
            release.assets[0].digest=invalidDigest;bool rejected=false;try{GitHubUpdater.Parse(serializer.Serialize(release),new Version(0,4,2,0));}catch(IOException){rejected=true;}Check(rejected,"Updater rejects malformed digest");
        }
        release.assets[0].digest=digest(updateZip);
        release.assets[0].size=0;bool invalidSize=false;try{GitHubUpdater.Parse(serializer.Serialize(release),new Version(0,4,2,0));}catch(IOException){invalidSize=true;}Check(invalidSize,"Updater rejects empty package metadata");release.assets[0].size=updateZip.Length;
        release.tag_name="invalid";bool invalidVersion=false;try{GitHubUpdater.Parse(serializer.Serialize(release),new Version(0,4,2,0));}catch(IOException){invalidVersion=true;}Check(invalidVersion,"Updater rejects malformed release version");release.tag_name="v"+releaseVersion;
        update=GitHubUpdater.Parse(serializer.Serialize(release),new Version(0,4,2,0));
        var mismatched=new GitHubUpdater.Update { Version=new Version(99,0,0),Asset=update.Asset };
        bool wrongVersion=false;try{GitHubUpdater.Stage(updateZip,mismatched,Path.Combine(work,"wrong-version"));}catch(IOException){wrongVersion=true;}Check(wrongVersion&&!File.Exists(Path.Combine(work,"wrong-version","Cubby.exe")),"Updater rejects and removes mismatched executable");
        Check(GitHubUpdater.Parse(serializer.Serialize(release),new Version(0,5,5,0))!=null,"Migration candidate metadata selects a genuinely newer version than installed 0.5.5");
        Check(GitHubUpdater.Parse(serializer.Serialize(release),new Version(0,5,6,0))!=null,"Final migration candidate is newer than the corrected 0.5.6 updater");
        string staged=GitHubUpdater.Stage(updateZip,update,Path.Combine(work,"staged-update"));
        Check(File.Exists(staged)&&!File.Exists(Path.Combine(work,"ignored.txt")),"Verified update extracts only the executable to a fixed safe filename");
        updateZip[0]^=1;updateRejected=false;try{GitHubUpdater.Stage(updateZip,update,Path.Combine(work,"corrupt-update"));}catch(IOException){updateRejected=true;}
        Check(updateRejected&&!Directory.Exists(Path.Combine(work,"corrupt-update")),"Corrupt update is rejected before extraction or replacement");
        string exportDesktop=Path.Combine(work,"export-desktop"),exportStore=Path.Combine(work,"export-backups");Directory.CreateDirectory(exportDesktop);Directory.CreateDirectory(exportStore);
        string exportSource=Path.Combine(exportStore,"App.lnk");File.WriteAllText(exportSource,"independent shortcut bytes");
        string exported=DesktopTransfer.Export(exportSource,"App",exportDesktop);
        Check(ManagedShortcuts.SameBytes(exportSource,exported)&&File.Exists(exportSource),"Move to Desktop copies and verifies shortcut while preserving shared backup");
        Check(DesktopTransfer.Export(exportSource,"App",exportDesktop)==exported,"Retry reuses identical desktop shortcut");
        File.WriteAllText(exported,"different existing shortcut");string conflict=DesktopTransfer.Export(exportSource,"App",exportDesktop);
        Check(conflict!=exported&&File.ReadAllText(exported)=="different existing shortcut","Move to Desktop preserves name conflicts");
        string webShortcut=DesktopTransfer.Export("https://example.com/","Example website",exportDesktop);
        Check(Path.GetExtension(webShortcut)==".url"&&File.ReadAllText(webShortcut).Contains("URL=https://example.com/"),"Website entry becomes a desktop internet shortcut");
        string documentSource=Path.Combine(work,"Keep document.txt");File.WriteAllText(documentSource,"document contents");
        string documentShortcut=DesktopTransfer.Export(documentSource,"My document",exportDesktop);
        Check(Path.GetExtension(documentShortcut)==".lnk"&&File.ReadAllText(documentSource)=="document contents","Document entry creates a link without relocating the document");
        string exportCubby=Path.Combine(work,"export.appfolder");
        FolderForm.WriteFolderFile(exportCubby,new Bitmap(256,256),"title=Export\r\nitem="+exportSource+"|App\r\n");
        using(var movingFolder=new TestFolder(exportCubby,Path.Combine(work,"export-data")))
        {
            var selected=movingFolder.PromoItems[0];
            Check(movingFolder.MoveItemToDesktop(selected,exportDesktop)&&movingFolder.PromoItems.Count==0,"Move to Desktop removes the chosen item after successful export and Cubby save");
            Check(!Config(exportCubby).Contains("item="+selected.Path+"|"),"Move to Desktop persists item removal in the Cubby file");
            var missingItem=new Item { Path=Path.Combine(work,"missing-target.exe"),Label="Missing" };movingFolder.PromoItems.Add(missingItem);
            bool exportFailed=false;try{movingFolder.MoveItemToDesktop(missingItem,exportDesktop);}catch(IOException){exportFailed=true;}
            Check(exportFailed&&movingFolder.PromoItems.Contains(missingItem),"Failed desktop export retains the Cubby item");
        }
        string blockedCubby=Path.Combine(work,"blocked-export.appfolder");FolderForm.WriteFolderFile(blockedCubby,new Bitmap(256,256),"title=Blocked\r\nitem="+exportSource+"|App\r\n");
        using(var movingFolder=new TestFolder(blockedCubby,Path.Combine(work,"blocked-export-data")))
        using(var lockedFile=new FileStream(blockedCubby,FileMode.Open,FileAccess.Read,FileShare.Read))
        {
            var selected=movingFolder.PromoItems[0];bool saveFailed=false;try{movingFolder.MoveItemToDesktop(selected,exportDesktop);}catch(IOException){saveFailed=true;}
            Check(saveFailed&&movingFolder.PromoItems.Contains(selected)&&File.Exists(selected.Path),"Cubby save failure retains item and managed backup after desktop export");
        }
        Console.WriteLine("PASS: "+checks+" folder appearance checks. Only isolated offscreen test windows were used; no installation changes. Test data: "+work);
    }
}
