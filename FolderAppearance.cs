using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Text;
using System.Windows.Forms;

// Per-folder preferences are embedded with the .appfolder data, including the
// custom image itself. Moving/deleting the original image cannot break the icon.
class FolderAppearance
{
    public int Width, Height; // logical pixels; zero means automatic sizing
    public string IconPng = "";
    public FolderAppearance Copy() { return new FolderAppearance { Width = Width, Height = Height, IconPng = IconPng }; }

    public void Read(string key, string value)
    {
        int number;
        if (key == "windowwidth" && int.TryParse(value, out number)) Width = number > 0 ? Math.Max(240, Math.Min(1600, number)) : 0;
        if (key == "windowheight" && int.TryParse(value, out number)) Height = number > 0 ? Math.Max(184, Math.Min(1200, number)) : 0;
        if (key == "customicon" && value.Length <= 512 * 1024) IconPng = value;
    }
    public void Write(StringBuilder text)
    {
        text.AppendLine("windowwidth=" + Width);
        text.AppendLine("windowheight=" + Height);
        if (!string.IsNullOrEmpty(IconPng)) text.AppendLine("customicon=" + IconPng);
    }

    public Size WindowSize(Size automatic, Size available, float scale)
    {
        int width = Width > 0 ? (int)Math.Round(Width * scale) : automatic.Width;
        int height = Height > 0 ? (int)Math.Round(Height * scale) : automatic.Height;
        return new Size(Math.Min(available.Width, Math.Max((int)Math.Round(240 * scale), width)),
                        Math.Min(available.Height, Math.Max((int)Math.Round(184 * scale), height)));
    }

    public static Bitmap Normalize(Image image, int size)
    {
        if (image.Width > 8192 || image.Height > 8192) throw new IOException("Choose an image no larger than 8192 pixels on either side.");
        var bitmap = new Bitmap(size, size, PixelFormat.Format32bppArgb);
        using (var g = Graphics.FromImage(bitmap))
        {
            g.Clear(Color.Transparent);
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            double ratio = Math.Min((double)size / image.Width, (double)size / image.Height);
            int w = Math.Max(1, (int)Math.Round(image.Width * ratio)), h = Math.Max(1, (int)Math.Round(image.Height * ratio));
            g.DrawImage(image, new Rectangle((size - w) / 2, (size - h) / 2, w, h));
        }
        return bitmap;
    }
    public static string Encode(Image image)
    {
        using (var bitmap = Normalize(image, 256))
        using (var stream = new MemoryStream()) { bitmap.Save(stream, ImageFormat.Png); return Convert.ToBase64String(stream.ToArray()); }
    }
    public Bitmap CustomIcon(int size)
    {
        if (string.IsNullOrEmpty(IconPng) || IconPng.Length > 512 * 1024) return null;
        try
        {
            using (var stream = new MemoryStream(Convert.FromBase64String(IconPng)))
            using (var image = Image.FromStream(stream)) return Normalize(image, size);
        }
        catch { return null; } // damaged/older configs retain a usable live preview
    }
    public static string ReadIconFile(string path)
    {
        if (new FileInfo(path).Length > 8 * 1024 * 1024) throw new IOException("Choose an icon or image smaller than 8 MB.");
        if (string.Equals(Path.GetExtension(path), ".ico", StringComparison.OrdinalIgnoreCase))
            using (var stream = File.OpenRead(path)) return ReadIco(stream);
        using (var image = Image.FromFile(path)) return Encode(image);
    }
    public static string ReadIco(Stream stream)
    {
        using (var copy = new MemoryStream())
        {
            stream.CopyTo(copy);
            if (copy.Length > 8 * 1024 * 1024) throw new IOException("Icon is too large.");
            byte[] bytes = copy.ToArray();
            using (var reader = new BinaryReader(new MemoryStream(bytes)))
            {
                if (reader.ReadUInt16() != 0 || reader.ReadUInt16() != 1) throw new IOException("Not a Windows icon file.");
                int count = reader.ReadUInt16(), bestWidth = 0, bestOffset = 0, bestLength = 0;
                if (count == 0 || 6L + 16L * count > bytes.Length) throw new IOException("Invalid icon directory.");
                for (int i = 0; i < count; i++)
                {
                    int width = reader.ReadByte(); if (width == 0) width = 256;
                    reader.ReadByte(); reader.ReadUInt16(); reader.ReadUInt16(); reader.ReadUInt16();
                    uint length = reader.ReadUInt32(), offset = reader.ReadUInt32();
                    if (length < 8 || offset < 6L + 16L * count || (long)offset + length > bytes.Length) continue;
                    // Decode PNG-compressed frames directly: .NET Framework's Icon.ToBitmap
                    // mishandles some 256-pixel icons. Older bitmap frames use a small icon.
                    if (width > bestWidth && bytes[offset] == 137 && bytes[offset + 1] == 80 && bytes[offset + 2] == 78 && bytes[offset + 3] == 71)
                    { bestWidth = width; bestOffset = (int)offset; bestLength = (int)length; }
                }
                if (bestLength > 0)
                    using (var png = new MemoryStream(bytes, bestOffset, bestLength))
                    using (var image = Image.FromStream(png)) return Encode(image);
                using (var icon = new Icon(new MemoryStream(bytes), new Size(48, 48)))
                using (var bitmap = icon.ToBitmap()) return Encode(bitmap);
            }
        }
    }
}

