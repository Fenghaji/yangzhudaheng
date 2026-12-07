# 下载卡通图标素材并缩到 128px（保留 Alpha），供 csc /resource 嵌入单 exe
$ErrorActionPreference = "Stop"
Set-Location $PSScriptRoot\..
Add-Type -AssemblyName System.Drawing
$map = [ordered]@{
  "money"="https://aka.doubaocdn.com/s/KUE8JnvIp6"; "pigface"="https://aka.doubaocdn.com/s/gLYdhFS0E0";
  "scale"="https://aka.doubaocdn.com/s/HVTKy4efq7"; "chart"="https://aka.doubaocdn.com/s/qQ5E4ZAtyC";
  "blossom"="https://aka.doubaocdn.com/s/RXHEeVw42s"; "syringe"="https://aka.doubaocdn.com/s/1jxnfCw9bj";
  "heart"="https://aka.doubaocdn.com/s/R8VBUuxrgQ"; "card"="https://aka.doubaocdn.com/s/kVCG6LvLzU";
  "coin"="https://aka.doubaocdn.com/s/VRggsULRlZ"; "map"="https://aka.doubaocdn.com/s/2je0WYI7RC";
  "leaf"="https://aka.doubaocdn.com/s/M0d16VUVHr"; "bank"="https://aka.doubaocdn.com/s/67JGfidV0g";
  "person"="https://aka.doubaocdn.com/s/k0Il6fIJUa"; "box"="https://aka.doubaocdn.com/s/APuOiFRv7g";
  "tree"="https://aka.doubaocdn.com/s/0EUEwgND7H"; "flag"="https://aka.doubaocdn.com/s/GdTFkmbJiD";
  "link"="https://aka.doubaocdn.com/s/Re7JdOwSi6"; "list"="https://aka.doubaocdn.com/s/2CwdoagsNb";
  "trophy"="https://aka.doubaocdn.com/s/uHDP4hjv6h"; "feed"="https://aka.doubaocdn.com/s/1eWPUV9ua6";
  "broom"="https://aka.doubaocdn.com/s/FjEqu9iN8c"; "cross"="https://aka.doubaocdn.com/s/04hK6snaVV";
  "tag"="https://aka.doubaocdn.com/s/zIHnUzpONi"; "tags"="https://aka.doubaocdn.com/s/N2mksqwhUJ";
  "expand"="https://aka.doubaocdn.com/s/M6rRy0LW4R"; "gear"="https://aka.doubaocdn.com/s/IiKNeeF9bG";
  "shield"="https://aka.doubaocdn.com/s/BbWX2Bknz6"; "virus"="https://aka.doubaocdn.com/s/1rQmhg5viY";
  "pig_tu"="https://aka.doubaocdn.com/s/dVV9XKTlfI"; "pig_bai"="https://aka.doubaocdn.com/s/YLmv7Ex9u3";
  "pig_hua"="https://aka.doubaocdn.com/s/PU4opji3BD"; "pig_hei"="https://aka.doubaocdn.com/s/ytFpECS0eT";
  "pig_zang"="https://aka.doubaocdn.com/s/M50VUR5vqe"; "pig_chang"="https://aka.doubaocdn.com/s/ASjYEXJP08";
  "pig_du"="https://aka.doubaocdn.com/s/aauPsUZlkR"
}
New-Item -ItemType Directory -Force -Path "build\icons" | Out-Null
$tmp = "build\icons\_raw.png"
foreach ($k in $map.Keys) {
  Invoke-WebRequest -Uri $map[$k] -OutFile $tmp
  $src = [System.Drawing.Image]::FromFile((Resolve-Path $tmp))
  $dst = New-Object System.Drawing.Bitmap 128, 128
  $g = [System.Drawing.Graphics]::FromImage($dst)
  $g.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
  $g.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::HighQuality
  $g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::HighQuality
  $g.DrawImage($src, 0, 0, 128, 128)
  $g.Dispose(); $src.Dispose()
  $out = "build\icons\$k.png"
  $dst.Save((Join-Path (Get-Location) $out), [System.Drawing.Imaging.ImageFormat]::Png)
  $a = $dst.GetPixel(0,0).A
  $dst.Dispose()
  "{0,-10} alpha0={1} bytes={2}" -f $k, $a, (Get-Item $out).Length
}
Remove-Item $tmp -Force
"total icons: " + (Get-ChildItem "build\icons\*.png").Count