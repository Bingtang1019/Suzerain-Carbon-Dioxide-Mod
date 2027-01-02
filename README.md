# Suzerain: Carbon-Dioxide-Mod

A **source** snapshot of two Suzerain projects (no build outputs, no prebuilt binaries):

- **Oikonomia** — an in-game BepInEx gameplay mod (economy rules + decree changes)
- **Suzerain-JSON Injector** — an external save editor / trainer GUI and CLI

This is a reference snapshot, not the upstream development
repository. Source comments were stripped and the original docs were not
copied. This README is the repository guide.

Snapshot version: **2.18.1-CommunityTechnologyPreview.1** — **2027-01-02**

---

## English

## What these projects actually do

### Oikonomia — in-game gameplay mod

Oikonomia is a **BepInEx 6 (IL2CPP) plugin** for Suzerain. It changes rules
through the game's own variable system; it does not replace game files.
Nothing is written into a save file — uninstalling the plugin restores
vanilla behaviour.

#### 1. Dynamic presidential decree limit (administrative capacity)

Vanilla limits a run to **3 decrees**. Since 2.4.0 Oikonomia no longer just
raises that number to a fixed value: the limit is calculated from the
government's administrative capacity when the panel opens, then cached for
that panel session.

```text
limit = base 4
      + 1 per ministry with an increased budget          (up to +4)
      + 2 when all four ministries are funded            (+2)
      + 1 when the economy is Growing (from turn 8)
      + 1 when the constitution reform passed with 225 votes
      + 2 during a state of emergency
      - 2 when any major crisis is active
      - 1 while the Corruption situation is active
      - 1 while nationwide peaceful protests are active  (from turn 8)
      - 2 while the nationwide armed revolt is active    (from turn 8)
      floor 2, no upper limit
```

The exact formula, thresholds and even the Lua variable names are configurable
under `[Decrees]` / `[Decrees.Vars]`. Set `[Decrees] DynamicLimit = false` to
fall back to the fixed `[General] MaxDecrees` value (default 500).

It also applies to the parliamentary acts panel, with an optional exclusion
list, and hides the now-meaningless page dots and the hard-coded “you may
choose 3” subtitle. Config changes hot-reload in about one second.

#### 2. Adds end-of-turn economy settlements

Every turn, Oikonomia adjusts the government budget from the current economy
state and situation tags:

| Mechanism | Effect |
|---|---|
| Economy indicator (ED) | Dangerous **−2**, Unstable **−1**, Stable **0**, Growing **+1** |
| Regional situation tiers | Each region tier up/down gives **±1** (two tiers = ±2) |
| Tourism | Booming **+1**, Average **0**, Severe recession **−1** |
| Tax | Tax efficiency **+1 per turn**; tax avoidance turning on gives a one-time **−1**; tax evasion has no penalty |
| Growth situations | Each growth-related situation turning on gives **+1 once** |

It refreshes the budget HUD after writing, and rebuilds its baseline after
loading a save/new campaign so tier changes are not double-counted.

A trigger flag does not pay out the moment it turns true. Every rule settles at
the **end-of-turn settlement that closes the turn in which its flag turned
true** (the one that advances the turn), so a mid-turn change is banked by that
turn's settlement instead of being pushed one settlement further out. A trigger
flag written as a bare variable name is read straight from the live variable
table first and falls back to the string evaluator only if that is empty; the
settlement logs one diagnostic line per turn naming which rules matched, so a
gap between the previewed detail and what actually landed can be traced.

Loading a save also resets the turn-number high-water mark, so an older save is
no longer settled on its own before the turn actually advances.

#### 3. Personal wealth

A per-turn wealth ledger, four-tier wealth quotes shown in the stat tooltip
(the same 4×4 tier matrix as the budget quotes below), and an oligarch-scandal
penalty rule that raises scandal severity while no exemption applies.

#### 4. Own decrees, own panel

Beyond lifting the vanilla limit, Oikonomia ships **its own decree list**:
64 slots (the first 13 are real decrees, the rest are placeholders that are
revealed in tiers so the panel is not flooded on turn 1), a self-built decree
panel, its own independent quota, injected situation entries, opening
situations, and three vanilla tax bills moved into the modded list.

#### 5. Budget quotes and the detail tooltip

