$ErrorActionPreference = "Continue"
$script:failedSuites = 0
$b = $PSScriptRoot
$root = Split-Path $PSScriptRoot -Parent
& (Join-Path $b "stage_build.ps1")

function Purge {
  # 三套测试程序的 BaseDirectory 都在 build；只清理测试存档，绝不碰玩家根目录存档。
  Remove-Item (Join-Path $b "养猪存档.txt") -ErrorAction SilentlyContinue
  Remove-Item (Join-Path $b "养猪存档.txt.bak") -ErrorAction SilentlyContinue
  Remove-Item (Join-Path $b "养猪存档2.txt") -ErrorAction SilentlyContinue
  Remove-Item (Join-Path $b "养猪存档3.txt") -ErrorAction SilentlyContinue
  Remove-Item (Join-Path $b "当前槽位.txt") -ErrorAction SilentlyContinue
  Remove-Item (Join-Path $b "崩溃日志.txt") -ErrorAction SilentlyContinue
}

function RunOne($name, $reportArg) {
  $path = Join-Path $b $name
  Remove-Item $reportArg -ErrorAction SilentlyContinue
  $out = & $path $reportArg 2>&1
  $code = $LASTEXITCODE
  if ($code -ne 0) { $script:failedSuites++ }
  Write-Output ("== " + $name + " exit=" + $code)
  $out | Select-String -Pattern "FAIL|CRASH|通过 "
}

# 直接调用 exe 并接管道，不用 Start-Process：后者在受限（沙箱）会话里会被拒绝访问
Purge
RunOne "selftest.exe" (Join-Path $b "st.txt")
Purge
RunOne "e2e.exe" (Join-Path $b "e2.txt")
Purge
RunOne "uiprobe.exe" (Join-Path $b "ui.txt")
Purge

if ($script:failedSuites -gt 0) { exit 1 }
exit 0
