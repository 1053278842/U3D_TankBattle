# 用 Unity batchmode 构建 Windows x64
param(
    [string]$Unity = 'C:\Program Files\Unity\Hub\Editor\2019.1.0f2\Editor\Unity.exe'
)

$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$log = Join-Path $root 'build.log'

if (-not (Test-Path $Unity)) {
    throw "找不到 Unity 编辑器：$Unity"
}

& $Unity -batchmode -quit -projectPath $root -executeMethod BuildTank.BuildWindows -buildTarget Win64 -logFile $log
if ($LASTEXITCODE -ne 0) {
    Get-Content $log -Tail 40
    throw '构建失败'
}

$exe = Join-Path $root 'Build\TankBattle.exe'
if (-not (Test-Path $exe)) { throw '没有生成 Build\TankBattle.exe' }
Write-Host "完成：$exe"