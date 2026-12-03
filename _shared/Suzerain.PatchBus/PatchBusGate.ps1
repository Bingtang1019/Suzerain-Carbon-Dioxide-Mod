
[CmdletBinding()]
param(
    [switch]$SelfTest,
    [string]$GoodDll = '',
    [string[]]$OldDlls = @(),
    [version]$MinVersion = $null
)

$ErrorActionPreference = 'Stop'


$script:PatchBusDllName = 'Suzerain.PatchBus.dll'







$script:PatchBusMinVersion = [version]'0.2.0.0'


$script:PatchBusGenMarker = 'multi-owner'
$script:PatchBusOldMarker = '拒绝第二个 owner'

if ($null -ne $MinVersion) { $script:PatchBusMinVersion = $MinVersion }




function Get-PatchBusGeneration {
    [CmdletBinding()]
    param(
        [Parameter(Mandatory = $true)][string]$Path,
        [version]$Min = $null
    )
    if ($null -eq $Min) { $Min = $script:PatchBusMinVersion }

    $r = [pscustomobject]@{
        Path           = $Path
        Exists         = $false
        Size           = 0L
        Sha256         = ''
        FileVersion    = $null      
        FileVersionRaw = ''
        HasGenMarker   = $false
        HasOldMarker   = $false
        Verdict        = ''         
        Reason         = ''
        Warnings       = @()
    }

    if (-not (Test-Path -LiteralPath $Path -PathType Leaf)) {
        $r.Verdict = 'MISSING'
        $r.Reason = ('文件不存在：' + $Path)
        return $r
    }
    $r.Exists = $true
    $r.Size = (Get-Item -LiteralPath $Path).Length
    try { $r.Sha256 = (Get-FileHash -LiteralPath $Path -Algorithm SHA256).Hash.ToLowerInvariant() } catch { $r.Sha256 = '' }

    
    $raw = ''
    try {
        $vi = [System.Diagnostics.FileVersionInfo]::GetVersionInfo($Path)
        if ($vi -and $vi.FileVersion) { $raw = [string]$vi.FileVersion }
    } catch { $raw = '' }
    $r.FileVersionRaw = $raw
    if ($raw) {
        
        $m = [regex]::Match($raw, '^\s*(\d+\.\d+\.\d+(\.\d+)?)')
        if ($m.Success) {
            try { $r.FileVersion = [version]$m.Groups[1].Value } catch { $r.FileVersion = $null }
        }
    }

    
    try {
        $bytes = [System.IO.File]::ReadAllBytes($Path)
        $text = [System.Text.Encoding]::Unicode.GetString($bytes)
        $r.HasGenMarker = ($text.IndexOf($script:PatchBusGenMarker) -ge 0)
        $r.HasOldMarker = ($text.IndexOf($script:PatchBusOldMarker) -ge 0)
    } catch {
        
        $r.Warnings += ('二进制标记扫描失败：' + $_.Exception.Message)
    }

    
    if ($null -eq $r.FileVersion) {
        $r.Verdict = 'NO_VERSION'
        $r.Reason = ('读不到版本资源（FileVersion="' + $raw + '"）。这通常意味着它根本不是 .NET 程序集，' + '或者版本资源被剥掉了 —— 两种都不许进发行包')
        return $r
    }
    if ($r.FileVersion -lt $Min) {
        $r.Verdict = 'TOO_OLD'
        $r.Reason = ('代际过旧：实测 ' + $r.FileVersion.ToString() + ' < 下限 ' + $Min.ToString() + '（' + $r.Size + ' B）。这是 2026-11-29 之前的旧代 —— 装上去不会报错，只会静默丢功能')
        return $r
    }
    if ($r.HasOldMarker) {
        $r.Verdict = 'OLD_CODE'
        $r.Reason = ('版本号是新的（' + $r.FileVersion.ToString() + '）但 dll 里仍带着已废弃的「拒绝第二个 owner」闸：' + '这是「新版本号 + 旧代码」的组合，必须整批重建后再打包')
        return $r
    }
    if (-not $r.HasGenMarker) {
        $r.Warnings += ('未找到语义标记 "' + $script:PatchBusGenMarker + '"（版本号已通过，仅记录）')
    }
    $r.Verdict = 'OK'
    $sha12 = $(if ($r.Sha256.Length -ge 12) { $r.Sha256.Substring(0, 12) } else { $r.Sha256 })
    $r.Reason = ('代际通过：' + $r.FileVersion.ToString() + ' · ' + $r.Size + ' B · sha256=' + $sha12 + '…')
    return $r
}




