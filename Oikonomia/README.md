# 安济艺术 Oikonomia · 索德兰治国规则扩展

> Suzerain **本体（索德兰）** 的 gameplay 规则模组，当前含两套机制：
>
> 1. **总统令上限：按行政能力动态计算** —— 原版一局只能签 **3** 个；本模组改成按政府行政能力算
>    （基数 4，部门预算/经济/宪法/紧急加分，危机/腐败/抗议/起义减分，**下限 2、上限不限**）；
>    关掉 `[Decrees] DynamicLimit` 才回退到固定 `[General] MaxDecrees`（默认 **500**，2.4.0 之前的旧行为）；
> 2. **经济结算四机制** —— 每回合结束按经济状态与词条自动调整政府预算（详见第一节）。
>
> 全部改动经**官方变量系统**读写，卸载即还原原版行为。

---

## 一、功能总览

### 1.1 总统令上限（行政能力动态计算）

| 功能 | 说明 |
|---|---|
| 解除固定名额 | 原版「最多 3 个」限制解除；默认改按**行政能力**动态计算（规则见文末专章），**下限 2、上限不限** |
| 固定上限（回退） | 关掉 `[Decrees] DynamicLimit` 即回退到 `[General] MaxDecrees`（默认 500）——2.4.0 之前的旧行为 |
| 同时覆盖法案面板 | 同为 `OneTimeDecreesPanel` 的「法案」（`Panel_ParliamentActs`）一并生效，可用配置排除 |
| 隐藏页码点位 | 原版底部点位数量 = 上限（视觉噪音大），模组将其隐藏（可配置恢复） |
| 隐藏副标题 | 面板副标题写死"您最多可以选择 3 个法令来制定"，与模组行为不符，默认隐藏（**不修改本地化文案**） |
| 配置热重载 | 改配置文件后 1 秒内生效，**无需重启游戏** |
| 零存档结构写入 | 只改运行时内存中的实体数据；卸载后行为完全还原原版 |

### 1.2 经济结算四机制（2.0.0 新增）

每条机制独立开关，每回合结束（`GameFlowManager.EndTurn`）结算一次：

| 机制 | 节奏 | 规则 | 数据来源 |
|---|---|---|---|
| **ED 机制（主）** | 每回合 | 经济显示 **危险 −2** ／ **不稳定 −1** ／ **稳定 0** ／ **增长 +1** | `BaseGame.Economy_Indicator` |
| **地区三档词条** | 档位变化时 | 贝吉亚/格鲁尼/洛伦/阿格兰：每升/降 **一档 ±1**（跨两档 = ±2） | 12 个互斥布尔（每地区 3 档） |
| **旅游业三档** | 每回合 | 蓬勃发展 **+1** ／ 平均水平 0 ／ 严重衰退 **−1** | `Economy_Tourism_*` |
| **税务组** | 混合 | 税务效率经济为真 → **每回合 +1**；避税由假变真 → **一次性 −1**；逃税**不产生减益** | `Situation_Economy_Tax*` |
| **增长组** | 一次性 | 8 个增长类词条由假变真各 **+1**（不重复触发） | `Situation_Economy_*`（就业/产量/投资等） |

**设计要点**

- **ED 为主、词条为辅**：ED 代表经济总量状态，词条补充 ED 覆盖不到的结构性因素；
- **每回合类 vs 边沿类**：ED 与税务效率按回合结算；地区升降、避税、增长组按"状态变化"结算（变化才触发，不重复）；
- **关闭语义**：`[Economy] Enabled = false` 时结算逻辑与快照仍运行，但**不写预算** —— 重新开启不会补发历史事件；
- **读档安全**：检测到读档/新战役后**重建基线**，本回合只结算每回合类机制，避免跨存档误判升降；
- **HUD 同步**：写入预算后主动刷新 `Sordland_HUDStat_GovernmentBudget`，游戏内数字即时更新。

---

## 二、安装 / 卸载

**前置**：游戏已装 BepInEx 6（IL2CPP）。

**安装（三选一）**

