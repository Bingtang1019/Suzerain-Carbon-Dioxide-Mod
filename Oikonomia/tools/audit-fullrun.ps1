
















param(
    [Parameter(Position = 0)][string]$Jsonl = '',
    [string]$SavePath = '',
    [string]$Session = '',
    [switch]$Json,
    [switch]$Quiet
)

$ErrorActionPreference = 'Stop'
try { [Console]::OutputEncoding = [System.Text.Encoding]::UTF8 } catch { }


$MEGA_FLAGS = @(
    'BaseGame.Decision_Turn06_Megaproject_Benfi',
    'BaseGame.Decision_Turn06_Megaproject_Conriat',
    'BaseGame.Decision_Turn06_Megaproject_Morna',
    'BaseGame.Decision_Turn06_Megaproject_Sarna'
)
$MEGA_STATUS = @(
    'Progress_InternationalAirport',
    'Progress_IndustrialZone',
    'Progress_SeaPort',
    'Progress_AgriculturalZone'
)





$MEGA2_SEED = @(
    [pscustomobject]@{ City = 'Sordland_City_Benfi';   Flag = $MEGA_FLAGS[0]; Progress = 'Progress_InternationalAirport'; Built = 'City_TheJewel' },
    [pscustomobject]@{ City = 'Sordland_City_Conriat'; Flag = $MEGA_FLAGS[1]; Progress = 'Progress_IndustrialZone';        Built = 'City_IndustrialCenter' },
    [pscustomobject]@{ City = 'Sordland_City_Morna';   Flag = $MEGA_FLAGS[2]; Progress = 'Progress_SeaPort';               Built = 'City_MornaPort' },
    [pscustomobject]@{ City = 'Sordland_City_Sarna';   Flag = $MEGA_FLAGS[3]; Progress = 'Progress_AgriculturalZone';      Built = 'City_SarnaAgricultureCity' }
)
$T1_STATUS = @('Progress_Highway', 'Progress_Railway')
$T1_FLAGS = @('BaseGame.Turn01_InT_Investment_Highway', 'BaseGame.Turn01_InT_Investment_Railway')
$REGIONS = @('Gruni', 'Bergia', 'Lorren', 'Agnland')


function P {
    param($Obj, [string]$Name)
    if ($null -eq $Obj) { return $null }
    try {
        $p = $Obj.PSObject.Properties[$Name]
        if ($null -ne $p) { return $p.Value }
    } catch { }
    return $null
}
function A {
    param($Value)
    if ($null -eq $Value) { return @() }
    return @($Value)
}
function S {
    param($Value)
    if ($null -eq $Value) { return '' }
    return [string]$Value
}
function I {
    param($Value)
    if ($null -eq $Value) { return $null }
    try { return [int]$Value } catch { return $null }
}
function Cap {
    param($Value, [int]$Max)
    $s = S $Value
    if ($s.Length -le $Max) { return $s }
    return $s.Substring(0, $Max) + '…'
}
function Mark {
    param([bool]$Ok)
    if ($Ok) { return '✓' } else { return '✘' }
}

$rows = New-Object System.Collections.ArrayList
function AddRow {
    param([string]$Id, [string]$Name, [string]$Verdict, [string]$Evidence)
    [void]$rows.Add([pscustomobject]@{ Id = $Id; Name = $Name; Verdict = $Verdict; Evidence = $Evidence })
}


if ([string]::IsNullOrEmpty($Jsonl)) {
    $envPath = [Environment]::GetEnvironmentVariable('OIK_FULLRUN_JSONL')
    if (-not [string]::IsNullOrEmpty($envPath)) { $Jsonl = $envPath }
}
if ([string]::IsNullOrEmpty($Jsonl)) {
    $candidate = Join-Path $PSScriptRoot '..\_verify\artifacts\fullrun.jsonl'
    if (Test-Path -PathType Leaf $candidate) { $Jsonl = $candidate }
}
if ([string]::IsNullOrEmpty($Jsonl)) {
    Write-Host '[STOP] 仪器无效：没有给 -Jsonl，且默认路径不存在。'
    Write-Host '       插件产物在 <游戏>\BepInEx\plugins\_verify\artifacts\fullrun.jsonl（可在 cfg [Probe.FullRun] Dir 改）。'
    exit 2
}
if (Test-Path -PathType Container $Jsonl) { $Jsonl = Join-Path $Jsonl 'fullrun.jsonl' }
if (-not (Test-Path -PathType Leaf $Jsonl)) {
    Write-Host ('[STOP] 仪器无效：找不到 JSONL = ' + $Jsonl)
    exit 2
}

$lines = [System.IO.File]::ReadAllLines((Resolve-Path $Jsonl).Path, [System.Text.Encoding]::UTF8)
$all = New-Object System.Collections.ArrayList
$badLines = 0
foreach ($line in $lines) {
    if ([string]::IsNullOrWhiteSpace($line)) { continue }
    try {
        $o = $line | ConvertFrom-Json
        if ($null -ne (P $o 'type')) { [void]$all.Add($o) }
    } catch { $badLines++ }
}
if ($all.Count -eq 0) {
    Write-Host ('[STOP] 仪器无效：JSONL 里没有可解析事件（坏行=' + $badLines + '）')
    exit 2
}

