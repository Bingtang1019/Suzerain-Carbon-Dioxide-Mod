































param(
    [string]$Save = '',
    [string]$Before = '',
    [string]$Log = '',
    [string]$SaveDir = '',
    [switch]$Json,
    [switch]$Quiet
)

$ErrorActionPreference = 'Stop'

try { [Console]::OutputEncoding = [System.Text.Encoding]::UTF8 } catch { }




$DEC_NAME   = 'Turn04_Decision_RegionalInvestment'
$REGIONS    = @('Bergia', 'Lorren', 'Agnland')
$BUDGET_VAR = 'BaseGame.GovernmentBudget'
$COST_EACH  = 2                                            
$OPINION    = @{ Bergia = 1; Lorren = 2; Agnland = 1 }     
$BLUDISH    = @{ Bergia = 1; Lorren = 0; Agnland = 0 }     

$script:verdict = 0        
$results = New-Object System.Collections.ArrayList

function Add-Result {
    param([string]$Kind, [string]$Name, [object]$Ok, [string]$Detail)
    [void]$results.Add([pscustomobject]@{ Kind = $Kind; Name = $Name; Ok = $Ok; Detail = $Detail })
    if ($Ok -eq $false -and $script:verdict -lt 2) { $script:verdict = 1 }
}
function Add-Info {
    param([string]$Kind, [string]$Name, [string]$Detail)
    [void]$results.Add([pscustomobject]@{ Kind = $Kind; Name = $Name; Ok = $null; Detail = $Detail })
}
function Say {
    param([string]$Text)
    if (-not $Quiet) { Write-Host $Text }
}
function Str {
    param($Value)
    if ($null -eq $Value) { return '(缺)' }
    return [string]$Value
}







$VarPattern = '\["(?<k>[^"]+)"\]\s*=\s*(?<v>-?\d+(?:\.\d+)?|true|false)'

function Read-SaveFile {
    param([string]$Path, [string]$Label)

    if ([string]::IsNullOrEmpty($Path)) { return $null }
    if (-not (Test-Path -PathType Leaf $Path)) {
        Write-Host ('[STOP] 仪器无效：找不到存档（' + $Label + '）= ' + $Path)
        $script:verdict = 2
        return $null
    }
    $len = (Get-Item $Path).Length
    if ($len -le 0) {
        Write-Host ('[STOP] 仪器无效：存档是空文件（' + $Label + '）= ' + $Path)
        $script:verdict = 2
        return $null
    }

    
    
    $raw = [System.IO.File]::ReadAllText($Path, [System.Text.Encoding]::UTF8)
    $obj = $null
    try { $obj = $raw | ConvertFrom-Json }
    catch {
        Write-Host ('[STOP] 仪器无效：存档不是合法 JSON（' + $Label + '）：' + $_.Exception.Message)
        $script:verdict = 2
        return $null
    }

    $varsText = [string]$obj.variables
    if ([string]::IsNullOrEmpty($varsText)) {
        Write-Host ('[STOP] 仪器无效：存档里没有 variables 段（' + $Label + '）')
        $script:verdict = 2
        return $null
    }

    $vars = @{}
    foreach ($m in [regex]::Matches($varsText, $VarPattern)) {
        $key = $m.Groups['k'].Value
        $val = $m.Groups['v'].Value
        if ($val -eq 'true') { $vars[$key] = $true }
        elseif ($val -eq 'false') { $vars[$key] = $false }
        else {
            $num = 0.0
            if ([double]::TryParse($val, [ref]$num)) { $vars[$key] = [int]$num }
            else { $vars[$key] = $val }
        }
    }

    
    if (-not $vars.ContainsKey($BUDGET_VAR)) {
        Write-Host ('[STOP] 仪器无效：变量区里读不到阳性对照 ' + $BUDGET_VAR + '（' + $Label + '）' +
                    ' ⇒ 解析契约失效，本脚本的任何结论都不作数')
        $script:verdict = 2
        return $null
    }

    return [pscustomobject]@{
        Path      = $Path
        Label     = $Label
        Size      = $len
        Vars      = $vars
        VarsCount = $vars.Count
        Turn      = $obj.turnNo
        Updates   = @($obj.entityUpdates)
    }
}