1. **双击 `install.bat`** —— 自动定位游戏目录（支持 **Steam / GOG / Epic / 绿色版 / 任意路径**）
2. **拖拽安装** —— 把游戏文件夹或 `Suzerain.exe` 拖到 `install.bat` 上
3. **手动** —— 把 `Oikonomia.dll` 放进 `<游戏目录>\BepInEx\plugins\`

> 安装器按**文件签名**识别游戏（`Suzerain.exe` + `Suzerain_Data\`，并校验 `GameAssembly.dll` / `UnityPlayer.dll` / `app.info` 的 Torpor 签名），不依赖文件夹名。
> 若从旧版 **Real President** 升级，安装器会**自动清除旧 `RealPresident.dll` 与旧配置**（GUID 已变更，避免新旧同时加载）。
> 自检：`powershell -File install.ps1 -SelfTest`（末行 `SELFTEST_OK`）；卸载：`install.ps1 -Uninstall`。

---

## 三、配置

首次启动游戏后生成：`<游戏目录>\BepInEx\config\com.dell.suzerain.oikonomia.cfg`（改后 1 秒内热重载）

```ini
[General]
Language = zh               # 界面语言：zh | en（默认 zh；旧值 auto 已移除，不再跟随游戏语言）
Enabled = true              # 总统令相关功能总开关
MaxDecrees = 500            # 固定上限**回退值**：仅 [Decrees] DynamicLimit=false 时生效（建议 ≤2000）
AffectedPanels = *          # 作用面板白名单，* = 全部
VerboseLog = false

[UI]
HidePageCounter = true      # 隐藏页码点位（数量 = 上限）
HideSubtitle = true         # 隐藏"最多 3 个"副标题（不改本地化文案）

[Decrees]
DynamicLimit = true         # 按行政能力动态计算（默认开）；false → 回退到 [General] MaxDecrees
Base = 4                    # 基数（原版 3）
MinistryBonus = 1           # 每增加一个部门预算：+N
MinistryFullSetBonus = 2    # 四个部门预算**全加**时，再额外 +N
EconomyBonus = 1            # T8 起经济为「增长」：+N
ConstitutionBonus = 1       # 宪法改革以门槛票数通过：+N
EmergencyBonus = 2          # 开启紧急状态：+N
CrisisPenalty = -2          # 触发任一危机：N
CorruptionPenalty = -1      # 存在「腐败」词条：N
UnrestPenalty = -1          # T8 起仍有「和平抗议」：N
RevoltPenalty = -2          # T8 起仍有「全国起义（武斗）」：N
Floor = 2                   # 下限
# 另有 [Decrees.Vars] 分区：可改每一项判据的**变量名**（防猜错变量导致功能静默失效）

[Economy]
Enabled = true              # 经济结算总开关（false = 完全等同原版）
VerboseLog = false          # 结算明细日志

[Economy.ED]
Enabled = true
DangerDelta = -2            # 危险
UnstableDelta = -1          # 不稳定
StableDelta = 0             # 稳定
GrowingDelta = 1            # 增长
VeryGoodDelta = 1           # 极快增长（本体不出现，DLC 用）

[Economy.Regions]
Enabled = true
StepDelta = 1               # 每升降一档的预算变化（按档数计）

[Economy.Trade]
Enabled = true
IncreasedDelta = 2          # 贸易量增加（每回合）
RecoveredDelta = 1          # 恢复的贸易量
DecreasedDelta = 0          # 贸易量减少

[Economy.TradeDeals]
Enabled = true
BonusPerDeal = 1            # 每签订一份贸易协议（一次性）

[Economy.Tourism]
Enabled = true
GoodDelta = 1               # 蓬勃发展（每回合）
AverageDelta = 0            # 平均水平
BadDelta = -1               # 严重衰退

[Economy.Tax]
Enabled = true
EfficientDelta = 1          # 税务效率经济为真 → 每回合
AvoidanceDelta = -1         # 避税由假变真 → 一次性

