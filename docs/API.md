# API

## C# API

完整接入流程见 [UsingInYourMod](UsingInYourMod.md)。

### `WebBridge.ForUMM(modEntry, options)`

从 UnityModManager 的 `ModEntry` 创建 bridge。SDK 会读取 `modEntry.Path` 作为相对 `WebRoot` 的基准路径。

### `WebBridgeOptions`

| 字段 | 说明 |
| --- | --- |
| `ModId` | 必填。模组唯一 ID，用于端口分配和隔离。 |
| `DisplayName` | 展示名。 |
| `WebRoot` | 生产模式静态文件目录，默认 `webui/dist`。 |
| `PreferredPort` | 首选端口；为空时由 `ModId` 稳定计算。 |
| `DevServerUrl` | 开发模式打开的 Vite 地址。 |
| `Mode` | `Development` 或 `Production`。 |
| `OpenKey` | 文档化快捷键字段，具体监听由模组自己处理。 |
| `UseSteamOverlay` | 优先用 Steam Overlay 打开 URL。 |
| `RequireToken` | WebSocket 是否要求 session token。 |

### `[WebCommand]`

```csharp
[WebCommand("settings.save")]
public static object Save(SettingsDto dto)
{
    return new { ok = true };
}
```

命令支持：

- 无参数方法
- 单个 DTO 参数
- `WebCommandContext` 参数
- 返回普通对象或 `Task` / `Task<T>`

### `Emit(eventName, data)`

向所有已连接前端发送事件：

```csharp
bridge.Emit("level.loaded", levelInfo);
```

## TypeScript API

```ts
const bridge = createBridgeClient();
await bridge.connect();
await bridge.invoke("settings.save", data);
const unlisten = bridge.listen("level.loaded", handler);
bridge.disconnect();
```

## Wire Protocol

请求：

```json
{ "id": 1, "method": "game.getStatus", "params": {} }
```

成功响应：

```json
{ "id": 1, "result": { "playing": true } }
```

失败响应：

```json
{ "id": 1, "error": { "code": "unknown_command", "message": "Unknown command" } }
```

事件：

```json
{ "event": "game.beat", "data": { "beat": 128 } }
```
