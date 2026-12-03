






































param(
    [Parameter(Mandatory = $false)][string]$Readme = '',
    [switch]$SelfTest
)
$ErrorActionPreference = 'Stop'



$comps = @(
    @{ Key = 'oikonomia';            Re = '(?i)oikonomia' },
    @{ Key = 'horrifyingbombardment'; Re = '(?i)horrifying\s*bombardment|(?i)\bHB\b' },
    @{ Key = 'warprobe';             Re = '(?i)war\s*probe' },
    @{ Key = 'suzeraingui';          Re = '(?i)suzeraingui|(?i)trainer|(?i)修改器' },
    @{ Key = 'bepinex';              Re = '(?i)bepinex' }
)
$VerBody = '[^\r\n]*?v?(\d+\.\d+\.\d+(?:-[0-9A-Za-z.]+)?)'
foreach ($c in $comps) { $c.Pattern = '(?:' + $c.Re + ')' + $VerBody }   

$LoadingRe = 'Loading\s*\[([^\]\r\n]+)\]'

function Get-Declared([string]$text) {
    $declared = @{}
    
    foreach ($line in ($text -split "`r?`n")) {
        if ($line -match 'Loading') { continue }
        foreach ($c in $comps) {
            $mm = [regex]::Matches($line, $c.Pattern)
            foreach ($x in $mm) {
                if ($x.Groups[1].Success -and $x.Groups[1].Value) { $declared[$c.Key] = $x.Groups[1].Value }
            }
        }
    }
    return $declared
}

function Test-Readme([string]$text) {
    $declared = Get-Declared $text
    $checked = 0; $skipped = 0
    $stale = New-Object System.Collections.Generic.List[string]
    foreach ($m in [regex]::Matches($text, $LoadingRe)) {
        $inner = $m.Groups[1].Value.Trim()
        $vm = [regex]::Match($inner, '(\d+\.\d+\.\d+(?:-[0-9A-Za-z.]+)?)\s*$')
        if (-not $vm.Success) { $skipped++; continue }          
        $ver = $vm.Groups[1].Value
        $name = $inner.Substring(0, $vm.Index).Trim()
        $hit = $null
        foreach ($c in $comps) { if ($name -match $c.Re) { $hit = $c.Key; break } }
        if (-not $hit -or -not $declared.ContainsKey($hit)) { $skipped++; continue }
        $checked++
        if ($declared[$hit] -ne $ver) {
            $stale.Add($name.Trim() + "=" + $ver + "(正文声明 " + $declared[$hit] + ")")
        }
    }
    return @{ Declared = $declared; Checked = $checked; Skipped = $skipped; Stale = $stale }
}

function Invoke-Gate([string]$path) {
    if (-not (Test-Path $path)) {
        Write-Host ("[说明版本检查] 找不到文件：" + $path) -ForegroundColor Red
        Write-Host "README_VER_CHECK: FAIL stale=<readme-missing> checked=0 skipped=0"; return 2
    }
    $text = [System.IO.File]::ReadAllText($path, [System.Text.Encoding]::UTF8)
    $r = Test-Readme $text

    
    if ($r.Checked -eq 0) {
        Write-Host ("[说明版本检查] ✗ 无可比对项：0 条样例行带具体版本号（跳过 " + $r.Skipped + " 条）") -ForegroundColor Red
        Write-Host "  ⇒ 本项**没有验过任何东西**，因此不能报 PASS。常见原因：样例行写的是占位符"
        Write-Host "     例：Loading [Oikonomia （版本见上表三 · 自动同步）]  —— 这种形态里没有版本号，本闸无从比对。"
        Write-Host "  ⇒ 处置二选一：① 样例行写具体版本（随后由本闸守着）；② 在模板里删掉这段占位样例。"
        Write-Host ("  文档：" + $path)
        Write-Host ("README_VER_CHECK: FAIL(ITEM0) stale= checked=" + $r.Checked + " skipped=" + $r.Skipped)
        return 1
    }
    if ($r.Stale.Count -gt 0) {
        Write-Host ("[说明版本检查] ✗ 样例日志的版本与正文声明不符：" + ($r.Stale -join '；')) -ForegroundColor Red
        Write-Host "  ⇒ 样例没跟着组件升级 ✗ —— 请更新 tools\先读我.template.txt 后重打。" -ForegroundColor Red
        Write-Host ("  文档：" + $path)
        Write-Host ("README_VER_CHECK: FAIL stale=" + ($r.Stale -join ';') + " checked=" + $r.Checked + " skipped=" + $r.Skipped)
        return 1
    }
    Write-Host ("[说明版本检查] ✓ 样例版本与正文声明一致（比对 " + $r.Checked + " 条，跳过 " + $r.Skipped + " 条）") -ForegroundColor Green
    Write-Host ("README_VER_CHECK: PASS stale= checked=" + $r.Checked + " skipped=" + $r.Skipped)
    return 0
}


