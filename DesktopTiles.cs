using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

// Tiles are child windows of Explorer's desktop icon view. The .appfolder file
// remains a normal desktop item underneath its tile, so it is still accessible
// if the helper stops. No files are hidden, moved or removed by this feature.
static class DesktopTiles
{
    static readonly Dictionary<string, DesktopTile> tiles = new Dictionary<string, DesktopTile>(StringComparer.OrdinalIgnoreCase);
    static System.Windows.Forms.Timer timer;
    public static Action<string, bool> Open;
    public static void Start()
    {
        if (timer != null) return;
        timer = new System.Windows.Forms.Timer { Interval = 1500 };
        timer.Tick += (s,e) => Sync(); timer.Start();
        Application.ApplicationExit += (s,e) => { timer.Stop(); foreach(var t in tiles.Values) t.Dispose(); tiles.Clear(); };
        Sync();
    }
    public static bool IsDesktopFile(string file)
    {
        if (string.IsNullOrEmpty(file)) return false;
        string parent = Path.GetDirectoryName(Path.GetFullPath(file));
        foreach(var kind in new[] { Environment.SpecialFolder.DesktopDirectory, Environment.SpecialFolder.CommonDesktopDirectory })
            if (string.Equals(parent, Environment.GetFolderPath(kind), StringComparison.OrdinalIgnoreCase)) return true;
        return false;
    }
    internal static FolderAppearance Read(string file)
    {
        var value = new FolderAppearance();
        foreach(var line in FolderForm.ReadFolderFileConfig(file).Split(new[] { '\r','\n' }, StringSplitOptions.RemoveEmptyEntries))
        { int at = line.IndexOf('='); if(at>=0) value.Read(line.Substring(0,at),line.Substring(at+1)); }
        value.IconPng=CategoryIcons.Upgrade(value.IconPng);
        return value;
    }
    public static Size TileDimensions(int footprint, Size spacing)
    {
        int n = footprint == 3 ? 3 : 2;
        int side = Math.Max(72,Math.Min(160,Math.Min(spacing.Width,spacing.Height)))*n;
        return new Size(side, side + (int)Math.Round(side * .14));
    }
    public static Point ClampPosition(Point point, Size size, Size desktop)
    {
        return new Point(Math.Max(0,Math.Min(point.X,Math.Max(0,desktop.Width-size.Width))),Math.Max(0,Math.Min(point.Y,Math.Max(0,desktop.Height-size.Height))));
    }
    public static void SavePosition(string file, Point point)
    {
        var lines = new List<string>();
        foreach(var line in FolderForm.ReadFolderFileConfig(file).Split(new[] { "\r\n","\n" }, StringSplitOptions.RemoveEmptyEntries))
            if(!line.StartsWith("tilex=") && !line.StartsWith("tiley=")) lines.Add(line);
        lines.Add("tilex="+point.X); lines.Add("tiley="+point.Y);
        using(var input=File.OpenRead(file))
        {
            string image = FolderAppearance.ReadIco(input);
            input.Close();
            FolderForm.WriteFolderFile(file,new FolderAppearance { IconPng=image }.CustomIcon(256),string.Join("\r\n",lines)+"\r\n");
        }
    }
    public static void Sync()
    {
        DesktopRecovery.Sync();
        IntPtr host = HoverWatcher.DesktopListView();
        var wanted = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if(host != IntPtr.Zero)
            foreach(var kind in new[] { Environment.SpecialFolder.DesktopDirectory, Environment.SpecialFolder.CommonDesktopDirectory })
            {
                string directory=Environment.GetFolderPath(kind);
                if(string.IsNullOrEmpty(directory)||!Directory.Exists(directory))continue;
                foreach(var file in Directory.GetFiles(directory,"*.appfolder"))
                {
                    try
                    {
                        var appearance=Read(file); if(appearance.TileSize==0)continue;
                        wanted.Add(file);
                        DesktopTile tile;
                        if(tiles.TryGetValue(file,out tile) && !tile.IsDisposed && tile.Host==host) { tile.Reload(appearance); continue; }
                        if(tile!=null)tile.Dispose();
                        IntPtr previous=IntPtr.Zero;
                        try
                        {
                            // Create the child using the desktop's DPI context; never change
                            // the running helper's process-wide awareness with SetParent.
                            previous=SetThreadDpiAwarenessContext(GetWindowDpiAwarenessContext(host));
                            tile=new DesktopTile(host,file,appearance); tiles[file]=tile; tile.Show();
                        }
                        finally { if(previous!=IntPtr.Zero)SetThreadDpiAwarenessContext(previous); }
                    }
                    catch(Exception ex) { HoverWatcher.Log("desktop tile: "+ex.Message); }
                }
            }
        foreach(var key in new List<string>(tiles.Keys)) if(!wanted.Contains(key)) { tiles[key].Dispose(); tiles.Remove(key); }
    }
    [DllImport("user32.dll")] static extern IntPtr GetWindowDpiAwarenessContext(IntPtr h);
    [DllImport("user32.dll")] static extern IntPtr SetThreadDpiAwarenessContext(IntPtr context);
}

