





















param(
    [Parameter(Mandatory=$true)][string]$Dll,
    
    [string]$CoreDir = '',
    [string]$Probe = '',
    [switch]$AllowSkip
)

$ErrorActionPreference = 'Stop'

function Skip($msg) {
    if ($AllowSkip) {
        Write-Host ('[SKIP] ' + $msg + ' -- 已按 -AllowSkip 降级为跳过（**未验证**）')
        exit 0
    }
    Write-Host ('[STOP] ' + $msg + ' -- 无法验证即视为失败；确需跳过请显式加 -AllowSkip')
    exit 2
}

if (-not (Test-Path $Dll)) { Write-Host ('[STOP] DLL not found: ' + $Dll); exit 2 }

$repo = Split-Path $PSScriptRoot -Parent
$scanProj = Join-Path $PSScriptRoot 'cfg-default-scan\cfg-default-scan.csproj'
if (-not (Test-Path $scanProj)) { Skip ('scanner project not found: ' + $scanProj) }


$dotnet = $env:SUZERAIN_DOTNET
if (-not $dotnet -or -not (Test-Path $dotnet)) {
    foreach ($c in @(
        (Join-Path $env:USERPROFILE '.dotnet\dotnet.exe'),
        (Join-Path (Split-Path $repo -Parent) '.dotnet8\dotnet.exe')
    )) { if (Test-Path $c) { $dotnet = $c; break } }
}
if (-not $dotnet) { $dotnet = 'dotnet' }

$out = & $dotnet run -c Release --project $scanProj --nologo -- $Dll 2>&1
$code = $LASTEXITCODE
$out | ForEach-Object { Write-Host ('   ' + $_) }

if ($code -eq 0) {
    Write-Host ('[PASS] 配置默认值检查通过（无本机绝对路径）：' + (Split-Path $Dll -Leaf))
    exit 0
}
if ($code -eq 1) {
    Write-Host '[FAIL] 配置默认值里出现本机绝对路径/盘符/用户名 ⇒ 打包必须中止'
    Write-Host '[HINT] 默认值改成 ""（关闭）或相对插件目录的路径；描述文本里也不要写本机路径。'
    exit 1
}

Skip ('scanner failed with exit code ' + $code + '（可能是 Mono.Cecil 缺失或工程编译失败）')
