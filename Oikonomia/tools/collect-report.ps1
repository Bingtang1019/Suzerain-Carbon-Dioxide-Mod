








param(
    [string]$GameDir = '',
    [string]$OutDir = ''
)

$ErrorActionPreference = 'Continue'
try { [Console]::OutputEncoding = [System.Text.Encoding]::UTF8 } catch { }

function Say($m) { Write-Host $m }
function Find-GameDir {
    param([string]$hint)
    
    if ($hint) {
        $h = $hint.Trim().Trim('"')
        if (Test-Path (Join-Path $h 'Suzerain.exe')) { return $h }
    }
    $cands = @()
    if ($hint) { $cands += $hint }
    
    $cands += "D:\SteamLibrary\steamapps\common\Suzerain"
    $cands += "C:\Program Files (x86)\Steam\steamapps\common\Suzerain"
    $cands += "C:\Program Files\Steam\steamapps\common\Suzerain"
    $cands += "E:\SteamLibrary\steamapps\common\Suzerain"
    
    try {
        $steam = (Get-ItemProperty 'HKCU:\Software\Valve\Steam' -ErrorAction Stop).SteamPath
        if ($steam) {
            $cands += (Join-Path $steam 'steamapps\common\Suzerain')
            $vdf = Join-Path $steam 'steamapps\libraryfolders.vdf'
            if (Test-Path $vdf) {
                foreach ($m in [regex]::Matches((Get-Content $vdf -Raw), '"path"\s*"([^"]+)"')) {
                    $cands += (Join-Path ($m.Groups[1].Value -replace '\\\\','\') 'steamapps\common\Suzerain')
                }
            }
        }
    } catch { }
    
    
    
    foreach ($c in $cands) {
        if (-not $c) { continue }
        if (Test-Path (Join-Path $c 'BepInEx\plugins')) { return $c }
    }
    foreach ($c in $cands) {
        if (-not $c) { continue }
        if (Test-Path (Join-Path $c 'Suzerain.exe')) { return $c }
    }
    return $null
}

$game = Find-GameDir $GameDir
if (-not $game) {
    Say '✘ 没找到游戏目录。请手动指定：'
    Say '   powershell -ExecutionPolicy Bypass -File .\Oikonomia-收集日志与配置.ps1 -GameDir "<Suzerain 安装目录>"'
    Read-Host '按回车退出'
    exit 2
}
Say ("游戏目录：" + $game)
if (-not (Test-Path (Join-Path $game 'BepInEx'))) {
    Say '⚠ 这个目录里没有 BepInEx 文件夹 —— 模组没装上（这本身就是关键线索，继续收集）'
}

if (-not $OutDir) {
    $OutDir = [Environment]::GetFolderPath('Desktop')
    if (-not $OutDir) { $OutDir = $PWD.Path }
}

$stamp = Get-Date -Format 'yyyyMMdd-HHmmss'
$work = Join-Path $env:TEMP ("oi-report-" + $stamp)
New-Item -ItemType Directory -Path $work -Force | Out-Null


$logDir = Join-Path $game 'BepInEx'
$copied = @()
foreach ($n in @('LogOutput.log', 'LogOutput.prev.log', 'LogOutput.1.log')) {
    $p = Join-Path $logDir $n
    if (Test-Path $p) { Copy-Item $p (Join-Path $work $n) -Force; $copied += $n }
}
Say ("日志：" + ($(if ($copied.Count) { $copied -join ', ' } else { '（没找到 BepInEx\LogOutput.log）' })))

$plog = Join-Path $env:USERPROFILE 'AppData\LocalLow\Torpor Games\Suzerain\Player.log'
if (Test-Path $plog) {
    try { Copy-Item $plog (Join-Path $work 'Player.log') -Force; Say 'Unity Player.log：已收' } catch { Say ('Unity Player.log 复制失败：' + $_.Exception.Message) }
} else { Say 'Unity Player.log：没找到' }


$cfgDir = Join-Path $game 'BepInEx\config'
$cfg = Join-Path $cfgDir 'com.dell.suzerain.oikonomia.cfg'
if (Test-Path $cfg) { Copy-Item $cfg (Join-Path $work 'oikonomia.cfg') -Force; Say '配置：oikonomia.cfg 已收' }
else { Say '配置：✘ 没找到 com.dell.suzerain.oikonomia.cfg（游戏至少要启动过一次才会生成）' }


$keys = @(
    '[Economy.Quotes] Enabled',
    '[Wealth] TooltipWidth',
    '[Economy] InGameDetail',
    '[Economy] InGameDetailProducer',
    '[Economy] InGameDetailBackupSlot',
    '[General] Enabled',
    '[Mega2] Enabled'
)
$probe = @()
$probe += '==== Oikonomia 关键配置（采集时间 ' + (Get-Date) + '）===='
if (Test-Path $cfg) {
    $lines = Get-Content $cfg
    $section = ''
    foreach ($ln in $lines) {
        if ($ln -match '^\s*\[(.+?)\]\s*$') { $section = $Matches[1]; continue }
        if ($ln -match '^\s*([A-Za-z0-9_]+)\s*=\s*(.*)$') {
            $k = '[' + $section + '] ' + $Matches[1]
            if ($keys -contains $k) { $probe += ('  ' + $k + ' = ' + $Matches[2]) }
        }
    }
    foreach ($k in $keys) {
        if (-not ($probe -join "`n").Contains($k)) { $probe += ('  ' + $k + ' = （配置文件里没有，使用默认值）') }
    }
} else {
    $probe += '  （没有配置文件）'
}
$probe | Set-Content -Path (Join-Path $work 'config-keys.txt') -Encoding UTF8
Say ''
Say '关键配置：'
$probe | ForEach-Object { Say $_ }
Say ''


$env_info = @()
$env_info += '==== 环境 ===='
$env_info += ('时间      : ' + (Get-Date).ToString('yyyy-MM-dd HH:mm:ss'))
$env_info += ('机器名    : ' + $env:COMPUTERNAME)
$env_info += ('用户      : ' + $env:USERNAME)
$env_info += ('OS        : ' + [System.Environment]::OSVersion.VersionString)
$env_info += ('PS        : ' + $PSVersionTable.PSVersion)
$env_info += ('游戏目录  : ' + $game)
$env_info += ''
$env_info += '==== 插件（BepInEx\plugins）===='
$plugDir = Join-Path $game 'BepInEx\plugins'
if (Test-Path $plugDir) {
    foreach ($f in (Get-ChildItem $plugDir -Filter *.dll -Recurse -ErrorAction SilentlyContinue | Sort-Object FullName)) {
        $ver = ''
        try { $ver = $f.VersionInfo.FileVersion } catch { }
        $hash = ''
        try { $hash = (Get-FileHash $f.FullName -Algorithm SHA256).Hash } catch { }
        $env_info += ('  ' + $f.FullName.Substring($plugDir.Length).TrimStart('\') + '  ver=' + $ver + '  sha256=' + $hash)
    }
}
$env_info += ''
$env_info += '==== BepInEx 本体 ===='
foreach ($n in @('BepInEx\core\BepInEx.dll', 'BepInEx\core\0Harmony.dll')) {
    $p = Join-Path $game $n
    if (Test-Path $p) {
        $vi = (Get-Item $p).VersionInfo
        $env_info += ('  ' + $n + '  ver=' + $vi.FileVersion)
    }
}
$env_info += ''
$env_info += '==== BepInEx 启动件（根目录；红迪反馈「一条日志都没有」时看这段）===='
foreach ($n in @('winhttp.dll','doorstop_config.ini','.doorstop_version','GameAssembly.dll')) {
    $p = Join-Path $game $n
    if (Test-Path $p) {
        $fi = Get-Item $p
        $h = ''; try { $h = (Get-FileHash $p -Algorithm SHA256).Hash } catch { }
        $env_info += ('  ' + $n + '  size=' + $fi.Length + '  sha256=' + $h)
    } else { $env_info += ('  ' + $n + '  [缺失]') }
}
$dsc = Join-Path $game 'doorstop_config.ini'
if (Test-Path $dsc) {
    foreach ($l in (Get-Content $dsc)) {
        if ($l -match '^\s*(enabled|target_assembly|ignore_disable_switch)\s*=') { $env_info += ('    ' + $l.Trim()) }
    }
}
$dotnet = Join-Path $game 'dotnet'
$env_info += ('  dotnet\ 文件数 = ' + $(if (Test-Path $dotnet) { (Get-ChildItem $dotnet -File -ErrorAction SilentlyContinue).Count } else { '[缺失]' }))
foreach ($n in @('BepInEx\core\BepInEx.Unity.IL2CPP.dll','BepInEx\core\BepInEx.Core.dll','BepInEx\unity-libs\6000.3.27.zip')) {
    $p = Join-Path $game $n
    if (Test-Path $p) {
        $fi = Get-Item $p
        $h = ''; try { $h = (Get-FileHash $p -Algorithm SHA256).Hash } catch { }
        $env_info += ('  ' + $n + '  size=' + $fi.Length + '  sha256=' + $h)
    } else { $env_info += ('  ' + $n + '  [缺失]') }
}
$env_info += ('  BepInEx\LogOutput.log : ' + $(if (Test-Path (Join-Path $game 'BepInEx\LogOutput.log')) { '存在' } else { '[不存在]' }))
$env_info += ''
$env_info += '==== 存档目录（只列名字与时间，不含内容）===='
$saveDir = Join-Path $env:USERPROFILE 'AppData\LocalLow\Torpor Games\Suzerain'
if (Test-Path $saveDir) {
    $env_info += ('  ' + $saveDir)
    foreach ($s in (Get-ChildItem $saveDir -Filter *.json -ErrorAction SilentlyContinue | Sort-Object LastWriteTime -Descending | Select-Object -First 8)) {
        $env_info += ('    ' + $s.Name + '  ' + $s.LastWriteTime.ToString('yyyy-MM-dd HH:mm') + '  ' + [math]::Round($s.Length/1KB) + ' KB')
    }
} else { $env_info += '  （没找到）' }
$env_info | Set-Content -Path (Join-Path $work 'env.txt') -Encoding UTF8


$zip = Join-Path $OutDir ('Oikonomia-report-' + $env:COMPUTERNAME + '-' + $stamp + '.zip')
$readme = @()
$readme += '这份压缩包里是排查 Oikonomia 显示问题所需的最小证据集：'
$readme += '  config-keys.txt  —— 决定"走哪条代码路径"的关键开关（最重要）'
$readme += '  oikonomia.cfg    —— 完整配置'
$readme += '  LogOutput*.log   —— BepInEx 控制台日志'
$readme += '  env.txt          —— 版本 / 插件哈希 / 存档列表（不含存档内容）'
$readme += ''
$readme += '请把整个 zip 回传即可。'
$readme | Set-Content -Path (Join-Path $work '说明.txt') -Encoding UTF8

try {
    Add-Type -AssemblyName System.IO.Compression.FileSystem -ErrorAction SilentlyContinue
    if (Test-Path $zip) { Remove-Item $zip -Force }
    [System.IO.Compression.ZipFile]::CreateFromDirectory($work, $zip)
    Say ''
    Say ('✔ 已生成：' + $zip)
    Say ('  大小：' + [math]::Round((Get-Item $zip).Length/1KB) + ' KB')
} catch {
    Say ('✘ 打包失败：' + $_.Exception.Message)
    Say ('  原始文件在：' + $work)
    Read-Host '按回车退出'
    exit 1
}

Remove-Item $work -Recurse -Force -ErrorAction SilentlyContinue
Say ''
Read-Host '按回车退出'