The government-budget tooltip gets a bottom quote line: a **4×4 tier matrix ×
48 quotes**, plus special-event pools (nuclear war, Rumburg, Black Tuesday,
global trade war), with a few typewriter-style animations and its own switch.
Hovering the budget HUD also appends a “why the budget moved this turn”
breakdown — append-only, never overwriting the vanilla text.

The tooltip's width lock only trusts a cached HUD statistics instance while it
is still alive — a destroyed Unity object counts as gone, not just a null
reference — so the quote cannot be drawn wider than its configured limit after
the HUD has been rebuilt.

#### 6. Vote panel

A complete parliamentary vote panel: 250 assembly seats across 11 faction
blocks (pass threshold 126) and an 11-seat court (threshold 6), per-decree
pass/court gates, seeding, three-tier bribery (1 / 2 / 4 wealth buys +1 / +2 /
+4 attitude — charged against your current personal wealth, silently skipped
when you cannot afford it), a self-drawn full UI with faction art, court
portraits taken from the game's own assets at runtime, hover states and 33
tier-specific strings.

The court reads three vanilla "support" flags as well: each one that is
true lifts that seat's attitude to a floor of **1**, and when
`ChiefJustice_OrsoHawker` is false (Hawker has been replaced) seat 0 gains
another **+1**. All four flags are logged per seat, unreadable ones marked
as such instead of silently treated as false.

#### 7. Megaprojects, investments and multi-select decisions

- **Turn 1 dual project** — a third option that funds **both** the H-3 highway
  and the L-1 railway, with its own dialogue chain so both branches really run
  (both build flags, both journal entries, then back into the vanilla
  conversation).
- **First megaproject / second megaproject** — completion rewards, contractor
  mapping and a self-healing multi-select core.
- **Second-megaproject sync completion** — `[Mega2] SyncBuilt` (default
  **true**): once one building of the second megaproject batch is built in
  this run, the rest of that batch is closed out immediately instead of each
  one waiting for its own completion. Set `SyncBuilt = false` to go back to
  the one-by-one behaviour.
- **Contractor attribution** — which company won the H-3 highway and which won
  the L-1 railway is written into the save itself as six boolean variables
  (declared to the game before they are set). Loading a mid-run save — or
  starting the game again — therefore still knows the attribution, instead of
  requiring a replay of the Turn 1 dual choice.
- **C2 multi-select** — the Turn 6 megaproject, Turn 4 regional investment,
  Turn 4 Gruni rural and Turn 8 industrial expansion decisions can pick more
  than one option. Option labels go through the game's own `Localize` before
  they are drawn, so a translated option string is not overwritten with its
  English source text.
- **Pillar investment** — mirrored regional investment decisions and policy
  entries for the three economic pillars.
- **Paged decision injection** — two injected tables, carousel artwork and
  marker detection.

#### 8. Runtime content injection

New situations, six extra newspapers (with their own sort index), encyclopedia
(codex) entries with artwork, bills and dialogue are injected at runtime
through the game's data layer — no bundle is edited.

#### 9. English localization

Oikonomia is bilingual. Pick the language in the config file:

```ini
[General]
Language = zh        # zh | en — default zh
```

- `L10n.T(zh, en)` is the single lookup point (467 call sites in 41 files);
  when the language is `zh` it returns the Chinese text unchanged, so the
  default output is byte-for-byte what it always was.
- The plugin **does not follow the game's own language setting** — `Language`
  is an explicit choice, and anything it does not recognise falls back to `zh`.
- English players get an **English default bundle** whose shipped config file
  already contains `Language = en`.
- Coverage: 316 modded-line entries plus policies, bills, logs, tax rates,
  quotes, the vote panel and the C2 / detail-tooltip / panel-limit strings.
  Anything without a translation silently falls back to Chinese.
- The modded C2 option buttons take their text through the game's own
  `Localize` call as well (see §7), which is what keeps a translated option
  string on screen.

#### 10. One extra turn

`[ExtraTurn] Enabled = true` (the default) splits the ending over **two turns**
at runtime. The ending turn keeps its first step — the ending dialogue — and
the `Turn_Endings_A_ElectionSpeech` step is cloned into a new turn inserted
right after it (cloned first, then dropped from the original). The ending
turn therefore stays on turn **11** while the election speech moves to turn
**12**, and `Turns` grows from 11 entries to 12. The split is re-applied after
every save load and scene change and is idempotent — the speech turn is always
the ending turn plus one. Being an extra turn it is also an extra end-of-turn
settlement. Set `Enabled = false` to leave the game flow untouched.