function Val {
    param($SaveObj, [string]$Name)
    if ($null -eq $SaveObj) { return $null }
    if ($SaveObj.Vars.ContainsKey($Name)) { return $SaveObj.Vars[$Name] }
    return $null
}

function Resolve-SaveDir {
    param([string]$Given)
    if (-not [string]::IsNullOrEmpty($Given)) { return $Given }
    return (Join-Path $env:USERPROFILE 'AppData\LocalLow\Torpor Games\Suzerain')
}

function Find-LatestSave {
    param([string]$Dir)
    if (-not (Test-Path $Dir)) { return $null }
    $f = Get-ChildItem -Path $Dir -Filter '*.json' -File -ErrorAction SilentlyContinue |
         Sort-Object LastWriteTime -Descending | Select-Object -First 1
    if ($null -eq $f) { return $null }
    return $f.FullName
}

function Find-LogFile {
    param([string]$Given)
    if (-not [string]::IsNullOrEmpty($Given)) {
        if (Test-Path -PathType Leaf $Given) { return $Given }
        return $null
    }
    $cands = @(
        'D:\Program Files (x86)\Steam\steamapps\common\Suzerain\BepInEx\LogOutput.log',
        'C:\Program Files (x86)\Steam\steamapps\common\Suzerain\BepInEx\LogOutput.log',
        'D:\SteamLibrary\steamapps\common\Suzerain\BepInEx\LogOutput.log',
        'C:\SteamLibrary\steamapps\common\Suzerain\BepInEx\LogOutput.log'
    )
    foreach ($c in $cands) { if (Test-Path -PathType Leaf $c) { return $c } }
    return $null
}




$dir = Resolve-SaveDir $SaveDir
if ([string]::IsNullOrEmpty($Save)) { $Save = Find-LatestSave $dir }
if ([string]::IsNullOrEmpty($Save)) {
    Write-Host ('[STOP] 仪器无效：存档目录里没有任何 .json（dir=' + $dir + '）⇒ 用 -Save 指定')
    exit 2
}

$A = Read-SaveFile -Path $Save -Label '当前'
if ($null -eq $A) { exit 2 }

$B = $null
if (-not [string]::IsNullOrEmpty($Before)) {
    $B = Read-SaveFile -Path $Before -Label '基线'
    if ($null -eq $B) { exit 2 }
}

Say '══════════ 「地区投资」多选（C2）验收核对 ══════════'
Say ('当前存档：' + $A.Path)
Say ('  ' + [math]::Round($A.Size / 1024.0, 0) + ' KB ｜ turn=' + (Str $A.Turn) + ' ｜ 变量 ' + $A.VarsCount + ' 条 ｜ entityUpdates ' + $A.Updates.Count + ' 条')
if ($null -ne $B) {
    Say ('基线存档：' + $B.Path)
    Say ('  turn=' + (Str $B.Turn) + ' ｜ 变量 ' + $B.VarsCount + ' 条')
}


Say ''
Say '── ① 选项旗标：BaseGame.Decision_Turn04_RegionalInvestment_* ──'
$picked = New-Object System.Collections.ArrayList
foreach ($r in $REGIONS) {
    $keyName = 'BaseGame.Decision_Turn04_RegionalInvestment_' + $r
    $v = Val $A $keyName
    $isPick = ($v -eq $true)
    if ($isPick) { [void]$picked.Add($r) }
    $mark = ''
    if ($isPick) { $mark = '   <- 已选' }
    Say ('  ' + $keyName.PadRight(56) + ' = ' + (Str $v) + $mark)
    if ($null -eq $v) {
        Add-Result '旗标' $keyName $false '存档里没有这个变量（不是 false，是缺失）⇒ 需确认本档是否已走到该决策'
    }
}
$dontKey = 'BaseGame.Decision_Turn04_RegionalInvestment_DontInvest'
$dont = Val $A $dontKey
Say ('  ' + $dontKey.PadRight(56) + ' = ' + (Str $dont))
$k = $picked.Count
Say ('  => k（已选地区数）= ' + $k)


