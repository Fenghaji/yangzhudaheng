$ErrorActionPreference = "Stop"
$root = Split-Path $PSScriptRoot -Parent
$src = Join-Path $root "src"
$build = Join-Path $root "build"
$csc = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
function Build($exe, $target, $main, $files) {
  $a = @("/nologo", ("/target:" + $target), "/utf8output", ("/out:" + (Join-Path $build $exe)))
  if ($main) { $a += ("/main:" + $main) }
  $a += @("/r:System.dll","/r:System.Core.dll","/r:System.Drawing.dll","/r:System.Windows.Forms.dll")
  foreach ($f in $files) { $a += (Join-Path $src $f) }
  & $csc @a
  if ($LASTEXITCODE -ne 0) { Write-Output ("BUILD FAILED: " + $exe) } else { Write-Output ("OK " + $exe) }
}
$core = @("GameData.cs","Pig.cs","GameState.cs","SaveSystem.cs")
Build "selftest.exe" "exe" "PigTycoon.TestProgram" ($core + @("SelfTest.cs","CrashHook.cs"))
Build "uiprobe.exe" "exe" "PigTycoon.UiProbeProgram" ($core + @("MainForm.cs","MainForm.Actions.cs","Dialogs.cs","UiProbe.cs","CrashHook.cs"))
Build "e2e.exe" "exe" "PigTycoon.E2E" ($core + @("MainForm.cs","MainForm.Actions.cs","Dialogs.cs","E2E.cs","CrashHook.cs"))
Build "养猪大亨.exe" "winexe" "" ($core + @("MainForm.cs","MainForm.Actions.cs","Dialogs.cs","Program.cs"))