#### 11. Ending title

Vanilla picks the `<TITLE>` of the ending screen's *"History will remember
you as …"* line from the political compass alone (16 texts). On top of that,
`[EndingTitle] Enabled = true` (the default) swaps in a title decided by your
economic record, first match wins: all-round record (`Dispensator
Oeconomiae`) → the Sordish Miracle situation → all six megaprojects built →
economy indicator ≥ 2 → at least 10 of the 14 trade agreements → budget ≤
−10 → budget ≥ 0 with indicator ≥ 1. When no rule matches, or the variables
cannot be read, **not a single byte is touched** and the 16 vanilla titles
stay as they were.

#### 12. Corruption — three tracks, six tiers

`[Corruption] Enabled = true` (the default) replaces the three placeholder
situations with **18 tier situations** — three tracks (administrative
corruption, political donations, anti-corruption capacity) × six tiers —
recomputed from the vanilla variables on every turn and on every save load
rather than accumulated. Each track has a raw tier plus an effective tier:
the Secret State Police and an emergency decree clamp them, the
Anti-Corruption Police lifts the clamp, and all three tracks plus the 18
tier booleans are written out for the situations to read.

### Suzerain-JSON Injector — external save editor

This is **not an in-game mod**. It is a Windows GUI/CLI trainer that edits a
Suzerain save file and writes it back, with automatic `.bak` backups.

Main capabilities:

- Base-game resources, political spectrum, turn/vote values and custom variables;
- 370 diplomacy variables (relations, trade, alliances, sanctions, war);
- 559 character relationship/opinion values;
- Event-chain flags and presidential-decree conditions;
- Rizia DLC resources (Authority / Budget / Energy), HUD caps and 110+ modifiers;
- Browse all variables and entity fields present in the selected save;
- Search, favorites, edit history and automatic Active-save synchronization;
- A JSON bridge to the in-game mod plugins, including a live named-pipe channel.

Typical flow (once you have built the executable yourself): run `SuzerainGUI.exe`
→ choose save → edit values → **Save changes** (automatic `.bak`) → reload the
save in game.

## Repository contents

```text
.
├─ README.md
├─ Oikonomia/
│  ├─ src/
│  │  ├─ Oikonomia/          main BepInEx plugin (Oikonomia.dll)
│  │  ├─ OI.Probe/           runtime probe / diagnostics plugin
│  │  ├─ OI.Probe.Tests/     tests for the probe plugin
│  │  └─ Oi.Verify/          verification helper plugin
│  ├─ tests/                 41 standalone test projects
│  ├─ tools/                 build, deploy, packaging and checking scripts
│  ├─ .gitignore
│  └─ .gitattributes
├─ Suzerain-JSON-Injector/
│  ├─ src/                   GUI, core logic and bridge integrations
│  ├─ tools/                 JS/PowerShell self-check and contract tools
│  ├─ .gitignore
│  └─ .gitattributes
└─ _shared/
   └─ Suzerain.PatchBus/     shared Harmony patch bus (Oikonomia + OI.Probe):
                             PatchBus, ClrjitGuard and LoaderCompat sources,
                             plus its project file and gate script
```

## How to use

### Oikonomia

1. Install BepInEx 6 (IL2CPP) for Suzerain.
2. Copy `Oikonomia.dll` to `<game>\BepInEx\plugins\`.
3. Launch the game once; edit
   `<game>\BepInEx\config\com.dell.suzerain.oikonomia.cfg`.
4. Key defaults:

```ini
[General]
Enabled = true
Language = zh             # zh | en (no auto; default zh)
MaxDecrees = 500          # fallback, used when DynamicLimit = false

[Decrees]
DynamicLimit = true       # administrative capacity
Base = 4
Floor = 2

[Economy]
Enabled = true
InGameDetail = true

[T1]
Enabled = true            # Turn 1 "build both projects"

[ExtraTurn]
Enabled = true            # split the election speech into a new turn (11 -> 12)

[EndingTitle]
Enabled = true            # ending title from the economic record

