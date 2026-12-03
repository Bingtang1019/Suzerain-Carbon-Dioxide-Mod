





























param(
    [string]$Bundle = "D:\Program Files (x86)\Steam\steamapps\common\Suzerain\Suzerain_Data\StreamingAssets\aa\StandaloneWindows64\database_assets_all_2c5c6df453acd4d096b216389ddafa9b.bundle",
    [string]$Out = "",
    [string[]]$Id = @(),
    [int]$Actor = -1,
    [string]$TitleMatch = "",
    [string[]]$OnlyTitle = @(),
    [int]$MaxRecords = 0,
    [switch]$NoLocalization,
    [switch]$SelfTestOnly
)
$ErrorActionPreference = 'Stop'



function Split-List([string[]]$v) {
    $out = @()
    foreach ($x in $v) {
        foreach ($p in ($x -split ',')) {
            $t = $p.Trim()
            if ($t.Length -ge 2) {
                if (($t.StartsWith('"') -and $t.EndsWith('"')) -or ($t.StartsWith("'") -and $t.EndsWith("'"))) {
                    $t = $t.Substring(1, $t.Length - 2).Trim()
                }
            }
            if ($t) { $out += $t }
        }
    }
    return , $out
}
$Id = Split-List $Id
$OnlyTitle = Split-List $OnlyTitle

if (-not (Test-Path -LiteralPath $Bundle)) {
    Write-Host ('[FAIL] bundle not found: ' + $Bundle)
    exit 3
}
if ((-not $SelfTestOnly) -and [string]::IsNullOrWhiteSpace($Out)) {
    Write-Host '[FAIL] -Out <csv|jsonl> is required (or use -SelfTest)'
    exit 3
}

$LAT = [System.Text.Encoding]::GetEncoding(28591)   
$UTF8 = [System.Text.Encoding]::UTF8
$NUL3 = ([string][char]0) + ([string][char]0) + ([string][char]0)


function Anchor([string]$name) { return ([string][char]$name.Length) + $NUL3 + $name }

