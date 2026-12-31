

[CmdletBinding()]
param(
    [string]$LoadReport = "",
    [string]$GameDir = "",
    [switch]$Quiet
)

$ErrorActionPreference = "Stop"


try { [Console]::OutputEncoding = [System.Text.Encoding]::UTF8 } catch { }

if (-not $LoadReport) {
    if (-not $GameDir) { $GameDir = "D:\Program Files (x86)\Steam\steamapps\common\Suzerain" }
    $LoadReport = Join-Path $GameDir "StoryMods\load-report.json"
}

$fail = New-Object System.Collections.Generic.List[string]

if (-not (Test-Path -LiteralPath $LoadReport)) {
    Write-Host ("[RED] 找不到 load-report.json： " + $LoadReport)
    Write-Host "      （这份文件是 Suzerain Story Kit 运行一次后写在 StoryMods\ 里的；先跑一次游戏再来判。）"
    exit 2
}

$raw = Get-Content -LiteralPath $LoadReport -Raw -Encoding UTF8
try { $report = $raw | ConvertFrom-Json } catch {
    Write-Host ("[RED] load-report.json 不是合法 JSON：" + $_.Exception.Message)
    exit 2
}

Write-Host ""
Write-Host ("load-report : " + $LoadReport)
Write-Host ("runtime     : " + $report.runtime + "   time : " + $report.time)
foreach ($m in @($report.mods)) {
    Write-Host ("mod         : " + $m.Id + " " + $m.Version + "  loaded=" + $m.loaded)
}
Write-Host ""

function Get-FileEntry($name) {
    foreach ($f in @($report.files)) {
        if ([string]$f.file -eq $name) { return $f }
    }
    return $null
}

function Count-Changed($entry) {
    
    $n = 0
    if ($entry -and $entry.conditionErrors) {
        foreach ($s in @($entry.conditionErrors)) {
            if ([string]$s -match "the game changed") { $n++ }
        }
    }
    return $n
}


$ce = Get-FileEntry "_ConversationEdits"
if (-not $ce) {
    Write-Host "[RED] load-report.json 里没有 files[file='_ConversationEdits'] 这一条 —— 齐勒战争没被加载？"
    $fail.Add("_ConversationEdits 条目缺失（mod 没加载）")
} else {
    $notPlaced = 0
    if ($ce.notPlaced) { $notPlaced = @($ce.notPlaced).Count }
    $placedN = 0
    if ($ce.placed) { $placedN = @($ce.placed).Count }
    Write-Host ("_ConversationEdits : items=" + $ce.items + "  placed=" + $placedN + "  notPlaced=" + $notPlaced)
    if ($notPlaced -gt 0) {
        Write-Host ("  样例（前 3 条）：")
        $i = 0
        foreach ($s in @($ce.notPlaced)) {
            if ($i -ge 3) { break }
            Write-Host ("    - " + [string]$s)
            $i++
        }
        $fail.Add("_ConversationEdits.notPlaced = $notPlaced （必须 0）")
    } else {
        Write-Host "  OK  notPlaced = 0（1496 条编辑全部落地）"
    }
}

Write-Host ""
Write-Host "各表的「the game changed」计数（必须是 0）："
foreach ($name in @("CodexEntryData", "DecreeData", "NewsData", "ReportData")) {
    $e = Get-FileEntry $name
    if (-not $e) {
        Write-Host ("  " + $name.PadRight(16) + " （load-report 里没有这一条）")
        continue
    }
    $n = Count-Changed $e
    $mark = if ($n -eq 0) { "OK  " } else { "FAIL" }
    Write-Host ("  " + $name.PadRight(16) + " " + $mark + "  the game changed = " + $n + "   (items=" + $e.items + ")")
    if ($n -ne 0) { $fail.Add("${name}: the game changed = $n （必须 0）") }
}


$v = Get-FileEntry "_Variables"
if ($v) {
    $n = Count-Changed $v
    Write-Host ("  " + "_Variables".PadRight(16) + " 参考   the game changed = " + $n + "   (items=" + $v.items + ")")
}

Write-Host ""
if ($fail.Count -eq 0) {
    Write-Host "[GREEN] 5.4 门禁 ② 通过：齐勒战争没有编辑被丢。" -ForegroundColor Green
    exit 0
}
Write-Host "[RED] 5.4 门禁 ② 不通过：" -ForegroundColor Red
foreach ($x in $fail) { Write-Host ("  - " + $x) }
Write-Host ""
Write-Host "  ⇒ 若 _ConversationEdits.notPlaced > 0：bundle 里的原版台词很可能不是英文（被汉化了）。"
Write-Host "     处置：把 6a3ab0140c3b400647df52886c717f4a.bundle 换成官方英文原版"
Write-Host "     （sha256 1B18351C7E6793A03E112323E94091B4CF8115157FFAEFE277BA17FD5C9AE51E / 19,430,658 B），"
Write-Host "     并让齐勒战争的中文走 StoryMods\zille-war\lang\Chinese.json（显示层）。"
exit 1
