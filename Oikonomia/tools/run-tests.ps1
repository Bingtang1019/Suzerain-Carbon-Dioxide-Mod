










































param(
    [switch]$Quiet
)

$ErrorActionPreference = 'Stop'

$projRoot = Split-Path $PSScriptRoot -Parent
$testsDir = Join-Path $projRoot 'tests'


$gate = Join-Path $PSScriptRoot 'check-version-consistency.ps1'
if (-not (Test-Path -PathType Leaf $gate)) { Write-Host '[仪器坏] 找不到版本门禁脚本 ⇒ exit 2'; exit 2 }




function Assert-GateParses {
    param([string]$Path)
    if (-not (Test-Path -PathType Leaf $Path)) { return 2 }
    $errs = $null
    [void][System.Management.Automation.Language.Parser]::ParseFile($Path, [ref]$null, [ref]$errs)
    if ($errs -and $errs.Count -gt 0) { return 2 }
    return 0
}
$gateParseCode = Assert-GateParses -Path $gate
if ($gateParseCode -ne 0) {
    Write-Host ('[仪器坏] Assert-GateParses 返回 ' + $gateParseCode + ' ⇒ 门禁脚本语法坏 ⇒ exit ' + $gateParseCode)
    exit $gateParseCode
}
if (-not $Quiet) { Write-Host '[接入] 版本门禁脚本语法 OK（★ 由本链外部解析 ✗）' }


$chainBadOk = $false
$chainBadNote = ''
try {
    $badDir = Join-Path $env:TEMP ('oi-gatebad-' + (Get-Date -Format 'HHmmssfff'))
    New-Item -ItemType Directory -Force -Path $badDir | Out-Null
    $badCopy = Join-Path $badDir 'check-version-consistency.ps1'
    $gateText = [System.IO.File]::ReadAllText($gate, [System.Text.Encoding]::UTF8)
    [System.IO.File]::WriteAllText($badCopy, ($gateText.Replace('$ErrorActionPreference = ''Stop''', '$ErrorActionPreference = ''Stop'' (')), (New-Object System.Text.UTF8Encoding($true)))
    $assertCode = Assert-GateParses -Path $badCopy
    $chainBadOk = ($assertCode -eq 2)
    $chainBadNote = if ($chainBadOk) { 'expect=2 got=2 (Assert-GateParses return value, not a hardcoded string)' } else { ('expect=2 got=' + $assertCode + ' -- chain would NOT stop on a broken gate') }
    Remove-Item -Recurse -Force $badDir -ErrorAction SilentlyContinue
} catch { $chainBadOk = $false; $chainBadNote = ('harness error: ' + $_.Exception.Message) }
$tag = if ($chainBadOk) { 'OK' } else { 'BAD' }
Write-Host ('[' + $tag + '] chain-parse-rejects-bad ' + $chainBadNote)
if (-not $chainBadOk) { Write-Host '[仪器坏] 链未能拒绝坏副本 ⇒ exit 2'; exit 2 }


$gateDll = Join-Path $projRoot 'src\Oikonomia\bin\Release\Oikonomia.dll'

function Invoke-Gate {
    param([string]$GatePath, [string]$PluginCs, [string]$Csproj, [string]$Dll, [string]$GeneratedCs)
    & powershell -NoProfile -ExecutionPolicy Bypass -File $GatePath -PluginCs $PluginCs -Csproj $Csproj -Dll $Dll -GeneratedCs $GeneratedCs | Out-Null
    $code = $LASTEXITCODE
    if ($code -eq 0) { return 0 }
    if ($code -eq 1) { return 1 }
    return 2
}
& powershell -NoProfile -ExecutionPolicy Bypass -File $gate -PluginCs (Join-Path $projRoot 'src\Oikonomia\Plugin.cs') -Csproj (Join-Path $projRoot 'src\Oikonomia\Oikonomia.csproj') -Dll $gateDll -GeneratedCs (Join-Path $projRoot 'src\Oikonomia\obj\Release\VersionInfo.g.cs')
$gateCode = $LASTEXITCODE
if ($gateCode -ne 0) {
    if ($gateCode -eq 2) { Write-Host '[仪器坏] 版本门禁自身报告仪器坏 ⇒ 本链同样退 2（★ 不与"真违规"同码 ✗）' -ForegroundColor Red; exit 2 }
    if ($gateCode -eq 3) { Write-Host '[环境错] 版本门禁报告输入/环境问题 ⇒ 本链退 2（★ 绝不退 1 ✗ 免得与违规混淆 ✓）' -ForegroundColor Red; exit 2 }
    Write-Host ('[测试失败] 版本一致性门禁未通过（真违规）⇒ exit=' + $gateCode + '（★ 若原因含 G2 ⇒ 正是预期的"该红时红" ✓）') -ForegroundColor Red
    exit $gateCode
}
if (-not $Quiet) { Write-Host '[接入] 版本一致性门禁通过 ✓' }



