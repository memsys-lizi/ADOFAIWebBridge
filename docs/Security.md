# Security

ADOFAIWebBridge 面向本地 Steam Overlay WebUI，不是公网服务。

## 默认安全策略

- 只监听 `127.0.0.1`
- WebSocket 只接受本机连接
- 默认启用随机 session token
- 不修改 hosts
- 不监听 `0.0.0.0`

## Token

`bridge.OpenSteamOverlay()` 会给 URL 附加：

```text
?bridgeToken=<random>
```

前端 client 会把它转成：

```text
ws://host/rpc?token=<random>
```

token 不匹配时，WebSocket 连接会被关闭。

## 命令设计建议

不要暴露危险命令：

- 任意文件读写
- 任意进程启动
- 任意 shell 命令
- 未校验的下载和执行

所有命令都应是明确的、受控的业务动作。
