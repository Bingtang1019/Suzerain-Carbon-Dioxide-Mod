






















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


$HookRel    = 'src/Oikonomia/PagedDecisionArtHook.cs'
$WireRel    = 'src/Oikonomia/EconomyPatches.cs'


$Forbidden = @('MakeGenericMethod', 'LoadAsset', 'AssetLoader')


$TpOwner    = 'TP.AnnounceArt.AssignPoint'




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
    param([string]$Raw, [string]$Masked)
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


function Invoke-Checks {
    param([string]$RootDir)

    $out = New-Object System.Collections.ArrayList
    $hookPath = Join-Path $RootDir $HookRel
    $wirePath = Join-Path $RootDir $WireRel

    
    if (-not (Test-Path -LiteralPath $hookPath -PathType Leaf)) {
        [void]$out.Add((New-Result 'A0/hook-exists' 'FAIL' "missing $HookRel"))
    }
    if (-not (Test-Path -LiteralPath $wirePath -PathType Leaf)) {
        [void]$out.Add((New-Result 'B0/wire-exists' 'FAIL' "missing $WireRel"))
    }
    if ($out.Count -gt 0) { return $out.ToArray() }

    $hookRaw = [System.IO.File]::ReadAllText($hookPath)
    $wireRaw = [System.IO.File]::ReadAllText($wirePath)
    $hookMasked = Get-MaskedText $hookRaw
    $wireMasked = Get-MaskedText $wireRaw

    
    $hits = New-Object System.Collections.ArrayList
    foreach ($tok in $Forbidden) {
        $from = 0
        while ($true) {
            $k = $hookRaw.IndexOf($tok, $from, [System.StringComparison]::Ordinal)
            if ($k -lt 0) { break }
            [void]$hits.Add(('{0}@L{1}' -f $tok, (Get-LineNo $hookRaw $k)))
            $from = $k + $tok.Length
        }
    }
    if ($hits.Count -eq 0) {
        [void]$out.Add((New-Result 'A1/no-loader-token' 'PASS' ('scanned {0} tokens x 1 file = {0} probes, 0 hits' -f $Forbidden.Count)))
    } else {
        [void]$out.Add((New-Result 'A1/no-loader-token' 'FAIL' ('{0} hit(s): {1}' -f $hits.Count, ($hits -join ', '))))
    }

    
    $br = Get-SuppressBranches -Raw $wireRaw -Masked $wireMasked
    if ($br.ThenOpen -lt 0) {
        [void]$out.Add((New-Result 'B1/suppress-branch-found' 'FAIL' 'if (EconomyConfig.SuppressCustomArtOn) block not found => instrument cannot judge'))
    } else {
        $hookKey = 'PagedDecisionArtHook.Install('
        $occ = New-Object System.Collections.ArrayList
        $from = 0
        while ($true) {
            $k = $wireMasked.IndexOf($hookKey, $from, [System.StringComparison]::Ordinal)
            if ($k -lt 0) { break }
            [void]$occ.Add($k)
            $from = $k + $hookKey.Length
        }
        if ($occ.Count -eq 0) {
            [void]$out.Add((New-Result 'B2/install-outside-suppress' 'FAIL' 'no call site for PagedDecisionArtHook.Install( in EconomyPatches.cs'))
        } else {
            $bad = New-Object System.Collections.ArrayList
            foreach ($k in $occ) {
                $inThen = ($k -ge $br.ThenOpen -and $k -le $br.ThenClose)
                $inElse = ($br.ElseOpen -ge 0 -and $k -ge $br.ElseOpen -and $k -le $br.ElseClose)
                if ($inThen) { [void]$bad.Add(('L{0} inside suppress-then' -f (Get-LineNo $wireRaw $k))) }
                if ($inElse) { [void]$bad.Add(('L{0} inside suppress-else' -f (Get-LineNo $wireRaw $k))) }
            }
            if ($bad.Count -eq 0) {
                [void]$out.Add((New-Result 'B2/install-outside-suppress' 'PASS' ('{0} call site(s), 0 gated; then=[{1}..{2}] else=[{3}..{4}]' -f $occ.Count, $br.ThenOpen, $br.ThenClose, $br.ElseOpen, $br.ElseClose)))
            } else {
                [void]$out.Add((New-Result 'B2/install-outside-suppress' 'FAIL' ($bad -join ', ')))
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
    if ($sigOk) { [void]$out.Add((New-Result 'C1/no-suppress-param' 'PASS' $sigDetail)) }
    else { [void]$out.Add((New-Result 'C1/no-suppress-param' 'FAIL' $sigDetail)) }

    
    
    $om = [regex]::Match($hookRaw, 'BusOwner\s*=\s*"([^"]*)"')
    if (-not $om.Success) {
        [void]$out.Add((New-Result 'D1/owner-oi-specific' 'FAIL' 'BusOwner constant not found'))
    } else {
        $owner = $om.Groups[1].Value
        if ($owner -eq $TpOwner) {
            [void]$out.Add((New-Result 'D1/owner-oi-specific' 'FAIL' ('owner == TP owner "{0}"' -f $TpOwner)))
        } elseif ($owner -notlike 'Oikonomia.*') {
            [void]$out.Add((New-Result 'D1/owner-oi-specific' 'FAIL' ('owner "{0}" is not Oikonomia.*' -f $owner)))
        } else {
            [void]$out.Add((New-Result 'D1/owner-oi-specific' 'PASS' ('owner "{0}" (TP owner is "{1}")' -f $owner, $TpOwner)))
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
    Write-Host ('[check-assignpoint-hook] PASS={0} FAIL={1} (root={2})' -f $passCount, $fails.Count, $Root)
}


if ($PositiveControl) {
    $ctlRoot = Join-Path ([System.IO.Path]::GetTempPath()) 'oi-assignpoint-ctl'
    if (Test-Path -LiteralPath $ctlRoot) { Remove-Item -LiteralPath $ctlRoot -Recurse -Force }
    $ctlHookDir = Join-Path $ctlRoot 'src/Oikonomia'
    New-Item -ItemType Directory -Path $ctlHookDir -Force | Out-Null

    $ctlFails = New-Object System.Collections.ArrayList

    
    $h1 = Join-Path $ctlHookDir 'PagedDecisionArtHook.cs'
    [System.IO.File]::WriteAllText($h1, ([System.IO.File]::ReadAllText((Join-Path $Root $HookRel)) + "`r`n// ctl: MakeGenericMethod`r`n"))
    Copy-Item -LiteralPath (Join-Path $Root $WireRel) -Destination (Join-Path $ctlHookDir 'EconomyPatches.cs') -Force
    $r1 = Invoke-Checks -RootDir $ctlRoot
    $a1 = @($r1 | Where-Object { $_.Id -eq 'A1/no-loader-token' -and $_.Status -eq 'FAIL' })
    if ($a1.Count -eq 1) {
        Write-Host ('[CTL] A1 control OK => FAIL as expected: {0}' -f $a1[0].Detail)
    } else {
        Write-Host '[CTL] A1 control BROKEN => forbidden token was NOT detected (instrument invalid)'
        [void]$ctlFails.Add('A1')
    }

    
    $wireLines = [System.IO.File]::ReadAllLines((Join-Path $Root $WireRel))
    $hookLineIdx = -1
    for ($i = 0; $i -lt $wireLines.Length; $i++) {
        $t = $wireLines[$i].Trim()
        if ($t.StartsWith('PagedDecisionArtHook.Install(') -and -not $t.StartsWith('//')) { $hookLineIdx = $i; break }
    }
    $ifIdx = -1
    for ($i = 0; $i -lt $wireLines.Length; $i++) {
        if ($wireLines[$i].IndexOf('if (EconomyConfig.SuppressCustomArtOn)', [System.StringComparison]::Ordinal) -ge 0) { $ifIdx = $i; break }
    }
    if ($hookLineIdx -lt 0 -or $ifIdx -lt 0) {
        Write-Host '[CTL] B2 control BROKEN => anchor lines not found (hook call line / suppress if line)'
        [void]$ctlFails.Add('B2-anchors')
    } else {
        $moved = New-Object System.Collections.ArrayList
        $j = 0
        while ($j -lt $wireLines.Length) {
            if ($j -eq $hookLineIdx) { $j++; continue }
            [void]$moved.Add($wireLines[$j])
            
            if ($j -eq $ifIdx) {
                $k = $j
                while ($k -lt $wireLines.Length -and $wireLines[$k].Trim() -ne '{') { $k++; [void]$moved.Add($wireLines[$k]) }
                [void]$moved.Add(('            ' + 'PagedDecisionArtHook.Install(harmony, asm, _log, ref ok, ref miss);'))
            }
            $j++
        }
        [System.IO.File]::WriteAllLines((Join-Path $ctlHookDir 'EconomyPatches.cs'), $moved.ToArray())
        Copy-Item -LiteralPath (Join-Path $Root $HookRel) -Destination $h1 -Force
        $r2 = Invoke-Checks -RootDir $ctlRoot
        $a2 = @($r2 | Where-Object { $_.Id -eq 'B2/install-outside-suppress' -and $_.Status -eq 'FAIL' })
        if ($a2.Count -eq 1) {
            Write-Host ('[CTL] B2 control OK => FAIL as expected: {0}' -f $a2[0].Detail)
        } else {
            Write-Host '[CTL] B2 control BROKEN => hook moved into suppress branch was NOT flagged (instrument invalid)'
            [void]$ctlFails.Add('B2')
        }
    }

    
    $h3 = [System.IO.File]::ReadAllText((Join-Path $Root $HookRel))
    $h3 = $h3.Replace('Install(Harmony harmony, Assembly asm, ManualLogSource log, ref int ok, ref int miss)',
                      'Install(Harmony harmony, Assembly asm, ManualLogSource log, bool suppress, ref int ok, ref int miss)')
    [System.IO.File]::WriteAllText($h1, $h3)
    Copy-Item -LiteralPath (Join-Path $Root $WireRel) -Destination (Join-Path $ctlHookDir 'EconomyPatches.cs') -Force
    $r3 = Invoke-Checks -RootDir $ctlRoot
    $a3 = @($r3 | Where-Object { $_.Id -eq 'C1/no-suppress-param' -and $_.Status -eq 'FAIL' })
    if ($a3.Count -eq 1) {
        Write-Host ('[CTL] C1 control OK => FAIL as expected: {0}' -f $a3[0].Detail)
    } else {
        Write-Host '[CTL] C1 control BROKEN => suppress parameter was NOT flagged (instrument invalid)'
        [void]$ctlFails.Add('C1')
    }

    if (Test-Path -LiteralPath $ctlRoot) { Remove-Item -LiteralPath $ctlRoot -Recurse -Force }

    if ($ctlFails.Count -gt 0) {
        Write-Host ('[CTL] INSTRUMENT_INVALID: {0}' -f ($ctlFails -join ','))
        exit 2
    }
    Write-Host '[CTL] all 3 positive controls behaved as expected'
}

if ($fails.Count -gt 0) {
    Write-Host ('[check-assignpoint-hook] RESULT=FAIL ({0} rule(s))' -f $fails.Count)
    exit 1
}
Write-Host ('[check-assignpoint-hook] RESULT=PASS ({0} rules)' -f $passCount)
exit 0