$starts = @($all | Where-Object { (S (P $_ 'type')) -eq 'session.start' })
if ($starts.Count -eq 0) {
    Write-Host '[STOP] 仪器无效：没有 session.start ⇒ 无法证明探针装过/挂了几个钩子'
    exit 2
}

$start = $null
if (-not [string]::IsNullOrEmpty($Session)) {
    $start = @($starts | Where-Object { (S (P $_ 'session')) -eq $Session } | Select-Object -Last 1)
    if ($start.Count -eq 0) {
        Write-Host ('[STOP] 仪器无效：找不到 session=' + $Session)
        exit 2
    }
    $start = $start[0]
} else {
    $start = $starts[$starts.Count - 1]
}
$sessId = S (P $start 'session')
$ev = @($all | Where-Object { (S (P $_ 'session')) -eq $sessId })
if ($ev.Count -eq 0) { $ev = @($all) }   
$ev = @($ev | Sort-Object { $n = I (P $_ 'seq'); if ($null -eq $n) { [int]::MaxValue } else { $n } })

function Events {
    param([string]$Type)
    return @($script:ev | Where-Object { (S (P $_ 'type')) -eq $Type })
}
function LastEvent {
    param([string]$Type)
    $x = @(Events $Type)
    if ($x.Count -eq 0) { return $null }
    return $x[$x.Count - 1]
}

$hooks = P $start 'hooks'
$cfg = P $start 'cfg'
$hooksOk = I (P $start 'hooksOk')
if ($null -eq $hooksOk) { $hooksOk = 0 }
$stepHookOk = I (P (P $hooks 'step.enter') 'ok')
if ($null -eq $stepHookOk) { $stepHookOk = 0 }

if (-not $Quiet) {
    Write-Host '══════════ 全流程只读探针 · 判定表 ══════════'
    Write-Host ('JSONL   : ' + (Resolve-Path $Jsonl).Path)
    Write-Host ('session : ' + $sessId + ' ｜ 事件 ' + $ev.Count + ' 条 ｜ 坏行 ' + $badLines)
    Write-Host ('plugin  : ' + (S (P $start 'plugin')) + ' ｜ 钩子 ok=' + $hooksOk + ' ｜ 探针配置=' + (S (P $cfg 'probeEnabled')))
    Write-Host ''
}


function ReadSaveFile {
    param([string]$Path)
    if ([string]::IsNullOrEmpty($Path)) { return $null }
    if (-not (Test-Path -PathType Leaf $Path)) {
        Write-Host ('[WARN] 存档不存在，K8/K9/K10 只吃事件：' + $Path)
        return $null
    }
    try {
        $raw = [System.IO.File]::ReadAllText($Path, [System.Text.Encoding]::UTF8)
        $obj = $raw | ConvertFrom-Json
        $varsText = S (P $obj 'variables')
        $vars = @{}
        foreach ($m in [regex]::Matches($varsText, '\["(?<k>[^"]+)"\]\s*=\s*(?<v>-?\d+(?:\.\d+)?|true|false)')) {
            $v = $m.Groups['v'].Value
            if ($v -eq 'true') { $vars[$m.Groups['k'].Value] = $true }
            elseif ($v -eq 'false') { $vars[$m.Groups['k'].Value] = $false }
            else {
                $n = 0.0
                if ([double]::TryParse($v, [ref]$n)) { $vars[$m.Groups['k'].Value] = [int]$n }
                else { $vars[$m.Groups['k'].Value] = $v }
            }
        }
        if (-not $vars.ContainsKey('BaseGame.GovernmentBudget')) {
            Write-Host '[WARN] 存档里没有阳性对照 BaseGame.GovernmentBudget ⇒ 存档交叉核对记为 UNVERIFIED'
            return $null
        }
        return [pscustomobject]@{
            Path = $Path
            Vars = $vars
            Updates = @(P $obj 'entityUpdates')
            Turn = P $obj 'turnNo'
            Valid = $true
        }
    } catch {
        Write-Host ('[WARN] 存档解析失败，交叉核对记为 UNVERIFIED：' + $_.Exception.Message)
        return $null
    }
}