function Assert-PatchBusGeneration {
    [CmdletBinding()]
    param(
        [Parameter(Mandatory = $true)][string]$Path,
        [string]$Where = '',
        [version]$Min = $null,
        [switch]$PassThru
    )
    $gen = Get-PatchBusGeneration -Path $Path -Min $Min
    
    foreach ($w in @($gen.Warnings)) { if ($w) { Write-Host ('[PatchBus 闸·告警] ' + $(if ($Where) { $Where + '：' } else { '' }) + $w) } }
    if ($gen.Verdict -ne 'OK') {
        $msg = '[PatchBus 闸·拒绝] ' + $(if ($Where) { $Where + '：' } else { '' }) + $gen.Reason
        throw $msg
    }
    Write-Host ('[PatchBus 闸·通过] ' + $(if ($Where) { $Where + '：' } else { '' }) + $gen.Reason)
    if ($PassThru) { return $gen }
}




function Assert-PatchBusNoDowngrade {
    [CmdletBinding()]
    param(
        [Parameter(Mandatory = $true)][string]$Source,      
        [Parameter(Mandatory = $true)][string]$Target,      
        [string]$Where = '',
        [switch]$AllowDowngrade
    )
    $src = Get-PatchBusGeneration -Path $Source
    if ($src.Verdict -ne 'OK') {
        throw ('[PatchBus 闸·拒绝] ' + $(if ($Where) { $Where + '：' } else { '' }) + '源文件不合格 —— ' + $src.Reason)
    }
    if (-not $src.Exists) {
        throw ('[PatchBus 闸·拒绝] ' + $(if ($Where) { $Where + '：' } else { '' }) + '源文件不存在：' + $Source)
    }
    if (-not (Test-Path -LiteralPath $Target -PathType Leaf)) {
        Write-Host ('[PatchBus 闸·通过] ' + $(if ($Where) { $Where + '：' } else { '' }) + '目标不存在，无需防降级（将新建 ' + $src.FileVersion.ToString() + '）')
        return
    }
    $dst = Get-PatchBusGeneration -Path $Target
    if ($null -eq $dst.FileVersion) {
        
        Write-Host ('[PatchBus 闸·告警] ' + $(if ($Where) { $Where + '：' } else { '' }) + '目标文件的版本读不出来（' + $Target + '）⇒ 无法判定是否降级，按「允许覆盖」处理')
        return
    }
    if ($dst.FileVersion -gt $src.FileVersion) {
        $msg = '[PatchBus 闸·拒绝] ' + $(if ($Where) { $Where + '：' } else { '' }) + '拒绝降级覆盖：目标已是更新代 ' + $dst.FileVersion.ToString() + '，而源是 ' + $src.FileVersion.ToString() + '。目标=' + $Target + ' 源=' + $Source
        if ($AllowDowngrade) { Write-Host ($msg + '（-AllowDowngrade：仅告警）') ; return }
        throw $msg
    }
    if ($dst.FileVersion -eq $src.FileVersion -and $dst.Sha256 -ne $src.Sha256) {
        Write-Host ('[PatchBus 闸·告警] ' + $(if ($Where) { $Where + '：' } else { '' }) + '同代际但内容不同（Debug/Release 或不同提交计数）；将覆盖：' + $dst.Sha256.Substring(0, 12) + '… -> ' + $src.Sha256.Substring(0, 12) + '…')
        return
    }
    Write-Host ('[PatchBus 闸·通过] ' + $(if ($Where) { $Where + '：' } else { '' }) + '允许覆盖：目标 ' + $dst.FileVersion.ToString() + ' -> 源 ' + $src.FileVersion.ToString())
}







