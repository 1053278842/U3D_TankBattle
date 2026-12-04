# 常见问题

## Unity 打开提示版本不一致

工程是 Unity **2019.1.0f2**。2019.3 / 2020.3 打开会提示升级资源，点「继续」一般能跑；升级不可逆，建议先备份。

## 运行后坦克不动

- 确认游戏窗口有焦点（点一下窗口）；
- 输入用的是旧 Input Manager，检查 `Project Settings → Player → Active Input Handling` 是否为 `Input Manager (Old)`。

## 敌人不刷新

`Born` 脚本挂在出生点上，检查场景里三个出生点是否都启用了，以及 `enemyPrefablist` 是否为空。

## 构建报错找不到 `BuildTank`

确认 `Assets/Editor/BuildTank.cs` 存在，并且在 `Editor` 目录下；首次打开工程等 Unity 编译完再构建。

## 构建返回 110

Unity 没有许可证，打开 Unity Hub 登录并激活 Personal 许可证。

## 打包后打不开

`TankBattle.exe` 必须和 `TankBattle_Data`、`UnityPlayer.dll`、`MonoBleedingEdge` 放在一起。

## 画面是黑边 / 比例不对

游戏默认 16:9。窗口被拉伸时左右会出现黑边，属于正常现象；在 Player Settings 里可以改默认分辨率。