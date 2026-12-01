$ErrorActionPreference = "Continue"
$b = $PSScriptRoot
$root = Split-Path $PSScriptRoot -Parent
& (Join-Path $b "stage_build.ps1")
function Purge {
  Remove-Item (Join-Path $root "养猪存档.txt") -ErrorAction SilentlyContinue
  Remove-Item (Join-Path $root "养猪存档.txt.bak") -ErrorAction SilentlyContinue
  Remove-Item (Join-Path $root "崩溃日志.txt") -ErrorAction SilentlyContinue
}
Purge
$st = Join-Path $b "st.txt"
Remove-Item $st -ErrorAction SilentlyContinue
$o = Start-Process -FilePath (Join-Path $b "selftest.exe") -ArgumentList $st -PassThru -Wait -RedirectStandardOutput ($st + ".out") -RedirectStandardError ($st + ".err")
Write-Output ("== selftest exit=" + $o.ExitCode)
if (Test-Path $st) { Get-Content $st | Select-String -Pattern "FAIL|结论|通过 " }
Purge
$e2 = Join-Path $b "e2.txt"
Remove-Item $e2 -ErrorAction SilentlyContinue
$o = Start-Process -FilePath (Join-Path $b "e2e.exe") -ArgumentList $e2 -PassThru -Wait -RedirectStandardOutput ($e2 + ".out") -RedirectStandardError ($e2 + ".err")
Write-Output ("== e2e exit=" + $o.ExitCode)
if (Test-Path $e2) { Get-Content $e2 | Select-String -Pattern "FAIL|结论|通过 " }
Purge
$ui = Join-Path $b "ui.txt"
Remove-Item $ui -ErrorAction SilentlyContinue
$o = Start-Process -FilePath (Join-Path $b "uiprobe.exe") -ArgumentList $ui -PassThru -Wait -RedirectStandardOutput ($ui + ".out") -RedirectStandardError ($ui + ".err")
Write-Output ("== uiprobe exit=" + $o.ExitCode)
if (Test-Path $ui) { Get-Content $ui | Select-String -Pattern "FAIL|结论|通过 " }
Purge
