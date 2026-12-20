# mslx-plugin-kajiuli-qqbot

MSLX 的 QQ 官方机器人插件。群聊 @ 机器人就能查服务器状态、开服/停服/重启、下发命令、聊天互通，开服/停服/崩溃/玩家进出会播报到群或频道。

走 QQ 开放平台的 WebSocket 长连接，**不需要公网 IP，也不用配回调地址**。

## 目录

```
MSLXPluginEntry.cs          插件入口
Core/QqConfig.cs            配置模型 + config.json 读写
Core/QqApi.cs               access_token 缓存、群/单聊/频道发消息
Core/QqGateway.cs           WebSocket 网关（Hello/鉴权/心跳/Resume/重连）
Core/BotRuntime.cs          运行态：日志、消息路由、播报、最近会话
Core/Stores.cs              QQ openid ↔ 游戏名 绑定
Core/ServerHub.cs           MSLX 实例事件接入（启停/崩溃/日志/玩家）
Core/Commands.cs            指令实现与文案
Core/MessageRouter.cs       事件分发
Controllers/QqController.cs 面板接口
Frontend/                   Vue 面板页（构建产物打进 dll）
```

## 构建

前端：

```powershell
cd Frontend
npm install --legacy-peer-deps
npm run build
```

> 注意：npm 里 `vite-plugin-css-injected-by-js@5` 要求 vite>8，这里用 vite 7，所以必须加 `--legacy-peer-deps`。

后端（Release 会把依赖 ILRepack 合并成单个 dll）：

```powershell
dotnet build -c Release
```

产物：`bin/Release/net10.0/MSLX.Plugin.KajiuliQqBot.dll`，丢进
`MSLX-Desktop\MSLXData\DaemonData\Plugins\` 后重启 MSLX。

本机没有全局 dotnet，用用户目录的 SDK：
`C:\Users\Admin\.dotnet\dotnet.exe`

## 用起来

1. 去 [q.qq.com](https://q.qq.com) 建机器人，拿到 **AppID / AppSecret**（沙箱环境也能连）。
2. 面板左侧「QQ 机器人」→ 填 AppID / AppSecret → 保存并连接。日志里看到「QQ 机器人已上线」就通了。
3. 把机器人拉进群，@ 它发「帮助」，群里出现回复即可。
4. 在群里发「绑定群 <服名>」把这台服接上；或者从面板「最近会话」里复制群 openid 填进「服务器」。
5. 想锁管理权限：在群里 @ 它发「我是谁」，把自己的 openid 填进「服主 openid」。

## 指令

| 指令 | 说明 |
| --- | --- |
| 状态 | 所有实例在线情况 |
| 玩家 <服名> | 在线玩家 |
| 绑定 <玩家名> / 解绑 / 我是谁 | QQ 账号与游戏名绑定 |
| 同步码 | 查当前群/频道对应服的同步码 |
| 绑定群 <服名> / 绑定频道 <服名> | 把当前群/频道接给某台服（加「取消」解绑） |
| 开服 / 停服 / 重启 <服名> | 仅服主 |
| 执行 <服名> <命令> | 仅服主，原版命令不带 `/` |
| 说话 <服名> <内容> | 往游戏聊天栏发一句 |
| `/time set day` | 在群里 @ 机器人直接发原版命令（仅服主） |
| `/summon zombie ~ ~ ~ x5` | 末尾 `x5` 连发 5 次，最大 100 |

## 几个必须知道的限制

- **群消息只有 @ 机器人才收得到**，所以「QQ 群 → 游戏」的聊天互通只能转发 @ 它的那些句子。
- **群主动消息额度很低**（每月 4 条量级），播报（开服/停服/进出）长期用建议填一个 **频道 ID**，走 QQ 频道消息，额度稳定。
- 被动回复要在 5 分钟内、同一条消息最多回 5 条；插件已做 `msg_seq` 递增。
- 默认订阅 `群与单聊 (1<<25) | 频道@ (1<<30)`。频道私信 `1<<12` 需要先在开放平台申请权限，没权限勾了会连不上。

## 数据

插件数据目录（MSLX 分配）下：

- `config.json`：AppID/AppSecret、服主、实例绑定、事件开关
- `bindings.json`：QQ openid ↔ 游戏名
