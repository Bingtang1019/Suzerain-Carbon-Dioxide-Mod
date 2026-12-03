


















param(
    
    [string[]]$Dirs = @(),
    [switch]$Quiet
)

$ErrorActionPreference = 'Stop'
$projRoot = Split-Path $PSScriptRoot -Parent
$repoRoot = Split-Path $projRoot -Parent
$wsRoot   = Split-Path $repoRoot -Parent          

$roots = @()
foreach ($d in $Dirs) {
    $p = if ([IO.Path]::IsPathRooted($d)) { $d } else { Join-Path $projRoot $d }
    if (-not (Test-Path $p)) { $p = Join-Path $repoRoot $d }
    if (Test-Path $p) { $roots += $p }
}





$dropped = @()
if ($roots.Count -eq 0) {
    $roots += (Join-Path $projRoot 'tools')
    $toolCands = @(
        (Join-Path $wsRoot 'shared\_tools'),        
        (Join-Path $wsRoot '_tools'),              
        (Join-Path $repoRoot '_tools')             
    )
    $hit = $null
    foreach ($c in $toolCands) { if (Test-Path $c) { $hit = $c; break } }
    if ($hit) { $roots += $hit }
    else { $dropped += ('工作区根 _tools\（试过：' + ($toolCands -join ' | ') + '）') }
    $roots = @($roots | Where-Object { Test-Path $_ })
}
if ($roots.Count -eq 0) { Write-Host '[STOP] 没有可扫描的目录'; exit 2 }
if ($dropped.Count -gt 0) {
    Write-Host ('[WARN] 声明的默认扫描目录不存在，已跳过：' + ($dropped -join '；') + ' —— 本次扫描空间**比声明的小**')
}

$bom = [byte[]](0xEF, 0xBB, 0xBF)
$files = @()
foreach ($r in $roots) {
    $files += Get-ChildItem -Path $r -Filter '*.ps1' -File -Recurse -ErrorAction SilentlyContinue |
              
              Where-Object { $_.FullName -notmatch '\\_history\\' -and $_.FullName -notmatch '\\_recon\\' }
}

$badEnc = @()
$badParse = @()
foreach ($f in $files) {
    $bytes = [IO.File]::ReadAllBytes($f.FullName)
    $hasBom = ($bytes.Length -ge 3 -and $bytes[0] -eq 0xEF -and $bytes[1] -eq 0xBB -and $bytes[2] -eq 0xBF)
    $hasNonAscii = $false
    for ($i = 0; $i -lt $bytes.Length; $i++) { if ($bytes[$i] -gt 127) { $hasNonAscii = $true; break } }
    if ($hasNonAscii -and -not $hasBom) { $badEnc += $f.FullName }

    $errs = $null
    [void][System.Management.Automation.Language.Parser]::ParseFile($f.FullName, [ref]$null, [ref]$errs)
    if ($errs -and $errs.Count -gt 0) { $badParse += [pscustomobject]@{ File = $f.FullName; Err = $errs[0] } }
}

if (-not $Quiet) {
    Write-Host ('[ps1] host=' + $PSVersionTable.PSVersion.ToString() + '  scanned=' + $files.Count +
                '  dirs=' + ($roots -join ' ; '))
    
    
    
    
    
    if ($PSVersionTable.PSVersion.Major -ge 6) {
        Write-Host ('[WARN] 当前宿主是 PowerShell ' + $PSVersionTable.PSVersion.ToString() + '：判据②验的是该宿主的语法，')
        Write-Host '       **不覆盖** Windows PowerShell 5.1 的解析差异。本次真正守住 5.1 的是判据①（含非 ASCII 必须带 BOM）。'
        Write-Host '       要连 5.1 语法一起验：powershell -ExecutionPolicy Bypass -File tools\check-ps1-encoding.ps1'
    }
}

if ($files.Count -eq 0) {
    Write-Host ('[FAIL] scanned=0：一个 .ps1 都没扫到（dirs=' + ($roots -join ' ; ') + '）⇒ **没有验过任何东西**，不能报 PASS')
    exit 1
}
if ($badEnc.Count -gt 0) {
    Write-Host ('[FAIL] 含中文但缺 UTF-8 BOM（5.1 下会按 GBK 解码 ⇒ 语法错误）共 ' + $badEnc.Count + ' 个：')
    $badEnc | Select-Object -First 15 | ForEach-Object { Write-Host ('   ' + $_) }
    Write-Host '[HINT] 重新保存为 UTF-8 with BOM（PowerShell: [IO.File]::WriteAllText($p,$c,[Text.UTF8Encoding]::new($true))）'
}
if ($badParse.Count -gt 0) {
    Write-Host ('[FAIL] 解析失败共 ' + $badParse.Count + ' 个：')
    $badParse | Select-Object -First 15 | ForEach-Object {
        Write-Host ('   ' + $_.File + '  line ' + $_.Err.Extent.StartLineNumber + ': ' + $_.Err.Message)
    }
}
if ($badEnc.Count -eq 0 -and $badParse.Count -eq 0) {
    Write-Host ('[PASS] ' + $files.Count + ' 个 .ps1 编码与语法均合格')
    exit 0
}
exit 1