$save = ReadSaveFile $SavePath
$saveMegaN = $null
$saveMegaM = $null
$saveMegaK = $null
$saveMegaCovered = @()
$saveMegaUncovered = @()
$saveCityEffects = @{}
$saveMegaData = $false
$saveT1Both = $false
$saveT1Progress = $false
$saveT1Data = $false
$saveDupPairs = @()
if ($null -ne $save) {
    $presentFlagKeys = 0
    $n = 0
    foreach ($f in $MEGA_FLAGS) {
        if ($save.Vars.ContainsKey($f)) { $presentFlagKeys++ }
        if ($save.Vars.ContainsKey($f) -and $save.Vars[$f] -eq $true) { $n++ }
    }
    if ($presentFlagKeys -gt 0) {
        $saveMegaN = $n
        $statusSeen = New-Object 'System.Collections.Generic.HashSet[string]'
        $pairCounts = @{}
        $cityEffects = @{}
        foreach ($u in $save.Updates) {
            $nm = S (P $u 'nameInDatabase')   
            $fn = S (P $u 'fieldName')        
            $fv = S (P $u 'fieldValue')       
            if ($MEGA_STATUS -contains $nm) { [void]$statusSeen.Add($nm) }
            if ($MEGA_STATUS -contains $nm -or $T1_STATUS -contains $nm) {
                $key = $nm + '|' + $fn
                if ($pairCounts.ContainsKey($key)) { $pairCounts[$key] = [int]$pairCounts[$key] + 1 }
                else { $pairCounts[$key] = 1 }
            }
            if ($fn -like 'StatusEffect_*' -and $fv -ne '') {
                if ($cityEffects.ContainsKey($nm)) { $cityEffects[$nm] += $fv } else { $cityEffects[$nm] = @($fv) }
            }
        }
        $saveMegaM = $statusSeen.Count
        $saveCityEffects = $cityEffects
        
        $k = 0
        $covered = @(); $uncovered = @()
        foreach ($seed in $MEGA2_SEED) {
            $hasBuilt = ($cityEffects.ContainsKey($seed.City) -and (@($cityEffects[$seed.City]) -contains $seed.Built))
            $hasProg = ($statusSeen.Contains($seed.Progress))
            if ($hasBuilt) { $k++ }
            $flagTrue = ($save.Vars.ContainsKey($seed.Flag) -and $save.Vars[$seed.Flag] -eq $true)
            if ($hasBuilt -or $hasProg) { $covered += ($seed.City + '(' + $(if ($hasBuilt) { '建成' } else { '进度' }) + ')') }
            elseif ($flagTrue) { $uncovered += $seed.City }
        }
        $saveMegaK = $k
        $saveMegaCovered = $covered
        $saveMegaUncovered = $uncovered
        $saveMegaData = $true
        foreach ($k2 in $pairCounts.Keys) {
            if ([int]$pairCounts[$k2] -gt 1) { $saveDupPairs += ($k2 + ' ×' + $pairCounts[$k2]) }
        }
    }
    $t1FlagCount = 0
    foreach ($f in $T1_FLAGS) { if ($save.Vars.ContainsKey($f) -and $save.Vars[$f] -eq $true) { $t1FlagCount++ } }
    $hasH = $false; $hasR = $false
    foreach ($u in $save.Updates) {
        $nm = S (P $u 'nameInDatabase')
        if ($nm -eq 'Progress_Highway') { $hasH = $true }
        if ($nm -eq 'Progress_Railway') { $hasR = $true }
    }
    $saveT1Data = $true
    $saveT1Both = ($t1FlagCount -eq 2)
    $saveT1Progress = ($hasH -and $hasR)
}


$opens = @(Events 'decision.open')
$clicks = @(Events 'decision.click' | Where-Object { (P $_ 'isSyntheticConfirm') -ne $true })
$confirms = @(Events 'decision.confirm')
$dones = @(Events 'decision.done')
$budgets = @(Events 'decision.budget')
$luaRuns = @(Events 'lua.run')
$steps = @(Events 'step.enter')
$snaps = @(Events 'state.snapshot')
$mega = @(Events 'mega2.heal')
$t1s = @(Events 't1.both')
$decrees = @(Events 'decree.sign')
$suppressed = @(Events 'probe.suppressed')
$openSnaps = @($snaps | Where-Object { (S (P $_ 'reason')) -eq 'decision.open' })
$doneSnaps = @($snaps | Where-Object { (S (P $_ 'reason')) -eq 'decision.done' })

function FindOpenSnap {
    param([string]$Decision, [int]$BeforeSeq)
    $best = $null
    foreach ($s in $openSnaps) {
        if ((S (P $s 'decision')) -ne $Decision) { continue }
        $q = I (P $s 'seq')
        if ($null -ne $q -and $q -lt $BeforeSeq) { $best = $s }
    }
    return $best
}
function FindDoneSnap {
    param([string]$Decision, [int]$AfterSeq)
    foreach ($s in $doneSnaps) {
        if ((S (P $s 'decision')) -ne $Decision) { continue }
        $q = I (P $s 'seq')
        if ($null -ne $q -and $q -gt $AfterSeq) { return $s }
    }
    return $null
}