$mapProbe = Join-Path $projRoot 'tests\DecreeLimitTest\DecreeLimitTest.csproj'
if (Test-Path -PathType Leaf $mapProbe) {
    $mapCode = Invoke-Gate -GatePath $gate -PluginCs (Join-Path $projRoot 'src\Oikonomia\Plugin.cs') -Csproj (Join-Path $projRoot 'src\Oikonomia\Oikonomia.csproj') -Dll $mapProbe -GeneratedCs (Join-Path $projRoot 'src\Oikonomia\obj\Release\VersionInfo.g.cs')
    $mapOk = ($mapCode -eq 2)
    $mapTag = if ($mapOk) { 'OK' } else { 'BAD' }
    Write-Host ('[' + $mapTag + '] chain-gate-env-maps-to-2 expect=2 got=' + $mapCode + ' (non-PE artifact ⇒ gate 3 ⇒ chain 2)')
    if (-not $mapOk) { Write-Host '[仪器坏] 3→2 映射失效 ⇒ exit 2'; exit 2 }
} else {
    Write-Host '[仪器坏] 对照组所需的非 PE 文件不存在 ⇒ exit 2'; exit 2
}


$dotnet = $env:SUZERAIN_DOTNET
if (-not $dotnet -or -not (Test-Path $dotnet)) { $dotnet = 'dotnet' }
$env:DOTNET_ROOT = Split-Path $dotnet -Parent
if ($env:DOTNET_ROOT -eq '.') { $env:DOTNET_ROOT = Join-Path $env:USERPROFILE '.dotnet' }

function Step($m) { if (-not $Quiet) { Write-Host ("== " + $m) } }
function Info($m) { if (-not $Quiet) { Write-Host ("  " + $m) } }




$encChk = Join-Path $PSScriptRoot 'check-ps1-encoding.ps1'
if (-not (Test-Path $encChk)) { Write-Host '[仪器坏] 找不到 check-ps1-encoding.ps1 ⇒ exit 2'; exit 2 }
& powershell -ExecutionPolicy Bypass -File $encChk -Quiet
if ($LASTEXITCODE -ne 0) {
    Write-Host ''
    Write-Host '[仪器坏] PowerShell 脚本编码/语法不合格（详情见上）⇒ exit 2'
    Write-Host '         修法：把该文件另存为 UTF-8 with BOM'
    exit 2
}


