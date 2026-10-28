# Endless Tower Defense | 无尽塔防

<p align="center">
  <b>A Commercial-Grade 3D Tower Defense Game Engineered with Unity & C#</b><br>
  <sub>21 Self-Developed Modules | ~4,000 Lines of C# | 8-Week Agile Development</sub><br>
  <sub>Author: Wang Yuning (王昱宁) | Version 1.0.0</sub>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/Engine-Unity%202021.3%20LTS-blue" alt="Unity"/>
  <img src="https://img.shields.io/badge/Language-C%23%20/.NET%20Standard%202.1-green" alt="C#"/>
  <img src="https://img.shields.io/badge/Architecture-Component--Based%20Singleton-orange" alt="Architecture"/>
  <img src="https://img.shields.io/badge/Version%20Control-Git-red" alt="Git"/>
  <img src="https://img.shields.io/badge/Status-Released-brightgreen" alt="Status"/>
</p>

---

# English Version

## 📸 Screenshot Tour

### 1. Main Menu
<p align="center"><img src="screenshots/主菜单界面.jpg" width="560"/></p>

The entry point: a stylized title over a **real-time rendered** forest scene (not a static backdrop). Three actions route into the game loop, settings, or exit. All pages share one Canvas and switch via state toggling — a deliberate choice that removes scene-loading latency from the UI flow.

### 2. Settings
<p align="center"><img src="screenshots/设置页面.jpg" width="560"/></p>

Three-channel audio (Master / Music / SFX). Every slider write goes `SaveManager` → `PlayerPrefs` immediately, and the singleton `AudioManager` applies the change live across all playing sources. Settings survive both scene reloads and application restarts.

### 3. Full Battle View
<p align="center"><img src="screenshots/战斗全景.jpg" width="560"/></p>

The entire combat HUD in a single frame: level timer, level index, base HP, remaining enemies, gold, kill count and pause control on top; the 5-slot tower build bar (10–400 gold) below. An enemy marches the waypoint path toward the crystal base while towers stand ready. Every HUD value refreshes through event-driven `UpdateBattleData()` calls rather than per-frame polling.

### 4. Pre-Wave Countdown
<p align="center"><img src="screenshots/倒计时（赛前准备）.jpg" width="560"/></p>

The strategic breathing room between waves — "Monsters arriving in 3…". The countdown is driven by `WaitForSecondsRealtime`, so it remains accurate while the game is paused or running at 1x / 2x speed.

### 5. Tower Info Hover
<p align="center"><img src="screenshots/塔信息悬浮提示.jpg" width="560"/></p>

Hovering a tower issues a `Physics.Raycast` that resolves the component and renders a live attribute card (here: "Transport Turret"), accompanied by a selection-ring VFX. Enemy health bars — billboarded world-space UI generated at runtime — float above each unit.

### 6. Victory Panel
<p align="center"><img src="screenshots/胜利结算面板.jpg" width="560"/></p>

A **fully procedural** sci-fi panel — zero prefabs, roughly 780 lines of UI construction code. It contains the 3-star rating, an itemized score breakdown (Kill 1400 + HP Bonus 880 + Time Bonus 776 + Star Reward 900 = **3956**), the gold payout (+150), and three navigation buttons. Stars animate in with a 3-phase rotation/scale curve; the score and stars persist through `SaveManager`.

### 7. Next Level Progression
<p align="center"><img src="screenshots/胜利后进入下一关.jpg" width="560"/></p>

Level 2 opens with **exactly 700 gold** — matching the economy formula `500 + (level−1) × 200` — and **34 enemies** from `30 + (level−1) × 5`. The numerical balance model is not a claim in a document; it is visible in the running game.

### 8. Pause Menu
<p align="center"><img src="screenshots/暂停页面.jpg" width="560"/></p>

Five actions (Resume / Restart / Settings / Main Menu / Quit) under a `Time.timeScale = 0` freeze. Because every gameplay timer uses unscaled time, pausing never desynchronises wave schedules, tweens, or countdowns — a subtle real-time systems pitfall that most first projects ship with.

### 9. Defeat Screen
<p align="center"><img src="screenshots/失败结算页面.jpg" width="560"/></p>