function Test-PatchBusGenerationConsistency {
    [CmdletBinding()]
    param(
        [Parameter(Mandatory = $true)][string[]]$Paths,
        [string]$Where = ''
    )
    $seen = @()
    foreach ($p in $Paths) {
        if (-not (Test-Path -LiteralPath $p -PathType Leaf)) {
            $seen += [pscustomobject]@{ Path = $p; FileVersion = $null; Verdict = 'MISSING'; Size = 0 }
            continue
        }
        $g = Get-PatchBusGeneration -Path $p
        $seen += [pscustomobject]@{ Path = $p; FileVersion = $g.FileVersion; Verdict = $g.Verdict; Size = $g.Size }
    }
    $known = @($seen | Where-Object { $null -ne $_.FileVersion })
    $distinct = @($known | ForEach-Object { $_.FileVersion.ToString() } | Sort-Object -Unique)
    $ok = ($seen.Count -ge 2) -and ($distinct.Count -eq 1) -and (@($seen | Where-Object { $_.Verdict -ne 'OK' }).Count -eq 0)
    $tag = $(if ($ok) { '通过' } else { '不一致' })
    Write-Host ('[PatchBus 闸·同批一致性:' + $tag + '] ' + $(if ($Where) { $Where + '：' } else { '' }) + '参与 ' + $seen.Count + ' 份，版本集合 = [' + ($distinct -join ', ') + ']')
    foreach ($s in $seen) {
        Write-Host ('    ' + $(if ($null -ne $s.FileVersion) { $s.FileVersion.ToString() } else { '(缺)' }) + '  ' + $s.Verdict + '  ' + $s.Size + ' B  ' + $s.Path)
    }
    return $ok
}