try {
    $groups = @{}
    foreach ($c in $clicks) {
        $dec = S (P $c 'decision')
        $os = S (P $c 'openSeq')
        $key = $dec + '|' + $os
        if (-not $groups.ContainsKey($key)) { $groups[$key] = New-Object System.Collections.ArrayList }
        [void]$groups[$key].Add($c)
    }
    $candidates = 0
    $fails = @()
    $passes = @()
    $abandoned = @()
    foreach ($k in $groups.Keys) {
        $arr = @($groups[$k])
        if ($arr.Count -lt 2) { continue }
        $candidates++
        $dec = S (P $arr[0] 'decision')
        $os = I (P $arr[0] 'openSeq')
        $first = $arr[0]
        $last = $arr[$arr.Count - 1]
        $cf = @($confirms | Where-Object {
            (S (P $_ 'decision')) -eq $dec -and (I (P $_ 'openSeq')) -eq $os
        })
        $doneBetween = @($dones | Where-Object {
            (S (P $_ 'decision')) -eq $dec -and
            (I (P $_ 'seq')) -gt (I (P $first 'seq')) -and
            (I (P $_ 'seq')) -lt (I (P $last 'seq'))
        })
        
        $doneAfter = @($dones | Where-Object {
            (S (P $_ 'decision')) -eq $dec -and (I (P $_ 'seq')) -gt (I (P $first 'seq'))
        })
        if ($cf.Count -eq 0) {
            if ($doneAfter.Count -gt 0) {
                
                $fails += ($dec + ' 有 ' + $arr.Count + ' 次点击、且已落账，但全程无 confirm（openSeq=' + $os + '）')
            } else {
                
                $abandoned += ($dec + '（' + $arr.Count + ' 击，未落账，openSeq=' + $os + '）')
            }
        }
        elseif ($doneBetween.Count -gt 0) { $fails += ($dec + ' 两次点击之间出现 decision.done') }
        else { $passes += ($dec + ' clicks=' + $arr.Count + ' confirmSeq=' + (S (P $cf[0] 'seq'))) }
    }
    $abandonNote = ''
    if ($abandoned.Count -gt 0) { $abandonNote = ' ｜ 未落账页（不计入 FAIL）：' + ($abandoned -join '；') }
    if ($candidates -eq 0) {
        AddRow 'K1' '多选生效' 'UNVERIFIED' '未观察到同一决策页 ≥2 条真实 decision.click（可能没走到 C2 目标页，或 C2 未开）'
    } elseif ($fails.Count -gt 0) {
        AddRow 'K1' '多选生效' 'FAIL' (Cap (($fails -join '；') + ' ｜ 通过组：' + ($passes -join '；') + $abandonNote) 900)
    } elseif ($passes.Count -eq 0) {
        AddRow 'K1' '多选生效' 'UNVERIFIED' (Cap ('没有可判定的落账组。' + $abandonNote) 900)
    } else {
        AddRow 'K1' '多选生效' 'PASS' (Cap ('通过 ' + $passes.Count + ' 组：' + ($passes -join '；') + $abandonNote) 900)
    }
} catch { AddRow 'K1' '多选生效' 'UNVERIFIED' ('审计器异常：' + $_.Exception.Message) }




try {
    if ($confirms.Count -eq 0) {
        AddRow 'K2' '每项只执行一次' 'UNVERIFIED' '没有 decision.confirm'
    } elseif (($luaRuns.Count -eq 0) -and ((I (P (P $hooks 'lua.run') 'ok')) -eq 0)) {
        AddRow 'K2' '每项只执行一次' 'UNVERIFIED' 'lua.run 钩子成功数为 0，无法核对 Instruction 执行次数'
    } else {
        $fails = @(); $ok = @()
        foreach ($cf in $confirms) {
            $dec = S (P $cf 'decision')
            $hashes = @(A (P $cf 'instructionHashes') | ForEach-Object { S $_ } | Select-Object -Unique)
            if ($hashes.Count -eq 0) { $fails += ($dec + ' 的 confirm 没有 instructionHashes'); continue }
            foreach ($h in $hashes) {
                $cnt = @($luaRuns | Where-Object { (S (P $_ 'instructionHash')) -eq $h }).Count
                if ($cnt -ne 1) { $fails += ($dec + ' hash=' + $h.Substring(0, [Math]::Min(8, $h.Length)) + ' 执行=' + $cnt) }
                else { $ok += $h.Substring(0, [Math]::Min(8, $h.Length)) }
            }
        }
        if ($fails.Count -gt 0) { AddRow 'K2' '每项只执行一次' 'FAIL' (Cap ($fails -join '；') 900) }
        elseif ($ok.Count -eq 0) { AddRow 'K2' '每项只执行一次' 'UNVERIFIED' 'confirm 的 hash 集合为空' }
        else { AddRow 'K2' '每项只执行一次' 'PASS' ('核对 ' + $ok.Count + ' 个 instruction hash，均恰好执行 1 次：' + (Cap ($ok -join ',') 400)) }
    }
} catch { AddRow 'K2' '每项只执行一次' 'UNVERIFIED' ('审计器异常：' + $_.Exception.Message) }




try {
    if ($dones.Count -eq 0) {
        AddRow 'K3' '落账恰一次' 'UNVERIFIED' '没有 decision.done（钩子可能没触发，或本局没完成决策）'
    } else {
        $counts = @{}
        foreach ($d in $dones) {
            $dec = S (P $d 'decision')
            if ($counts.ContainsKey($dec)) { $counts[$dec] = [int]$counts[$dec] + 1 }
            else { $counts[$dec] = 1 }
        }
        
        
        
        $loadSeqs = @($mega | Where-Object { (S (P $_ 'where')) -eq 'LoadSaveFile' } | ForEach-Object { I (P $_ 'seq') } | Sort-Object)
        $fails = @()
        $reloadOk = @()
        foreach ($dec in $counts.Keys) {
            if ([int]$counts[$dec] -eq 1) { continue }
            $decDones = @($dones | Where-Object { (S (P $_ 'decision')) -eq $dec } | Sort-Object { I (P $_ 'seq') })
            $unexplained = 0
            for ($i = 1; $i -lt $decDones.Count; $i++) {
                $prevSeq = I (P $decDones[$i - 1] 'seq')
                $curSeq = I (P $decDones[$i] 'seq')
                $hit = @($loadSeqs | Where-Object { $_ -gt $prevSeq -and $_ -lt $curSeq })
                if ($hit.Count -eq 0) { $unexplained++ }
            }
            if ($unexplained -gt 0) { $fails += ($dec + ' done=' + $counts[$dec] + '（其中 ' + $unexplained + ' 次无法用读档解释）') }
            else { $reloadOk += ($dec + ' done=' + $counts[$dec]) }
        }
        foreach ($cf in $confirms) {
            $dec = S (P $cf 'decision')
            if (-not $counts.ContainsKey($dec)) { $fails += ($dec + ' 已 confirm 但 0 条 decision.done') }
        }
        if ($fails.Count -gt 0) { AddRow 'K3' '落账恰一次' 'FAIL' (Cap ($fails -join '；') 900) }
        else {
            $sum = ($counts.Values | Measure-Object -Sum).Sum
            $note = ''
            if ($reloadOk.Count -gt 0) { $note = ' ｜ 读档重入已豁免：' + ($reloadOk -join '；') }
            AddRow 'K3' '落账恰一次' 'PASS' (Cap ('决策 ' + $counts.Count + ' 个，done 总数=' + $sum + '，每个均 1' + $note) 900)
        }
    }
} catch { AddRow 'K3' '落账恰一次' 'UNVERIFIED' ('审计器异常：' + $_.Exception.Message) }