Say ''
Say '── ② 政策旗标：BaseGame.Policy_Economy_RegionalInvestment_* ──'
$policyTrue = 0
foreach ($r in $REGIONS) {
    $pk = 'BaseGame.Policy_Economy_RegionalInvestment_' + $r
    $v = Val $A $pk
    if ($v -eq $true) { $policyTrue++ }
    $want = ($picked -contains $r)
    $wantText = 'false（该地区没选）'
    if ($want) { $wantText = 'true' }
    Say ('  ' + $pk.PadRight(56) + ' = ' + (Str $v) + '   期望=' + $wantText)
    Add-Result '政策旗标' $pk (($v -eq $true) -eq $want) ('实际=' + (Str $v) + ' 期望=' + $wantText)
}
Add-Result '数量恒等式' 'Policy 为真的条数 == k' ($policyTrue -eq $k) ('Policy=true 共 ' + $policyTrue + ' 条 / k=' + $k)


Say ''
Say '── ③ 互斥（不投资 ↔ 投资不能并存）──'
Say ('  DontInvest=' + (Str $dont) + '　k=' + $k + '　=> ' + $(if ($bothOn) { '★ 并存 = 非法世界态' } else { '合法（选一个都算，且投资项与不投资不共存）' }))
$bothOn = ($dont -eq $true) -and ($k -gt 0)
$mutexDetail = 'DontInvest=' + (Str $dont) + ' k=' + $k
if ($bothOn) { $mutexDetail = $mutexDetail + ' => ★ 并存 = 非法世界态（互斥闸失效）' }
else { $mutexDetail = $mutexDetail + ' => 合法' }
Add-Result '互斥' 'DontInvest 不与任何投资项并立' (-not $bothOn) $mutexDetail


Say ''
Say '── ④ 政府预算 BaseGame.GovernmentBudget ──'
$budNow = Val $A $BUDGET_VAR
$expectDelta = -1 * $COST_EACH * $k
if ($null -ne $B) {
    $budBefore = Val $B $BUDGET_VAR
    $dBud = [int]$budNow - [int]$budBefore
    Say ('  ' + (Str $budBefore) + ' -> ' + (Str $budNow) + '   Δ=' + $dBud + '   期望 Δ=' + $expectDelta + '（-2 x k，k=' + $k + '）')
    Add-Result '预算' 'Δ预算 == -2k' ($dBud -eq $expectDelta) ('实际 Δ=' + $dBud + ' 期望 Δ=' + $expectDelta)
} else {
    Say ('  当前 = ' + (Str $budNow) + '   （未给 -Before => 无法断言 Δ；期望 Δ=' + $expectDelta + '）')
    Add-Info '预算' 'Δ预算（需 -Before）' ('当前=' + (Str $budNow) + '，期望 Δ=' + $expectDelta + '；未给基线 => 只做自洽核对')
}


Say ''
Say '── ⑤ 地区经济指示器 BaseGame.Economy_<地区> ──'
foreach ($r in $REGIONS) {
    $ek = 'BaseGame.Economy_' + $r
    $now = Val $A $ek
    $want = 0
    if ($picked -contains $r) { $want = 1 }
    if ($null -ne $B) {
        $bef = Val $B $ek
        if ($null -eq $now -or $null -eq $bef) {
            Say ('  ' + $ek.PadRight(28) + ' 读数缺失（基线=' + (Str $bef) + ' 当前=' + (Str $now) + '）')
            Add-Result '地区ED' $ek $false ('读数缺失：基线=' + (Str $bef) + ' 当前=' + (Str $now))
        } else {
            $dEd = [int]$now - [int]$bef
            Say ('  ' + $ek.PadRight(28) + ' ' + (Str $bef) + ' -> ' + (Str $now) + '   Δ=' + $dEd + '   期望 Δ=' + $want)
            Add-Result '地区ED' ($ek + ' Δ==' + $want) ($dEd -eq $want) ('实际 Δ=' + $dEd + ' 期望=' + $want + '（选中 => +1，未选中 => 0）')
        }
    } else {
        Say ('  ' + $ek.PadRight(28) + ' = ' + (Str $now) + '   （期望相对决策前 +' + $want + '；未给基线 => 不做断言）')
    }
}


