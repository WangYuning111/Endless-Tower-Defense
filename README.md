# 塔防守卫战 / Tower Defense Guardian

<p align="center">
  <b>Unity 3D 塔防策略游戏 | Unity 3D Tower Defense Strategy Game</b><br>
  <sub>Version 1.0.0 | Authors: 王昱宁 (Wang Yuning), 苏菩涵 (Su Puhan)</sub>
</p>

---

## 目录 / Table of Contents

- [中文介绍](#中文介绍)
  - [项目简介](#项目简介)
  - [技术栈](#技术栈)
  - [团队分工](#团队分工)
  - [运行部署](#运行部署)
  - [环境依赖](#环境依赖)
  - [项目亮点](#项目亮点)
  - [开发周期](#开发周期)
  - [Git 迭代说明](#git-迭代说明)
- [English Introduction](#english-introduction)
  - [Project Overview](#project-overview)
  - [Tech Stack](#tech-stack)
  - [Team Division](#team-division)
  - [Deployment Guide](#deployment-guide)
  - [Dependencies](#dependencies)
  - [Project Highlights](#project-highlights)
  - [Development Cycle](#development-cycle)
  - [Git Iteration](#git-iteration)

---

## 中文介绍

### 项目简介

**塔防守卫战** 是一款基于 Unity 引擎开发的 3D 塔防策略小游戏。玩家需要在敌人进攻路径旁建造不同类型的防御塔，通过合理布局和资源分配来保护水晶不被摧毁。游戏包含关卡选择、波次系统、存档系统、星级评价等完整的商业化功能体系。

**开发目的**：本项目旨在实现一款具有完整核心玩法与商业级功能体系的塔防游戏，通过自研数值平衡系统、波次控制机制与模块化架构设计，锻炼游戏架构设计能力与团队协作开发能力，为后续上架发布奠定技术基础。

### 技术栈

- **游戏引擎**：Unity 2021.3 LTS
- **编程语言**：C#（.NET Standard 2.1）
- **版本控制**：Git
- **开发平台**：Windows 10/11
- **目标平台**：PC (Windows / Mac / Linux Standalone)
- **架构模式**：组件化脚本架构 + 单例管理器模式

### 团队分工

本项目由两人协作完成，分工与软件著作权登记完全一致。

| 成员 | 职责 | 具体工作 |
|------|------|----------|
| **王昱宁**（第一作者 / First Author） | 架构、核心玩法、角色控制、碰撞逻辑 | 游戏整体架构设计（GameData、EnemyManager、TowerManager、WaveManager 等核心系统）；敌人 AI 寻路与移动控制；塔的自动索敌、旋转与射击逻辑；子弹与敌人的碰撞检测与伤害计算；游戏状态机与胜负判定；数值平衡性设计；存档与进度系统；游戏速度控制与暂停系统 |
| **苏菩涵** | 资源、UI 素材、音效、测试 BUG | 美术资源整合与导入（模型、贴图、粒子特效）；UI 界面设计与实现（主菜单、战斗 HUD、暂停菜单、胜利/失败面板、关卡选择界面）；音效与背景音乐系统（AudioManager）；新手教程系统（TutorialManager）；浮动文字特效（FloatingText）；敌人血条显示（EnemyHealthBar）；塔信息提示面板；全面功能测试与 Bug 修复；游戏平衡性测试与调优 |

### 运行部署

#### 步骤一：环境准备
1. 安装 **Unity Hub**（推荐版本 3.0 及以上）
2. 通过 Unity Hub 安装 **Unity Editor 2021.3 LTS**（或兼容版本）
3. 安装 **Visual Studio 2022**（包含 Unity 游戏开发工作负载）

#### 步骤二：项目导入
1. 克隆或下载本项目源码到本地
2. 打开 Unity Hub，点击 "Open"，选择项目根目录
3. 等待 Unity 自动导入资源与编译脚本（首次加载约 3-5 分钟）

#### 步骤三：场景配置
1. 打开 `File -> Build Settings`
2. 确保以下场景已按顺序添加：
   - `Scenes/MainMenu`（索引 0）
   - `Scenes/LevelSelect`（索引 1）
   - `Scenes/Game`（索引 2）
3. 若缺少场景，将 `Assets/Scenes/` 下的对应场景拖拽至 Build Settings 列表

#### 步骤四：运行游戏
- **编辑器内运行**：点击 Unity 顶部 Play 按钮，从主菜单场景开始
- **打包运行**：
  - `File -> Build Settings -> Build`
  - 选择输出目录，生成可执行文件
  - 运行生成的 `.exe`（Windows）或对应平台可执行文件

### 环境依赖

| 依赖项 | 版本要求 | 说明 |
|--------|----------|------|
| Unity Editor | 2021.3 LTS 或更高 | 核心开发引擎 |
| .NET Standard | 2.1 | 脚本运行时 |
| Visual Studio | 2022+ | 代码编辑器与调试工具 |
| Git | 2.35+ | 版本控制 |
| 操作系统 | Windows 10/11 | 开发环境 |
| 显卡 | 支持 DirectX 11 | 图形渲染 |
| 内存 | 8GB+ | 推荐配置 |

### 演示截图

> 以下为游戏运行效果示意，实际截图/GIF 请替换为最新版本。

**主菜单界面**
```
[Assets/Screenshots/MainMenu.png]
浮动标题动画、开始游戏、关卡选择、设置、退出按钮
```

**战斗场景**
```
[Assets/Screenshots/BattleScene.png]
敌人沿路径移动、防御塔自动攻击、波次信息显示、资源 HUD
```

**暂停菜单**
```
[Assets/Screenshots/PauseMenu.png]
半透明遮罩、继续/重启/设置/返回主菜单/退出游戏选项
```

**胜利结算**
```
[Assets/Screenshots/VictoryPanel.png]
得分统计、星级评价（1-3星）、用时、击杀数、下一关按钮
```

**关卡选择**
```
[Assets/Screenshots/LevelSelect.png]
10个关卡卡片、星级显示、锁定状态、最高分记录
```

### 项目亮点

#### 1. 自研数值平衡系统
- 摒弃线性增长灾难，采用**渐进式难度曲线**：敌人血量、攻击、防御、速度独立参数化增长
- 子弹伤害与塔攻击力**动态关联**，防御属性**实际生效**，避免数值虚设
- 内置 `GameBalanceTester` 脚本，支持运行时一键检测平衡性

#### 2. 波次控制机制（WaveManager）
- 自研波次分配算法，将单调连续生成改为**多波次节奏进攻**
- 波间自动插入**准备倒计时**，给玩家策略调整时间
- 后期波次间隔动态缩短，营造紧张感

#### 3. 塔类型差异化策略
- 5种独立配置塔型：基础炮塔、速射塔、狙击塔、范围塔、减速塔
- 每种塔拥有独立的攻击、射速、射程、造价参数
- 通过 `TowerConfig` 配置表驱动，易于扩展新塔型

#### 4. 完整的商业化功能体系
- **存档系统**：关卡进度、分数、星级、音量、速度偏好持久化（PlayerPrefs）
- **星级评价**：基于剩余血量百分比的 1-3 星动态评价
- **游戏速度控制**：1x / 2x 实时切换
- **新手教程**：6 步引导，自动保存完成状态
- **音效管理**：BGM + SFX 独立控制，跨场景单例保留

#### 5. 模块化组件架构
- 核心管理器均采用 **Singleton 单例模式**，解耦 UI 与游戏逻辑
- `Enemy`、`Tower`、`Bullet` 等实体独立负责自身行为
- 事件驱动式 UI 更新，避免紧耦合

### 开发周期

| 阶段 | 时间 | 主要工作 |
|------|------|----------|
| 需求分析与原型设计 | 第 1 周 | 确定塔防核心玩法、设计游戏循环、规划功能模块 |
| 核心系统开发 | 第 2-3 周 | 敌人寻路、塔索敌射击、碰撞检测、胜负判定 |
| 数值平衡与测试 | 第 4 周 | 修复数值灾难（原 10000 敌人/关）、调整属性曲线、Bug 修复 |
| 商业化功能开发 | 第 5-6 周 | 存档系统、波次系统、音效系统、胜利/失败面板、关卡选择 |
| 界面与资源集成 | 第 7 周 | UI 面板、主菜单、教程、血条、浮动文字、美术资源导入 |
| 整体测试与优化 | 第 8 周 | 全流程测试、性能优化、数值微调、文档编写 |

**总开发周期**：约 8 周（2 个月）

### Git 迭代说明

本项目采用 Git 进行版本控制，采用 **功能分支（Feature Branch）** 工作流，主要迭代节点如下：

```
main (稳定分支)
  ├── v0.1-prototype      # 原型验证：基础寻路+单塔射击
  ├── v0.2-core           # 核心玩法：多塔类型+敌人生成+碰撞伤害
  ├── v0.3-balance        # 数值重构：修复平衡灾难，引入属性配置系统
  ├── v0.4-features       # 功能扩展：存档、音效、波次、速度控制
  ├── v0.5-ui             # 界面完善：主菜单、关卡选择、胜利面板、教程
  ├── v0.9-beta           # 测试版本：全功能集成，Bug 修复与性能调优
  └── v1.0-release        # 正式版本：文档完善，准备上架
```

**提交规范**：
- `feat`: 新增功能（如 `feat: add WaveManager`）
- `fix`: Bug 修复（如 `fix: enemy attack *100 exploit`）
- `balance`: 数值调整（如 `balance: reduce level 1 enemy count`）
- `refactor`: 代码重构（如 `refactor: extract TowerConfig`）
- `docs`: 文档更新（如 `docs: update README`）

---

## English Introduction

### Project Overview

**Tower Defense Guardian** is a 3D tower defense strategy game developed with the Unity engine. Players must build different types of defensive towers alongside enemy attack paths, using strategic placement and resource management to protect the crystal from destruction. The game features a complete commercial-grade feature set including level selection, wave-based enemy spawning, a save system, and star-rating evaluation.

**Development Purpose**: This project aims to deliver a tower defense game with complete core gameplay and commercial-grade functionality. Through a self-developed numerical balance system, wave control mechanism, and modular architecture, it exercises game architecture design and team collaboration capabilities, laying a technical foundation for future publishing.

### Tech Stack

- **Game Engine**: Unity 2021.3 LTS
- **Programming Language**: C# (.NET Standard 2.1)
- **Version Control**: Git
- **Development Platform**: Windows 10/11
- **Target Platform**: PC (Windows / Mac / Linux Standalone)
- **Architecture Pattern**: Component-based Script Architecture + Singleton Manager Pattern

### Team Division

This project was collaboratively completed by two team members. The division of labor is fully consistent with the software copyright registration.

| Member | Role | Specific Tasks |
|--------|------|----------------|
| **Wang Yuning** (First Author) | Architecture, Core Gameplay, Character Control, Collision Logic | Overall game architecture design (GameData, EnemyManager, TowerManager, WaveManager, etc.); Enemy AI pathfinding and movement control; Tower auto-targeting, rotation, and shooting logic; Bullet-enemy collision detection and damage calculation; Game state machine and win/loss judgment; Numerical balance design; Save and progress system; Game speed control and pause system |
| **Su Puhan** | Resources, UI Assets, Audio, Testing & Bug Fixes | Art resource integration and import (models, textures, particle effects); UI design and implementation (main menu, battle HUD, pause menu, victory/defeat panels, level selection); Audio and background music system (AudioManager); New player tutorial system (TutorialManager); Floating text effects (FloatingText); Enemy health bar display (EnemyHealthBar); Tower info tooltip panel; Comprehensive functional testing and bug fixing; Game balance testing and tuning |

### Deployment Guide

#### Step 1: Environment Setup
1. Install **Unity Hub** (version 3.0 or above recommended)
2. Install **Unity Editor 2021.3 LTS** (or a compatible version) via Unity Hub
3. Install **Visual Studio 2022** (with Unity Game Development workload)

#### Step 2: Project Import
1. Clone or download the project source code to your local machine
2. Open Unity Hub, click "Open", and select the project root directory
3. Wait for Unity to automatically import assets and compile scripts (first load takes approx. 3-5 minutes)

#### Step 3: Scene Configuration
1. Open `File -> Build Settings`
2. Ensure the following scenes are added in order:
   - `Scenes/MainMenu` (Index 0)
   - `Scenes/LevelSelect` (Index 1)
   - `Scenes/Game` (Index 2)
3. If any scenes are missing, drag the corresponding scene from `Assets/Scenes/` into the Build Settings list

#### Step 4: Run the Game
- **Run in Editor**: Click the Play button in Unity to start from the main menu scene
- **Build and Run**:
  - `File -> Build Settings -> Build`
  - Select an output directory to generate the executable
  - Run the generated `.exe` (Windows) or the corresponding platform executable

### Dependencies

| Dependency | Version | Description |
|------------|---------|-------------|
| Unity Editor | 2021.3 LTS or higher | Core development engine |
| .NET Standard | 2.1 | Script runtime |
| Visual Studio | 2022+ | Code editor and debugger |
| Git | 2.35+ | Version control |
| OS | Windows 10/11 | Development environment |
| GPU | DirectX 11 support | Graphics rendering |
| RAM | 8GB+ | Recommended |

### Project Highlights

#### 1. Self-Developed Numerical Balance System
- Abandons linear growth disasters in favor of a **progressive difficulty curve**: enemy HP, attack, defense, and speed use independently parameterized growth
- Bullet damage is **dynamically linked** to tower attack power, and defense attributes **actually take effect**
- Includes a built-in `GameBalanceTester` script for one-click runtime balance checking

#### 2. Wave Control Mechanism (WaveManager)
- Self-developed wave allocation algorithm transforms monotonous continuous spawning into **multi-wave rhythmic attacks**
- Automatically inserts a **preparation countdown** between waves, giving players time to adjust strategy
- Later wave intervals dynamically shorten to create tension

#### 3. Tower Type Differentiation Strategy
- 5 independently configured tower types: Basic Turret, Rapid-Fire Turret, Sniper Turret, Area Turret, Slowing Turret
- Each tower has independent attack, fire rate, range, and cost parameters
- Driven by the `TowerConfig` configuration table for easy expansion of new tower types

#### 4. Complete Commercial-Grade Feature Set
- **Save System**: Persistent storage for level progress, scores, stars, volume, and speed preferences (via PlayerPrefs)
- **Star Rating**: Dynamic 1-3 star evaluation based on remaining HP percentage
- **Game Speed Control**: Real-time switching between 1x and 2x speed
- **Tutorial System**: 6-step guided tutorial with automatic completion state saving
- **Audio Management**: Independent BGM + SFX control with cross-scene singleton persistence

#### 5. Modular Component Architecture
- Core managers use the **Singleton pattern**, decoupling UI from game logic
- Entities like `Enemy`, `Tower`, and `Bullet` independently manage their own behavior
- Event-driven UI updates to avoid tight coupling

### Development Cycle

| Phase | Duration | Main Tasks |
|-------|----------|------------|
| Requirements & Prototyping | Week 1 | Finalize core tower defense gameplay, design game loop, plan functional modules |
| Core System Development | Weeks 2-3 | Enemy pathfinding, tower targeting/shooting, collision detection, win/loss judgment |
| Balance & Testing | Week 4 | Fix numerical disasters (originally 10,000 enemies/level), adjust attribute curves, bug fixing |
| Commercial Feature Dev | Weeks 5-6 | Save system, wave system, audio system, victory/defeat panels, level selection |
| UI & Asset Integration | Week 7 | UI panels, main menu, tutorial, health bars, floating text, art resource import |
| Final Testing & Polish | Week 8 | Full-flow testing, performance optimization, numerical tuning, documentation |

**Total Development Cycle**: Approx. 8 weeks (2 months)

### Git Iteration

This project uses Git for version control, following a **Feature Branch** workflow. Key iteration milestones are as follows:

```
main (stable branch)
  ├── v0.1-prototype      # Prototype validation: basic pathfinding + single-tower shooting
  ├── v0.2-core           # Core gameplay: multi-tower types + enemy spawning + collision damage
  ├── v0.3-balance        # Numerical refactor: fix balance disaster, introduce attribute config system
  ├── v0.4-features       # Feature expansion: save, audio, wave, speed control
  ├── v0.5-ui             # UI completion: main menu, level select, victory panels, tutorial
  ├── v0.9-beta           # Beta testing: full feature integration, bug fixes, performance tuning
  └── v1.0-release        # Official release: documentation finalized, ready for publishing
```

**Commit Conventions**:
- `feat`: New features (e.g., `feat: add WaveManager`)
- `fix`: Bug fixes (e.g., `fix: enemy attack *100 exploit`)
- `balance`: Numerical adjustments (e.g., `balance: reduce level 1 enemy count`)
- `refactor`: Code refactoring (e.g., `refactor: extract TowerConfig`)
- `docs`: Documentation updates (e.g., `docs: update README`)

---

## License / 许可证

本项目由 **王昱宁、苏菩涵** 共同开发完成，版权归开发者所有。

This project was co-developed by **Wang Yuning** and **Su Puhan**. All rights reserved.

---

<p align="center">
  <sub>Made with Unity | Crafted by Wang Yuning & Su Puhan</sub>
</p>