try {
    if ($confirms.Count -eq 0) {
        AddRow 'K4' 'step 推进' 'UNVERIFIED' '没有 decision.confirm'
    } elseif ($stepHookOk -eq 0) {
        AddRow 'K4' 'step 推进' 'UNVERIFIED' 'step.enter 钩子成功数为 0'
    } else {
        $fails = @(); $ok = @()
        foreach ($cf in $confirms) {
            $dec = S (P $cf 'decision')
            $cq = I (P $cf 'seq')
            $next = @($steps | Where-Object { (I (P $_ 'seq')) -gt $cq } | Select-Object -First 1)
            if ($next.Count -eq 0) { $fails += ($dec + ' confirm 后没有 step.enter'); continue }
            $ct = S (P $cf 'turn'); $cs = S (P $cf 'step')
            $nt = S (P $next[0] 'turn'); $ns = S (P $next[0] 'step')
            $reopen = @($opens | Where-Object {
                (S (P $_ 'decision')) -eq $dec -and (I (P $_ 'seq')) -gt $cq -and (I (P $_ 'seq')) -lt (I (P $next[0] 'seq'))
            })
            if ($ct -eq $nt -and $cs -eq $ns) { $fails += ($dec + ' 后 step 未变（仍 ' + $cs + '）') }
            elseif ($reopen.Count -gt 0) { $fails += ($dec + ' 确认后、推进前又 open 了同一决策') }
            else { $ok += ($dec + ' ' + $cs + ' → ' + $ns) }
        }
        if ($fails.Count -gt 0) { AddRow 'K4' 'step 推进' 'FAIL' (Cap ($fails -join '；') 900) }
        else { AddRow 'K4' 'step 推进' 'PASS' (Cap (($ok -join '；')) 900) }
    }
} catch { AddRow 'K4' 'step 推进' 'UNVERIFIED' ('审计器异常：' + $_.Exception.Message) }




try {
    $managed = @($budgets | Where-Object { (P $_ 'c2Active') -eq $true -and (S (P $_ 'kind')) -eq 'option' })
    $denied = @($managed | Where-Object { $a = P $_ 'allowed'; $null -ne $a -and $a -eq $false })
    $denyFails = @()
    foreach ($b in $denied) {
        $d = I (P $b 'delta')
        if ($null -eq $d) { $denyFails += ('拒绝点击 seq=' + (S (P $b 'seq')) + ' 缺 delta') }
        elseif ($d -ne 0) { $denyFails += ('拒绝点击 seq=' + (S (P $b 'seq')) + ' delta=' + $d) }
    }

    $pairs = 0; $pairFails = @(); $pairOk = @()
    foreach ($d in $doneSnaps) {
        $dec = S (P $d 'decision')
        $dq = I (P $d 'seq')
        $o = FindOpenSnap $dec $dq
        if ($null -eq $o) { continue }
        $oq = I (P $o 'seq')
        $pageBudget = @($managed | Where-Object {
            (S (P $_ 'decision')) -eq $dec -and
            (I (P $_ 'clickSeq')) -gt $oq -and (I (P $_ 'clickSeq')) -lt $dq
        })
        if ($pageBudget.Count -eq 0) { continue }
        $pairs++
        $expected = 0
        $badCost = $false
        foreach ($b in $pageBudget) {
            $a = P $b 'allowed'
            if ($a -eq $true) {
                $cost = I (P $b 'cost')
                if ($null -eq $cost) { $badCost = $true } else { $expected += $cost }
            }
        }
        $ob = I (P $o 'budget'); $db = I (P $d 'budget')
        if ($badCost -or $null -eq $ob -or $null -eq $db) { $pairFails += ($dec + ' 预算读数缺失'); continue }
        $actual = $ob - $db
        if ($actual -ne $expected) { $pairFails += ($dec + ' 允许成本=' + $expected + ' 快照差=' + $actual) }
        else { $pairOk += ($dec + ' ' + $expected + '=' + $actual) }
    }

    if ($managed.Count -eq 0 -and $denied.Count -eq 0) {
        AddRow 'K5' '预算守恒' 'UNVERIFIED' '没有 c2Active=true 的 decision.budget（没走到 C2 受管页）'
    } elseif ($denyFails.Count -gt 0 -or $pairFails.Count -gt 0) {
        AddRow 'K5' '预算守恒' 'FAIL' (Cap ((@($denyFails) + @($pairFails)) -join '；') 900)
    } elseif ($pairs -eq 0) {
        AddRow 'K5' '预算守恒' 'UNVERIFIED' ('有 ' + $managed.Count + ' 条受管点击，但缺 decision.open/done 快照配对')
    } else {
        AddRow 'K5' '预算守恒' 'PASS' ('配对 ' + $pairs + ' 页：' + ($pairOk -join '；') + ' ｜ 拒绝点击 ' + $denied.Count + ' 条 delta 均为 0')
    }
} catch { AddRow 'K5' '预算守恒' 'UNVERIFIED' ('审计器异常：' + $_.Exception.Message) }





