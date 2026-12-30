# Tiny pixel sprites. Mirror the left half, then add an asymmetric flame.
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
$palette = @{
    k = '211732'; v = '43305b'; w = 'fff6dd'; s = 'eeb6a6'
    p = 'fa7960'; r = 'ed3944'; d = '9c2140'; g = 'ffb53c'; y = 'fff391'
}
$large = @(
    '............'
    '............'
    '..kk........'
    '.kwwk.......'
    '.kwwwk......'
    '.kwpwwk...kk'
    '.kwppwwkkkww'
    '.kwrppwwwwww'
    '.ksrrpwwwwww'
    '.ksrwwwwwwww'
    '.kwwwwwwwwww'
    '.kwwwrrwwwww'
    'kwwwwwrwwwww'
    'kwwwwkkkwwww'
    'kswwwkkkwwww'
    '.kswwkkkwwww'
    '..ksswwwwwkk'
    '...kksswwwwk'
    '....krksswww'
    '...kgrrkkkkk'
    '..kgrrrrrrrr'
    '..krrkkddddd'
    '..kkk..kkkkk'
    '............'
)
$small = @(
    '........','..k.....','.kwk....','.kwwk..k',
    '.kwpwkkw','.kprwwww','.kwwwwww','kwwwrwww',
    'kwwkkwww','kswkkwww','.kswwwkk','..ksswww',
    '..krkkkk','.kgrrrrr','.krkkkkk','.kk.....'
)
function New-FoxBitmap([int]$size) {
    $rows = if ($size -le 32 -or $size -eq 64) { $small } else { $large }
    $pixels = foreach ($row in $rows) {
        $other = $row.ToCharArray()
        [Array]::Reverse($other)
        $row + (-join $other)
    }
    if ($rows.Length -eq 24) {
        $flame = @('...kk..','..krk..','.krgkk.','kkrggrk','krgygrk','.kryrk.','..kkk..')
        $start = 9
    } else {
        $flame = @('..kk.','.krk.','krgrk','kryrk','.kkk.')
        $start = 6
    }
    for ($y=0; $y -lt $flame.Length; $y++) {
        $pixels[$y] = $pixels[$y].Remove($start,$flame[$y].Length).Insert($start,$flame[$y])
    }
    $bmp = [Drawing.Bitmap]::new($size,$size)
    for ($y=0; $y -lt $size; $y++) {
        for ($x=0; $x -lt $size; $x++) {
            $key = [string]$pixels[[Math]::Floor($y*$rows.Length/$size)][[Math]::Floor($x*$rows.Length/$size)]
            if ($palette.ContainsKey($key)) {
                $bmp.SetPixel($x,$y,[Drawing.ColorTranslator]::FromHtml('#'+$palette[$key]))
            }
        }
    }
    return $bmp
}
$sizes = 16,24,32,48,64,96,256
$root = Split-Path $PSScriptRoot
$ico = [IO.BinaryWriter]::new([IO.File]::Create("$root\assets\Fox.ico"))
try {
    $ico.Write([uint16]0)
    $ico.Write([uint16]1)
    $ico.Write([uint16]$sizes.Length)
    $offset = 6 + 16 * $sizes.Length
    $images = [Collections.Generic.List[byte[]]]::new()
    foreach ($n in $sizes) {
        $bmp = New-FoxBitmap $n
        $data = [IO.MemoryStream]::new()
        $bmp.Save($data,[Drawing.Imaging.ImageFormat]::Png)
        if ($n -eq 96) { [IO.File]::WriteAllBytes("$root\docs\fox.png",$data.ToArray()) }
        $images.Add($data.ToArray())
        $ico.Write([byte]($n % 256))
        $ico.Write([byte]($n % 256))
        $ico.Write([uint16]0)
        $ico.Write([uint16]1)
        $ico.Write([uint16]32)
        $ico.Write([uint32]$data.Length)
        $ico.Write([uint32]$offset)
        $offset += $data.Length
        $data.Dispose()
        $bmp.Dispose()
    }
    foreach ($image in $images) { $ico.Write($image) }
} finally { $ico.Dispose() }