Say ''
Say '── ⑥ 舆论：Public_Opinion（Bergia +1 / Lorren +2 / Agnland +1）、Bludish_Opinion（仅 Bergia +1）──'
$expPub = 0
$expBlu = 0
foreach ($r in $picked) {
    $expPub = $expPub + [int]$OPINION[$r]
    $expBlu = $expBlu + [int]$BLUDISH[$r]
}
$pubNow = Val $A 'BaseGame.Public_Opinion'
$bluNow = Val $A 'BaseGame.Bludish_Opinion'
if ($null -ne $B) {
    $pubBef = Val $B 'BaseGame.Public_Opinion'
    $bluBef = Val $B 'BaseGame.Bludish_Opinion'
    $dPub = [int]$pubNow - [int]$pubBef
    $dBlu = [int]$bluNow - [int]$bluBef
    Say ('  Public_Opinion  ' + (Str $pubBef) + ' -> ' + (Str $pubNow) + '   Δ=' + $dPub + '   期望 Δ=' + $expPub)
    Say ('  Bludish_Opinion ' + (Str $bluBef) + ' -> ' + (Str $bluNow) + '   Δ=' + $dBlu + '   期望 Δ=' + $expBlu)
    Add-Result '舆论' 'ΔPublic_Opinion == 各项原文累加' ($dPub -eq $expPub) ('实际 Δ=' + $dPub + ' 期望 Δ=' + $expPub)
    Add-Result '舆论' 'ΔBludish_Opinion == Bergia 原文' ($dBlu -eq $expBlu) ('实际 Δ=' + $dBlu + ' 期望 Δ=' + $expBlu)
} else {
    Say ('  Public_Opinion  = ' + (Str $pubNow) + '   （已选项原文累加 = +' + $expPub + '；绝对读数不能单独断言，需 -Before）')
    Say ('  Bludish_Opinion = ' + (Str $bluNow) + '   （已选项原文累加 = +' + $expBlu + '）')
}


Say ''
Say ('── ⑦ 落账（entityUpdates）：' + $DEC_NAME + ' 的 IsDone 条数必须 == 1 ──')
$doneCount = 0
$doneVals = New-Object System.Collections.ArrayList
foreach ($u in $A.Updates) {
    if ($null -eq $u) { continue }
    if ([string]$u.nameInDatabase -eq $DEC_NAME -and [string]$u.fieldName -eq 'IsDone') {
        $doneCount++
        [void]$doneVals.Add([string]$u.fieldValue)
    }
}
Say ('  IsDone 条数 = ' + $doneCount + '（值：' + ($doneVals -join ',') + '）')
$doneDetail = '实际 ' + $doneCount + ' 条 => '
if ($doneCount -eq 0) { $doneDetail = $doneDetail + '还没落账（面板可能未确认，或本档存于确认前）' }
elseif ($doneCount -eq 1) { $doneDetail = $doneDetail + '正确：多选只落一次' }
else { $doneDetail = $doneDetail + '★ 落了多次 = 每次多写一条 entityUpdate 且重跑 EndInstruction（严重）' }
Add-Result '落账' 'IsDone 只写一次（多选必须只落一次）' ($doneCount -eq 1) $doneDetail
if ($k -gt 0 -and $doneCount -eq 0) {
    Add-Info '落账' '已选但未落账' 'k>0 而 IsDone 缺失 => 常见于"选了没确认就退出/存档" => 会二次扣款（见验收报告 §破坏面）'
}