[Corruption]
Enabled = true            # three tracks x six tiers
```

The release bundles ship an `install.bat` / `install.ps1` pair (the
installer sources are in `Oikonomia/tools/installer-src/`). Installing into
the default Steam directory — `C:\Program Files (x86)\...` — needs
administrator rights: the installer first probes the target directory for
write access and, when it is not writable, re-launches itself elevated
through a UAC prompt. If it still reports **access denied**, right-click
`install.bat` and choose **Run as administrator**.

It also verifies the BepInEx payload it laid down: a half-finished install
— a missing `winhttp.dll`, `doorstop_config.ini` or `.doorstop_version`, a
missing `dotnet` folder or `BepInEx\unity-libs`, or a `BepInEx\core` that
does not hold all 37 files — is no longer taken for "already installed". It
is re-laid, and the log names the pieces that were missing. Pass
`-ForcePrereq` to force that step regardless.

The bundles also carry a log collector (in the bundle; the source is
`Oikonomia/tools/collect-report.ps1`). The `env.txt` it writes now records
the BepInEx start-up pieces as well — `winhttp.dll`, `doorstop_config.ini`,
`.doorstop_version`, the dotnet file count, the two BepInEx core assemblies,
and the size plus SHA-256 of the unity-libs zip — and it collects `Player.log`
from the game's `LocalLow` folder, so a single archive is enough to tell why
no log line showed up. The game folder is located in two steps
(`BepInEx\plugins`, then `Suzerain.exe`), an explicit `-GameDir` takes
precedence, and the archive is produced even when no BepInEx is installed
at all.

### JSON Injector

- **No executable is shipped in this snapshot.** The sources are here but the
  project file is not (see *Build Oikonomia* below) — you must supply your own
  project file to build `SuzerainGUI.exe` (GUI) or `SuzerainTrainer.exe` (CLI).
- Save location is normally:

```text
C:\Users\<user>\AppData\LocalLow\Torpor Games\Suzerain\
```

- The editor creates a `.bak` next to the save before writing.

### Build Oikonomia

```powershell
dotnet build Oikonomia/src/Oikonomia/Oikonomia.csproj -c Release
```

Default game path in the project file:

```text
D:\Program Files (x86)\Steam\steamapps\common\Suzerain
```

Override with:

```powershell
-p:GameDir="D:\path\to\Suzerain"
```

`Oikonomia.csproj` links a set of files that live one level above the project
tree and pulls in `Suzerain.PatchBus.csproj` by relative path. Those relative
paths assume the layout of the original development tree, so building straight
from this snapshot needs them satisfied first (put the shared sources next to
`Oikonomia/`, or adjust the `<Compile Include=…>` / `<ProjectReference …>`
paths). `_shared/Suzerain.PatchBus/Suzerain.PatchBus.csproj` itself builds
as-is.

The injector folder contains source only. Its original standalone project file
was not present in the source snapshot, so this repository cannot build or run
the injector as-is.

## Included / excluded

Included:

- source with comments stripped;
- the artwork the plugins embed as build inputs;
- this README.

Excluded:

- original `docs/` and documentation files;
- `bin/` and `obj/` build outputs, assemblies and debug symbols;
- NuGet restore caches;
- temporary `_out/`, `_staging/` folders;
- test run logs, screenshots and before/after dumps;
- game saves, credentials and personal data.

## Notes

- No build outputs are shipped. Build `Oikonomia` locally to get `Oikonomia.dll`;
  the injector cannot be built from this repository because its project file is
  not part of the snapshot.
- Some of the standalone test projects point at game tables that only exist on
  the original author's machine; the product code and the plugin build do not
  depend on them.
- This repository is a reference snapshot, not an official
  release channel.
- No game files are redistributed here.

## License

This project (**Oikonomia**, including its source code, its translations and
the documentation shipped with it) is licensed under the **GNU General
Public License v3.0** — see [`LICENSE`](LICENSE) at the repository root. You
may use, modify and redistribute it freely, including translating it and
publishing the translation. The conditions are the ones GPLv3 sets: keep the
licence and the copyright notices, provide the corresponding source, state
your changes, and do not add further restrictions.

Third-party components shipped alongside keep their own licences (BepInEx 6 =
LGPL-2.1; Il2CppInterop = LGPL-3.0-only). Game text and story data remain the
property of Torpor Games and are not covered by this licence.

---

## 中文

## 这两个项目实际是做什么的

### Oikonomia —— 游戏内玩法模组

Oikonomia 是 Suzerain 的 **BepInEx 6（IL2CPP）插件**，通过游戏自己的变量系统
改规则，不替换游戏文件，也不往存档里写东西 —— 卸载插件即还原原版行为。

#### 1. 动态总统令上限（行政能力）

原版一局最多签 **3** 个总统令。自 2.4.0 起，Oikonomia 开始按**政府行政能力**计算：

```text
上限 = 基数 4
     + 每增加一个部门的预算 ×1            （最多 +4）
     + 四个部门预算全部增加                （额外 +2）
     + T8 起经济状态为「增长」             （+1）
     + 宪法改革以 225 票通过议会           （+1）
     + 开启紧急状态                       （+2）
     − 触发任一重大危机                   （−2）
     − 存在「腐败」词条                   （−1）
     − T8 起仍有全国和平抗议              （−1）
     − T8 起仍有全国武装起义              （−2）
     下限 2，上限不限
