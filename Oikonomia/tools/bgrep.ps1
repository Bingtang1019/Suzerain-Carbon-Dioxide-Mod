















param(
  [string[]]$Needles = @(),
  
  
  [string[]]$Targets = @("dll","md"),
  [string[]]$Files = @(),
  [string]$Dll      = "D:\Program Files (x86)\Steam\steamapps\common\Suzerain\GameAssembly.dll",
  [string]$Metadata = "D:\Program Files (x86)\Steam\steamapps\common\Suzerain\Suzerain_Data\il2cpp_data\Metadata\global-metadata.dat",
  
  
  
  [string[]]$ControlsMd  = @("TokenStatusEffectProperties","ArticyLuaHelper"),
  [string[]]$ControlsDll = @("UnityEngine","il2cpp"),
  [switch]$NoControl,
  [switch]$IgnoreCase,
  [int]$Ctx = 0
)
$ErrorActionPreference = "Stop"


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
  return ,$out
}
$Needles  = Split-List $Needles
$Targets  = Split-List $Targets
$ControlsMd = Split-List $ControlsMd
$ControlsDll = Split-List $ControlsDll
foreach ($t in $Targets) {
  if ($t -ne 'dll' -and $t -ne 'md') { Write-Host "参数错：-Targets 只接受 dll/md，收到 '$t'"; exit 3 }
}

if ($Needles.Count -eq 0 -and $NoControl) { Write-Host "参数错：没给 -Needles"; exit 3 }

$src = @'
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

public static class BinGrep
{
    // 一次读入，Span.IndexOf 走 SIMD；返回出现次数与首/末偏移。
    public static long Count(byte[] hay, byte[] needle, out long first, out long last)
    {
        first = -1; last = -1;
        if (needle.Length == 0 || hay.Length < needle.Length) return 0;
        var hs = new ReadOnlySpan<byte>(hay);
        var ns = new ReadOnlySpan<byte>(needle);
        long n = 0; int pos = 0;
        while (pos <= hay.Length - needle.Length)
        {
            int i = hs.Slice(pos).IndexOf(ns);
            if (i < 0) break;
            long at = pos + i;
            if (first < 0) first = at;
            last = at; n++;
            pos = (int)at + 1;
        }
        return n;
    }

    public static long CountCI(byte[] hay, string needle, out long first, out long last)
    {
        first = -1; last = -1;
        string h = Encoding.Latin1.GetString(hay);
        long n = 0; int pos = 0;
        while (pos <= h.Length - needle.Length)
        {
            int i = h.IndexOf(needle, pos, StringComparison.OrdinalIgnoreCase);
            if (i < 0) break;
            if (first < 0) first = i;
            last = i; n++;
            pos = i + 1;
        }
        return n;
    }

    public static string Snippet(byte[] hay, long at, int needleLen, int ctx)
    {
        long s = Math.Max(0, at - ctx), e = Math.Min(hay.Length, at + needleLen + ctx);
        var sb = new StringBuilder();
        for (long i = s; i < e; i++)
        {
            byte b = hay[i];
            sb.Append(b >= 32 && b < 127 ? (char)b : '.');
        }
        return sb.ToString();
    }
}
'@
if (-not ("BinGrep" -as [type])) { Add-Type -TypeDefinition $src -Language CSharp }

$fileList = New-Object System.Collections.Generic.List[object]
foreach ($f in $Files) {
  if (-not (Test-Path -LiteralPath $f)) { Write-Host "缺文件：$f"; exit 3 }
  $fileList.Add([pscustomobject]@{ Tag = (Split-Path $f -Leaf); Path = (Resolve-Path -LiteralPath $f).Path }) | Out-Null
}
if ($Files.Count -eq 0) {
  foreach ($t in $Targets) {
    $p = if ($t -eq "dll") { $Dll } else { $Metadata }
    if (-not (Test-Path -LiteralPath $p)) { Write-Host "缺文件：$p"; exit 3 }
    $fileList.Add([pscustomobject]@{ Tag = $t; Path = (Resolve-Path -LiteralPath $p).Path }) | Out-Null
  }
}

$invalid = $false
$rows = New-Object System.Collections.Generic.List[string]

foreach ($fi in $fileList) {
  $sw = [System.Diagnostics.Stopwatch]::StartNew()
  $bytes = [System.IO.File]::ReadAllBytes($fi.Path)
  $sw.Stop()
  $readMs = $sw.ElapsedMilliseconds

  Write-Host ("== {0}  {1:N0} bytes  (read {2} ms)  {3}" -f $fi.Tag, $bytes.Length, $readMs, $fi.Path)

  
  $ctlLine = @()
  $ctlSet = if ($fi.Tag -eq 'dll') { $ControlsDll } else { $ControlsMd }
  if (-not $NoControl) {
    foreach ($c in $ctlSet) {
      [long]$f = 0; [long]$l = 0
      $n = if ($IgnoreCase) { [BinGrep]::CountCI($bytes, $c, [ref]$f, [ref]$l) } else { [BinGrep]::Count($bytes, [Text.Encoding]::Latin1.GetBytes($c), [ref]$f, [ref]$l) }
      $ctlLine += ("{0}={1}" -f $c, $n)
      if ($n -eq 0) { $invalid = $true }
    }
    Write-Host ("   [对照] " + ($ctlLine -join "  "))
  }

  
  foreach ($need in $Needles) {
    [long]$f = 0; [long]$l = 0
    $n = if ($IgnoreCase) { [BinGrep]::CountCI($bytes, $need, [ref]$f, [ref]$l) } else { [BinGrep]::Count($bytes, [Text.Encoding]::Latin1.GetBytes($need), [ref]$f, [ref]$l) }
    $off = if ($n -eq 0) { "-" } else { ("0x{0:X}..0x{1:X}" -f $f, $l) }
    Write-Host ("   {0,-48} {1,6}  {2}" -f $need, $n, $off)
    $rows.Add(("{0}`t{1}`t{2}`t{3}" -f $fi.Tag, $need, $n, $off)) | Out-Null
    if ($Ctx -gt 0 -and $n -gt 0) {
      Write-Host ("      ctx: " + [BinGrep]::Snippet($bytes, $f, $need.Length, $Ctx))
    }
  }
  $bytes = $null
  [System.GC]::Collect()
}

Write-Host ""
Write-Host ("分母：{0} 个文件 × {1} 个 needle" -f $fileList.Count, $Needles.Count)
if ($invalid) {
  Write-Host "结果：INSTRUMENT_INVALID —— 阳性对照出现 0 命中，仪器或文件有问题，本次任何「0 命中」都不得作为结论。" -ForegroundColor Red
  exit 2
}
if (-not $NoControl) { Write-Host "结果：仪器自证通过（全部阳性对照 > 0）" -ForegroundColor Green }
exit 0
