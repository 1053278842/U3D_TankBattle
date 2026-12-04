# 实现原理

## 场景

| 场景 | 内容 |
| --- | --- |
| `BeforeGame.unity` | 开始界面：标题、开始按钮、选项 |
| `game.unity` | 战斗场景：玩家、敌人出生点、地图、老巢、UI |

## 脚本

| 脚本 | 作用 |
| --- | --- |
| `player.cs` | 玩家移动、开火、无敌时间 |
| `Enemy.cs` | 敌人移动、随机转向、开火 |
| `Bullect.cs` | 子弹飞行、命中判定 |
| `Born.cs` | 敌人出生点，定时生成敌人 Prefab |
| `MapCreation.cs` | 用二维数组生成地图 |
| `Heart.cs` | 老巢血量、被毁后的失败处理 |
| `PlayerManager.cs` | 单例：分数、生命、UI |
| `Option.cs` | 选项/暂停 |
| `explosion.cs` | 爆炸动画，播完销毁 |
| `AwakeDestory.cs` | 通用「延迟销毁」 |

## 地图

`MapCreation` 里一个二维数组决定每个格子的类型：

| 值 | 类型 | 行为 |
| --- | --- | --- |
| 0 | 空地 | 可通过 |
| 1 | 砖墙 | 可被子弹打穿 |
| 2 | 钢墙 | 普通子弹无效 |
| 3 | 河流 | 不可通过 |
| 4 | 树林 | 可通过、遮挡视线 |

生成时按格子坐标 `Instantiate` 对应 Prefab。

## 移动与碰撞

- 玩家和敌人都挂 `Rigidbody2D`（`gravityScale = 0`）+ `BoxCollider2D`。
- 移动用 `transform.Translate` 或 `rb.MovePosition`，碰撞由物理引擎处理。
- 子弹是 `isTrigger` 的碰撞体，命中砖墙/敌人/老巢后触发爆炸并销毁。

## 敌人 AI

- 每隔一段时间随机换方向；
- 撞到墙或边界时重新选方向；
- 有概率朝玩家/老巢方向移动；
- 进入射程后开火。

## 计分与生命

`PlayerManager` 是单例：

- 击杀敌人加分；
- 玩家被击中扣生命，生命为 0 游戏结束；
- 老巢被毁直接失败；
- 分数和生命实时写到 UGUI 文本。

## 版本

`ProjectSettings/ProjectVersion.txt`：`2019.1.0f2`。