function Test-SelfControls {
    $fail = 0
    $body = "组件表`n· 安济艺术 Oikonomia v2.13.11`n· HorrifyingBombardment v0.4.0-alpha3`n`n自查：`n    Loading [Oikonomia {0}]`n    Loading [Horrifying Bombardment {1}]`n"

    
    $a = $body -f '2.13.11', '0.4.0-alpha3'
    $ra = Test-Readme $a
    $okA = ($ra.Checked -eq 2 -and $ra.Stale.Count -eq 0)
    Write-Host ('[CTL A] 样例==声明 ⇒ 期望 PASS，实测 checked=' + $ra.Checked + ' stale=' + $ra.Stale.Count + '  ' + $(if ($okA) { 'OK' } else { 'BAD' }))
    if (-not $okA) { $fail++ }

    
    $b = $body -f '2.6.0', '0.4.0-alpha3'
    $rb = Test-Readme $b
    $okB = ($rb.Stale.Count -eq 1 -and ($rb.Stale -join ';') -match 'Oikonomia=2\.6\.0')
    Write-Host ('[CTL B] 样例 2.6.0 ≠ 声明 2.13.11 ⇒ 期望 FAIL(Oikonomia)，实测 stale=' + ($rb.Stale -join ';') + '  ' + $(if ($okB) { 'OK' } else { 'BAD' }))
    if (-not $okB) { $fail++ }

    
    $okC = ($ra.Declared.ContainsKey('horrifyingbombardment') -and $ra.Declared['horrifyingbombardment'] -eq '0.4.0-alpha3')
    Write-Host ("[CTL C] 含 `|` 的组件名声明版本必须非空 ⇒ 期望 '0.4.0-alpha3'，实测 '" + $ra.Declared['horrifyingbombardment'] + "'  " + $(if ($okC) { 'OK' } else { 'BAD' }))
    if (-not $okC) { $fail++ }

    
    $okD = ($rb.Declared.ContainsKey('oikonomia') -and $rb.Declared['oikonomia'] -eq '2.13.11')
    Write-Host ("[CTL D] 声明值不得被样例行覆盖 ⇒ 期望 '2.13.11'，实测 '" + $rb.Declared['oikonomia'] + "'  " + $(if ($okD) { 'OK' } else { 'BAD' }))
    if (-not $okD) { $fail++ }

    
    $e = $body -f '（版本见上表三 · 自动同步）', '（版本见上表三 · 自动同步）'
    $re5 = Test-Readme $e
    $okE = ($re5.Checked -eq 0 -and $re5.Skipped -eq 2)
    Write-Host ('[CTL E] 占位符样例（无版本号）⇒ 期望 checked=0 skipped=2（随后必须 FAIL(ITEM0)），实测 checked=' + $re5.Checked + ' skipped=' + $re5.Skipped + '  ' + $(if ($okE) { 'OK' } else { 'BAD' }))
    if (-not $okE) { $fail++ }

    if ($fail -gt 0) { Write-Host ('[INSTRUMENT-BROKEN] ' + $fail + '/5 对照未按预期'); return 2 }
    Write-Host '[selftest] 5/5 对照 OK（阴性 1 + 阳性 4）'
    return 0
}

if ($SelfTest) { exit (Test-SelfControls) }
if (-not $Readme) { Write-Host '[ENV] 需要 -Readme <先读我.txt>，或用 -SelfTest 只跑对照'; exit 2 }
exit (Invoke-Gate $Readme)
