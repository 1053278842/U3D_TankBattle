# U3D_TankBattle

**开坦克守老巢：打光敌人、护住鹰徽，经典坦克大战的 Unity 复刻。**

2019 年 9 月做的 2D 坦克大战：砖墙、钢墙、河流、树林、敌人出生点、老巢和计分都还原了。跟着教程一步步敲的，也是我第一个完整的 Unity 项目。

![游戏画面](docs/images/gameplay.gif)

## 开发时间与经验

| 项 | 内容 |
| --- | --- |
| 开发时间 | 2019 年 9 月（大二上） |
| 起点 | 刚学 Unity，跟着 siki 学院的 2D 坦克大战教程 |
| 技术栈 | Unity 2019.1.0f2、C#、2D 物理、UGUI |
| 规模 | 2 个场景、10 个脚本、约 7 MB 资源 |

**当时学到的东西**

- 第一次系统用 Prefab 和 `Instantiate` 做敌人/子弹的批量生成；
- 用 `Rigidbody2D` + `Collider2D` 处理坦克移动、子弹碰撞和砖墙破坏；
- 敌人 AI 的简单状态机：随机转向、朝玩家/老巢移动、到路口再决策；
- 用二维数组生成地图（砖墙/钢墙/水/草/空地）；
- 用单例 `PlayerManager` 管分数、生命和 UI；
- 第一次处理「暂停 / 选项 / 重新开始」这类游戏流程。

**现在回看**

- 代码是教程式写法，类名、变量名比较随意，但结构完整、能跑通；
- 场景切换和 UI 是早期做法，没有用后来常见的 ScriptableObject / 状态机框架；
- 这个项目之后才敢碰更大的 3D 和联机项目。

## 这是什么

一个俯视角 2D 坦克游戏：玩家坦克从底部出生，保护底部的鹰徽老巢，消灭不断刷新的敌方坦克。

敌人会从顶部三个出生点出现，砖墙可以被打穿，钢墙只能被强化子弹打掉，河流挡路、树林遮挡视线。老巢被击毁或生命耗尽就失败。

## 能干什么

- **直接玩**：Release 里是免安装包，解压运行 `TankBattle.exe`。
- **看完整流程**：开始界面 → 游戏 → 失败/胜利 → 重新开始。
- **改地图**：`MapCreation.cs` 用二维数组生成地图，改数组就能换布局。
- **改敌人**：`Born.cs` 里配置敌人 Prefab 和出生点，`Enemy.cs` 调移动速度和 AI 参数。
- **学习参考**：10 个脚本覆盖了角色控制、子弹、敌人、地图、计分、UI 的完整闭环。

## Quick Start

**直接玩**

1. 从 [Release](https://github.com/1053278842/U3D_TankBattle/releases) 下载 `TankBattle-1.0.0.exe`
2. 解压后运行 `TankBattle.exe`

**用 Unity 打开**

1. 安装 Unity **2019.1.0f2**（2019.3 / 2020.3 也能打开，会提示升级）
2. Unity Hub → Add → 选本仓库目录
3. 打开 `Assets/scenes/BeforeGame.unity`，点 Play

**命令行构建**

```powershell
.\build.ps1 -Unity "C:\Program Files\Unity\Hub\Editor\2019.1.0f2\Editor\Unity.exe"
```

产物在 `Build\TankBattle.exe`。

## 怎么玩

| 操作 | 说明 |
| --- | --- |
| `W` `A` `S` `D` / 方向键 | 移动坦克 |
| `空格` / `J` | 开火 |
| 消灭全部敌人 | 过关 |
| 老巢被毁 / 生命耗尽 | 失败 |

- 砖墙可以打穿，钢墙需要强化子弹（吃到道具后）。
- 河流不能过，树林会挡住视线但能穿过。
- 底部鹰徽是老家，被敌人打中就输。

## 工程结构

```
Assets/
├── scenes/            # BeforeGame（开始界面）、game（战斗）
├── Scripts/           # 10 个脚本
│   ├── player.cs          # 玩家移动/开火
│   ├── Enemy.cs           # 敌人 AI
│   ├── Bullect.cs         # 子弹
│   ├── Born.cs            # 敌人生成
│   ├── MapCreation.cs     # 地图生成
│   ├── Heart.cs           # 老巢
│   ├── PlayerManager.cs   # 分数/生命/UI
│   ├── Option.cs          # 选项/暂停
│   └── explosion.cs / AwakeDestory.cs
├── Prefab/            # 坦克、子弹、特效
├── Sprite/            # 砖墙、钢墙、水、草、鹰徽
└── Audio/             # 音效
```

## 怎么实现的

```mermaid
flowchart LR
    A["MapCreation<br/>二维数组生成地图"] --> B["Born<br/>定时生成敌人"]
    B --> C["Enemy AI<br/>移动 + 开火"]
    D["player<br/>WASD + 空格"] --> E["Bullect<br/>子弹碰撞"]
    E --> F{"命中?"}
    F -- 砖墙 --> G["销毁砖块"]
    F -- 敌人 --> H["加分 + 爆炸"]
    F -- 老巢 --> I["失败"]
    C --> J["PlayerManager<br/>生命/分数/UI"]
```

- 地图是 `MapCreation` 里的二维数组，数字对应砖/钢/水/草/空。
- 子弹是触发器，碰到墙/坦克后播放爆炸并销毁。
- 敌人用 `Rigidbody2D` 移动，定时随机换方向，遇到阻挡再重选。
- `PlayerManager` 是单例，负责分数、生命和 UI 文本。

## 文档

- [怎么运行](docs/getting-started.md)：Unity 版本、打开、构建、打包
- [实现原理](docs/architecture.md)：场景、脚本、物理与 AI
- [常见问题](docs/troubleshooting.md)：版本升级、输入无响应、构建失败
- [整理记录](docs/changes.md)：相对原工程的改动

## 说明

- 美术素材来自教程，版权归原作者，仓库仅作学习记录。
- 代码保留了 2019 年的写法，没有做现代化重构，方便对照当年的学习轨迹。
- 构建产物未签名，Windows 可能提示未知发布者。