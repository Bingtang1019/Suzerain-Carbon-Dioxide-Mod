





param(
    [Parameter(Mandatory = $true)][string]$Dll,
    [string]$GameDir = 'D:\Program Files (x86)\Steam\steamapps\common\Suzerain',
    [int]$WaitSeconds = 0,
    [switch]$NoLaunch,
    [switch]$DryRun,
    
    [switch]$AllowPatchBusDowngrade
)
$ErrorActionPreference = 'Stop'
$dll = (Resolve-Path -LiteralPath $Dll).Path
if (-not (Test-Path -LiteralPath $dll)) { throw "DLL 不存在：$Dll" }

& (Join-Path $PSScriptRoot 'check-suzerain.ps1') -GameDir $GameDir -WaitSeconds $WaitSeconds
if ($LASTEXITCODE -ne 0) {
    throw "Suzerain 仍在运行，已中止部署；关闭游戏后重试，或加 -WaitSeconds 30。"
}

$dst = Join-Path $GameDir 'BepInEx\plugins\Oikonomia.dll'
$backupDir = Join-Path (Split-Path (Split-Path $PSScriptRoot -Parent) -Parent) '_verify\backups\deploy-auto'












$busSrcGuarded = Join-Path (Split-Path -Parent $dll) 'Suzerain.PatchBus.dll'
$busDstGuarded = Join-Path $GameDir 'BepInEx\plugins\Suzerain.PatchBus.dll'
$pbGate = Join-Path (Split-Path (Split-Path $PSScriptRoot -Parent) -Parent) 'shared\Suzerain.PatchBus\PatchBusGate.ps1'
if (-not (Test-Path -LiteralPath $busSrcGuarded)) {
    throw "缺少依赖：$busSrcGuarded（先构建 shared\Suzerain.PatchBus）"
}
if (-not (Test-Path -LiteralPath $pbGate -PathType Leaf)) {
    throw "找不到 PatchBus 代际闸：$pbGate ⇒ 按「仪器无效」中止（不在无闸状态下部署）"
}
. $pbGate
Assert-PatchBusGeneration -Path $busSrcGuarded -Where 'deploy-oik' | Out-Null
Assert-PatchBusNoDowngrade -Source $busSrcGuarded -Target $busDstGuarded -Where 'deploy-oik' -AllowDowngrade:$AllowPatchBusDowngrade

if ($DryRun) {
    $cur = if (Test-Path -LiteralPath $dst) { (Get-Item -LiteralPath $dst) } else { $null }
    Write-Host '[dry-run] 将备份到：' $backupDir
    if ($cur) { Write-Host ('[dry-run] 现有：size=' + $cur.Length + ' version=' + $cur.VersionInfo.FileVersion) }
    else { Write-Host '[dry-run] 目标当前不存在' }
    Write-Host ('[dry-run] 将复制：' + $dll + '  ->  ' + $dst)
    $busSrcD = Join-Path (Split-Path -Parent $dll) 'Suzerain.PatchBus.dll'
    Write-Host ('[dry-run] 将复制依赖：' + $busSrcD + '  ->  ' + (Join-Path $GameDir 'BepInEx\plugins\Suzerain.PatchBus.dll') + $(if (Test-Path -LiteralPath $busSrcD) { '' } else { '  ✗ 源不存在' }))
    Write-Host ('[dry-run] size=' + (Get-Item -LiteralPath $dll).Length + ' version=' + (Get-Item -LiteralPath $dll).VersionInfo.FileVersion)
    if ($NoLaunch) { Write-Host '[dry-run] 不启动游戏（-NoLaunch）' } else { Write-Host '[dry-run] 之后会启动 Suzerain' }
    Write-Host '[dry-run] 未做任何写操作'
    exit 0
}

New-Item -ItemType Directory -Path $backupDir -Force | Out-Null
if (Test-Path -LiteralPath $dst) {
    $stamp = Get-Date -Format 'yyyyMMdd-HHmmss'
    Copy-Item -LiteralPath $dst -Destination (Join-Path $backupDir ("Oikonomia-$stamp.dll")) -Force
}
Copy-Item -LiteralPath $dll -Destination $dst -Force


$busSrc = Join-Path (Split-Path -Parent $dll) 'Suzerain.PatchBus.dll'
if (-not (Test-Path -LiteralPath $busSrc)) { throw "缺少依赖：$busSrc（先构建 _shared\Suzerain.PatchBus）" }
$busDst = Join-Path $GameDir 'BepInEx\plugins\Suzerain.PatchBus.dll'
if (Test-Path -LiteralPath $busDst) {
    $stampB = Get-Date -Format 'yyyyMMdd-HHmmss'
    Copy-Item -LiteralPath $busDst -Destination (Join-Path $backupDir ("Suzerain.PatchBus-$stampB.dll")) -Force
}
Copy-Item -LiteralPath $busSrc -Destination $busDst -Force
$hash = (Get-FileHash -LiteralPath $dst -Algorithm SHA256).Hash
$ver = (Get-Item -LiteralPath $dst).VersionInfo.FileVersion
Write-Host "[deploy] $dll -> $dst"
Write-Host "[deploy] size=$((Get-Item -LiteralPath $dst).Length) sha256=$hash version=$ver"
$busHash = (Get-FileHash -LiteralPath $busDst -Algorithm SHA256).Hash
Write-Host "[deploy] 依赖 Suzerain.PatchBus.dll -> $busDst"
Write-Host "[deploy] size=$((Get-Item -LiteralPath $busDst).Length) sha256=$busHash"

if (-not $NoLaunch) {
    $exe = Join-Path $GameDir 'Suzerain.exe'
    $p = Start-Process -FilePath $exe -WorkingDirectory $GameDir -PassThru
    Write-Host "[deploy] 已启动 Suzerain pid=$($p.Id)"
}