$suites = @(
    @{ Name = 'DecreeLimitTest';    Desc = '总统令动态上限纯计算核心 + 自建总统令独立名额（2.17.63）' },
    @{ Name = 'EdgeSnapshotCompat'; Desc = '一次性边沿快照兼容分支' },
    @{ Name = 'InGameDetailFormatTest'; Desc = '游戏内预算加减明细格式化内核' },
    @{ Name = 'SettlePreviewTest';     Desc = '「下一回合预算变化」只读预演内核' },
    @{ Name = 'MemberWriteTest';       Desc = '属性/字段双探写入内核' },
    @{ Name = 'InteropContractTest';   Desc = 'task-19 原生成字段 vs interop 代理属性' },
    @{ Name = 'CompanyNodeMapTest';    Desc = '第一巨构 10 个选公司屏 → 项目映射' },
    @{ Name = 'T3CompanyPriorityTest'; Desc = 'T3 Gus/Tusk 差分优先级与场景白名单' },
    @{ Name = 'BudgetQuoteTest';      Desc = '2.11 预算引文 4×4 比例轴/选条/排版' },
    @{ Name = 'BridgeOutcomeTest';    Desc = '桥接 outcome 渲染兜底（applied/read_failed/未知/null）' },
    @{ Name = 'DialogueInjectTest';   Desc = 'C2SelectCore：前缀/作用域/夹紧/选择四态/确认文案/取消规则（2.17.60 起）' },
    @{ Name = 'ProbeCriteriaTest';    Desc = '诊断判据纯函数：武装四态(是/否/已完成/读不到)/名单可用性/噪音抑制/公告打印时机' },
    @{ Name = 'ItemsMergeTest';         Desc = '载荷合并纯核：items 追加/原文逐字保留/双层方括号拒绝' },
    @{ Name = 'QuoteRotationTest';      Desc = '引文轮转纯核：周期序号/该不该换/该不该重启/跨 stat 归属' },
    @{ Name = 'VeinsInjectWiringTest';  Desc = '注入接线：Postfix GetJson 的合并/幂等/回读/marker 取法' },
    @{ Name = 'DecisionDataPayloadTest';  Desc = '决策/条件指令/政策三根的载荷形态：元素数组被接受 / 空载荷 / marker 正负对照' },
    @{ Name = 'LuaExprTest';         Desc = '简单比较表达式的离线解析与比较（X>=6 / X==true / X!=false / 非法式拒绝 / 三态渲染）' },
    @{ Name = 'T1Both4Test';         Desc = 'T1 双选 · 4.0.0 运行时序列装置（同一组断言：--mode ui/head 红、--mode engine 绿）' },
    @{ Name = 'OurBillsTest';        Desc = '运行期注入法案 · 载荷内核（BillData 10 键形状/转义往返/使能判据真值表/现役表对照）' },
    @{ Name = 'VoteSliceTest';       Desc = '议会派系加权投票 · 最小切片（10 张卡 = 6 代表 + 4 法官 / 默认副标题 / 按法令生成的条件 / costText 一行已删 / 探针 / 法院裁定常量；带 legacy 参数 = 2.17.12 红臂）' },
    @{ Name = 'VotePanelTest';       Desc = '独立表决面板 · 决策面（镜像列 4 法官卡 / 镜像锚点照 agent-15 §3.2 / 合计行三态 / costText 幂等拼接 / 贿赂三档 / OI_CourtYes 名闸；★2.17.64 紧凑简报卡+档案行 BA 段，带 --pre-compact = 2.17.63 红臂；带 legacy 参数 = 2.17.13 红臂）' },
    @{ Name = 'VoteCourtTest';       Desc = '最高法院计票（4 仓态度 → 合宪票）：两张基础值表 + 票数换算表 + 人类四条 sanity（7/2/4/1）+ 贿赂封顶 {2,0,1,1} + 序列级（T1→紧急开→关→贿赂2→未知→写失败）+ 门禁联动；带 before 参数 = 2.17.41 无计票器红臂' },
    @{ Name = 'LoaderCompatTest';    Desc = 'PatchBus.LoaderCompat：KitLoader×BepInEx 共存探测（mode 解析 / sha 白名单 / 墙 A 字节 / 9 状态机 / Report 不写盘 / 不认的拒打 / 白名单命中真打+备份+幂等 / [bus][compat] 日志行）' },
    @{ Name = 'VoteArtCacheTest';    Desc = '★ 2026-12-20：表决面板贴图缓存 · 换场景自愈（缓存命中但 Unity 对象已销毁 ⇒ 丢弃重建 / 环境变了 ⇒ 整表作废 + 放行 _missing / DontDestroyOnLoad 接线闸；带 before 参数 = 2.17.52 红臂）' },
    @{ Name = 'C2ConfirmChargeSequenceTest'; Desc = '★ 2026-12-25：C2 多选「点击序列 → 确认以上」序列级装置（已选 vs 代价账本 / 否决型互斥 / 回滚 + 只清旗标 / CanConfirm 对账闸；带 before 参数 = 2.17.58 判定核红臂）' },
    @{ Name = 'RegionEDTest';       Desc = '★ 2026-12-27：伦姆兰/多姆 ED（联动功能）—— 16 变量名/6 条状态文案/7 条条件指令与 AGARD 底稿逐字对账 · 联动闸门（Enabled∧AGARD在场）与让位闸门的顺序 · 序列级：真 4.0.0 表 530→536 / 491→500；带 -p:Baseline=true / -p:NaiveGate=true 红臂' }
    @{ Name = 'TaxBillsMoveTest'; Desc = '★ 2026-12-25：税收法案搬进总统令（OnDecreeEnact 与游戏中文表 SignVariables 逐字节 diff / 标题·描述对账 / 「签了 Our08 → 原版 Turn08_Bill_TobaccoTax 不再弹」序列级判据；带 before 参数 = 2.17.61 红臂）' }
    
    @{ Name = 'L10nTest'; Desc = '★ 2026-12-31 去掉 auto：默认 zh · cfg 显式 zh/en（大小写/空白）· auto/空/乱写⇒zh（source=fallback）· 不再读游戏 CurrentLanguage（Resolve 无读口参数 · 无 PickAutoLanguage · 无 L10nGame 类型）· T(zh,en) 空英文回退 · 诊断行逐字 · Probe 快照 · 热切换'  },
    @{ Name = 'CompanyPerProjectTest'; Desc = '★ 2026-12-31 · bug⑤「按项目回答公司旗」的纯判定核（CompanyPerProjectPolicy：接管/放行七支 + 答案；带 -p:Before=true 红臂 = 默认值改回 false）' }
    @{ Name = 'CompanyFix400Test'; Desc = '★ 2026-12-31 · bug⑤ 在 4.0.0 的读口 + 归属（CompanyFix400Core：双线闸 / 节点→簇 / 公司旗上升沿；带 -p:Before=true 红臂 = 读口没挂）' }
    
    @{ Name = 'VoteL10nTest'; Desc = '★ 2026-12-31 W4：表决面板英文化（zh 逐条 == 原中文字面量 · en 逐条 == 英文 · 全字符在原版 Lora SDF 覆盖集 · 9 档名两两不等 · 11 格名形状 · 33 条主文案 ≤6 全角宽 · 封条字估宽 ≤ 牌宽 · 20 个 Vote* SelfCheck 两语 0 条 · zh→en→zh 往返）' }
    @{ Name = 'ExtraTurnTest'; Desc = '★ 2027-01-02：延长一回合 · 拆回合纯核（Turn_Endings_* 找结局 turn / 演说 turn / Decide 0|1|−1 / SpeechTurnNoAfterSplit）' }
    @{ Name = 'EndingTitleTest'; Desc = '★ 2027-01-02：结局称号 L2 纯核（P0..P6 first-match / P0 的 budget>-10 原始谓词 / 边界 9↔10 · −9↔−10 · budget 0 / trade≥10）' }
    @{ Name = 'CorruptionTest'; Desc = '★ 2027-01-02：腐败三轨六档纯核（ApplyLocks 真值表 6 行 / 三轨计分与封顶 / 丑闻三桶 / 阶梯 / 可达性 6 票）' }
)

