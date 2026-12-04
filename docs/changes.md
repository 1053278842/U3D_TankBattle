# 整理记录

## 原始状态

`E:\Tankgame\Tankgame` 是一个 Unity 2019.1.0f2 工程，带完整缓存：

| 目录 | 大小 |
| --- | --- |
| Assets | 约 7 MB |
| Library | 约 120 MB |
| 合计 | 127 MB |

没有 README、文档和 Release。

## 这次做的

| 改动 | 说明 |
| --- | --- |
| 剔除缓存 | 删除 `Library/`、`Temp/`、`obj/`，仓库约 7 MB |
| `.gitignore` | 忽略 Unity 生成目录和构建产物 |
| `Assets/Editor/BuildTank.cs` | 命令行构建入口（BeforeGame → game） |
| `build.ps1` | 调 Unity batchmode 构建 |
| `Assets/Capture/CaptureDriver.cs`、`Assets/Editor/BuildCapture.cs` | 带 `-capture` 参数启动时逐帧截图，用于录 GIF |
| `README.md` | 落地页，含「开发时间与经验」 |
| `docs/` | 运行、原理、常见问题、本记录 |

## 没有改的部分

- 场景、脚本、预制体、素材、数值全部保持原样。
- 没有升级 Unity 版本，`ProjectVersion.txt` 仍是 `2019.1.0f2`。

## 备注

- GIF 由 `BuildCapture` 构建的版本运行 `-capture` 参数生成（40 帧，1280×720）。
- Release 的 exe 用的是同一个构建，正常启动不会触发截图脚本。