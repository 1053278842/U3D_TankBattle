# 怎么运行

## 环境

| 项目 | 要求 |
| --- | --- |
| 直接玩 | Windows 10 / 11，64 位 |
| 打开工程 | Unity 2019.1.0f2（2019.3 / 2020.3 会提示升级） |
| 构建 | Unity 编辑器 + Windows Build Support |

## 直接玩

1. 从 [Release](https://github.com/1053278842/U3D_TankBattle/releases) 下载 `TankBattle-1.0.0.exe`
2. 双击解压到一个文件夹
3. 运行 `TankBattle.exe`

## 用 Unity 打开

1. Unity Hub → `Add` → 选本仓库根目录
2. 首次打开会导入 `Assets`（约 7 MB）
3. 打开 `Assets/scenes/BeforeGame.unity`
4. 点 `Play`

从开始界面点「开始游戏」进入战斗场景。

## 命令行构建

```powershell
.\build.ps1 -Unity "C:\Program Files\Unity\Hub\Editor\2019.1.0f2\Editor\Unity.exe"
```

脚本会调用：

```
Unity.exe -batchmode -quit -projectPath . -executeMethod BuildTank.BuildWindows -buildTarget Win64 -logFile build.log
```

产物：`Build\TankBattle.exe` + `TankBattle_Data`。

## 打包成免安装 exe

把 `Build` 目录用 7-Zip 打成自解压包，`RunProgram` 填 `TankBattle.exe` 即可。

## 目录

```
Assets/           工程资源
ProjectSettings/  工程设置（Unity 版本）
Packages/         包依赖
build.ps1         构建脚本
docs/             文档
```