class FolderAppearanceDialog : Form
{
    public FolderAppearance Result;
    readonly NumericUpDown widthBox = new NumericUpDown(), heightBox = new NumericUpDown();
    readonly CheckBox automatic = new CheckBox();
    readonly PictureBox preview = new PictureBox();
    readonly Label iconLabel = new Label();
    readonly Func<Bitmap> livePreview;
    public FolderAppearanceDialog(FolderAppearance value, Size current, Func<Bitmap> livePreview)
    {
        Result = value.Copy(); this.livePreview = livePreview;
        Text = "Folder size and icon"; FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent; MaximizeBox = false; MinimizeBox = false;
        ShowInTaskbar = false; AutoScaleMode = AutoScaleMode.Dpi; Font = SystemFonts.MessageBoxFont;
        ClientSize = new Size(390, 384);
        Controls.Add(new Label { Text = "Folder window size", Left = 18, Top = 18, Width = 350, Height = 22 });
        automatic.Text = "Size automatically to fit the items"; automatic.SetBounds(18, 46, 350, 24);
        automatic.Checked = value.Width == 0 && value.Height == 0; Controls.Add(automatic);
        Controls.Add(new Label { Text = "Width", Left = 18, Top = 84, Width = 55 });
        Controls.Add(new Label { Text = "Height", Left = 200, Top = 84, Width = 55 });
        widthBox.Minimum = 240; widthBox.Maximum = 1600; widthBox.Increment = 20; widthBox.SetBounds(76, 80, 100, 26);
        heightBox.Minimum = 184; heightBox.Maximum = 1200; heightBox.Increment = 20; heightBox.SetBounds(258, 80, 100, 26);
        widthBox.Value = Math.Max(240, Math.Min(1600, value.Width > 0 ? value.Width : current.Width));
        heightBox.Value = Math.Max(184, Math.Min(1200, value.Height > 0 ? value.Height : current.Height));
        Controls.Add(widthBox); Controls.Add(heightBox);
        automatic.CheckedChanged += (s, e) => { widthBox.Enabled = heightBox.Enabled = !automatic.Checked; };
        widthBox.Enabled = heightBox.Enabled = !automatic.Checked;
        Controls.Add(new Label { Text = "You can also drag the folder's lower-right grip.\nSizes are saved separately for each folder.", Left = 18, Top = 116, Width = 350, Height = 40 });
        Controls.Add(new Label { Text = "Desktop folder icon", Left = 18, Top = 168, Width = 350, Height = 22 });
        preview.SetBounds(18, 201, 72, 72); preview.SizeMode = PictureBoxSizeMode.Zoom; Controls.Add(preview);
        iconLabel.SetBounds(108, 199, 265, 30); Controls.Add(iconLabel);
        var choose = new Button { Text = "Choose image...", Left = 108, Top = 231, Width = 126, Height = 29 };
        var cubby = new Button { Text = "Use Cubby icon", Left = 240, Top = 231, Width = 132, Height = 29 };
        var reset = new Button { Text = "Use live preview", Left = 108, Top = 266, Width = 264, Height = 29 };
        Controls.Add(choose); Controls.Add(cubby); Controls.Add(reset);
        choose.Click += (s, e) =>
        {
            using (var picker = new OpenFileDialog { Title = "Choose a folder icon", Filter = "Icons and images|*.ico;*.png;*.jpg;*.jpeg;*.bmp|All files|*.*" })
                if (picker.ShowDialog(this) == DialogResult.OK)
                    try { Result.IconPng = FolderAppearance.ReadIconFile(picker.FileName); RefreshPreview(); }
                    catch (Exception ex) { MessageBox.Show(this, "Couldn't use that image:\n" + ex.Message, "Cubby", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        };
        cubby.Click += (s, e) =>
        {
            using (var stream = typeof(FolderAppearanceDialog).Assembly.GetManifestResourceStream("CubbyIcon"))
                Result.IconPng = FolderAppearance.ReadIco(stream);
            RefreshPreview();
        };
        reset.Click += (s, e) => { Result.IconPng = ""; RefreshPreview(); };
        Controls.Add(new Label { Text = "The image is saved inside the folder file.", Left = 18, Top = 306, Width = 350, Height = 22 });
        var save = new Button { Text = "Save", Left = 204, Top = 342, Width = 80, Height = 28 };
        var cancel = new Button { Text = "Cancel", Left = 292, Top = 342, Width = 80, Height = 28, DialogResult = DialogResult.Cancel };
        save.Click += (s, e) => { Result.Width = automatic.Checked ? 0 : (int)widthBox.Value; Result.Height = automatic.Checked ? 0 : (int)heightBox.Value; DialogResult = DialogResult.OK; Close(); };
        Controls.Add(save); Controls.Add(cancel); AcceptButton = save; CancelButton = cancel;
        RefreshPreview();
    }
    void RefreshPreview()
    {
        var old = preview.Image;
        preview.Image = Result.CustomIcon(72) ?? livePreview();
        if (old != null) old.Dispose();
        iconLabel.Text = string.IsNullOrEmpty(Result.IconPng) ? "Live preview of the folder's items" : "Custom folder icon";
    }
    protected override void Dispose(bool disposing)
    {
        if (disposing && preview.Image != null) { var old = preview.Image; preview.Image = null; old.Dispose(); }
        base.Dispose(disposing);
    }
}

class FolderResizeGrip : Control
{
    public Action BeginSizing;
    public Action FinishSizing;
    bool sizing;
    Point startMouse;
    Size startSize;
    public FolderResizeGrip() { Cursor = Cursors.SizeNWSE; SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true); }
    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.Clear(Theme.Panel);
        using (var pen = new Pen(Theme.Dim, Math.Max(1, Width / 18f)))
            for (int n = 5; n <= 13; n += 4) e.Graphics.DrawLine(pen, Width - n, Height - 3, Width - 3, Height - n);
    }
    protected override void OnMouseDown(MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left && FindForm() != null)
        {
            sizing = true; startMouse = Cursor.Position; startSize = FindForm().ClientSize;
            Capture = true;
            if (BeginSizing != null) BeginSizing();
        }
        base.OnMouseDown(e);
    }
    protected override void OnMouseMove(MouseEventArgs e)
    {
        if (sizing && Capture && FindForm() != null)
        {
            var form = FindForm(); var point = Cursor.Position;
            form.ClientSize = new Size(Math.Max(form.MinimumSize.Width, Math.Min(form.MaximumSize.Width, startSize.Width + point.X - startMouse.X)),
                                       Math.Max(form.MinimumSize.Height, Math.Min(form.MaximumSize.Height, startSize.Height + point.Y - startMouse.Y)));
        }
        base.OnMouseMove(e);
    }
    void Finish()
    {
        if (!sizing) return;
        sizing = false; Capture = false;
        if (FinishSizing != null && FindForm() != null && !FindForm().IsDisposed) FinishSizing();
    }
    protected override void OnMouseUp(MouseEventArgs e) { if (e.Button == MouseButtons.Left) Finish(); base.OnMouseUp(e); }
    protected override void OnMouseCaptureChanged(EventArgs e) { if (!Capture) Finish(); base.OnMouseCaptureChanged(e); }
}
