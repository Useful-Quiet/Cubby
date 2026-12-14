$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.Drawing
$iconDir=Join-Path $PSScriptRoot 'Icons'
New-Item -ItemType Directory -Path $iconDir -Force | Out-Null
$sheet=[Drawing.Image]::FromFile((Join-Path $PSScriptRoot 'CategorySheet.png'))
$names=@('Games','Productivity','Social','System','Media','Creative','Development','Utilities')
$sizes=@(16,24,32,48,64,128,256)
try {
    for($i=0;$i -lt $names.Count;$i++) {
        $rect=[Drawing.RectangleF]::new(($i%4)*$sheet.Width/4,[math]::Floor($i/4)*$sheet.Height/2,$sheet.Width/4,$sheet.Height/2)
        $frames=[Collections.Generic.List[byte[]]]::new()
        foreach($size in (@(512)+$sizes)) {
            $bitmap=[Drawing.Bitmap]::new($size,$size,[Drawing.Imaging.PixelFormat]::Format32bppArgb)
            $g=[Drawing.Graphics]::FromImage($bitmap)
            $memory=[IO.MemoryStream]::new()
            try {
                $g.Clear([Drawing.Color]::Transparent)
                $g.CompositingMode=[Drawing.Drawing2D.CompositingMode]::SourceCopy
                $g.InterpolationMode=[Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
                $g.PixelOffsetMode=[Drawing.Drawing2D.PixelOffsetMode]::HighQuality
                $g.DrawImage($sheet,[Drawing.RectangleF]::new(0,0,$size,$size),$rect,[Drawing.GraphicsUnit]::Pixel)
                if($size -eq 512) { $bitmap.Save((Join-Path $iconDir ($names[$i]+'.png')),[Drawing.Imaging.ImageFormat]::Png) }
                else { $bitmap.Save($memory,[Drawing.Imaging.ImageFormat]::Png);$frames.Add($memory.ToArray()) }
            } finally { $g.Dispose();$bitmap.Dispose();$memory.Dispose() }
        }
        $writer=[IO.BinaryWriter]::new([IO.File]::Create((Join-Path $iconDir ($names[$i]+'.ico'))))
        try {
            $writer.Write([uint16]0);$writer.Write([uint16]1);$writer.Write([uint16]$sizes.Count)
            $offset=6+16*$sizes.Count
            for($j=0;$j -lt $sizes.Count;$j++) {
                $dimension=if($sizes[$j] -eq 256){0}else{$sizes[$j]}
                $writer.Write([byte]$dimension);$writer.Write([byte]$dimension);$writer.Write([uint16]0)
                $writer.Write([uint16]1);$writer.Write([uint16]32)
                $writer.Write([uint32]$frames[$j].Length);$writer.Write([uint32]$offset)
                $offset+=$frames[$j].Length
            }
            foreach($frame in $frames){$writer.Write($frame)}
        } finally { $writer.Dispose() }
    }
} finally { $sheet.Dispose() }
Write-Output 'Created eight PNGs and seven-resolution Windows icons.'