Say ''
Say '── ⑧ BepInEx 日志对账（[OI][c2][*]）──'
$logPath = Find-LogFile $Log
if ($null -eq $logPath) {
    Say '  未找到日志（用 -Log 指定）=> 日志段**未验证**（这不算通过）'
    Add-Info '日志' '未找到日志' '用 -Log 显式指定 BepInEx\LogOutput.log'
} else {
    $logRaw = ''
    try { $logRaw = [System.IO.File]::ReadAllText($logPath, [System.Text.Encoding]::UTF8) } catch { $logRaw = '' }
    $lines = @($logRaw -split "`r?`n")
    $c2 = @($lines | Where-Object { $_ -ne $null -and $_.Contains('[OI][c2]') })
    Say ('  日志：' + $logPath + '（' + $lines.Count + ' 行）')
    $pickLines   = @($c2 | Where-Object { $_.Contains('[OI][c2][pick]') })
    $dupLines    = @($c2 | Where-Object { $_.Contains('已选过') })
    $budgetAllow = @($c2 | Where-Object { $_.Contains('[OI][c2][budget]') -and $_.Contains('→ 允许') })
    $budgetDeny  = @($c2 | Where-Object { $_.Contains('[OI][c2][budget]') -and $_.Contains('→ 拒绝') })
    $confirm     = @($c2 | Where-Object { $_.Contains('[OI][c2][confirm]') })
    $idxLines    = @($c2 | Where-Object { $_.Contains('[OI][c2][idx]') })
    $nocost      = @($c2 | Where-Object { $_.Contains('成本解析不到') })
    $nobudget    = @($c2 | Where-Object { $_.Contains('预算读不到') })
    Say ('  [OI][c2] 行=' + $c2.Count + ' ｜ pick=' + $pickLines.Count + ' ｜ budget(允许)=' + $budgetAllow.Count +
         ' ｜ budget(拒绝)=' + $budgetDeny.Count + ' ｜ confirm=' + $confirm.Count + ' ｜ idx=' + $idxLines.Count +
         ' ｜ 成本解析不到=' + $nocost.Count + ' ｜ 预算读不到=' + $nobudget.Count)
    if ($c2.Count -eq 0) {
        Say '  ★ 一条 [OI][c2] 都没有 => C2 没在这个档上跑过（或日志已轮转）=> 本段未验证，不是通过'
        Add-Info '日志' '无 [OI][c2] 行' '确认 cfg [C2] MultiSelect=true，且本档确实走过 Turn04 地区投资'
    } else {
        Add-Result '日志' '[OI][c2][pick] 行数 == k' ($pickLines.Count -eq $k) ('pick=' + $pickLines.Count + ' k=' + $k + '（重复点击会多出 dup 行，dup=' + $dupLines.Count + '）')
        Add-Result '日志' '至少一行 [OI][c2][confirm]（确认=落账放行）' ($confirm.Count -ge 1) ('confirm=' + $confirm.Count)
        if ($idxLines.Count -gt 0) {
            Add-Info '日志' '[OI][c2][idx]（有选项被 Condition 过滤）' ([string]$idxLines[$idxLines.Count - 1])
        }
    }
}


$passed = @($results | Where-Object { $_.Ok -eq $true }).Count
$failed = @($results | Where-Object { $_.Ok -eq $false }).Count
$info   = @($results | Where-Object { $null -eq $_.Ok }).Count

Say ''
Say '── 判据汇总 ──'
foreach ($r in $results) {
    $tag = '[未验证]'
    if ($r.Ok -eq $true) { $tag = '[PASS]' }
    elseif ($r.Ok -eq $false) { $tag = '[FAIL]' }
    Say ('  ' + $tag + ' ' + $r.Kind + ' · ' + $r.Name + ' ｜ ' + $r.Detail)
}
Say ''
Say ('合计：PASS=' + $passed + ' FAIL=' + $failed + ' 未验证=' + $info + ' ｜ k=' + $k +
     ' ｜ 期望：预算 -' + ($COST_EACH * $k) + '、地区 ED 各 +1（' + $k + ' 个）、Public_Opinion +' + $expPub)

if ($Json) {
    $beforePath = ''
    if ($null -ne $B) { $beforePath = $B.Path }
    $out = [pscustomobject]@{
        save        = $A.Path
        before      = $beforePath
        turn        = $A.Turn
        k           = $k
        picked      = @($picked)
        dontInvest  = ($dont -eq $true)
        budget      = $budNow
        expectDelta = $expectDelta
        isDoneCount = $doneCount
        pass        = $passed
        fail        = $failed
        unverified  = $info
        results     = @($results)
    }
    Write-Output ($out | ConvertTo-Json -Depth 5)
}

if ($script:verdict -eq 2) { Write-Host 'VERDICT: INSTRUMENT_INVALID (exit 2)'; exit 2 }
if ($script:verdict -eq 1) { Write-Host 'VERDICT: FAIL (exit 1)'; exit 1 }
Write-Host 'VERDICT: PASS (exit 0)'
exit 0
