$ErrorActionPreference = "Stop"
$root = Split-Path $PSScriptRoot -Parent
$src = Join-Path $root "src"
$build = Join-Path $root "build"
$csc = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
function Build($exe, $target, $main, $files, $withIcons = $false) {
  $a = @("/nologo", ("/target:" + $target), "/utf8output", ("/out:" + (Join-Path $build $exe)))
  if ($main) { $a += ("/main:" + $main) }
  $a += @("/r:System.dll","/r:System.Core.dll","/r:System.Drawing.dll","/r:System.Windows.Forms.dll")
  if ($withIcons) {
    # v3.0：把卡通位图图标作为 manifest 资源嵌入，保持单 exe 交付
    foreach ($png in (Get-ChildItem (Join-Path $build "icons") -Filter *.png)) {
      $a += ("/resource:" + $png.FullName + ",PigTycoon.icons." + $png.Name)
    }
  }
  foreach ($f in $files) { $a += (Join-Path $src $f) }
  & $csc @a
  if ($LASTEXITCODE -ne 0) { Write-Output ("BUILD FAILED: " + $exe) } else { Write-Output ("OK " + $exe) }
}
$core = @("GameData.cs","Pig.cs","GameState.cs","SaveSystem.cs")
Build "selftest.exe" "exe" "PigTycoon.TestProgram" ($core + @("SelfTest.cs","CrashHook.cs"))
Build "uiprobe.exe" "exe" "PigTycoon.UiProbeProgram" ($core + @("MainForm.cs","MainForm.Actions.cs","Dialogs.cs","UiProbe.cs","CrashHook.cs")) $true
Build "e2e.exe" "exe" "PigTycoon.E2E" ($core + @("MainForm.cs","MainForm.Actions.cs","Dialogs.cs","E2E.cs","CrashHook.cs")) $true
Build "养猪大亨.exe" "winexe" "" ($core + @("MainForm.cs","MainForm.Actions.cs","Dialogs.cs","Program.cs")) $true