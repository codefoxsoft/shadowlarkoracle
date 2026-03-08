param (
    [string]$pngPath,
    [string]$icoPath
)
Add-Type -AssemblyName System.Drawing

$img = [System.Drawing.Image]::FromFile($pngPath)
$resized = new-object System.Drawing.Bitmap(256, 256)
$g = [System.Drawing.Graphics]::FromImage($resized)
$g.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
$g.DrawImage($img, 0, 0, 256, 256)
$g.Dispose()
$img.Dispose()

$ms = New-Object System.IO.MemoryStream
$resized.Save($ms, [System.Drawing.Imaging.ImageFormat]::Png)
$pngBytes = $ms.ToArray()
$ms.Dispose()
$resized.Dispose()

$icoFile = [System.IO.File]::OpenWrite($icoPath)
$writer = New-Object System.IO.BinaryWriter($icoFile)

$writer.Write([uint16]0)
$writer.Write([uint16]1)
$writer.Write([uint16]1)

$writer.Write([byte]0)
$writer.Write([byte]0)
$writer.Write([byte]0)
$writer.Write([byte]0)
$writer.Write([uint16]1)
$writer.Write([uint16]32)
$writer.Write([uint32]$pngBytes.Length)
$writer.Write([uint32]22)

$writer.Write($pngBytes)

$writer.Close()