[Economy.Growth]
Enabled = true
BonusPerTerm = 1            # 每个增长词条由假变真 → 一次性
```

---

## 四、技术原理

- **不写存档结构**：全部经官方变量运行时 `ArticyLuaHelper.IsTrue(条件)` 读、`RunInstant(指令)` 写（如 `BaseGame.GovernmentBudget += 1;`），属正常游戏数据；
- **结算挂钩**：`Evaluate(GameFlowAction.TurnEnd)` 标记新回合 → 经济指示器重算后结算（首选）；`PersistenceManager.TurnSave` 前缀兜底，保证写入被本次存档序列化；
- **快照**：地区档位 / 避税 / 增长词条状态存于 `%LOCALAPPDATA%\Oikonomia\terms-snapshot.json`（**不放存档目录**，避开 Steam 云同步），跨会话保持；
- **优雅降级**：所有补丁按类型/方法名查找，缺失只停用对应功能并写日志，绝不影响游戏本体。

---

## 五、兼容性

| 维度 | 说明 |
|---|---|
| 存档 | 兼容；改变的是正常游戏变量，卸载后不再结算（已发生的变化保留） |
| 游戏版本 | 面向 Suzerain 3.1.0.1.175（本体 StoryPack_Main） |
| 其他模组 | 与 Horrifying Bombardment 等共存（各自独立 Harmony 实例） |
| 性能 | ED 机制开销可忽略；打开法令面板时按**当前上限**建页码点位（点位默认被隐藏）。动态模式下上限是个位数级别，几乎无开销；只有把 `DynamicLimit` 关掉、`MaxDecrees` 调到几百时点位创建才明显（建议 ≤2000） |

---

## 六、排错

| 现象 | 处理 |
|---|---|
| 装完没反应 | 确认 BepInEx 已装且日志出现 `Loading [Oikonomia …]`；插件目录含 `Oikonomia.dll` |
| 日志 `[OI][economy] 挂载…缺失 N 个` | 游戏版本更新导致方法名变化，对应机制自动停用（其余功能正常） |
| 预算没变化 | 查看 cfg `[Economy] Enabled`；日志应出现 `结算 turn=N … 合计=…`；`Enabled=false` 时显示"总开关关闭，跳过写入" |
| 经济面板数字未更新 | 2.0.0 已主动刷新 HUD；若仍异常请看日志中 `HUD 已刷新为 N` 一行 |
| 想完全停用经济机制 | `[Economy] Enabled = false`（热重载即时生效） |

---

## 七、修改器联动（可选）

配合「Suzerain 修改器」（**v1.6.0+**）：模组写 `%LOCALAPPDATA%\Oikonomia\Oikonomia.state.json`，修改器写 `Oikonomia.override.json`（每秒轮询）。
修改器导航树出现「**安济艺术 (Oikonomia)**」分组，内含：

- **总统令**：启用开关、上限、两个 UI 隐藏勾选；
- **经济结算（协议 v2）**：总开关、ED 五档预算变化、地区步长、税务效率/避税、增长组加成，
  以及只读的运行态（当前经济状态、四地区档位、税务/增长真值、**最近结算明细**、当前预算）。

命令行等价物：`tools\oi-switch.ps1`。

命令行等价物：`tools\oi-switch.ps1`。

---

## 八、目录结构

```
Oikonomia\
├─ src\Oikonomia\            模组源码（Plugin / OIConfig / EconomyConfig / DecreePatches / EconomyPatches / Bridge / Reflect）
├─ src\OI.Probe\             开发期探针（P0.2 验证用，不随发布包分发）
├─ tools\
│  ├─ installer-src\         安装器（install.ps1 + install.bat）
│  ├─ pack-release.ps1       发布打包（PluginOnly / Full / Both）
│  └─ oi-switch.ps1          命令行开关（写文件桥 override）
├─ docs\
│  ├─ p0.2-probe-report.md       P0.2 探针实测报告（时序链 / 读写通道）
│  ├─ p2-acceptance-report.md    P2 验收报告（11/11 通过）
│  └─ …                          开发过程记录（部署日志 / 探针原始日志）
└─ dist\                     发布产物
```

---

## 九、实测记录

| 报告 | 内容 |
|---|---|
| `docs/p0.2-probe-report.md` | 回合边界时序（`EndTurn` → `Evaluate(TurnEnd)` → 指示器重算 → `TurnSave`）、`ArticyLuaHelper` 读写通道、地区档位滞后规律 |
| `docs/p2-acceptance-report.md` | 四机制 11 项验收（含开关对照、存档交叉验证、HUD 刷新） |
---

## 总统令上限：行政能力动态计算（2.4.0 起）

自 2.4.0 起，默认不再"解除上限"，改为按**政府行政能力**动态计算（**面板打开时算一次并缓存**，
面板打开期间保持不变——原生会按该数值建页码点位并在签署后按它遍历，中途变动会越界）：

```
上限 = 基数 4
     + 每增加一个部门的预算 ×1        （四个部门 → +4）
     + 四个部门预算**全加**时再额外   （+2 ⇒ 满编合计 +6）
     + T8 起经济状态为「增长」        （+1）
     + 宪法改革以 225 票通过议会      （+1）
     + 开启紧急状态                   （+2）
     − 触发任一危机                   （−2）
     − 存在「腐败」词条               （−1）   ← 2.5.0 新增
     − T8 起仍有「和平抗议」          （−1）
     − T8 起仍有「全国起义（武斗）」  （−2）
     下限 2，上限不限