```

公式、门槛和每一项的 Lua 变量名都在 cfg 的 `[Decrees]` / `[Decrees.Vars]`
里，可热改。把 `[Decrees] DynamicLimit = false` 才会退回固定的
`[General] MaxDecrees`（默认 500）。

它同样作用于法案面板，可配置排除；并隐藏原版底部“上限数量”的页码点位和
写死的“最多选择 3 个”副标题。改配置约 1 秒热重载。

#### 2. 每回合经济结算

每回合结束时，按当前经济状态和词条自动调整政府预算：

| 机制 | 效果 |
|---|---|
| 经济指标 ED | 危险 **−2**、不稳定 **−1**、稳定 **0**、增长 **+1** |
| 地区三档词条 | 每升/降一档 **±1**（跨两档 ±2） |
| 旅游业 | 蓬勃发展 **+1**、平均 **0**、严重衰退 **−1** |
| 税务 | 税务效率每回合 **+1**；避税由假变真一次性 **−1**；逃税不惩罚 |
| 增长类词条 | 每个增长词条由假变真各 **+1**，只触发一次 |

写入后会刷新预算 HUD；读档/新战役后会重建基线，避免跨存档误判升降。

触发旗由假变真时**不会立刻结算**。每条规则在**该旗变真的那个回合结束时的结算**
（也就是推进到下一回合的那一次）入账 —— 回合中途刚变真的变化由这一回合末的结算收走，
而不是再往后推一回合。以裸变量名给出的触发旗，先直接从活值表读取，读不到才回落到
字符串求值器；每回合的结算会打一行诊断，写明哪些规则命中，所以「预览明细 +3、实际只 +1」
这类差值可以直接从日志定位。

读取存档还会清掉回合号的高水位地板，所以读旧档不会再在回合真正推进之前就被结算。

#### 3. 个人财富

每回合增量账本、显示在数值提示里的四档财富判词（与下面预算引文同一套 4×4 档位矩阵），
以及一条丑闻惩罚规则：没有豁免生效时每回合抬高丑闻严重度。

#### 4. 自建总统令与自建面板

除了解除原版上限，Oikonomia 还带**自己的一套总统令清单**：64 个槽位（前 13 条是真法令，
其余是分档显现的占位，避免第 1 回合就把面板挤爆）、自建法令面板、独立的法令名额、
注入的局势词条、开局词条，以及搬进自建清单的原版三条税收法案。

#### 5. 预算引文与明细提示

政府预算的提示会追加一行引文：**4×4 档位矩阵 × 48 条**，外加特殊事件引文池
（核战争、伦堡、黑色星期二、全球贸易战），配几种打字机动效，并可单独开关。
悬停预算 HUD 还会追加一段“这回合预算为什么涨跌”的明细 —— 只追加、不覆盖原版文本。

提示的宽度锁只在缓存的 HUD 统计实例**还活着**时才采信它 —— 已销毁的 Unity 对象一律当作
不存在，不只是空引用 —— 所以 HUD 重建之后，引文不会被画得超过配置的宽度上限。

#### 6. 投票面板

一整套议会投票面板：250 席分 11 个派系块（通过门槛 126）、11 席法院（门槛 6）、
逐法令的通过/法院门禁、种子写入、三档贿赂（1 / 2 / 4 财富换 +1 / +2 / +4 态度，
按**当前个人财富**扣，不够就静默跳过）、自绘的全套界面与派系美术、运行时取游戏
自带素材做法院立绘、悬停态，以及 33 条分档文案。

法院还会读三面原版「支持旗」：任一为真 ⇒ 该仓**态度下限锁 1**；`ChiefJustice_OrsoHawker` 为假
（霍克已被换掉）⇒ 仓 0 再 **+1** 态度。四面旗逐面打进日志，读不到的会标出来，不静默当成假。

#### 7. 巨构、投资与多选决策

- **第一回合双选** —— 增加第三项，让 H-3 公路和 L-1 高铁**同时开工**，并自带一条
  对话链，两条分支真的都会跑（两条开工旗 + 两条日志旗，再汇合回原版对话）。
- **第一巨构 / 第二巨构** —— 完工奖励、承建公司映射、自愈式多选核。
- **第二巨构同步完工** —— `[Mega2] SyncBuilt`（缺省 **true**）：本档里第二巨构那一批
  只要已有一个建筑建成，同批其余建筑就立刻同步收尾，不必各自等到完工；
  设 `SyncBuilt = false` 则回到逐个等完工。
- **承建公司归属** —— H-3 公路给了谁、L-1 高铁给了谁，会写进存档本身：
  6 枚布尔变量，先向游戏声明再写。因此中途读档（或重开游戏）仍然知道归属，
  不必从第 1 回合的双选重走一遍。
- **C2 多选** —— 第 6 回合巨构、第 4 回合地区投资、第 4 回合格鲁尼农村、第 8 回合
  工业扩张这几个决策都能多选。选项文字在绘制前会先过游戏自己的 `Localize`，
  所以汉化过的选项文本不会被英文原文盖掉。
- **支柱投资** —— 三大经济支柱的地区镜像决策与政策条目。
- **分页决策注入** —— 两张注入表、轮播页配图与标记判定。

#### 8. 运行期内容注入

新局势词条、六份新报纸（带自己的排序索引）、百科词条与配图、法案与对话，全部在运行期
经游戏自己的数据层注入 —— 不修改任何 bundle。

#### 9. 英文本地化

Oikonomia 是双语的。在配置文件里选语言：

```ini
[General]
Language = zh        # zh | en —— 默认 zh
```

- `L10n.T(zh, en)` 是唯一的取词入口（467 个调用点，分布 41 个文件）；语言为 `zh` 时
  原样返回中文文本，所以默认输出与以往逐字节相同。
- 插件**不跟随游戏自己的语言设置** —— `Language` 是显式选择，认不出的值一律回落到 `zh`。
- 英文玩家用**英文默认包（English variant）**：它的预置 cfg 里已经写好 `Language = en`。
- 覆盖范围：316 条模组自建文本，加上政策 / 法案 / 日志 / 税率 / 引文、投票面板，以及
  C2 / 明细提示 / 面板上限这几组文案。没有译文的地方会静默回落到中文。
- 模组自建的 C2 多选按钮同样走游戏自己的 `Localize` 取词（见 §7），
  汉化过的选项文字因此能留在屏幕上。

#### 10. 延长一个回合

`[ExtraTurn] Enabled = true`（缺省）在运行期把结局**拆成两个回合**：带结局的那个回合保留它的
第一步（结局对话），把其中 `Turn_Endings_A_ElectionSpeech` 那一步**克隆**到紧接其后的新回合
（先克隆、再从原 turn 里删掉）。于是**结局回合仍是第 11 回合，选举演说被挪到第 12 回合**，
`Turns` 从 11 个变成 12 个。拆分在每次读档 / 切场景后重新施加，且幂等 —— 演说回合恒为
「结局回合 + 1」。多出来的回合也就多一次回合末结算。设 `Enabled = false` 则完全不碰游戏流程。

#### 11. 结局称号

原版结局屏那句「历史会记住你是…… <TITLE>」里的 `<TITLE>` 只看政治罗盘坐标（16 条）。
`[EndingTitle] Enabled = true`（缺省）在此之上加一层**由经济记录决定的称号**，按顺序首个命中即用：
全条件（`Dispensator Oeconomiae`）→ 经济奇迹词条 → 六个巨构全建成 → 经济指标 ≥ 2 →
14 条贸易协议里 ≥ 10 条为真 → 预算 ≤ −10 → 预算 ≥ 0 且指标 ≥ 1。都不命中、或变量读不到时，
**一个字节都不动**，原版 16 条称号照旧。

#### 12. 腐败 —— 三轨六档

`[Corruption] Enabled = true`（缺省）把三条占位局势换成 **18 条档位局势**
（三轨：行政系统腐败 / 政治献金问题 / 反腐败能力，各 6 档），由一台**每回合 / 每次读档都从原版变量重算**
的状态机驱动（不累加、不靠时钟）。每轨分「原始档」与「生效档」：秘密警察与紧急状态会把它们锁档，
反腐败警察解除锁定；三轨的生效档与 18 个档位布尔一并写出去，供局势词条读取。

### Suzerain-JSON Injector —— 外部存档修改器

它不是游戏内模组，而是一个 Windows 的 GUI / 命令行修改器：读取 Suzerain 存档、修改、
写回，并在写回前自动生成 `.bak` 备份。

主要能力：

- 基础游戏资源、政治光谱、回合/票数数值与自定义变量；
- 370 个外交变量（关系、贸易、同盟、制裁、战争）；
- 559 个人物关系/好感数值；
- 事件链旗标与总统令条件；
- 里齐亚 DLC 资源（行政权 / 预算 / 能源）、HUD 上限与 110+ 个修正项；
- 浏览所选存档里出现的全部变量与实体字段；
- 搜索、收藏、编辑历史与 Active 存档自动同步；
- 与游戏内模组插件之间的 JSON 桥，含一条命名管道实时通道。

典型流程（需自己构建出 exe）：运行 `SuzerainGUI.exe` → 选存档 → 改数值 →
点“保存修改”（自动 `.bak`）→ 回游戏重新读档。

## 仓库内容

```text
.
├─ README.md
├─ Oikonomia/
│  ├─ src/
│  │  ├─ Oikonomia/          游戏内主插件（Oikonomia.dll）
│  │  ├─ OI.Probe/           运行期探针 / 诊断插件
│  │  ├─ OI.Probe.Tests/     探针插件的测试
│  │  └─ Oi.Verify/          验证用辅助插件
│  ├─ tests/                 41 个独立测试工程
│  ├─ tools/                 构建、部署、打包与检查脚本
│  ├─ .gitignore
│  └─ .gitattributes
├─ Suzerain-JSON-Injector/
│  ├─ src/                   GUI、核心逻辑与桥接
│  ├─ tools/                 JS / PowerShell 自检与契约工具
│  ├─ .gitignore
│  └─ .gitattributes
└─ _shared/
   └─ Suzerain.PatchBus/     共享的 Harmony 补丁总线（Oikonomia + OI.Probe）：
                             PatchBus、ClrjitGuard、LoaderCompat 三个源文件，
                             外加工程文件与门禁脚本