try {
    $checked = 0; $fails = @(); $ok = @()
    foreach ($cf in $confirms) {
        $regions = @(A (P $cf 'regions') | ForEach-Object { S $_ } | Select-Object -Unique)
        if ($regions.Count -eq 0) { continue }
        $dec = S (P $cf 'decision')
        $cq = I (P $cf 'seq')
        $o = FindOpenSnap $dec $cq
        $d = FindDoneSnap $dec $cq
        if ($null -eq $o -or $null -eq $d) { $fails += ($dec + ' 缺决策前后快照'); continue }
        $oe = P $o 'economy'; $de = P $d 'economy'
        foreach ($r in $regions) {
            $checked++
            $ov = I (P $oe $r); $dv = I (P $de $r)
            if ($null -eq $ov -or $null -eq $dv) { $fails += ($dec + '/' + $r + ' ED 读不到') }
            elseif (($dv - $ov) -lt 1) { $fails += ($dec + '/' + $r + ' ΔED=' + ($dv - $ov) + '（期望 ≥ +1）') }
            else { $ok += ($r + ' +' + ($dv - $ov)) }
        }
    }
    if ($checked -eq 0) {
        AddRow 'K6' '地区 ED' 'UNVERIFIED' '没有 confirm 携带 regions（或选中的选项不含 Economy_<地区> 指令）'
    } elseif ($fails.Count -gt 0) {
        AddRow 'K6' '地区 ED' 'FAIL' (Cap ($fails -join '；') 900)
    } else {
        AddRow 'K6' '地区 ED' 'PASS' ('核对 ' + $checked + ' 个地区：' + (Cap ($ok -join '；') 500))
    }
} catch { AddRow 'K6' '地区 ED' 'UNVERIFIED' ('审计器异常：' + $_.Exception.Message) }




try {
    if ($confirms.Count -eq 0) {
        AddRow 'K7' '互斥' 'UNVERIFIED' '没有 decision.confirm'
    } else {
        $checked = 0; $fails = @(); $ok = @()
        foreach ($cf in $confirms) {
            $kinds = @(A (P $cf 'kinds') | ForEach-Object { S $_ })
            if ($kinds.Count -eq 0) { continue }
            $checked++
            $dec = S (P $cf 'decision')
            $veto = @($kinds | Where-Object { $_ -eq 'veto' -or $_ -eq 'empty' }).Count
            $inv = @($kinds | Where-Object { $_ -eq 'invest' }).Count
            if ($veto -gt 0 -and $inv -gt 0) { $fails += ($dec + ' veto=' + $veto + ' invest=' + $inv) }
            elseif ($veto -gt 0 -and $kinds.Count -gt 1) { $fails += ($dec + ' veto 与其它选项并存') }
            else { $ok += ($dec + ' veto=' + $veto + ' invest=' + $inv) }
        }
        if ($checked -eq 0) { AddRow 'K7' '互斥' 'UNVERIFIED' 'confirm 没有 kinds 字段' }
        elseif ($fails.Count -gt 0) { AddRow 'K7' '互斥' 'FAIL' (Cap ($fails -join '；') 900) }
        else { AddRow 'K7' '互斥' 'PASS' (Cap ($ok -join '；') 900) }
    }
} catch { AddRow 'K7' '互斥' 'UNVERIFIED' ('审计器异常：' + $_.Exception.Message) }





