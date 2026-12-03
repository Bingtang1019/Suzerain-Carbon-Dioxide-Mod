































param(
    [string]$Root = '',
    [switch]$Quiet,
    [switch]$PositiveControl
)

$ErrorActionPreference = 'Stop'

if ([string]::IsNullOrEmpty($Root)) {
    $Root = Split-Path $PSScriptRoot -Parent
}
$Root = (Resolve-Path -LiteralPath $Root).Path


$HookRel  = 'src/Oikonomia/CodexArtAssignHook.cs'
$ClaimRel = 'src/Oikonomia/CodexArtClaim.cs'
$WireRel  = 'src/Oikonomia/EconomyPatches.cs'


$Forbidden = @('MakeGenericMethod', 'LoadAsset', 'AssetLoader')


$TpOwners = @('TP.CodexArt.AssignPoint', 'TP.AnnounceArt.AssignPoint')


$TpTails = @('c_portmonqiztimes', 'c_nationalvocationalcorps')




function Get-MaskedText {
    param([string]$Text)
    $n = $Text.Length
    $sb = New-Object System.Text.StringBuilder $n
    $i = 0
    $state = 'code'   
    while ($i -lt $n) {
        $c = $Text[$i]
        $c2 = if ($i + 1 -lt $n) { $Text[$i + 1] } else { [char]0 }
        switch ($state) {
            'code' {
                if ($c -eq '/' -and $c2 -eq '/') { [void]$sb.Append('  '); $i += 2; $state = 'line'; continue }
                if ($c -eq '/' -and $c2 -eq '*') { [void]$sb.Append('  '); $i += 2; $state = 'block'; continue }
                if ($c -eq '"') { [void]$sb.Append('"'); $i++; $state = 'dq'; continue }
                if ($c -eq "'") { [void]$sb.Append("'"); $i++; $state = 'sq'; continue }
                [void]$sb.Append($c); $i++; continue
            }
            'line' {
                if ($c -eq "`n") { [void]$sb.Append("`n"); $i++; $state = 'code'; continue }
                [void]$sb.Append(' '); $i++; continue
            }
            'block' {
                if ($c -eq '*' -and $c2 -eq '/') { [void]$sb.Append('  '); $i += 2; $state = 'code'; continue }
                if ($c -eq "`n") { [void]$sb.Append("`n") } else { [void]$sb.Append(' ') }
                $i++; continue
            }
            'dq' {
                if ($c -eq '\' -and $i + 1 -lt $n) { [void]$sb.Append('  '); $i += 2; continue }
                if ($c -eq "`n") { [void]$sb.Append("`n"); $i++; continue }
                if ($c -eq '"') { [void]$sb.Append('"'); $i++; $state = 'code'; continue }
                [void]$sb.Append(' '); $i++; continue
            }
            'sq' {
                if ($c -eq '\' -and $i + 1 -lt $n) { [void]$sb.Append('  '); $i += 2; continue }
                if ($c -eq "`n") { [void]$sb.Append("`n"); $i++; continue }
                if ($c -eq "'") { [void]$sb.Append("'"); $i++; $state = 'code'; continue }
                [void]$sb.Append(' '); $i++; continue
            }
        }
    }
    return $sb.ToString()
}


function Get-BraceSpan {
    param([string]$Masked, [int]$Start)
    if ($Start -lt 0 -or $Start -ge $Masked.Length) { return $null }
    if ($Masked[$Start] -ne '{') { return $null }
    $depth = 0
    for ($i = $Start; $i -lt $Masked.Length; $i++) {
        $c = $Masked[$i]
        if ($c -eq '{') { $depth++ }
        elseif ($c -eq '}') {
            $depth--
            if ($depth -eq 0) { return @{ Open = $Start; Close = $i } }
        }
    }
    return $null
}

function Get-LineNo {
    param([string]$Text, [int]$Offset)
    $ln = 1
    $max = [Math]::Min($Offset, $Text.Length)
    for ($i = 0; $i -lt $max; $i++) { if ($Text[$i] -eq "`n") { $ln++ } }
    return $ln
}


function Get-SuppressBranches {
    param([string]$Masked)
    $res = @{ ThenOpen = -1; ThenClose = -1; ElseOpen = -1; ElseClose = -1 }
    $key = 'if (EconomyConfig.SuppressCustomArtOn)'
    $at = $Masked.IndexOf($key, [System.StringComparison]::Ordinal)
    if ($at -lt 0) { return $res }

    $brace = $Masked.IndexOf('{', $at + $key.Length)
    if ($brace -lt 0) { return $res }
    $span = Get-BraceSpan -Masked $Masked -Start $brace
    if ($span -eq $null) { return $res }
    $res.ThenOpen = $span.Open
    $res.ThenClose = $span.Close

    $j = $span.Close + 1
    while ($j -lt $Masked.Length -and [char]::IsWhiteSpace($Masked[$j])) { $j++ }
    if ($j + 4 -le $Masked.Length -and $Masked.Substring($j, 4) -eq 'else') {
        $b2 = $Masked.IndexOf('{', $j)
        if ($b2 -ge 0) {
            $span2 = Get-BraceSpan -Masked $Masked -Start $b2
            if ($span2 -ne $null) { $res.ElseOpen = $span2.Open; $res.ElseClose = $span2.Close }
        }
    }
    return $res
}

function New-Result {
    param([string]$Id, [string]$Status, [string]$Detail)
    return [pscustomobject]@{ Id = $Id; Status = $Status; Detail = $Detail }
}




$ClaimTable = @(
    @{ Path = 'Codex Entries/c_mtfc';                     Expect = $true;  Why = '数据侧写死的唯一形态' },
    @{ Path = 'codex entries/C_MTFC';                     Expect = $true;  Why = 'OrdinalIgnoreCase' },
    @{ Path = 'Codex Entries/c_mtfc.png';                 Expect = $true;  Why = '容忍末尾一次 .png' },
    @{ Path = 'Rizia/Codex Entries/c_mtfc';               Expect = $true;  Why = '兜底：分隔符+整串结尾' },
    @{ Path = 'Codex Entries/C_MTFC.PNG';                 Expect = $true;  Why = '大小写 + 后缀同时' },

    @{ Path = 'Codex Entries/';                           Expect = $false; Why = '★ 禁止的宽前缀（必须不认领）' },
    @{ Path = 'Codex Entries/c_portmonqiztimes';          Expect = $false; Why = 'TP 图①（不得互抢）' },
    @{ Path = 'Codex Entries/c_nationalvocationalcorps';  Expect = $false; Why = 'TP 图②（不得互抢）' },
    @{ Path = 'Rizia/Codex Entries/c_portmonqiztimes';    Expect = $false; Why = 'TP 图① + 前缀（兜底也不得命中）' },
    @{ Path = 'Codex Entries/c_mtfc_alt';                 Expect = $false; Why = '只允许整串，不许前缀延伸' },
    @{ Path = 'Codex Entries/c_mtfc2';                    Expect = $false; Why = '同上' },
    @{ Path = 'XCodex Entries/c_mtfc';                    Expect = $false; Why = '前一个字符不是分隔符' },
    @{ Path = 'Codex Entries/c_mtfc/extra';               Expect = $false; Why = '不是结尾' },
    @{ Path = 'c_mtfc';                                   Expect = $false; Why = '缺命名空间 ⇒ 不是我们的路径' },
    @{ Path = 'OI/PagedDecision/MyFirstDecision';         Expect = $false; Why = '相邻特性的命名空间（另一 owner）' }
)


function Invoke-ClaimTable {
    param($Type, $Table)
    $m = $Type.GetMethod('IsOurs', [System.Reflection.BindingFlags]'Static,Public,NonPublic')
    if ($m -eq $null) { return @{ Ok = $false; Detail = 'IsOurs not found on ' + $Type.FullName; Bad = @(); Total = 0 } }
    $bad = New-Object System.Collections.ArrayList
    $total = 0
    foreach ($row in $Table) {
        $total++
        $arg = [object[]]@($row.Path)
        $got = $m.Invoke($null, $arg)
        if ($got -isnot [bool]) { [void]$bad.Add(('{0} => non-bool {1}' -f $row.Path, $got)); continue }
        if ($got -ne $row.Expect) {
            [void]$bad.Add(('{0} => expect={1} got={2} ({3})' -f $row.Path, $row.Expect, $got, $row.Why))
        }
    }
    return @{ Ok = ($bad.Count -eq 0); Detail = ''; Bad = $bad.ToArray(); Total = $total }
}


function Invoke-Checks {
    param([string]$RootDir, [bool]$Behavior = $true)

    $out = New-Object System.Collections.ArrayList
    $hookPath  = Join-Path $RootDir $HookRel
    $claimPath = Join-Path $RootDir $ClaimRel
    $wirePath  = Join-Path $RootDir $WireRel

    
    $missing = 0
    if (-not (Test-Path -LiteralPath $hookPath -PathType Leaf))  { [void]$out.Add((New-Result 'R0a/hook-exists'  'FAIL' "missing $HookRel"));  $missing++ }
    if (-not (Test-Path -LiteralPath $claimPath -PathType Leaf)) { [void]$out.Add((New-Result 'R0b/claim-exists' 'FAIL' "missing $ClaimRel")); $missing++ }
    if (-not (Test-Path -LiteralPath $wirePath -PathType Leaf))  { [void]$out.Add((New-Result 'R0c/wire-exists'  'FAIL' "missing $WireRel"));  $missing++ }
    if ($missing -gt 0) { return $out.ToArray() }

    $hookRaw  = [System.IO.File]::ReadAllText($hookPath)
    $claimRaw = [System.IO.File]::ReadAllText($claimPath)
    $wireRaw  = [System.IO.File]::ReadAllText($wirePath)
    $hookMasked = Get-MaskedText $hookRaw
    $wireMasked = Get-MaskedText $wireRaw

    
    $hits = New-Object System.Collections.ArrayList
    foreach ($pair in @(@{ N = 'hook'; T = $hookRaw }, @{ N = 'claim'; T = $claimRaw })) {
        foreach ($tok in $Forbidden) {
            $from = 0
            while ($true) {
                $k = $pair.T.IndexOf($tok, $from, [System.StringComparison]::Ordinal)
                if ($k -lt 0) { break }
                [void]$hits.Add(('{0}:{1}@L{2}' -f $pair.N, $tok, (Get-LineNo $pair.T $k)))
                $from = $k + $tok.Length
            }
        }
    }
    $probes = $Forbidden.Count * 2
    if ($hits.Count -eq 0) {
        [void]$out.Add((New-Result 'R1/no-loader-token' 'PASS' ('scanned {0} tokens x 2 files = {1} probes, 0 hits' -f $Forbidden.Count, $probes)))
    } else {
        [void]$out.Add((New-Result 'R1/no-loader-token' 'FAIL' ('{0} hit(s): {1}' -f $hits.Count, ($hits -join ', '))))
    }

    
    $br = Get-SuppressBranches -Masked $wireMasked
    if ($br.ThenOpen -lt 0) {
        [void]$out.Add((New-Result 'R2/install-outside-suppress' 'FAIL' 'if (EconomyConfig.SuppressCustomArtOn) block not found => instrument cannot judge'))
    } else {
        $hookKey = 'CodexArtAssignHook.Install('
        $occ = New-Object System.Collections.ArrayList
        $from = 0
        while ($true) {
            $k = $wireMasked.IndexOf($hookKey, $from, [System.StringComparison]::Ordinal)
            if ($k -lt 0) { break }
            [void]$occ.Add($k)
            $from = $k + $hookKey.Length
        }
        if ($occ.Count -eq 0) {
            [void]$out.Add((New-Result 'R2/install-outside-suppress' 'FAIL' 'no call site for CodexArtAssignHook.Install( in EconomyPatches.cs'))
        } else {
            $bad = New-Object System.Collections.ArrayList
            foreach ($k in $occ) {
                $inThen = ($k -ge $br.ThenOpen -and $k -le $br.ThenClose)
                $inElse = ($br.ElseOpen -ge 0 -and $k -ge $br.ElseOpen -and $k -le $br.ElseClose)
                if ($inThen) { [void]$bad.Add(('L{0} inside suppress-then' -f (Get-LineNo $wireRaw $k))) }
                if ($inElse) { [void]$bad.Add(('L{0} inside suppress-else' -f (Get-LineNo $wireRaw $k))) }
            }
            if ($bad.Count -eq 0) {
                [void]$out.Add((New-Result 'R2/install-outside-suppress' 'PASS' ('{0} call site(s), 0 gated; then=[{1}..{2}] else=[{3}..{4}]' -f $occ.Count, $br.ThenOpen, $br.ThenClose, $br.ElseOpen, $br.ElseClose)))
            } else {
                [void]$out.Add((New-Result 'R2/install-outside-suppress' 'FAIL' ($bad -join ', ')))
            }
        }
    }

    
    $sigOk = $false
    $sigDetail = 'Install( signature not found'
    $m = [regex]::Match($hookMasked, 'internal\s+static\s+void\s+Install\s*\(([^)]*)\)')
    if ($m.Success) {
        $params = $m.Groups[1].Value
        if ($params.IndexOf('suppress', [System.StringComparison]::OrdinalIgnoreCase) -ge 0) {
            $sigDetail = ('Install( params contain suppress: {0}' -f ($params -replace '\s+', ' '))
        } else {
            $sigOk = $true
            $sigDetail = ('Install( params: {0}' -f ($params -replace '\s+', ' '))
        }
    }
    if ($sigOk) { [void]$out.Add((New-Result 'R3/no-suppress-param' 'PASS' $sigDetail)) }
    else { [void]$out.Add((New-Result 'R3/no-suppress-param' 'FAIL' $sigDetail)) }

    
    $om = [regex]::Match($hookRaw, 'BusOwner\s*=\s*"([^"]*)"')
    if (-not $om.Success) {
        [void]$out.Add((New-Result 'R4/owner-oi-specific' 'FAIL' 'BusOwner constant not found'))
    } else {
        $owner = $om.Groups[1].Value
        if ($TpOwners -contains $owner) {
            [void]$out.Add((New-Result 'R4/owner-oi-specific' 'FAIL' ('owner == TP owner "{0}"' -f $owner)))
        } elseif ($owner -notlike 'Oikonomia.*') {
            [void]$out.Add((New-Result 'R4/owner-oi-specific' 'FAIL' ('owner "{0}" is not Oikonomia.*' -f $owner)))
        } else {
            [void]$out.Add((New-Result 'R4/owner-oi-specific' 'PASS' ('owner "{0}" (TP owners: {1})' -f $owner, ($TpOwners -join ' | '))))
        }
    }

    
    
    
    
    $keyed = ($hookMasked.IndexOf('Dictionary<string, Sprite>', [System.StringComparison]::Ordinal) -ge 0)
    $lookup = ($hookMasked.IndexOf('.TryGetValue(name', [System.StringComparison]::Ordinal) -ge 0)
    $antiPattern = ($hookMasked.IndexOf('ref Sprite', [System.StringComparison]::Ordinal) -ge 0)
    if ($keyed -and $lookup -and -not $antiPattern) {
        [void]$out.Add((New-Result 'R5/cache-name-keyed' 'PASS' 'code-only scan: name-keyed Dictionary<string, Sprite> + TryGetValue(name,..); no ref-Sprite single slot'))
    } else {
        $why = New-Object System.Collections.ArrayList
        if (-not $keyed) { [void]$why.Add('no Dictionary<string, Sprite>') }
        if (-not $lookup) { [void]$why.Add('no .TryGetValue(name') }
        if ($antiPattern) { [void]$why.Add('ref Sprite single-slot anti-pattern present') }
        [void]$out.Add((New-Result 'R5/cache-name-keyed' 'FAIL' ($why -join '; ')))
    }

    
    $tailHits = New-Object System.Collections.ArrayList
    foreach ($pair in @(@{ N = 'hook'; T = $hookRaw }, @{ N = 'claim'; T = $claimRaw })) {
        foreach ($t in $TpTails) {
            if ($pair.T.IndexOf($t, [System.StringComparison]::OrdinalIgnoreCase) -ge 0) { [void]$tailHits.Add($pair.N + ':' + $t) }
        }
    }
    $tailProbes = $TpTails.Count * 2
    if ($tailHits.Count -eq 0) {
        [void]$out.Add((New-Result 'R6/no-tp-tails' 'PASS' ('scanned {0} tails x 2 files = {1} probes, 0 hits' -f $TpTails.Count, $tailProbes)))
    } else {
        [void]$out.Add((New-Result 'R6/no-tp-tails' 'FAIL' ('{0} hit(s): {1}' -f $tailHits.Count, ($tailHits -join ', '))))
    }

    
    $anchor = 'Codex Entries/c_mtfc'
    $hasAnchor = ($claimRaw.IndexOf($anchor, [System.StringComparison]::Ordinal) -ge 0)
    $delegates = ($hookRaw.IndexOf('CodexArtClaim.', [System.StringComparison]::Ordinal) -ge 0)
    if ($hasAnchor -and $delegates) {
        [void]$out.Add((New-Result 'R8/claim-anchored' 'PASS' ('claim file anchors "' + $anchor + '"; hook delegates to CodexArtClaim.*')))
    } else {
        $why = New-Object System.Collections.ArrayList
        if (-not $hasAnchor) { [void]$why.Add('claim literal "' + $anchor + '" not found in CodexArtClaim.cs') }
        if (-not $delegates) { [void]$why.Add('hook does not call CodexArtClaim.*') }
        [void]$out.Add((New-Result 'R8/claim-anchored' 'FAIL' ($why -join '; ')))
    }

    
    if (-not $Behavior) {
        
        
        [void]$out.Add((New-Result 'R7/claim-behavior' 'SKIP' 'skipped in control mode (see control 6)'))
        return $out.ToArray()
    }
    $types = $null
    try { $types = @(Add-Type -Path $claimPath -PassThru -ErrorAction Stop -WarningAction SilentlyContinue) } catch { $types = $null }
    if ($types -eq $null -or $types.Count -eq 0) {
        [void]$out.Add((New-Result 'R7/claim-behavior' 'FAIL' 'Add-Type -Path CodexArtClaim.cs failed => instrument cannot judge'))
    } else {
        $claimType = $null
        foreach ($t in $types) { if ($t.Name -eq 'CodexArtClaim') { $claimType = $t; break } }
        if ($claimType -eq $null) {
            [void]$out.Add((New-Result 'R7/claim-behavior' 'FAIL' ('Add-Type returned {0} type(s) but none named CodexArtClaim' -f $types.Count)))
        } else {
            $r = Invoke-ClaimTable -Type $claimType -Table $ClaimTable
            if ($r.Ok) {
                [void]$out.Add((New-Result 'R7/claim-behavior' 'PASS' ('{0}/{0} paths behaved as expected (accept=5, reject=10, OrdinalIgnoreCase)' -f $r.Total)))
            } else {
                [void]$out.Add((New-Result 'R7/claim-behavior' 'FAIL' ('{0}/{1} wrong: {2}' -f $r.Bad.Count, $r.Total, ($r.Bad -join ' | '))))
            }
        }
    }

    return $out.ToArray()
}

function Show-Results {
    param($Results)
    foreach ($r in $Results) {
        Write-Host ('[{0}] {1} :: {2}' -f $r.Status, $r.Id, $r.Detail)
    }
}


$results = Invoke-Checks -RootDir $Root
if (-not $Quiet) { Show-Results $results }
$fails = @($results | Where-Object { $_.Status -ne 'PASS' })
$passCount = @($results | Where-Object { $_.Status -eq 'PASS' }).Count

if (-not $Quiet) {
    Write-Host ('[check-codex-assign-hook] PASS={0} FAIL={1} rules={2} (root={3})' -f $passCount, $fails.Count, $results.Count, $Root)
}


if ($PositiveControl) {
    $ctlRoot = Join-Path ([System.IO.Path]::GetTempPath()) 'oi-codexassign-ctl'
    if (Test-Path -LiteralPath $ctlRoot) { Remove-Item -LiteralPath $ctlRoot -Recurse -Force }
    $ctlDir = Join-Path $ctlRoot 'src/Oikonomia'
    New-Item -ItemType Directory -Path $ctlDir -Force | Out-Null

    $hookBase  = [System.IO.File]::ReadAllText((Join-Path $Root $HookRel))
    $claimBase = [System.IO.File]::ReadAllText((Join-Path $Root $ClaimRel))
    $wireBase  = [System.IO.File]::ReadAllText((Join-Path $Root $WireRel))

    $ctlHook  = Join-Path $ctlDir 'CodexArtAssignHook.cs'
    $ctlClaim = Join-Path $ctlDir 'CodexArtClaim.cs'
    $ctlWire  = Join-Path $ctlDir 'EconomyPatches.cs'

    $ctlFails = New-Object System.Collections.ArrayList

    function Reset-Ctl {
        param($Hook, $Claim, $Wire)
        [System.IO.File]::WriteAllText($ctlHook,  $Hook)
        [System.IO.File]::WriteAllText($ctlClaim, $Claim)
        [System.IO.File]::WriteAllText($ctlWire,  $Wire)
    }

    function Test-CtlExpectFail {
        param([string]$RuleId, [string]$Title)
        $r = Invoke-Checks -RootDir $ctlRoot -Behavior $false
        $hit = @($r | Where-Object { $_.Id -eq $RuleId -and $_.Status -eq 'FAIL' })
        if ($hit.Count -eq 1) {
            Write-Host ('[CTL] {0} OK => FAIL as expected: {1}' -f $Title, $hit[0].Detail)
        } else {
            Write-Host ('[CTL] {0} BROKEN => rule "{1}" was NOT flagged (instrument invalid)' -f $Title, $RuleId)
            [void]$ctlFails.Add($Title)
        }
    }

    
    Reset-Ctl ($hookBase + "`r`n// ctl: MakeGenericMethod`r`n") $claimBase $wireBase
    Test-CtlExpectFail 'R1/no-loader-token' 'R1'

    
    $wireLines = [System.IO.File]::ReadAllLines((Join-Path $Root $WireRel))
    $hookLineIdx = -1
    for ($i = 0; $i -lt $wireLines.Length; $i++) {
        $t = $wireLines[$i].Trim()
        if ($t.StartsWith('CodexArtAssignHook.Install(') -and -not $t.StartsWith('//')) { $hookLineIdx = $i; break }
    }
    $ifIdx = -1
    for ($i = 0; $i -lt $wireLines.Length; $i++) {
        if ($wireLines[$i].IndexOf('if (EconomyConfig.SuppressCustomArtOn)', [System.StringComparison]::Ordinal) -ge 0) { $ifIdx = $i; break }
    }
    if ($hookLineIdx -lt 0 -or $ifIdx -lt 0) {
        Write-Host '[CTL] R2 BROKEN => anchor lines not found (hook call line / suppress if line)'
        [void]$ctlFails.Add('R2-anchors')
    } else {
        $moved = New-Object System.Collections.ArrayList
        $j = 0
        while ($j -lt $wireLines.Length) {
            if ($j -eq $hookLineIdx) { $j++; continue }
            [void]$moved.Add($wireLines[$j])
            if ($j -eq $ifIdx) {
                $k = $j
                while ($k -lt $wireLines.Length -and $wireLines[$k].Trim() -ne '{') { $k++; [void]$moved.Add($wireLines[$k]) }
                [void]$moved.Add(('            ' + 'CodexArtAssignHook.Install(harmony, asm, _log, ref ok, ref miss);'))
            }
            $j++
        }
        Reset-Ctl $hookBase $claimBase ($moved -join "`r`n")
        Test-CtlExpectFail 'R2/install-outside-suppress' 'R2'
    }

    
    Reset-Ctl ($hookBase.Replace('Install(Harmony harmony, Assembly asm, ManualLogSource log, ref int ok, ref int miss)',
                                 'Install(Harmony harmony, Assembly asm, ManualLogSource log, bool suppress, ref int ok, ref int miss)')) $claimBase $wireBase
    Test-CtlExpectFail 'R3/no-suppress-param' 'R3'

    
    $tpAnti = "`r`n        // ctl: TP 的旧形态（一个槽接受任意 res）`r`n" +
              "        private static Sprite Get(string res, ref Sprite cache)`r`n" +
              "        {`r`n            if (cache != null) return cache;`r`n            return null;`r`n        }`r`n"
    Reset-Ctl ($hookBase + $tpAnti) $claimBase $wireBase
    Test-CtlExpectFail 'R5/cache-name-keyed' 'R5'

    
    Reset-Ctl ($hookBase + "`r`n// ctl: " + $TpTails[0] + "`r`n") $claimBase $wireBase
    Test-CtlExpectFail 'R6/no-tp-tails' 'R6'

    
    
    
    $broadened = $claimBase.Replace('namespace Oikonomia', 'namespace OikonomiaCtl')
    $anchorLine = 'if (string.IsNullOrEmpty(path)) return false;   // 闸门 ①：空路径（含第二个词条的 ImagePath=""）'
    if ($broadened.IndexOf($anchorLine, [System.StringComparison]::Ordinal) -lt 0) {
        Write-Host '[CTL] R7 BROKEN => anchor line not found in CodexArtClaim.cs'
        [void]$ctlFails.Add('R7-anchor')
    } else {
        $inject = 'if (path.StartsWith("Codex Entries/", StringComparison.OrdinalIgnoreCase)) return true;   // CTL 放宽前缀'
        $broadened = $broadened.Replace($anchorLine, $anchorLine + "`r`n            " + $inject)
        Reset-Ctl $hookBase $broadened $wireBase
        $r7 = $null
        $r7err = ''
        try { $r7 = @(Add-Type -Path $ctlClaim -PassThru -ErrorAction Stop -WarningAction SilentlyContinue) }
        catch { $r7 = $null; $r7err = $_.Exception.Message }
        if ($r7 -eq $null -or @($r7).Count -eq 0) {
            Write-Host ('[CTL] R7 BROKEN => control copy failed to compile: ' + $r7err)
            [void]$ctlFails.Add('R7-compile')
        } else {
            $ctlType = $null
            foreach ($t in @($r7)) { if ($t.Name -eq 'CodexArtClaim') { $ctlType = $t; break } }
            $res7 = $null
            if ($ctlType -ne $null) { $res7 = Invoke-ClaimTable -Type $ctlType -Table $ClaimTable }
            if ($res7 -ne $null -and -not $res7.Ok) {
                Write-Host ('[CTL] R7 OK => broadened prefix caught: {0}' -f (($res7.Bad | Select-Object -First 3) -join ' | '))
            } elseif ($res7 -eq $null) {
                Write-Host '[CTL] R7 BROKEN => compiled control copy has no CodexArtClaim type'
                [void]$ctlFails.Add('R7-type')
            } else {
                Write-Host '[CTL] R7 BROKEN => broadened prefix was NOT caught by the path table (instrument invalid)'
                [void]$ctlFails.Add('R7')
            }
        }
    }

    if (Test-Path -LiteralPath $ctlRoot) { Remove-Item -LiteralPath $ctlRoot -Recurse -Force }

    if ($ctlFails.Count -gt 0) {
        Write-Host ('[CTL] INSTRUMENT_INVALID: {0}' -f ($ctlFails -join ','))
        exit 2
    }
    Write-Host '[CTL] all 6 positive controls behaved as expected'
}

if ($fails.Count -gt 0) {
    Write-Host ('[check-codex-assign-hook] RESULT=FAIL ({0} rule(s))' -f $fails.Count)
    exit 1
}
Write-Host ('[check-codex-assign-hook] RESULT=PASS ({0} rules)' -f $passCount)
exit 0