When base HP reaches zero (shown: **−10**), a blood-splash "Game Over!!!" overlay appears with a restart option. Enemy spawning halts, all units are destroyed, and camera control freezes — the coordinated shutdown path spanning `EnemyManager`, `UIManager`, and `CameraManager`.

## 📖 Project Overview

**Endless Tower Defense** is a fully functional 3D tower defense strategy game built from scratch with the Unity engine. It is not a tutorial follow-along — all 21 C# modules (~4,000 lines) under `Assets/Script/` were independently designed, implemented, and tuned by the author.

The project covers the **complete lifecycle of commercial game development**: core gameplay loop, numerical balance modeling, procedural UI construction, persistence, audio management, and a full meta-game layer (level progression, star ratings, tutorial, save system).

## 🎮 Core Features

### Gameplay
- **Wave-Based Combat** — Multi-wave assaults with preparation countdowns, dynamically generated wave tables, and progressive pacing (spawn interval shrinks each wave)
- **6 Distinct Tower Types** — Basic / Rapid-Fire / Sniper / Heavy / Area / Elite, each with independent attack, fire rate, range and cost parameters
- **Nearest-Enemy Targeting AI** — Towers scan the live enemy registry every frame, validate target liveness and range, rotate smoothly toward the locked target, and fire only inside a ≤15° angle gate
- **Pathfinding Enemies** — Waypoint movement with slope handling, slow-zone triggers (halved speed), and death/finish state machines
- **Dynamic Economy** — Kill rewards, wave bonuses and build costs form a closed-loop resource system that drives every strategic decision

### Meta-Game
- **Level Progression** — Multi-level campaign with unlock gating and cross-level economy carry-over
- **Star Rating** — 1–3 stars per level derived from remaining base HP (>80% = 3★, >40% = 2★)
- **Scoring Model** — Composite score: kill score + HP bonus + time bonus + star reward
- **Save System** — Highest level, per-level high scores and stars, audio settings, game speed and tutorial completion persisted via `PlayerPrefs`
- **Game Speed Control** — Real-time 1x / 2x switching, decoupled from pause through `Time.timeScale` + `WaitForSecondsRealtime`

### Presentation
- **Procedural Sci-Fi UI** — Victory panel, pause menu and settings are built entirely in code: glow borders, scan lines, corner brackets, animated star pop-in
- **Object-Pooled Floating Text** — Damage numbers recycled through a queue-based pool instead of per-use instantiation
- **Enemy Health Bars** — Billboarded world-space HP bars generated at runtime
- **Adaptive Camera** — Drag-to-pan (Lerp-smoothed) plus scroll-wheel FOV zoom (38°–95° clamp)
- **Layered Audio** — Singleton `AudioManager` with independent BGM/SFX/UI channels and `DontDestroyOnLoad` cross-scene persistence

## 🏗️ Technical Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                      Meta-Game Layer                         │
│  MainMenuManager · LevelSelectManager · TutorialManager     │
│  VictoryPanel · PauseMenu · SaveManager (static)            │
├─────────────────────────────────────────────────────────────┤
│                      Gameplay Layer                          │
│  WaveManager (singleton) ──► EnemyManager ──► Enemy         │
│  TowerManager ──Raycast──► TowerBase ──► Tower ──► Bullet   │
│  GameData (static blackboard) · GameSpeedController         │
├─────────────────────────────────────────────────────────────┤
│                    Presentation Layer                        │
│  UIManager · AudioManager (singleton) · CameraManager       │
│  FloatingTextManager (pool) · EnemyHealthBar · TowerInfoUI  │
└─────────────────────────────────────────────────────────────┘
```

| Principle | Implementation |
|-----------|----------------|
| **Singleton** | `WaveManager`, `AudioManager`, `FloatingTextManager`, `TutorialManager`, `VictoryPanel`, `TowerInfoUI` — each guards `Instance` in `Awake()` and destroys duplicates |
| **Object Pooling** | `FloatingTextManager` recycles instances via `Queue<GameObject>` to eliminate GC pressure |
| **Static Blackboard** | `GameData` decouples runtime state from any single scene object |
| **Component-Based Entities** | `Enemy`, `Tower`, `Bullet` own their behaviour; managers never reach into entity internals |
| **Coroutine-Driven Timing** | Wave sequences, spawn intervals and UI animations use `WaitForSecondsRealtime` to stay correct at `timeScale = 0` |
| **Defensive Programming** | `EnemyManager` self-heals: missing path → scene discovery → procedural default path; missing prefab → procedural fallback enemy |
| **Event-Driven UI** | Entities push `UpdateBattleData()` on state change instead of the UI polling each frame |

## 💡 Innovations & Highlights

### 1. Self-Designed Numerical Balance Model
Every enemy attribute scales independently with level:
```
hp        = 100 × level        moveSpeed = 5 × level
attack    = 1 × level          gold      = 10 × level
defensive = 10 × level
Economy:  coins   = 500 + (level−1) × 200
          enemies = 30  + (level−1) × 5