try {
    $m = LastEvent 'mega2.heal'
    $eventState = 'none'
    $eventText = '没有 mega2.heal（Mega2 未开/未触发）'
    $en = $null; $em = $null
    if ($null -ne $m) {
        $fe = P $m 'featureEnabled'
        $ro = P $m 'readOk'
        $en = I (P $m 'N'); $em = I (P $m 'M')
        if ($fe -eq $false) {
            $eventState = 'off'
            $eventText = '最近 mega2.heal 显示 featureEnabled=false'
        } elseif ($ro -ne $true) {
            $eventState = 'unverified'
            $eventText = '最近 mega2.heal readOk=false（TokenManager/城列表读不到）'
        } elseif ($null -eq $en -or $null -eq $em) {
            $eventState = 'unverified'
            $eventText = '最近 mega2.heal 的 N/M 为空'
        } elseif ($en -ne $em) {
            $eventState = 'fail'
            $eventText = '事件：N=' + $en + ' M=' + $em + '（where=' + (S (P $m 'where')) + '）'
        } else {
            $eventState = 'pass'
            $eventText = '事件：N=' + $en + ' M=' + $em
        }
    }

    if ($eventState -eq 'off') {
        AddRow 'K8' '巨构2 建成覆盖' 'UNVERIFIED' ($eventText + ' ⇒ 本局没有可判定的 Mega2 自愈数据')
    } elseif ($null -ne $save -and $saveMegaData) {
        
        
        $detail = '存档：N=' + $saveMegaN + ' 进度M=' + $saveMegaM + ' 建成K=' + $saveMegaK +
                  '（turn=' + (S $save.Turn) + '）'
        if (@($saveMegaCovered).Count -gt 0) { $detail += ' ｜ 覆盖：' + (@($saveMegaCovered) -join '、') }
        if ($eventState -ne 'none') { $detail += ' ｜ 事件：' + $eventText }
        if (@($saveMegaUncovered).Count -gt 0) {
            AddRow 'K8' '巨构2 建成覆盖' 'FAIL' ($detail + ' ⇒ 旗为真却既无进度、也无建成效果：' + (@($saveMegaUncovered) -join '、'))
        } elseif ($eventState -eq 'fail') {
            AddRow 'K8' '巨构2 建成覆盖' 'FAIL' $detail
        } else {
            AddRow 'K8' '巨构2 建成覆盖' 'PASS' ($detail + ' ⇒ 旗为真的城市全部有落盘证据（N=M+K 的逐城形式）')
        }
    } elseif ($eventState -eq 'pass') {
        AddRow 'K8' '巨构2 建成覆盖' 'PASS' ($eventText + '（未给存档，未做落盘交叉核对）')
    } else {
        
        AddRow 'K8' '巨构2 建成覆盖' 'UNVERIFIED' ($eventText + '；也没有可用的存档交叉核对（N!=M 在强制完工路径下是合法的）')
    }
} catch { AddRow 'K8' '巨构2 建成覆盖' 'UNVERIFIED' ('审计器异常：' + $_.Exception.Message) }




try {
    $t1 = @($t1s | Where-Object { (P $_ 'bothStarted') -eq $true } | Select-Object -Last 1)
    if ($t1.Count -gt 0) { $t1 = $t1[0] } else { $t1 = $null }
    $eventClaims = ($null -ne $t1 -and (P $t1 'bothStarted') -eq $true)
    $saveClaims = ($null -ne $save -and $saveT1Both)
    if (-not $eventClaims -and -not $saveClaims) {
        AddRow 'K9' 'T1 双巨构' 'UNVERIFIED' '事件与存档都没有“两条开工旗同真”'
    } else {
        $fails = @(); $oks = @(); $unreadable = $false
        if ($eventClaims) {
            $ro = P $t1 'progressReadOk'
            $bp = P $t1 'bothProgress'
            if ($ro -ne $true) { $unreadable = $true; $oks += '事件：Progress_* 读不到（此项为 UNVERIFIED 贡献）' }
            elseif ($bp -ne $true) { $fails += ('事件：Lachaven=' + (S (P $t1 'lachavenHighway')) + ' Holsord=' + (S (P $t1 'holsordRailway')) + ' ｜ bothProgress=' + (S (P $t1 'bothProgress')) + ' ｜ progressReadOk=' + (S (P $t1 'progressReadOk'))) }
            else { $oks += '事件：两城 Progress_* 都在' }
        }
        if ($saveClaims) {
            if ($saveT1Progress) { $oks += '存档：两条 Progress_* 都在' }
            else { $fails += '存档：两旗同真但 Progress_Highway/Railway 未齐' }
        }
        if ($fails.Count -gt 0) { AddRow 'K9' 'T1 双巨构' 'FAIL' (Cap ($fails -join '；') 900) }
        elseif (-not $unreadable -and $oks.Count -gt 0) { AddRow 'K9' 'T1 双巨构' 'PASS' (Cap ($oks -join '；') 900) }
        elseif ($unreadable -and @($oks | Where-Object { $_ -notmatch '读不到' }).Count -gt 0) { AddRow 'K9' 'T1 双巨构' 'PASS' (Cap ($oks -join '；') 900) }
        else { AddRow 'K9' 'T1 双巨构' 'UNVERIFIED' '两旗同真，但没有任何可用的 Progress 读数' }
    }
} catch { AddRow 'K9' 'T1 双巨构' 'UNVERIFIED' ('审计器异常：' + $_.Exception.Message) }




try {
    $dups = @()
    $hasData = $false
    foreach ($m in $mega) {
        if ((P $m 'readOk') -ne $true) { continue }
        foreach ($d in @(A (P $m 'details'))) {
            $hasData = $true
            $c = I (P $d 'duplicateCount')
            if ($null -ne $c -and $c -gt 1) { $dups += ((S (P $d 'city')) + '|' + (S (P $d 'status')) + ' ×' + $c) }
        }
    }
    foreach ($s in @($snaps | Where-Object { (S (P $_ 'reason')) -in @('turn_boundary', 'save', 'decision.open', 'decision.done') })) {
        $pr = P $s 'progress'
        $ro = P $pr 'readOk'
        if ($ro -eq $true) { $hasData = $true }
        $dp = P $pr 'duplicate'
        if ($null -ne $dp) {
            foreach ($p in $dp.PSObject.Properties) {
                if ($p.Value -eq $true) { $dups += ('快照 ' + (S (P $s 'reason')) + '：' + $p.Name + ' 重复') }
            }
        }
    }
    
    if ($null -ne $save -and $saveMegaData) { $hasData = $true }
    foreach ($x in $saveDupPairs) { $hasData = $true; $dups += ('存档：' + $x) }
    if (-not $hasData) {
        AddRow 'K10' '无重复挂载' 'UNVERIFIED' '没有可读的 Progress_* 明细/存档'
    } elseif ($dups.Count -gt 0) {
        AddRow 'K10' '无重复挂载' 'FAIL' (Cap (($dups | Select-Object -Unique) -join '；') 900)
    } else {
        AddRow 'K10' '无重复挂载' 'PASS' ('存档与事件里可读的 Progress_* 字段均只有 1 条' + $(if ($null -ne $save) { '（存档 turn=' + (S $save.Turn) + '）' } else { '' }))
    }
} catch { AddRow 'K10' '无重复挂载' 'UNVERIFIED' ('审计器异常：' + $_.Exception.Message) }