$results = @()
foreach ($s in $suites) {
    $csproj = Join-Path $testsDir (Join-Path $s.Name ($s.Name + '.csproj'))
    Step ("运行 " + $s.Name + "（" + $s.Desc + "）")
    if (-not (Test-Path $csproj)) {
        $results += [pscustomobject]@{ Name = $s.Name; Pass = $false; Note = "找不到工程 $csproj" }
        continue
    }

    $out = @(& $dotnet run --project $csproj -c Release -v quiet --nologo 2>&1)
    $code = $LASTEXITCODE

    if (-not $Quiet) { $out | ForEach-Object { Write-Host ("  | " + $_) } }

    
    $verdictLine = @($out | Where-Object { "$_" -match '结果' }) | Select-Object -Last 1
    $verdictText = if ($verdictLine) { "$verdictLine" } else { "" }

    
    
    
    
    
    $okByVerdict = $true
    if ($verdictText -match 'FAIL\s*=\s*([0-9]+)') { $okByVerdict = ([int]$Matches[1] -eq 0) }
    elseif ($verdictText -match '([0-9]+)\s*/\s*([0-9]+)') { $okByVerdict = ([int]$Matches[1] -eq [int]$Matches[2]) }
    $pass = ($code -eq 0) -and $okByVerdict

    $note = if ($verdictLine) {
        ("结果：" + ($verdictText -replace '^.*?结果[:：]', '' -replace '\s*[═=]+\s*$', '').Trim())
    } else { "exit=$code" }
    $results += [pscustomobject]@{
        Name = $s.Name
        Pass = $pass
        Note = $note
    }
}


Write-Host ""
Write-Host "═══ Oikonomia 测试汇总 ═══"
$bad = 0
foreach ($r in $results) {
    $mark = if ($r.Pass) { '  PASS  ' } else { '  FAIL  ' }
    if (-not $r.Pass) { $bad++ }
    Write-Host ($mark + $r.Name.PadRight(22) + $r.Note)
}

if ($bad -eq 0) {
    Write-Host ""
    Write-Host ("[测试通过] " + $results.Count + "/" + $results.Count + " 个套件全部通过")
    exit 0
} else {
    Write-Host ""
    Write-Host ("[测试失败] " + $bad + "/" + $results.Count + " 个套件未通过 —— 中止后续流程") -ForegroundColor Red
    exit 1
}