```

## 怎么用

### Oikonomia

1. 为 Suzerain 安装 BepInEx 6（IL2CPP）。
2. 把 `Oikonomia.dll` 放到 `<游戏目录>\BepInEx\plugins\`。
3. 启动一次游戏，然后编辑
   `<游戏目录>\BepInEx\config\com.dell.suzerain.oikonomia.cfg`。
4. 关键默认值：

```ini
[General]
Enabled = true
Language = zh             # zh | en（没有 auto；默认 zh）
MaxDecrees = 500          # 回退值，DynamicLimit = false 时使用

[Decrees]
DynamicLimit = true       # 行政能力
Base = 4
Floor = 2

[Economy]
Enabled = true
InGameDetail = true

[T1]
Enabled = true            # 第 1 回合“两个项目同时开工”

[ExtraTurn]
Enabled = true            # 把选举演说拆到新的 T12（Turns 11 → 12）

[EndingTitle]
Enabled = true            # 结局称号（按经济记录）

[Corruption]
Enabled = true            # 腐败三轨六档
```

发布整合包里带 `install.bat` / `install.ps1` 一对安装脚本（源码在
`Oikonomia/tools/installer-src/`）。装进默认的 Steam 目录 ——
`C:\Program Files (x86)\...` —— 需要管理员权限：安装器会先探测目标目录是否可写，
写不进去就通过 UAC 自提权重跑一遍。若仍然提示 **access denied**，
请右键 `install.bat` → **以管理员身份运行**。

它还会验收自己铺下的 BepInEx 前置件：装了一半的残缺状态 —— 缺 `winhttp.dll` /
`doorstop_config.ini` / `.doorstop_version`、缺 `dotnet` 目录、缺 `BepInEx\unity-libs`，
或 `BepInEx\core` 不齐 37 个文件 —— 不再被当成「已装好」，会自动重铺一遍，
并在日志里写明缺了哪几样。要让这一步无条件重跑，加 `-ForcePrereq`。

同一批整合包里还有收集脚本（源码是 `Oikonomia/tools/collect-report.ps1`）。
它写出的 `env.txt` 现在还会记下 BepInEx 的启动件 —— `winhttp.dll`、
`doorstop_config.ini`、`.doorstop_version`、dotnet 文件数、BepInEx core 的两个 dll，
以及 unity-libs zip 的大小 + SHA-256 —— 并会一并收走游戏 `LocalLow` 目录里的
`Player.log`，所以一份压缩包就足以判断「为什么一条日志都没有」。
游戏目录走两段式识别（先 `BepInEx\plugins`，再 `Suzerain.exe`），显式的
`-GameDir` 优先；即使一个 BepInEx 都还没装，也照样出 zip。

### JSON Injector

- **本快照不含任何 exe**。源码在、工程文件不在（见下「构建 Oikonomia」）——
  需自备工程文件才能构建出 `SuzerainGUI.exe`（GUI）或 `SuzerainTrainer.exe`（命令行版）。
- 存档位置一般是：

```text
C:\Users\<user>\AppData\LocalLow\Torpor Games\Suzerain\
```

- 修改器在写回前会在存档旁边生成 `.bak` 备份。

### 构建 Oikonomia

```powershell
dotnet build Oikonomia/src/Oikonomia/Oikonomia.csproj -c Release
```

工程文件里的默认游戏路径：

```text
D:\Program Files (x86)\Steam\steamapps\common\Suzerain
```

可以覆盖：

```powershell
-p:GameDir="D:\path\to\Suzerain"
```

`Oikonomia.csproj` 会 Link 一批位于工程树上层的共享源文件，并按相对路径引用
`Suzerain.PatchBus.csproj`。这些相对路径假定的是原开发树的布局，所以想直接从本快照
构建，需要先把它们满足好（把共享源文件放到 `Oikonomia/` 旁边，或改掉那些
`<Compile Include=…>` / `<ProjectReference …>` 路径）。
`_shared/Suzerain.PatchBus/Suzerain.PatchBus.csproj` 本身可以直接构建。

修改器目录只有源码：原工程的独立项目文件不在源码快照里，因此**本仓无法直接构建或
运行修改器**。

## 包含与排除

包含：

- 已剥注释的源码；
- 插件作为构建输入而内嵌的美术素材；
- 本 README。

排除：

- 原 `docs/` 与各类文档；
- `bin/`、`obj/` 构建产物、程序集与调试符号；
- NuGet 还原缓存；
- 临时目录 `_out/`、`_staging/`；
- 测试运行日志、截图与前后对照 dump；
- 游戏存档、凭据与个人数据。

## 说明

- 不含任何构建产物：要 `Oikonomia.dll` 请在本机构建（见上）；修改器无法从本仓构建，
  它的工程文件不在快照里。
- 部分独立测试工程指向只存在于原作者机器上的游戏数据表；产品代码与插件构建不依赖它们。
- 本仓库是参考用快照，不是官方发布渠道。
- 这里不重新分发任何游戏文件。

## 许可证

本项目（**Oikonomia**，含源代码、翻译文本与随包文档）以 **GNU General Public
License v3.0** 授权 —— 见仓库根目录的 [`LICENSE`](LICENSE)。你可以自由使用、修改、
再分发（包括翻译成其它语言并发布翻译版），条件是遵守 GPLv3 的要求：保留许可证与版权声明、
提供对应源码、说明改动、不得附加额外限制。

随包发布的第三方件各自保留原许可（BepInEx 6 = LGPL-2.1；Il2CppInterop =
LGPL-3.0-only）。游戏文本与剧情数据的版权归 Torpor Games 所有，不在本许可证范围内。