```
This replaces the classic "linear growth disaster" — where late-game enemies become either unkillable or trivial — with a calibrated curve validated through playtesting. It is applied **mathematical modelling of a game system**, and Screenshot #7 shows the formulas holding true in the shipped build.

### 2. Procedural Wave Allocation Algorithm
`WaveManager.GenerateDefaultWaves()` turns a flat enemy count into rhythm:
```csharp
int waveCount      = Clamp(CeilToInt(Sqrt(totalEnemies / 5f)), 3, 8);
int enemiesPerWave = CeilToInt(totalEnemies / waveCount);
spawnInterval      = Max(1f, 3f − i × 0.2f);   // waves accelerate
delayAfterWave     = Max(3f, 8f − i × 0.5f);   // breathing room shrinks
```
The square-root wave count balances encounter density against player reaction time — a small but deliberate algorithmic decision.

### 3. Fully Procedural UI Construction
The victory panel builds a complete sci-fi interface with **zero prefabs**: nested `VerticalLayoutGroup`/`HorizontalLayoutGroup`, `LayoutElement` constraints, layered glow borders, corner brackets, and a 3-phase star animation (overshoot 1.3x → settle 0.9x → rest 1.0x). Screenshot #6 is that code running.

### 4. Fault-Tolerant Scene Bootstrap
`EnemyManager` implements a three-tier fallback chain: serialised path → tag/name-based scene discovery with regex numeric sorting → procedural default path generation. Misconfiguration degrades gracefully instead of crashing.

### 5. Pause-Safe Time Architecture
All gameplay timers run on `WaitForSecondsRealtime` / `Time.unscaledDeltaTime`, keeping wave countdowns, star animations and UI tweens functional while `Time.timeScale = 0` — the exact bug class that breaks most first-time Unity projects.

## 🔥 Technical Challenges & Solutions

| Challenge | Solution |
|---|---|
| **Balance collapse at scale** — stats multiplied by level made late waves unwinnable | Independent per-attribute growth rates + closed-form economy coupling (coins vs. enemy count vs. tower DPS), iterated via playtest-driven tuning |
| **Stale target references** — towers kept firing at destroyed or dead enemies | Liveness validation (`IsAlive()`) plus range re-check before every shot; invalid targets released to `null` |
| **Physics vs. gameplay timing** — bullets overflew targets at 2x speed | Scaled bullet translation by `GameData.gameSpeed` while keeping spawn cadence on real-time waits — separating simulation speed from schedule speed |
| **Duplicate singleton corruption across scene reloads** | `Instance` guard in `Awake()` with duplicate destruction; `AudioManager` uses `DontDestroyOnLoad` for genuine cross-scene persistence |
| **GC spikes from floating combat text** | Replaced instantiate/destroy with a queue-based object pool |
| **Legacy JavaScript assets breaking modern Unity** | Migrated deprecated UnityScript (`CharacterMotor`, `FPSInputController`) to C# while preserving serialised fields |

## 🛠️ Tech Stack

| Category | Technology |
|----------|-----------|
| Game Engine | Unity 2021.3 LTS |
| Language | C# / .NET Standard 2.1 |
| UI Framework | Unity UGUI (procedural construction, layout groups) |
| Physics | Unity Physics (raycast build & hover, trigger collisions, kinematic rigidbodies) |
| Persistence | `PlayerPrefs` |
| Concurrency | Unity Coroutines (`IEnumerator`, `WaitForSecondsRealtime`) |
| Version Control | Git (feature-branch workflow, conventional commits) |
| IDE | Visual Studio 2022 / JetBrains Rider |
| Target Platform | Windows / Mac / Linux Standalone |

## 📁 Project Structure

```
Assets/
├── Script/                    # 21 self-developed C# modules
│   ├── Entities/              # Enemy, Tower, TowerBase, Bullet, CoinManager
│   ├── Managers/              # EnemyManager, TowerManager, WaveManager, AudioManager
│   ├── UI/                    # UIManager, MainMenuManager, LevelSelectManager,
│   │                          # VictoryPanel, PauseMenu, TutorialManager,
│   │                          # TowerInfoUI, EnemyHealthBar, FloatingTextManager
│   └── Systems/               # SaveManager, GameSpeedController, GameData,
│                              # CameraManager, FontHelper, MoveTween
├── Scenes/                    # MainMenu, LevelSelect, Game, Level2, Level3
├── screenshots/               # Documentation screenshots
├── Resources/                 # Runtime-loaded prefabs & audio
└── [Third-party art assets]   # Fantasy Forest environment, VFX packs
```

## 🚀 Getting Started

### Prerequisites
- Unity Hub 3.0+ with **Unity Editor 2021.3 LTS**
- Visual Studio 2022 (Unity workload) or JetBrains Rider
- GPU with DirectX 11 support, 8GB+ RAM

### Run the Game
1. Clone this repository
2. Open the project root via Unity Hub (first import takes 3–5 minutes)
3. In `File → Build Settings`, ensure scenes are ordered:
   `Scenes/MainMenu` (0) → `Scenes/LevelSelect` (1) → `Scenes/Game` (2) → `Scenes/Level2` → `Scenes/Level3`
4. Press **Play**, or **Build** for a standalone executable

### How to Play
| Action | Input |
|--------|-------|
| Build tower | Click an empty tower base |
| Select tower type | Click a tower button at the bottom |
| Inspect a tower | Hover the mouse over it |
| Pan camera | Hold left mouse button and drag |
| Zoom camera | Mouse scroll wheel |
| Pause / Resume | Pause button (top-right) |
| Speed up | Speed toggle (1x / 2x) |

## 📅 Development Process

| Phase | Duration | Deliverables |
|-------|----------|--------------|
| Requirements & Prototype | Week 1 | Core loop design, module decomposition |
| Core Systems | Weeks 2–3 | Enemy pathfinding, tower targeting & shooting, collision damage, win/loss logic |
| Balance & Testing | Week 4 | Numerical model redesign, attribute curves, bug fixing |
| Commercial Features | Weeks 5–6 | Wave system, save system, audio system, star ratings, speed control |
| UI & Integration | Week 7 | Procedural panels, tutorial, health bars, floating text, art integration |
| Polish & Release | Week 8 | Full-flow testing, performance tuning, documentation |

### Git History
```
main
├── v0.1-prototype   # pathfinding + single-tower proof of concept
├── v0.2-core        # multi-tower types + spawning + collision damage
├── v0.3-balance     # numerical refactor, attribute config system
├── v0.4-features    # save, audio, waves, speed control
├── v0.5-ui          # menus, level select, victory panel, tutorial
├── v0.9-beta        # full integration, bug fixes, performance pass
└── v1.0-release     # documentation, release candidate
```

## 🔮 Future Roadmap

Prepared as groundwork for graduate study in **Software Engineering and AI**:

- **A\* Pathfinding + Flow Fields** — replace linear waypoints with grid-based A* and crowd-efficient flow-field pathfinding *(algorithms, graph search)*
- **Behavior-Tree Enemies** — flanking, shielding and retreating behaviours *(game AI architectures)*
- **Reinforcement Learning Opponent** — train an RL agent (Unity ML-Agents) to place towers adversarially *(machine learning, reward design)*
- **Difficulty DDA via Player Modeling** — adapt wave strength from a player-skill estimator *(applied ML, user modelling)*
- **Addressables + Full Object Pool Coverage** — asset streaming and pool-based spawning for towers and bullets *(systems performance engineering)*

## 📄 License

Code authored by **Wang Yuning**. Third-party art assets retain their original licenses.

---

# 中文版本

## 📸 截图导览

### 1. 主菜单界面
<p align="center"><img src="screenshots/主菜单界面.jpg" width="560"/></p>

游戏入口：艺术化标题叠加在**实时渲染**的森林场景之上（并非静态贴图）。三个入口分别通向游戏循环、设置与退出。所有页面共享同一个 Canvas 并通过状态切换，这是有意为之的设计——让 UI 流程完全不受场景加载延迟影响。

### 2. 设置页面
<p align="center"><img src="screenshots/设置页面.jpg" width="560"/></p>

三通道音频（主音量 / 音乐 / 音效）。每一次滑条写入都立即走 `SaveManager` → `PlayerPrefs` 持久化，并由单例 `AudioManager` 对所有正在播放的音源实时生效。设置在场景重载与应用重启后都不会丢失。

### 3. 战斗全景
<p align="center"><img src="screenshots/战斗全景.jpg" width="560"/></p>

一帧呈现整套战斗 HUD：顶部为关卡计时、关卡序号、基地血量、剩余敌人、金币、击杀数与暂停控制；底部为 5 格塔建造栏（造价 10–400 金币）。敌人沿路点路径向水晶基地行军，防御塔随时待命。所有 HUD 数值通过事件驱动的 `UpdateBattleData()` 刷新，而不是每帧轮询。

### 4. 倒计时（赛前准备）
<p align="center"><img src="screenshots/倒计时（赛前准备）.jpg" width="560"/></p>

波次之间留给玩家的策略窗口——"怪物即将到来 3"。倒计时由 `WaitForSecondsRealtime` 驱动，因此在游戏暂停或 1x / 2x 变速下依然保持准确。

### 5. 塔信息悬浮提示
<p align="center"><img src="screenshots/塔信息悬浮提示.jpg" width="560"/></p>

鼠标悬停塔身时触发 `Physics.Raycast`，解析组件并显示实时属性卡（此处为"运输炮塔"），同时附带选中光环特效。敌人头顶的血条是运行时生成的世界空间 billboard UI。

### 6. 胜利结算面板
<p align="center"><img src="screenshots/胜利结算面板.jpg" width="560"/></p>

**完全程序化构建**的科幻面板——零 Prefab，约 780 行 UI 构建代码。包含三星评价、逐项得分明细（击杀分 1400 + 血量加成 880 + 时间奖励 776 + 星级奖励 900 = **3956**）、金币奖励（+150）以及三个导航按钮。星星以三阶段旋转/缩放曲线依次弹出；得分与星级通过 `SaveManager` 持久化。

### 7. 胜利后进入下一关
<p align="center"><img src="screenshots/胜利后进入下一关.jpg" width="560"/></p>

第 2 关开局金币**恰为 700**——与经济公式 `500 + (level−1) × 200` 完全吻合；敌人数 **34** 来自 `30 + (level−1) × 5`。数值平衡模型不是文档里的声明，而是运行中的游戏里可见的事实。

### 8. 暂停页面
<p align="center"><img src="screenshots/暂停页面.jpg" width="560"/></p>

在 `Time.timeScale = 0` 冻结下提供五项操作（继续游戏 / 重新开始 / 设置 / 回到主菜单 / 退出游戏）。由于所有玩法计时器都使用非缩放时间，暂停不会让波次调度、补间动画或倒计时失步——这是大多数第一个 Unity 项目都会带上的隐蔽实时系统缺陷。

### 9. 失败结算页面
<p align="center"><img src="screenshots/失败结算页面.jpg" width="560"/></p>

基地血量归零时（图中为 **−10**），血溅风格的 "Game Over!!!" 覆盖层出现并提供重开选项。敌人生成停止、所有单位销毁、相机控制冻结——这条协同关闭链路横跨 `EnemyManager`、`UIManager` 与 `CameraManager`。

## 📖 项目简介

**无尽塔防** 是一款基于 Unity 引擎从零构建的完整 3D 塔防策略游戏。这不是照抄教程的项目——`Assets/Script/` 下全部 21 个 C# 模块（约 4000 行代码）均由作者独立设计、实现并调优。

项目覆盖**商业游戏开发的完整生命周期**：核心玩法循环、数值平衡建模、程序化 UI 构建、持久化存储、音频管理，以及完整的元游戏层（关卡进程、星级评价、新手引导、存档系统）。

## 🎮 核心功能

### 玩法系统
- **波次制战斗** — 多波次进攻，带备战倒计时、动态生成的波次表与渐进节奏（每波生成间隔递减）
- **6 种差异化防御塔** — 基础 / 速射 / 狙击 / 重击 / 范围 / 精英，每种拥有独立的攻击、射速、射程与造价参数
- **最近敌人索敌 AI** — 塔每帧扫描存活敌人注册表，验证目标存活状态与射程，平滑转向锁定目标，并仅在 ≤15° 角度门内开火
- **寻路敌人** — 基于路点的移动，含斜坡处理、减速区域触发（速度减半）与死亡/终点状态机
- **动态经济系统** — 击杀奖励、波次奖励与建造消耗构成闭环资源系统，驱动每一次策略决策

### 元游戏层
- **关卡进程** — 多关卡战役，带解锁门槛与跨关卡经济继承
- **星级评价** — 每关按剩余基地血量推导 1–3 星（>80% = 3★，>40% = 2★）
- **评分模型** — 综合得分：击杀分 + 血量加成 + 时间奖励 + 星级奖励
- **存档系统** — 最高关卡、每关最高分与星级、音频设置、游戏速度、教程完成状态，均通过 `PlayerPrefs` 持久化
- **游戏速度控制** — 实时 1x / 2x 切换，通过 `Time.timeScale` + `WaitForSecondsRealtime` 与暂停解耦

### 表现层
- **程序化科幻 UI** — 胜利面板、暂停菜单与设置全部由代码构建：发光边框、扫描线、四角括号、星星弹出动画
- **对象池浮动文字** — 伤害数字通过基于队列的对象池回收，而非每次实例化
- **敌人血条** — 运行时生成的世界空间 billboard 血条
- **自适应相机** — 拖拽平移（Lerp 平滑）加滚轮 FOV 缩放（38°–95° 钳制）
- **分层音频** — 单例 `AudioManager`，BGM/SFX/UI 三通道独立，`DontDestroyOnLoad` 跨场景持久化

## 🏗️ 技术架构

```
┌─────────────────────────────────────────────────────────────┐
│                       元游戏层                                │
│  MainMenuManager · LevelSelectManager · TutorialManager     │
│  VictoryPanel · PauseMenu · SaveManager (静态类)            │
├─────────────────────────────────────────────────────────────┤
│                       玩法层                                  │
│  WaveManager (单例) ──► EnemyManager ──► Enemy              │
│  TowerManager ──Raycast──► TowerBase ──► Tower ──► Bullet   │
│  GameData (静态黑板) · GameSpeedController                  │
├─────────────────────────────────────────────────────────────┤
│                       表现层                                  │
│  UIManager · AudioManager (单例) · CameraManager            │
│  FloatingTextManager (对象池) · EnemyHealthBar · TowerInfoUI│
└─────────────────────────────────────────────────────────────┘
```

| 原则 | 实现方式 |
|------|---------|
| **单例模式** | `WaveManager`、`AudioManager`、`FloatingTextManager`、`TutorialManager`、`VictoryPanel`、`TowerInfoUI` — 均在 `Awake()` 中守护 `Instance` 并销毁重复实例 |
| **对象池** | `FloatingTextManager` 通过 `Queue<GameObject>` 回收实例，消除 GC 压力 |
| **静态黑板** | `GameData` 将运行时状态与任何单一场景物体解耦 |
| **基于组件的实体** | `Enemy`、`Tower`、`Bullet` 各自拥有自身行为；管理器从不侵入实体内部 |
| **协程驱动计时** | 波次序列、生成间隔与 UI 动画使用 `WaitForSecondsRealtime`，在 `timeScale = 0` 时依然正确 |
| **防御式编程** | `EnemyManager` 自愈：路径缺失 → 场景发现 → 程序化默认路径；Prefab 缺失 → 程序化兜底敌人 |
| **事件驱动 UI** | 实体在状态变化时推送 `UpdateBattleData()`，而非 UI 每帧轮询 |

## 💡 创新点与优势

### 1. 自研数值平衡模型
每个敌人属性随等级独立缩放：
```
hp        = 100 × 等级        moveSpeed = 5 × 等级
attack    = 1 × 等级          gold      = 10 × 等级
defensive = 10 × 等级
经济系统:  coins   = 500 + (level−1) × 200
          enemies = 30  + (level−1) × 5