function ReadU32([string]$s, [int]$off) {
    if ($off -lt 0 -or ($off + 4) -gt $s.Length) { return -1 }
    return ([int][char]$s[$off]) -bor (([int][char]$s[$off + 1]) -shl 8) -bor `
           (([int][char]$s[$off + 2]) -shl 16) -bor (([int][char]$s[$off + 3]) -shl 24)
}
function Pad4([int]$n) { return [int]([math]::Ceiling($n / 4.0) * 4) }





function HitSpan([string]$s, [int]$hitPos, [int]$nameLen) {
    if ($hitPos -lt 0) { return $null }
    $vs = $hitPos + 4 + (Pad4 $nameLen)
    $vl = ReadU32 $s $vs
    if ($vl -lt 0 -or $vl -gt 400000) { return $null }
    $st = $vs + 4
    if (($st + $vl) -gt $s.Length) { return $null }
    return @($st, $vl)
}
function DecodeUtf8([string]$s, [int]$st, [int]$len) {
    if ($null -eq $st -or $len -le 0 -or $st -lt 0) { return '' }
    if (($st + $len) -gt $s.Length) { return '' }
    $bytes = $LAT.GetBytes($s.Substring($st, $len))
    return $UTF8.GetString($bytes)
}


$sw = [System.Diagnostics.Stopwatch]::StartNew()
Write-Host ('[read] ' + $Bundle)
$s = [System.IO.File]::ReadAllText($Bundle, $LAT)      
Write-Host ('[read] chars=' + $s.Length + '  ' + [math]::Round($sw.Elapsed.TotalSeconds, 1) + 's')


$FIELDS = @('Title', 'Description', 'Actor', 'Conversant', 'Menu Text', 'Dialogue Text', 'Sequence', 'Articy Id')
$counts = @{}
$idPos = New-Object System.Collections.Generic.List[int]
$idVal = New-Object System.Collections.Generic.List[int]
$idLen = New-Object System.Collections.Generic.List[int]

foreach ($f in $FIELDS) {
    $pat = Anchor $f
    $c = 0
    $p = 0
    while ($true) {
        $p = $s.IndexOf($pat, $p, [System.StringComparison]::Ordinal)
        if ($p -lt 0) { break }
        $span = HitSpan $s $p $f.Length
        if ($null -ne $span) {
            $c++
            if ($f -eq 'Articy Id') { $idPos.Add($p); $idVal.Add($span[0]); $idLen.Add($span[1]) }
        }
        $p = $p + 4
    }
    $counts[$f] = $c
    Write-Host ('[anchor] ' + $f.PadRight(14) + $c)
}


$badId = 0
$seenIds = New-Object 'System.Collections.Generic.HashSet[string]'
$idStrings = New-Object System.Collections.Generic.List[string]
for ($i = 0; $i -lt $idPos.Count; $i++) {
    $v = $s.Substring($idVal[$i], $idLen[$i])
    if ($v -match '^0x[0-9A-Fa-f]{16}$') { [void]$seenIds.Add($v) } else { $badId++ }
    $idStrings.Add($v)
}


$selfTestOk = $true
if ($badId -gt 0) { $selfTestOk = $false }
if ($idPos.Count -lt 1000) { $selfTestOk = $false }
$ratio = 0
if ($idPos.Count -gt 0) { $ratio = [math]::Round(100.0 * $seenIds.Count / $idPos.Count, 1) }

Write-Host ''
Write-Host '[selftest] ------------------------------------------------------------------'
Write-Host ('[selftest] ArticyId anchors       : ' + $idPos.Count)
Write-Host ('[selftest] unique ids             : ' + $seenIds.Count)
Write-Host ('[selftest] malformed ids          : ' + $badId)
Write-Host ('[selftest] unique ratio           : ' + $ratio + '%')
Write-Host ('[selftest] Title anchors          : ' + $counts['Title'])
Write-Host ('[selftest] Description anchors    : ' + $counts['Description'])
Write-Host ('[selftest] Actor anchors          : ' + $counts['Actor'])
Write-Host ('[selftest] Conversant anchors     : ' + $counts['Conversant'])
Write-Host ('[selftest] Menu Text anchors      : ' + $counts['Menu Text'])
Write-Host ('[selftest] Dialogue Text anchors  : ' + $counts['Dialogue Text'])
Write-Host ('[selftest] Sequence anchors       : ' + $counts['Sequence'])
Write-Host ('[selftest] result                 : ' + $(if ($selfTestOk) { 'PASS' } else { 'FAIL' }))
Write-Host '[selftest] ------------------------------------------------------------------'

if ($SelfTestOnly) {
    if ($selfTestOk) { exit 0 } else { exit 2 }
}


$PRE = @('Title', 'Description', 'Actor', 'Conversant', 'Menu Text', 'Dialogue Text', 'Sequence')
$prePat = @{}
foreach ($f in $PRE) { $prePat[$f] = Anchor $f }
$POST = @('en', 'Menu Text en', 'Sequence en', 'InputId', 'OutputId')
$postPat = @{}
foreach ($f in $POST) { $postPat[$f] = Anchor $f }

function FindBack([string]$s, [string]$pat, [int]$from) {
    if ($from -le 0) { return -1 }
    $lo = [Math]::Max(0, $from - 6000)
    $cnt = $from - $lo
    if ($cnt -le 0) { return -1 }
    return $s.LastIndexOf($pat, ($from - 1), $cnt, [System.StringComparison]::Ordinal)
}

$rows = New-Object System.Collections.Generic.List[object]
$selIds = @{}
foreach ($x in $Id) { $selIds[('0x' + ($x -replace '^0x', '').ToUpper())] = $true }
$titleRe = $null
if ($TitleMatch) { $titleRe = [regex]$TitleMatch }
$onlySet = @{}
foreach ($x in $OnlyTitle) { $onlySet[$x] = $true }

for ($i = 0; $i -lt $idPos.Count; $i++) {
    $rid = $idStrings[$i]
    if ($selIds.Count -gt 0 -and -not $selIds.ContainsKey($rid)) { continue }

    
    
    $segStart = 0
    if ($i -gt 0) { $segStart = $idVal[$i - 1] + $idLen[$i - 1] }
    $segLen = $idPos[$i] - $segStart
    $seg = ''
    if ($segLen -gt 0) { $seg = $s.Substring($segStart, $segLen) }

    $preSpan = @{}
    foreach ($f in $PRE) {
        $q = -1
        if ($seg.Length -gt 0) { $q = $seg.LastIndexOf($prePat[$f], [System.StringComparison]::Ordinal) }
        $sp = $null
        if ($q -ge 0) { $sp = HitSpan $seg $q $f.Length }
        $preSpan[$f] = $sp
    }
    $actorTxt = ''; $convTxt = ''; $titleTxt = ''
    if ($null -ne $preSpan['Actor']) { $actorTxt = DecodeUtf8 $seg $preSpan['Actor'][0] $preSpan['Actor'][1] }
    if ($null -ne $preSpan['Conversant']) { $convTxt = DecodeUtf8 $seg $preSpan['Conversant'][0] $preSpan['Conversant'][1] }
    if ($null -ne $preSpan['Title']) { $titleTxt = DecodeUtf8 $seg $preSpan['Title'][0] $preSpan['Title'][1] }

    if ($Actor -ge 0 -and $actorTxt -ne [string]$Actor) { continue }
    if ($null -ne $titleRe -and -not $titleRe.IsMatch($titleTxt)) { continue }
    if ($onlySet.Count -gt 0 -and -not $onlySet.ContainsKey($titleTxt)) { continue }

    
    $postEnd = $s.Length
    if (($i + 1) -lt $idPos.Count) { $postEnd = $idPos[$i + 1] }
    $spanLen = $postEnd - $idPos[$i]
    if ($spanLen -lt 0) { $spanLen = 0 }
    $postStr = ''
    if ($spanLen -gt 0) { $postStr = $s.Substring($idPos[$i], $spanLen) }

    $locTitle = ''
    $locMenu = ''
    if (-not $NoLocalization) {
        $q = $postStr.IndexOf($postPat['en'], [System.StringComparison]::Ordinal)
        if ($q -ge 0) {
            $sp = HitSpan $postStr $q 2
            if ($null -ne $sp) { $locTitle = DecodeUtf8 $postStr $sp[0] $sp[1] }
        }
        $q = $postStr.IndexOf($postPat['Menu Text en'], [System.StringComparison]::Ordinal)
        if ($q -ge 0) {
            $sp = HitSpan $postStr $q 12
            if ($null -ne $sp) { $locMenu = DecodeUtf8 $postStr $sp[0] $sp[1] }
        }
    }

    $scripts = @()
    foreach ($m in [regex]::Matches($postStr, 'Variable\[[^\]]{0,160}\]')) { $scripts += $m.Value }
    foreach ($m in [regex]::Matches($postStr, 'Jump to:\s*\[[^\]]{0,120}\]')) { $scripts += $m.Value }
    $scriptTxt = (($scripts | Select-Object -First 3) -join ' ; ')

    $menuTxt = ''; $dialTxt = ''; $seqTxt = ''
    if ($null -ne $preSpan['Menu Text']) { $menuTxt = DecodeUtf8 $seg $preSpan['Menu Text'][0] $preSpan['Menu Text'][1] }
    if ($null -ne $preSpan['Dialogue Text']) { $dialTxt = DecodeUtf8 $seg $preSpan['Dialogue Text'][0] $preSpan['Dialogue Text'][1] }
    if ($null -ne $preSpan['Sequence']) { $seqTxt = DecodeUtf8 $seg $preSpan['Sequence'][0] $preSpan['Sequence'][1] }

    $rows.Add([pscustomobject]@{
        Id           = $rid
        Pos          = $idPos[$i]
        Actor        = $actorTxt
        Conversant   = $convTxt
        Title        = $titleTxt
        MenuText     = $menuTxt
        DialogueText = $dialTxt
        Sequence     = $seqTxt
        TitleZh      = $locTitle
        MenuZh       = $locMenu
        Script       = $scriptTxt
    })
    if ($MaxRecords -gt 0 -and $rows.Count -ge $MaxRecords) { break }
}


if ($Out -match '\.csv$') {
    $rows | Export-Csv -LiteralPath $Out -NoTypeInformation -Encoding UTF8
} else {
    $sw2 = New-Object System.IO.StreamWriter($Out, $false, (New-Object System.Text.UTF8Encoding($false)))
    foreach ($r in $rows) { $sw2.WriteLine(($r | ConvertTo-Json -Compress -Depth 3)) }
    $sw2.Flush(); $sw2.Close()
}

Write-Host ''
Write-Host ('[out] ' + $Out + '  records=' + $rows.Count)
Write-Host ('[time] ' + [math]::Round($sw.Elapsed.TotalSeconds, 1) + 's')
if ($selfTestOk) { exit 0 } else { exit 2 }