class DesktopTile : Form
{
    public readonly IntPtr Host;
    readonly string file;
    readonly bool isolated;
    FolderAppearance appearance;
    Image image;
    DateTime loaded;
    bool pressed, moved;
    bool positioned;
    Point pressPoint, pressPosition;
    readonly System.Windows.Forms.Timer hover = new System.Windows.Forms.Timer { Interval=300 };
    public DesktopTile(IntPtr host,string file,FolderAppearance value,bool isolated=false)
    {
        Host=host;this.file=file;this.isolated=isolated;appearance=value.Copy();
        TopLevel=false;FormBorderStyle=FormBorderStyle.None;ShowInTaskbar=false;AutoScaleMode=AutoScaleMode.None;
        StartPosition=FormStartPosition.Manual;BackColor=Theme.Panel;
        Font=Theme.UiFont(9f);AllowDrop=true;
        SetStyle(ControlStyles.UserPaint|ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer,true);
        hover.Tick+=(s,e)=>{hover.Stop();if(!pressed && Control.MouseButtons==MouseButtons.None && Settings.HoverOpen && DesktopTiles.Open!=null)DesktopTiles.Open(file,true);};
        MouseEnter+=(s,e)=>{if(!pressed)hover.Start();}; MouseLeave+=(s,e)=>hover.Stop();
        DragEnter+=(s,e)=>{e.Effect=e.Data.GetDataPresent(DataFormats.FileDrop)?DragDropEffects.Copy:DragDropEffects.None;};
        DragDrop+=(s,e)=>
        {
            if(!e.Data.GetDataPresent(DataFormats.FileDrop))return;
            using(var folder=new FolderForm("tile-drop",file))folder.AddDropped((string[])e.Data.GetData(DataFormats.FileDrop));
            Reload(DesktopTiles.Read(file));if(DesktopTiles.Open!=null)DesktopTiles.Open(file,false);
        };
        Reload(value);
    }
    protected override bool ShowWithoutActivation { get { return true; } }
    protected override CreateParams CreateParams
    {
        get { var cp=base.CreateParams;cp.Parent=Host;cp.Style=(cp.Style & unchecked((int)~0x80000000))|0x40000000;cp.ExStyle|=0x08000080;return cp; }
    }
    internal static Bitmap LoadImage(string file, FolderAppearance value)
    {
        var custom=value.CustomIcon(512);
        if(custom!=null)return custom;
        using(var stream=File.OpenRead(file))return new FolderAppearance { IconPng=FolderAppearance.ReadIco(stream) }.CustomIcon(512);
    }
    public void Reload(FolderAppearance value)
    {
        if(pressed)return;
        DateTime stamp=File.GetLastWriteTimeUtc(file);
        if(stamp==loaded && appearance.TileSize==value.TileSize)return;
        appearance=value.Copy();loaded=stamp;
        var old=image;
        image=LoadImage(file, appearance);
        if(old!=null)old.Dispose();
        Size=DesktopTiles.TileDimensions(value.TileSize,new Size(GetSystemMetrics(38),GetSystemMetrics(39)));
        Rectangle desktop;GetClientRect(Host,out desktop);
        bool firstPosition=value.TileX==int.MinValue||value.TileY==int.MinValue;
        Point point=firstPosition?(positioned?Location:isolated?new Point(24,24):HoverWatcher.DesktopIconPosition(file)):new Point(value.TileX,value.TileY);
        if(point.X==int.MinValue)point=new Point(24,24);
        Location=DesktopTiles.ClampPosition(point,Size,new Size(desktop.Width,desktop.Height));
        positioned=true;
        if(!isolated)
        {
            if(firstPosition)try{DesktopTiles.SavePosition(file,Location);}catch(Exception ex){HoverWatcher.Log("initial tile position: "+ex.Message);}
            HoverWatcher.PlaceDesktopIcon(file,new Point(Left+16,Top+16));
        }
        using(var shape=FolderForm.Rounded(new RectangleF(0,0,Width,Height),Math.Min(24,Width/8f))) { var oldRegion=Region;Region=new Region(shape);if(oldRegion!=null)oldRegion.Dispose(); }
        Invalidate();
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.Clear(Theme.Panel);e.Graphics.SmoothingMode=SmoothingMode.AntiAlias;e.Graphics.InterpolationMode=InterpolationMode.HighQualityBicubic;
        int margin=Math.Max(2,(int)Math.Round(Width*.02)), label=Height-Width, side=Width-2*margin;
        if(image!=null)e.Graphics.DrawImage(image,new Rectangle((Width-side)/2,margin,side,side));
        TextRenderer.DrawText(e.Graphics,Path.GetFileNameWithoutExtension(file),Font,new Rectangle(6,Height-label,Width-12,label),Theme.Fg,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis|TextFormatFlags.SingleLine);
        using(var pen=new Pen(Theme.Rim))using(var shape=FolderForm.Rounded(new RectangleF(.5f,.5f,Width-1,Height-1),Math.Min(24,Width/8f)))e.Graphics.DrawPath(pen,shape);
    }
    protected override void OnMouseDown(MouseEventArgs e)
    {
        hover.Stop();if(e.Button==MouseButtons.Left){pressed=true;moved=false;pressPoint=Cursor.Position;pressPosition=Location;Capture=true;}base.OnMouseDown(e);
    }
    protected override void OnMouseMove(MouseEventArgs e)
    {
        if(pressed){var now=Cursor.Position;int dx=now.X-pressPoint.X,dy=now.Y-pressPoint.Y;if(Math.Abs(dx)>SystemInformation.DragSize.Width||Math.Abs(dy)>SystemInformation.DragSize.Height)moved=true;
            if(moved){Rectangle desktop;GetClientRect(Host,out desktop);Location=DesktopTiles.ClampPosition(new Point(pressPosition.X+dx,pressPosition.Y+dy),Size,new Size(desktop.Width,desktop.Height));}}
        base.OnMouseMove(e);
    }
    protected override void OnMouseUp(MouseEventArgs e)
    {
        if(e.Button==MouseButtons.Left && pressed)
        {
            pressed=false;Capture=false;
            if(moved){try{DesktopTiles.SavePosition(file,Location);if(!isolated)HoverWatcher.PlaceDesktopIcon(file,new Point(Left+16,Top+16));}catch(Exception ex){HoverWatcher.Log("tile position: "+ex.Message);}}
            else if(DesktopTiles.Open!=null)DesktopTiles.Open(file,false);
        }
        base.OnMouseUp(e);
    }
    protected override void OnMouseCaptureChanged(EventArgs e)
    {
        if(pressed&&!Capture)
        {
            pressed=false;
            if(moved)try{DesktopTiles.SavePosition(file,Location);if(!isolated)HoverWatcher.PlaceDesktopIcon(file,new Point(Left+16,Top+16));}catch(Exception ex){HoverWatcher.Log("tile drag interrupted: "+ex.Message);}
        }
        base.OnMouseCaptureChanged(e);
    }
    protected override void Dispose(bool disposing){if(disposing){hover.Dispose();if(image!=null){image.Dispose();image=null;}}base.Dispose(disposing);}
    [DllImport("user32.dll")] static extern int GetSystemMetrics(int index);
    [DllImport("user32.dll")] static extern bool GetClientRect(IntPtr h,out Rectangle rect);
}