try {
    if ($decrees.Count -eq 0) {
        AddRow 'K11' '总统令' 'UNVERIFIED' '没有 decree.sign'
    } else {
        $checked = 0; $unver = 0; $fails = @(); $oks = @()
        foreach ($d in $decrees) {
            $name = S (P $d 'decree')
            $ct = S (P $d 'costText')
            $delta = I (P $d 'budgetDelta')
            $m = [regex]::Match($ct, '(?<sign>[+-]?)\s*(?<num>\d+)')
            if (-not $m.Success) { $unver++; continue }
            if ($null -eq $delta) { $unver++; continue }
            $checked++
            $num = [int]$m.Groups['num'].Value
            $sign = $m.Groups['sign'].Value
            if ($sign -eq '-') { $expected = -$num }
            elseif ($sign -eq '+') { $expected = $num }
            else { $expected = -$num }
            if ($expected -ne $delta) { $fails += ($name + ' CostText=' + $ct + ' 期望Δ=' + $expected + ' 实际Δ=' + $delta) }
            else { $oks += ($name + ' Δ=' + $delta) }
        }
        if ($fails.Count -gt 0) { AddRow 'K11' '总统令' 'FAIL' (Cap ($fails -join '；') 900) }
        elseif ($checked -eq 0) { AddRow 'K11' '总统令' 'UNVERIFIED' ('有 ' + $decrees.Count + ' 条签署事件，但 CostText 为空/不可解析或预算读数缺失') }
        else { AddRow 'K11' '总统令' 'PASS' (Cap (($oks -join '；') + '（未验证 ' + $unver + ' 条）') 900) }
    }
} catch { AddRow 'K11' '总统令' 'UNVERIFIED' ('审计器异常：' + $_.Exception.Message) }




try {
    if ($null -eq $start) {
        AddRow 'K12' '探针自身健康' 'UNVERIFIED' '没有 session.start'
    } elseif ($hooksOk -le 0) {
        AddRow 'K12' '探针自身健康' 'FAIL' ('session.start hooksOk=' + $hooksOk + ' ⇒ 探针一个钩子都没挂上')
    } else {
        $evid = 'session.start 存在；hooksOk=' + $hooksOk
        $badSupp = $false
        if ($suppressed.Count -gt 0) {
            $last = $suppressed[$suppressed.Count - 1]
            $cum = P $last 'suppressedCumulative'
            $tot = I (P $last 'suppressedTotal')
            if ($null -eq $cum -or $null -eq $tot) { $badSupp = $true; $evid += '；probe.suppressed 缺 suppressedCumulative/suppressedTotal' }
            else {
                $parts = @()
                foreach ($p in $cum.PSObject.Properties) { $parts += ($p.Name + '=' + $p.Value) }
                $evid += '；截断已显式报告：total=' + $tot + '（' + (Cap ($parts -join ',') 400) + '）'
            }
        } else {
            $evid += '；无 probe.suppressed（未截断）'
        }
        if ($badSupp) { AddRow 'K12' '探针自身健康' 'FAIL' (Cap $evid 900) }
        else { AddRow 'K12' '探针自身健康' 'PASS' (Cap $evid 900) }
    }
} catch { AddRow 'K12' '探针自身健康' 'UNVERIFIED' ('审计器异常：' + $_.Exception.Message) }




$pass = @($rows | Where-Object { $_.Verdict -eq 'PASS' }).Count
$fail = @($rows | Where-Object { $_.Verdict -eq 'FAIL' }).Count
$unv = @($rows | Where-Object { $_.Verdict -eq 'UNVERIFIED' }).Count

if (-not $Quiet) {
    $rows | Format-Table -AutoSize -Wrap -Property @(
        @{ Label = '检查项'; Expression = { $_.Id + ' ' + $_.Name } },
        @{ Label = '判定'; Expression = { $_.Verdict } },
        @{ Label = '证据'; Expression = { $_.Evidence } }
    ) | Out-String -Width 300 | Write-Host
    Write-Host ('汇总：PASS=' + $pass + '  FAIL=' + $fail + '  UNVERIFIED=' + $unv)
    if ($fail -gt 0) { Write-Host '结论：存在 FAIL —— 本轮功能/状态有问题（逐行看证据）。' }
    elseif ($unv -gt 0) { Write-Host '结论：无 FAIL，但仍有 UNVERIFIED —— 不能宣称全部通过。' }
    else { Write-Host '结论：全部 PASS。' }
}

if ($Json) {
    [pscustomobject]@{
        jsonl = (Resolve-Path $Jsonl).Path
        save = $SavePath
        session = $sessId
        pass = $pass
        fail = $fail
        unverified = $unv
        checks = $rows
    } | ConvertTo-Json -Depth 6
}

if ($fail -gt 0) { exit 1 }
exit 0
