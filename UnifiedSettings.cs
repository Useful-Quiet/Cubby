using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

// One glass settings surface. Per-folder controls use the same pills, toggles,
// typography and backdrop as the original general settings.
class SettingsCard : Form, IGlassHost, IFolderChild, IDecoHost
{
    readonly FolderForm folder;
    readonly Action<bool> setLook;
    readonly string cubbyIcon;
    GlassBackdrop glass;
    bool folderTab;
    int hot=-1;
    readonly Font titleFont=Theme.UiFont(11f,FontStyle.Regular,true),font=Theme.UiFont(9.5f),small=Theme.UiFont(8.5f);
    readonly Dictionary<int,Rectangle> targets=new Dictionary<int,Rectangle>();
    static int Px(float v){return (int)Math.Round(v*FolderForm.S);}
    public FolderForm Folder { get { return folder; } }
    public int PromoHot { set { hot=value;Invalidate(); } }
    public Rectangle PromoSolidRect { get { return targets.ContainsKey(5)?targets[5]:Rectangle.Empty; } }
    public SettingsCard(FolderForm folder,Action<bool> setLook,bool thisFolder=false)
    {
        this.folder=folder;this.setLook=setLook;folderTab=thisFolder;
        using(var stream=typeof(SettingsCard).Assembly.GetManifestResourceStream("CubbyIcon"))cubbyIcon=FolderAppearance.ReadIco(stream);
        FormBorderStyle=FormBorderStyle.None;StartPosition=FormStartPosition.Manual;ShowInTaskbar=false;TopMost=true;KeyPreview=true;
        BackColor=Theme.Bg;TransparencyKey=Theme.Key;Cursor=Cursors.Hand;
        SetStyle(ControlStyles.OptimizedDoubleBuffer|ControlStyles.AllPaintingInWmPaint|ControlStyles.UserPaint,true);
        BuildLayout();
        new PopupDismissal(this, () => glass, () => !picking && !closing);
    }
    public void SelectFolderTab(){folderTab=true;BuildLayout();KeepOnScreen();Invalidate();}
    void BuildLayout()
    {
        ClientSize=new Size(Px(328),Px(folderTab?574:458));targets.Clear();
        Add(0,14,46,150,34);Add(1,164,46,150,34);
        if(!folderTab)
        {
            Add(2,14,96,300,48);Add(3,14,150,300,48);
            Add(4,14,238,150,36);Add(5,164,238,150,36);
            Add(6,14,324,150,36);Add(7,164,324,150,36);Add(8,14,382,300,36);
        }
        else
        {
            for(int i=0;i<3;i++){Add(10+i,14+i*100,120,100,36);Add(20+i,14+i*100,266,100,36);}
            Add(13,14,193,150,36);Add(14,164,193,150,36);
            Add(23,14,310,300,34);
            Add(30,14,384,300,44);
            Add(31,126,441,40,34);Add(32,274,441,40,34);
            Add(33,126,485,40,34);Add(34,274,485,40,34);
        }
        if(glass!=null&&!glass.IsDisposed)glass.Bounds=Bounds;
    }
    void Add(int key,int x,int y,int w,int h){targets[key]=new Rectangle(Px(x),Px(y),Px(w),Px(h));}
    void KeepOnScreen(){var area=Screen.FromControl(this).WorkingArea;Left=Math.Max(area.Left+8,Math.Min(Left,area.Right-Width-8));Top=Math.Max(area.Top+8,Math.Min(Top,area.Bottom-Height-8));}
    protected override void OnLoad(EventArgs e)
    {
        Opacity=0;base.OnLoad(e);glass=new GlassBackdrop(this,16);glass.Show();glass.Owner=Owner;Owner=glass;
        int round=glass.Rounded?1:2,rim=glass.Rounded?unchecked((int)0xFFFFFFFE):Theme.ToBgr(Theme.Rim),dark=Theme.Light?0:1,off=1;
        try{Native.DwmSetWindowAttribute(Handle,33,ref round,4);Native.DwmSetWindowAttribute(Handle,34,ref rim,4);Native.DwmSetWindowAttribute(Handle,20,ref dark,4);Native.DwmSetWindowAttribute(Handle,3,ref off,4);}catch{}
        KeepOnScreen();
    }
    protected override CreateParams CreateParams{get{var cp=base.CreateParams;cp.ExStyle|=0x80;return cp;}}
    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);if(glass!=null&&!glass.IsDisposed)glass.AnimateIn();
        if(!Settings.Animations){Opacity=1;return;}Anim.Run(140,f=>{if(!IsDisposed)Opacity=Anim.EaseOut(f);});
    }
    protected override void OnLocationChanged(EventArgs e){base.OnLocationChanged(e);if(glass!=null&&!glass.IsDisposed)glass.Bounds=Bounds;}
    bool closing;
    protected override void OnFormClosing(FormClosingEventArgs e){base.OnFormClosing(e);closing=!e.Cancel;}
    protected override void OnKeyDown(KeyEventArgs e){if(e.KeyCode==Keys.Escape)Close();base.OnKeyDown(e);}
    protected override void OnFormClosed(FormClosedEventArgs e){base.OnFormClosed(e);if(glass!=null&&!glass.IsDisposed){Owner=null;glass.Dispose();}}
    bool picking;
    int Hit(Point p){foreach(var target in targets)if(target.Value.Contains(p))return target.Key;return -1;}
    void SetHot(Point p){int value=Hit(p);if(value!=hot){hot=value;Invalidate();}}
    protected override void OnMouseMove(MouseEventArgs e){base.OnMouseMove(e);SetHot(e.Location);}
    protected override void OnMouseLeave(EventArgs e){hot=-1;Invalidate();base.OnMouseLeave(e);}
    protected override void OnMouseUp(MouseEventArgs e){base.OnMouseUp(e);if(e.Button==MouseButtons.Left)Choose(Hit(e.Location));}
    void Choose(int key)
    {
        if (IsDisposed || Disposing || closing || !folder.AcceptsSettings) return;
        if(key==0||key==1){folderTab=key==1;BuildLayout();KeepOnScreen();Invalidate();return;}
        if(!folderTab)
        {
            if(key==8){CheckForUpdates();return;}
            if(key==2&&Installer.IsInstalled)Settings.HoverOpen=!Settings.HoverOpen;
            if(key==3)Settings.Animations=!Settings.Animations;
            if(key==4||key==5){bool value=key==4;if(value!=Theme.Glass){Close();setLook(value);}return;}
            if(key==6||key==7){bool value=key==7;if(value!=Theme.Sharp){Close();folder.SetCorners(value);}return;}
            Invalidate();return;
        }
        var options=folder.appearance.Copy();
        if(key>=10&&key<=12)
        {
            if(key!=10&&!DesktopTiles.IsDesktopFile(folder.FilePath))return;
            options.TileSize=key==10?0:key==11?2:3;
        }
        else if(key==13||key==14)options.PreviewColumns=key==13?2:3;
        else if(key==20)options.IconPng="";
        else if(key==21)
        {
            options.IconPng=cubbyIcon;
        }
        else if(key==22)
        {
            picking=true;folder.HoldSettings(true);
            try
            {
                using(var picker=new OpenFileDialog{Title="Choose a Cubby icon",Filter="Icons and images|*.ico;*.png;*.jpg;*.jpeg;*.bmp|All files|*.*"})
                    if(picker.ShowDialog(this)==DialogResult.OK)options.IconPng=FolderAppearance.ReadIconFile(picker.FileName);else return;
            }
            catch(Exception ex){MessageBox.Show(this,"Couldn't use that image:\n"+ex.Message,"Cubby",MessageBoxButtons.OK,MessageBoxIcon.Warning);return;}
            finally{FinishPicking();}
        }
        else if(key==23)
        {
            picking=true;folder.HoldSettings(true);
            try { using(var picker=new CategoryIconPicker(options.IconPng)) { if(picker.ShowDialog(this)!=DialogResult.OK)return; options.IconPng=picker.SelectedIcon; } }
            finally { FinishPicking(); }
        }
        else if(key==30)
        {
            if(options.Width==0&&options.Height==0){options.Width=(int)Math.Round(folder.ClientSize.Width/FolderForm.S);options.Height=(int)Math.Round(folder.ClientSize.Height/FolderForm.S);}
            else{options.Width=0;options.Height=0;}
        }
        else if(key>=31&&key<=34)
        {
            if(options.Width==0)options.Width=(int)Math.Round(folder.ClientSize.Width/FolderForm.S);
            if(options.Height==0)options.Height=(int)Math.Round(folder.ClientSize.Height/FolderForm.S);
            if(key==31||key==32)options.Width=Math.Max(240,Math.Min(1600,options.Width+(key==31?-32:32)));
            else options.Height=Math.Max(184,Math.Min(1200,options.Height+(key==33?-32:32)));
        }
        else return;
        if (IsDisposed || Disposing || closing || !folder.AcceptsSettings) return;
        folder.ApplyAppearance(options);
        if (!IsDisposed) Invalidate();
    }
    bool updating;
    async void CheckForUpdates()
    {
        if(picking)return;picking=true;updating=true;folder.HoldSettings(true);Invalidate();
        try { await GitHubUpdater.CheckAsync(this); } finally { updating=false;FinishPicking();if(!IsDisposed)Invalidate(); }
    }
    void FinishPicking()
    {
        picking=false;
        bool alive=!IsDisposed && !Disposing && !closing && folder.AcceptsSettings;
        folder.HoldSettings(alive);
        if (alive) Activate();
    }
    public void GlassMouseMove(Point p){SetHot(p);}
    public void GlassMouseDown(MouseEventArgs e){}
    public void GlassMouseUp(MouseEventArgs e){if(e.Button==MouseButtons.Left)Choose(Hit(PointToClient(Cursor.Position)));}
    public void GlassDragOver(DragEventArgs e){e.Effect=DragDropEffects.None;}
    public void GlassDrop(DragEventArgs e){}
    void Label(Graphics g,string text,int y){FolderForm.DrawLabel(g,text,small,new Rectangle(Px(14),Px(y),Width-Px(28),Px(22)),Theme.Dim,false);}
    void Center(Graphics g,string text,Rectangle r,bool selected){if(selected)FolderForm.TextOnColor(g,text,font,Rectangle.Inflate(r,-Px(3),-Px(3)),Color.Black,Theme.Accent);else FolderForm.TextCentered(g,text,font,r,Theme.Fg2);}
    bool Selected(int key)
    {
        var value=folder.appearance;
        return key==0?!folderTab:key==1?folderTab:key==4?Theme.Glass:key==5?!Theme.Glass:key==6?!Theme.Sharp:key==7?Theme.Sharp:
            key==10?value.TileSize==0:key==11?value.TileSize==2:key==12?value.TileSize==3:
            key==13?(value.PreviewColumns==0?!Theme.Grid3:value.PreviewColumns==2):key==14?(value.PreviewColumns==0?Theme.Grid3:value.PreviewColumns==3):key==20?string.IsNullOrEmpty(value.IconPng):key==21?value.IconPng==cubbyIcon:key==22?!string.IsNullOrEmpty(value.IconPng)&&value.IconPng!=cubbyIcon:false;
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        var g=e.Graphics;g.Clear(Theme.Bg);g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        FolderForm.DrawLabel(g,"Settings",titleFont,new Rectangle(Px(14),Px(10),Width-Px(28),Px(28)),Theme.Fg,false);
        if(DecosOn)RequestDecos();else{var list=new List<Deco>();CollectDecos(list);Decor.Paint(g,list);}
        Center(g,"General",targets[0],Selected(0));Center(g,"This Cubby",targets[1],Selected(1));
        if(!folderTab)
        {
            FolderForm.DrawLabel(g,"Open by hovering",font,new Rectangle(Px(14),Px(101),Px(235),Px(22)),Theme.Fg,false);
            Label(g,"Point at a Cubby to open it",122);
            FolderForm.DrawLabel(g,"Animations",font,new Rectangle(Px(14),Px(155),Px(235),Px(22)),Theme.Fg,false);Label(g,"Smooth opening and closing",176);
            Label(g,"Look",210);Center(g,"See-through",targets[4],Selected(4));Center(g,"Solid",targets[5],Selected(5));
            Center(g,updating?"Checking / downloading...":"Check for updates",targets[8],false);
            FolderForm.TextCentered(g,"Version "+typeof(SettingsCard).Assembly.GetName().Version.ToString(3),small,new Rectangle(Px(14),Px(425),Width-Px(28),Px(22)),Theme.Dim);
            Label(g,"Corners",296);Center(g,"Rounded",targets[6],Selected(6));Center(g,"Sharper",targets[7],Selected(7));
        }
        else
        {
            Label(g,"Closed Cubby size",94);Center(g,"Icon",targets[10],Selected(10));Center(g,"2 × 2 tile",targets[11],Selected(11));Center(g,"3 × 3 tile",targets[12],Selected(12));
            Label(g,"Preview grid inside the icon or tile",167);Center(g,"2 × 2",targets[13],Selected(13));Center(g,"3 × 3",targets[14],Selected(14));
            Label(g,string.IsNullOrEmpty(folder.appearance.IconPng)?"Folder icon · live preview":"Folder icon · custom image",240);
            Center(g,"Live",targets[20],Selected(20));Center(g,"Cubby",targets[21],Selected(21));Center(g,"Image…",targets[22],Selected(22));
            Center(g,"Category icons...",targets[23],false);
            Label(g,"Open Cubby window",358);
            FolderForm.DrawLabel(g,"Automatic size",font,new Rectangle(Px(14),Px(394),Px(235),Px(24)),Theme.Fg,false);
            FolderForm.DrawLabel(g,"Width",font,new Rectangle(Px(14),Px(447),Px(100),Px(24)),Theme.Fg,false);
            FolderForm.DrawLabel(g,"Height",font,new Rectangle(Px(14),Px(491),Px(100),Px(24)),Theme.Fg,false);
            int w=folder.appearance.Width>0?folder.appearance.Width:(int)(folder.ClientSize.Width/FolderForm.S),h=folder.appearance.Height>0?folder.appearance.Height:(int)(folder.ClientSize.Height/FolderForm.S);
            FolderForm.TextCentered(g,w.ToString(),font,new Rectangle(Px(166),Px(441),Px(108),Px(34)),Theme.Fg);
            FolderForm.TextCentered(g,h.ToString(),font,new Rectangle(Px(166),Px(485),Px(108),Px(34)),Theme.Fg);
            foreach(int key in new[]{31,32,33,34})Center(g,key==31||key==33?"−":"+",targets[key],false);
            Label(g,DesktopTiles.IsDesktopFile(folder.FilePath)?"Drag the tile to move it on your desktop.":"Place this Cubby on your desktop to use a tile.",535);
        }
    }
    public bool DecosOn{get{return !Decor.Disabled&&glass!=null&&!glass.IsDisposed&&glass.Rounded;}}
    public RectangleF DecoClip{get{return RectangleF.Empty;}}
    bool pending;
    public void RequestDecos(){if(pending||!IsHandleCreated||IsDisposed)return;pending=true;BeginInvoke((Action)(()=>{pending=false;if(DecosOn)glass.UpdateDecos();}));}
    public void CollectDecos(List<Deco> list)
    {
        foreach(var target in targets)
        {
            int key=target.Key;var r=Rectangle.Inflate(target.Value,-Px(2),-Px(2));
            if(key==2||key==3||key==30)
            {
                if(hot==key)list.Add(Deco.Box(target.Value,Px(10),Theme.Ink07));
                var toggle=new Rectangle(target.Value.Right-Px(40),target.Value.Top+Px(12),Px(40),Px(20));
                bool on=key==2?Settings.HoverOpen&&Installer.IsInstalled:key==3?Settings.Animations:folder.appearance.Width==0&&folder.appearance.Height==0;
                list.Add(on?Deco.Box(toggle,toggle.Height/2f,Theme.Accent):Deco.Outline(toggle,toggle.Height/2f,Theme.Dim,Px(1)));
                float k=Px(12),cx=on?toggle.Right-toggle.Height/2f:toggle.X+toggle.Height/2f,cy=toggle.Y+toggle.Height/2f;
                list.Add(Deco.Circle(new RectangleF(cx-k/2,cy-k/2,k,k),on?Color.Black:Theme.Dim,Color.Empty,0));continue;
            }
            list.Add(Selected(key)?Deco.Box(r,r.Height/2f,Theme.Accent):Theme.Glass?Deco.Outline(r,r.Height/2f,hot==key?Theme.Dim:Theme.Ink18,1.2f*FolderForm.S):Deco.Box(r,r.Height/2f,hot==key?Theme.Ink12:Theme.Ink08));
        }
    }
}
