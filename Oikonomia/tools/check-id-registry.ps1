





















param(
    [string]$Registry = '',
    [string]$ExportedSegment = '',
    [switch]$SelfTest
)

$ErrorActionPreference = 'Stop'

function Test-SelfSyntax {
    try {
        $self = $PSCommandPath
        if (-not $self) { return @{ Ok = $false; Why = 'no script path' } }
        $errs = $null
        [void][System.Management.Automation.Language.Parser]::ParseFile($self, [ref]$null, [ref]$errs)
        if ($errs -and $errs.Count -gt 0) { return @{ Ok = $false; Why = $errs[0].Message } }
        return @{ Ok = $true; Why = '' }
    } catch { return @{ Ok = $false; Why = $_.Exception.Message } }
}

$syn = Test-SelfSyntax
if (-not $syn.Ok) { Write-Host ('[INSTRUMENT-BROKEN] this script does not parse: ' + $syn.Why); exit 2 }



$DecisionPrefixes = @(
    '0x01000065','0x01000046','0x010000BD','0x010000A5','0x0100008E','0x01000052',
    '0x010000B8','0x010000AA','0x010000C7','0x010000B4','0x01000064','0x010000C6',
    '0x010000AF','0x0100009A','0x01000051','0x01000074','0x010000C5','0x0100006A',
    '0x0100009E','0x010000AE','0x01000098','0x010000A1','0x010000A3'
)

$ConditionalPrefixes = @(
    '0x0100008E','0x010000BD','0x01000065','0x010000C6','0x010000B8','0x0100009E',
    '0x010000A1','0x0100009A','0x0100006A','0x010000C8','0x010000C5','0x01000074',
    '0x01000052','0x010000BE','0x0100009D','0x010000C7','0x010000B4','0x010000A3',
    '0x010000C4','0x010000AF','0x010000CA'
)

function Read-Registry([string]$path) {
    $rows = @()
    $i = 0
    foreach ($line in [System.IO.File]::ReadAllLines($path, [System.Text.Encoding]::UTF8)) {
        $i++
        if ($line -eq '') { continue }
        if ($line.StartsWith('#')) { continue }
        $c = $line.Split("`t")
        if ($c.Count -lt 4) {
            $rows += [pscustomobject]@{ Line = $i; Id = ''; Owner = ''; Kind = ''; Name = ''; Bad = "line $i has $($c.Count) columns (need >= 4)" }
            continue
        }
        $rows += [pscustomobject]@{ Line = $i; Id = $c[0].Trim(); Owner = $c[1].Trim(); Kind = $c[2].Trim(); Name = $c[3].Trim(); Bad = '' }
    }
    return $rows
}

function Test-Registry($rows) {
    $errs = @()

    
    foreach ($r in $rows) {
        if ($r.Bad -ne '') { $errs += $r.Bad; continue }
        $tag = "registry[$($r.Owner)/$($r.Kind)/$($r.Name)]"
        if ($r.Id -notmatch '^0x[0-9A-Fa-f]{16}$') {
            $errs += "$tag ID1: Id '$($r.Id)' is not ^0x[0-9A-Fa-f]{16}$ (len must be 18)"
            continue
        }
        if ($r.Id.ToUpperInvariant().Contains('MOD')) { $errs += "$tag ID2: Id contains MOD marker" }
        $high = $r.Id.Substring(0, 10)
        $wl = if ($r.Kind -eq 'conditional') { $ConditionalPrefixes } else { $DecisionPrefixes }
        if ($wl -notcontains $high) { $errs += "$tag ID3: high '$high' is not in the $($r.Kind) table whitelist" }
        if ([string]::IsNullOrEmpty($r.Name)) { $errs += "$tag NameInDatabase is empty" }
    }

    
    $byId = @{}
    foreach ($r in $rows) {
        if ($r.Bad -ne '' -or [string]::IsNullOrEmpty($r.Id)) { continue }
        $key = $r.Id.ToUpperInvariant()
        if (-not $byId.ContainsKey($key)) { $byId[$key] = $r; continue }
        $p = $byId[$key]
        if ($p.Owner -ne $r.Owner -or $p.Kind -ne $r.Kind -or $p.Name -ne $r.Name) {
            $errs += "G2-1: same Id '$($r.Id)' for [$($p.Owner)/$($p.Kind)/$($p.Name)] and [$($r.Owner)/$($r.Kind)/$($r.Name)]"
        }
    }

    
    $byName = @{}
    foreach ($r in $rows) {
        if ($r.Bad -ne '' -or [string]::IsNullOrEmpty($r.Name)) { continue }
        $key = "$($r.Kind)|$($r.Name)"
        if (-not $byName.ContainsKey($key)) { $byName[$key] = $r; continue }
        $p = $byName[$key]
        if ($p.Id.ToUpperInvariant() -ne $r.Id.ToUpperInvariant()) {
            $errs += "G2-2: same (kind,name) '$key' maps to '$($p.Id)' and '$($r.Id)'"
        }
    }
    return $errs
}