```
这取代了经典的"线性增长灾难"——后期敌人要么无解、要么毫无挑战——换成经实机测试校准的难度曲线。这是一次**对一个游戏系统的数学建模**，而截图 #7 证明这些公式在成品中确实成立。

### 2. 程序化波次分配算法
`WaveManager.GenerateDefaultWaves()` 把扁平的敌人总数转化为节奏：
```csharp
int waveCount      = Clamp(CeilToInt(Sqrt(totalEnemies / 5f)), 3, 8);
int enemiesPerWave = CeilToInt(totalEnemies / waveCount);
spawnInterval      = Max(1f, 3f − i × 0.2f);   // 波次加速
delayAfterWave     = Max(3f, 8f − i × 0.5f);   // 喘息时间缩短
```
平方根波次数在遭遇密度与玩家反应时间之间取得平衡——一个小而刻意的算法设计决策。

### 3. 全程序化 UI 构建
胜利面板以**零 Prefab** 构建完整科幻界面：嵌套 `VerticalLayoutGroup`/`HorizontalLayoutGroup`、`LayoutElement` 约束、多层发光边框、四角括号，以及三阶段星星动画（过冲 1.3x → 回落 0.9x → 稳定 1.0x）。截图 #6 就是这段代码的运行结果。

### 4. 容错式场景引导
`EnemyManager` 实现三级回退链：序列化路径 → 基于标签/名称的场景发现（正则数字排序）→ 程序化默认路径生成。配置错误只会降级运行，不会崩溃。

### 5. 暂停安全的时间架构
所有玩法计时器运行在 `WaitForSecondsRealtime` / `Time.unscaledDeltaTime` 上，使波次倒计时、星星动画与 UI 补间在 `Time.timeScale = 0` 时依然可用——这正是大多数第一次做 Unity 项目会踩中的那类缺陷。

## 🔥 技术难点与解决方案

| 难点 | 解决方案 |
|---|---|
| **规模扩大后平衡崩坏** — 属性按等级乘算导致后期波次无解 | 独立属性增长率 + 闭环经济耦合（金币 vs 敌人数 vs 塔 DPS），通过实机测试驱动迭代调参 |
| **过期目标引用** — 塔持续射击已销毁或死亡的敌人 | 每次开火前做存活验证（`IsAlive()`）与射程复检；目标失效时置为 `null` |
| **物理与玩法计时不一致** — 2x 速度下子弹飞过目标 | 子弹位移按 `GameData.gameSpeed` 缩放，生成节奏保持在实时等待上——把模拟速度与调度速度分离 |
| **场景重载导致单例重复污染** | `Awake()` 中 `Instance` 守护并对重复实例销毁；`AudioManager` 使用 `DontDestroyOnLoad` 实现真正的跨场景持久化 |
| **浮动战斗文字引发 GC 尖峰** | 用基于队列的对象池替代实例化/销毁 |
| **旧版 JavaScript 资源在新版 Unity 中报错** | 将废弃的 UnityScript（`CharacterMotor`、`FPSInputController`）迁移到 C#，同时保留序列化字段兼容 |

## 🛠️ 技术栈

| 类别 | 技术 |
|------|------|
| 游戏引擎 | Unity 2021.3 LTS |
| 编程语言 | C# / .NET Standard 2.1 |
| UI 框架 | Unity UGUI（程序化构建、布局组） |
| 物理 | Unity Physics（射线建造与悬停、触发器碰撞、运动学刚体） |
| 持久化 | `PlayerPrefs` |
| 并发 | Unity 协程（`IEnumerator`、`WaitForSecondsRealtime`） |
| 版本控制 | Git（功能分支工作流、约定式提交） |
| IDE | Visual Studio 2022 / JetBrains Rider |
| 目标平台 | Windows / Mac / Linux Standalone |

## 📁 项目结构

```
Assets/
├── Script/                    # 21 个自研 C# 模块
│   ├── Entities/              # Enemy, Tower, TowerBase, Bullet, CoinManager
│   ├── Managers/              # EnemyManager, TowerManager, WaveManager, AudioManager
│   ├── UI/                    # UIManager, MainMenuManager, LevelSelectManager,
│   │                          # VictoryPanel, PauseMenu, TutorialManager,
│   │                          # TowerInfoUI, EnemyHealthBar, FloatingTextManager
│   └── Systems/               # SaveManager, GameSpeedController, GameData,
│                              # CameraManager, FontHelper, MoveTween
├── Scenes/                    # MainMenu, LevelSelect, Game, Level2, Level3
├── screenshots/               # 文档截图
├── Resources/                 # 运行时加载的 Prefab 与音频
└── [第三方美术资源]             # Fantasy Forest 场景、特效包
```

## 🚀 快速开始

### 环境要求
- Unity Hub 3.0+ 与 **Unity Editor 2021.3 LTS**
- Visual Studio 2022（Unity 工作负载）或 JetBrains Rider
- 支持 DirectX 11 的显卡，8GB+ 内存

### 运行游戏
1. 克隆本仓库
2. 通过 Unity Hub 打开项目根目录（首次导入约 3–5 分钟）
3. 在 `File → Build Settings` 中确认场景顺序：
   `Scenes/MainMenu` (0) → `Scenes/LevelSelect` (1) → `Scenes/Game` (2) → `Scenes/Level2` → `Scenes/Level3`
4. 在编辑器中点击 **Play**，或 **Build** 生成独立可执行文件

### 玩法说明
| 操作 | 输入 |
|------|------|
| 建造防御塔 | 点击空塔基 |
| 选择塔类型 | 点击底部塔按钮 |
| 查看塔属性 | 鼠标悬停在塔上 |
| 平移相机 | 按住鼠标左键拖拽 |
| 缩放相机 | 鼠标滚轮 |
| 暂停 / 恢复 | 暂停按钮（右上角） |
| 加速 | 速度切换按钮（1x / 2x） |

## 📅 开发流程

| 阶段 | 周期 | 交付物 |
|------|------|--------|
| 需求与原型 | 第 1 周 | 核心循环设计、模块拆解 |
| 核心系统 | 第 2–3 周 | 敌人寻路、塔索敌与射击、碰撞伤害、胜负判定 |
| 平衡与测试 | 第 4 周 | 数值模型重构、属性曲线、Bug 修复 |
| 商业功能 | 第 5–6 周 | 波次系统、存档系统、音频系统、星级评价、速度控制 |
| UI 与集成 | 第 7 周 | 程序化面板、新手引导、血条、浮动文字、美术资源集成 |
| 打磨与发布 | 第 8 周 | 全流程测试、性能调优、文档编写 |

### Git 迭代记录
```
main
├── v0.1-prototype   # 寻路 + 单塔原型验证
├── v0.2-core        # 多塔类型 + 生成 + 碰撞伤害
├── v0.3-balance     # 数值重构、属性配置系统
├── v0.4-features    # 存档、音频、波次、速度控制
├── v0.5-ui          # 菜单、关卡选择、胜利面板、新手引导
├── v0.9-beta        # 全功能集成、Bug 修复、性能优化
└── v1.0-release     # 文档完善、发布候选
```

## 🔮 未来规划

作为**软件工程与 AI 方向研究生学习**的前期准备：

- **A\* 寻路 + 流场** — 用基于网格的 A* 与面向群体的高效流场寻路替代线性路点（*算法、图搜索*）
- **行为树敌人** — 包抄、护盾与撤退行为（*游戏 AI 架构*）
- **强化学习对手** — 训练 RL 智能体（Unity ML-Agents）与玩家对抗性地放置防御塔（*机器学习、奖励设计*）
- **基于玩家建模的动态难度调节（DDA）** — 用玩家技能评估器动态调整波次强度（*应用机器学习、用户建模*）
- **Addressables + 全量对象池** — 塔与子弹的对象池覆盖及资源流式加载（*系统性能工程*）

## 📄 许可证

代码由**王昱宁（Wang Yuning）**编写。第三方美术资源保留其原始许可证。

---

<p align="center">
  <sub>Built with Unity · Engineered with C# · Crafted by Wang Yuning</sub><br>
  <sub>塔防游戏 | 无尽塔防 | 2026</sub>
</p>
