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
    public int TileSize; // 0: normal desktop icon; 2/3: desktop tile footprint
    public int TileX = int.MinValue, TileY = int.MinValue;
    public int PreviewColumns; // zero inherits the previous global preference
    public string IconPng = "";
    public FolderAppearance Copy() { return new FolderAppearance { Width = Width, Height = Height, IconPng = IconPng, TileSize = TileSize, TileX = TileX, TileY = TileY, PreviewColumns = PreviewColumns }; }

    public void Read(string key, string value)
    {
        int number;
        if (key == "windowwidth" && int.TryParse(value, out number)) Width = number > 0 ? Math.Max(240, Math.Min(1600, number)) : 0;
        if (key == "windowheight" && int.TryParse(value, out number)) Height = number > 0 ? Math.Max(184, Math.Min(1200, number)) : 0;
        if (key == "customicon" && value.Length <= 512 * 1024) IconPng = value;
        if (key == "tilesize" && int.TryParse(value, out number)) TileSize = number == 2 || number == 3 ? number : 0;
        if (key == "tilex" && int.TryParse(value, out number)) TileX = number;
        if (key == "tiley" && int.TryParse(value, out number)) TileY = number;
        if (key == "previewcolumns" && int.TryParse(value, out number)) PreviewColumns = number == 2 || number == 3 ? number : 0;
    }
    public void Write(StringBuilder text)
    {
        text.AppendLine("windowwidth=" + Width);
        text.AppendLine("windowheight=" + Height);
        text.AppendLine("tilesize=" + TileSize);
        if (TileX != int.MinValue) text.AppendLine("tilex=" + TileX);
        if (TileY != int.MinValue) text.AppendLine("tiley=" + TileY);
        if (PreviewColumns != 0) text.AppendLine("previewcolumns=" + PreviewColumns);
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
    public static string Encode(Image image, int size = 512)
    {
        using (var bitmap = Normalize(image, size))
        using (var stream = new MemoryStream())
        {
            bitmap.Save(stream, ImageFormat.Png);
            string data = Convert.ToBase64String(stream.ToArray());
            return data.Length > 512 * 1024 && size > 256 ? Encode(image, 256) : data;
        }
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
    public static string ReadIco(Stream stream, int size = 512)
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
                    using (var image = Image.FromStream(png)) return Encode(image, size);
                using (var icon = new Icon(new MemoryStream(bytes), new Size(48, 48)))
                using (var bitmap = icon.ToBitmap()) return Encode(bitmap, size);
            }
        }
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