if (-not $Registry) {
    $projRoot = Split-Path $PSScriptRoot -Parent          
    $repoRoot = Split-Path $projRoot -Parent              
    $wsRoot   = Split-Path $repoRoot -Parent              
    
    $cands = @(
        (Join-Path $wsRoot 'shared\_shared\id-registry.tsv'),
        (Join-Path $repoRoot 'shared\id-registry.tsv'),
        (Join-Path $repoRoot '_shared\id-registry.tsv')     
    )
    foreach ($c in $cands) { if (Test-Path -PathType Leaf $c) { $Registry = $c; break } }
    if (-not $Registry) { $Registry = $cands[0] }
}


if ($SelfTest) {
    Write-Host '[self] syntax OK'
    $tmp = [System.IO.Path]::Combine([System.IO.Path]::GetTempPath(), ('idreg-' + [guid]::NewGuid().ToString('N') + '.tsv'))
    $fail = 0
    
    @('# hdr', "0x01000065000000AA`tOI`tdecision`tOI_Decision_A`tv3") | Set-Content -Path $tmp -Encoding UTF8
    if ((Test-Registry (Read-Registry $tmp)).Count -ne 0) { Write-Host '[selftest] FAIL clean input flagged'; $fail++ }
    
    @('# hdr', "0x01000065000000AA`tOI`tdecision`tOI_Decision_A`tv3", "0x01000065000000AA`tTP`tdecision`tTP_Decision_B`tv3") | Set-Content -Path $tmp -Encoding UTF8
    if (-not ((Test-Registry (Read-Registry $tmp)) -match 'G2-1')) { Write-Host '[selftest] FAIL duplicate Id not caught'; $fail++ }
    
    @('# hdr', "0x01000065000000AA`tOI`tdecision`tSame`tv3", "0x01000065000000BB`tTP`tdecision`tSame`tv3") | Set-Content -Path $tmp -Encoding UTF8
    if (-not ((Test-Registry (Read-Registry $tmp)) -match 'G2-2')) { Write-Host '[selftest] FAIL duplicate name not caught'; $fail++ }
    
    @('# hdr', "0xMODP000000000AA`tOI`tdecision`tOI_Decision_C`tv3") | Set-Content -Path $tmp -Encoding UTF8
    if (-not ((Test-Registry (Read-Registry $tmp)) -match 'ID1')) { Write-Host '[selftest] FAIL 0xMOD not caught'; $fail++ }
    
    @('# hdr', "0x010000CA000000AA`tOI`tdecision`tOI_Decision_D`tv3") | Set-Content -Path $tmp -Encoding UTF8
    if (-not ((Test-Registry (Read-Registry $tmp)) -match 'ID3')) { Write-Host '[selftest] FAIL unobserved prefix not caught'; $fail++ }
    Remove-Item -Path $tmp -ErrorAction SilentlyContinue
    if ($fail -ne 0) { Write-Host "[selftest] $fail control(s) failed"; exit 2 }
    Write-Host '[selftest] 5/5 controls OK (clean pass + G2-1 + G2-2 + ID1 + ID3)'
    exit 0
}

$rows = Read-Registry $Registry
Write-Host "[reg] file=$Registry entries=$($rows.Count)"




if ($rows.Count -eq 0) {
    Write-Host "[FAIL] registry has 0 entries: $Registry"
    Write-Host '       ⇒ 一条都没查 ⇒ 不能报 PASS（空集不是干净）'
    exit 1
}

$errs = Test-Registry $rows
foreach ($e in $errs) { Write-Host "  [VIOLATION] $e" }


if ($ExportedSegment) {
    if (-not (Test-Path -PathType Leaf $ExportedSegment)) { Write-Host "[ENV] exported segment not found: $ExportedSegment"; exit 3 }
    $exp = Read-Registry $ExportedSegment
    $a = @($rows | Where-Object { $_.Bad -eq '' } | ForEach-Object { "$($_.Id)`t$($_.Kind)`t$($_.Name)" } | Sort-Object)
    $b = @($exp | Where-Object { $_.Bad -eq '' } | ForEach-Object { "$($_.Id)`t$($_.Kind)`t$($_.Name)" } | Sort-Object)
    $diff = Compare-Object -ReferenceObject $a -DifferenceObject $b
    if ($diff) {
        $errs += 'SEGMENT-MISMATCH: the registry file and the segment exported by the real builders disagree'
        foreach ($d in $diff) { Write-Host "  [SEGMENT-DIFF] $($d.SideIndicator) $($d.InputObject)" }
    } else {
        Write-Host "[reg] registry == exported segment ($($a.Count) entries)"
    }
}

if ($errs.Count -gt 0) {
    Write-Host "[FAIL] id-registry violations=$($errs.Count)"
    exit 1
}
Write-Host '[PASS] id registry OK (shape ID1/ID2/ID3 + G2-1 + G2-2)'
exit 0