```

> **`MaxDecrees = 500` 是什么**：那是 2.4.0 之前"固定上限"的遗留值，现在**只在 `DynamicLimit = false` 时作为回退**生效；
> 默认动态模式下它不参与计算（旧文档把它写成"默认上限"，已更正）。

- 全部参数（含**每一项的变量名**）都在 cfg 的 `[Decrees]` / `[Decrees.Vars]` 分区，可热改；
- 关闭动态模式：`[Decrees] DynamicLimit = false` → 回到固定的 `[General] MaxDecrees`；
- 计算明细会写入 BepInEx 日志（`[OI][limit] 总统令上限计算：基数 4 + 部门预算×4(+4) … = 10`）与状态文件 `decreeLimitDetail`。

**每回合经济效果新增**：
- 逃税（`TaxEvasion`）→ **每回合 −1**（`[Economy.Tax] EvasionDelta`）
- 免费处方药（`Welfare_FreeMedicine`）→ **每回合 −1**（`[Economy.PerTurn] FixedCosts`，格式 `变量名=增量`，可配多项）

---

## 十、整合包版本 ⇄ 插件版本（★ 定案 2026-10-04 ✓）

★ **规则** ✓：★ **整合包 `1.0.N` = 插件 `2.10.(N−1)`** ✓ —— ★ **只按「实际发布过的版本数」递增** ✗
（★ **跳号不计入** ✓）。

| 整合包 | 插件 | 备注 |
|---|---|---|
| **1.0.0** | **2.9.12** | ★ 起点（用户定案 ✓） |
| 1.0.1 | 2.10.0 | ★ 2.9.12 之后第 1 个 ✓ |
| … | … | ★ 逐个 +1 ✓ |
| **1.0.54** | **2.10.55** | ★ **当前** ✓ |

★★ **依据（★ 可用下面的命令从本仓 git 历史复核 ✓）**：★ 2.9.12 之后**实际发布过 54 个**版本 ✓
（★ `2.10.0` → `2.10.55` ＝ 56 个号 ✗ － ★ 跳号 **2.10.17** ✓ 与 **2.10.19** ✓ ⇒ **54** ✓✓）。

★★ **起点清单（★ 从今往后 ✓）**：★ **每发布一版 ⇒ 整合包号 +1** ✓
- ★ 下一版（插件 `2.10.56`）⇒ ★ **整合包 `1.0.55`** ✓
- ★ 将来进 `2.11.x`（或任何插件号）⇒ ★ **继续 +1** ✓ —— ★ **整合包号与插件号「解耦」✓**，
  ★ 只按「发布次数」递增 ✓。

★ **复核命令（★ 只读 ✓）**：

```powershell
git log --pretty=%s | Select-String -Pattern '\b(2\.9\.12|2\.10\.\d+)\b' -AllMatches |
  ForEach-Object { $_.Matches | ForEach-Object { $_.Value } } | Sort-Object -Unique
```


---

## 许可证 / License

本项目（Oikonomia，含源代码、翻译文本与随包文档）以 **GNU General Public License v3.0** 授权 ——
见仓库根目录的 [`LICENSE`](../LICENSE)。你可以自由使用、修改、再分发（包括翻译成其它语言并发布翻译版），
条件是遵守 GPLv3：保留许可证与版权声明、提供对应源码、说明改动、不得附加额外限制。

随包发布的第三方件**各自保留原许可**（例如 BepInEx 6 = LGPL-2.1；Il2CppInterop = LGPL-3.0-only）。
*game text/story data 的版权归原游戏公司（Torpor Games）所有，不在本许可证范围内。*