function Invoke-PatchBusGateSelfTest {
    [CmdletBinding()]
    param(
        [string]$Good = '',
        [string[]]$Old = @()
    )
    $root = Split-Path -Parent (Split-Path -Parent (Split-Path -Parent $PSScriptRoot))
    
    $modsRoot = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)   
    if (-not $Good) {
        $cand = Join-Path $PSScriptRoot 'bin\Release\net6.0\Suzerain.PatchBus.dll'
        if (Test-Path -LiteralPath $cand) { $Good = $cand }
        else {
            $hit = Get-ChildItem -LiteralPath (Join-Path $PSScriptRoot 'bin') -Filter 'Suzerain.PatchBus.dll' -Recurse -File -ErrorAction SilentlyContinue |
                   Sort-Object LastWriteTime -Descending | Select-Object -First 1
            if ($hit) { $Good = $hit.FullName }
        }
    }
    if (@($Old).Count -eq 0) {
        $Old = @(
            (Join-Path $modsRoot '_releases\Oikonomia-2.13.12\payload\Suzerain.PatchBus.dll'),
            (Join-Path $modsRoot '_releases\TerraPromissa-0.2.99\payload\Suzerain.PatchBus.dll')
        )
    }

    
    
    $script:pbChecks = 0
    $script:pbFailed = 0
    function PbT([string]$name, [bool]$ok, [string]$note) {
        $script:pbChecks++
        if ($ok) { Write-Host ('[OK ] ' + $name) }
        else { $script:pbFailed++; Write-Host ('[BAD] ' + $name + '  ' + $note) }
    }

    Write-Host '── PatchBusGate 自检 ────────────────────────────────────────'
    Write-Host ('   下限版本     = ' + $script:PatchBusMinVersion.ToString())
    Write-Host ('   阳性对照件   = ' + $Good)
    foreach ($o in $Old) { Write-Host ('   阴性对照件   = ' + $o) }

    
    $missing = @()
    if (-not $Good -or -not (Test-Path -LiteralPath $Good -PathType Leaf)) { $missing += ('阳性对照件缺失：' + $Good) }
    $oldPresent = @()
    foreach ($o in $Old) { if (Test-Path -LiteralPath $o -PathType Leaf) { $oldPresent += $o } }
    if ($oldPresent.Count -eq 0) { $missing += '阴性对照件（旧代 dll）一份都不在' }
    if ($missing.Count -gt 0) {
        foreach ($m in $missing) { Write-Host ('[仪器无效] ' + $m) }
        Write-Host 'SUMMARY checks=0 failed=0 instrument=INVALID'
        return 2
    }
    if ($oldPresent.Count -lt @($Old).Count) { Write-Host ('[warn] 阴性对照件缺 ' + (@($Old).Count - $oldPresent.Count) + ' 份（仍用剩下的跑）') }

    
    $g = Get-PatchBusGeneration -Path $Good
    PbT ('阳性对照：当今代 dll 判为 OK（实测 ' + $(if ($g.FileVersion) { $g.FileVersion.ToString() } else { '?' }) + ' / ' + $g.Size + ' B）') ($g.Verdict -eq 'OK') ('verdict=' + $g.Verdict + ' reason=' + $g.Reason)
    $threw = $false
    try { Assert-PatchBusGeneration -Path $Good -Where 'selftest' | Out-Null } catch { $threw = $true; Write-Host ('[BAD] 阳性件被拒：' + $_.Exception.Message) }
    PbT '阳性对照：Assert-PatchBusGeneration 不拒绝当今代 dll' (-not $threw) ''

    
    foreach ($o in $oldPresent) {
        $og = Get-PatchBusGeneration -Path $o
        PbT ('阴性对照：旧代被拒 ' + $(Split-Path -Leaf (Split-Path -Parent (Split-Path -Parent $o))) + '（实测 ' + $(if ($og.FileVersion) { $og.FileVersion.ToString() } else { '无版本' }) + ' / ' + $og.Size + ' B）') ($og.Verdict -ne 'OK') ('verdict=' + $og.Verdict)
        $t2 = $false
        try { Assert-PatchBusGeneration -Path $o -Where 'selftest' | Out-Null } catch { $t2 = $true }
        PbT ('阴性对照：Assert 对旧代抛异常 ' + $og.Size + ' B') $t2 'gate 未拒绝旧代 ⇒ 闸失效'
    }

    
    foreach ($o in $oldPresent) {
        $t3 = $false
        try { Assert-PatchBusNoDowngrade -Source $o -Target $Good -Where 'selftest' } catch { $t3 = $true }
        PbT ('降级闸：旧代 -> 新代 必须拒（源 ' + (Get-PatchBusGeneration -Path $o).Size + ' B）') $t3 '降级未被拒 ⇒ 闸失效'
    }
    
    foreach ($o in $oldPresent) {
        $t4 = $true
        try { Assert-PatchBusNoDowngrade -Source $Good -Target $o -Where 'selftest' | Out-Null } catch { $t4 = $false; Write-Host ('[BAD] 合法升级被拒：' + $_.Exception.Message) }
        PbT '升级闸：新代 -> 旧代 必须放行（反-假阳性对照）' $t4 '合法升级被拒 ⇒ 闸过严'
        break
    }
    
    $ghost = Join-Path ([System.IO.Path]::GetTempPath()) ('pb-gate-ghost-' + [guid]::NewGuid().ToString('N') + '.dll')
    $t5 = $true
    try { Assert-PatchBusNoDowngrade -Source $Good -Target $ghost -Where 'selftest' | Out-Null } catch { $t5 = $false }
    PbT '部署闸：目标不存在 ⇒ 放行（新建）' $t5 ''

    
    $gMiss = Get-PatchBusGeneration -Path $ghost
    PbT '仪器：不存在的文件判 MISSING（不许假 OK）' ($gMiss.Verdict -eq 'MISSING') ('verdict=' + $gMiss.Verdict)
    $txt = Join-Path ([System.IO.Path]::GetTempPath()) ('pb-gate-notdll-' + [guid]::NewGuid().ToString('N') + '.dll')
    [System.IO.File]::WriteAllText($txt, 'this is not a .NET assembly', (New-Object System.Text.UTF8Encoding($false)))
    $gTxt = Get-PatchBusGeneration -Path $txt
    
    
    PbT '仪器：非程序集绝不能被判 OK（读不到版本 ⇒ 拒绝，不许猜）' ($gTxt.Verdict -ne 'OK') ('verdict=' + $gTxt.Verdict + ' raw=' + $gTxt.FileVersionRaw)
    $t6 = $false
    try { Assert-PatchBusGeneration -Path $txt -Where 'selftest' | Out-Null } catch { $t6 = $true }
    PbT '仪器：非程序集被 Assert 拒' $t6 ''
    Remove-Item -LiteralPath $txt -Force -ErrorAction SilentlyContinue

    
    $same = Test-PatchBusGenerationConsistency -Paths @($Good, $Good) -Where 'selftest'
    PbT '一致性：同版两份判一致' ($same -eq $true) ''
    $mixed = Test-PatchBusGenerationConsistency -Paths @($Good, $oldPresent[0]) -Where 'selftest'
    PbT '一致性：新代+旧代混装判不一致' ($mixed -eq $false) '混装未被发现 ⇒ 同批闸失效'

    Write-Host ('SUMMARY checks=' + $script:pbChecks + ' failed=' + $script:pbFailed)
    if ($script:pbFailed -gt 0) { return 1 }
    return 0
}


if ($SelfTest) {
    $rc = Invoke-PatchBusGateSelfTest -Good $GoodDll -Old $OldDlls
    exit $rc
}
