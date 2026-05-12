# Development

## 推荐开发模式

开发时不要让 SDK 托管前端构建产物，而是直接打开 Vite：

```text
Steam Overlay -> http://127.0.0.1:5173/
Vite /rpc proxy -> ws://127.0.0.1:39800/rpc
C# SDK -> EmbedIO WebSocket
```

`web/example-vite-vue/vite.config.ts` 已包含代理：

```ts
proxy: {
  "/rpc": {
    target: "ws://127.0.0.1:39800",
    ws: true
  }
}
```

前端代码始终连接同源 `/rpc`：

```ts
const bridge = createBridgeClient();
```

## 命令

```powershell
pnpm install
pnpm dev
```

示例模组默认是生产模式。开发前端时，把 `examples/BasicOverlayMod/Main.cs` 中的配置改为：

```csharp
Set(options, "Mode", Enum.Parse(modeType, "Development"));
```

游戏中按 `F8`，SDK 会打开 `DevServerUrl`。URL 中会带上 `bridgeToken`，前端 client 会把它转成 WebSocket 的 `token` 参数。

## 生产模式

将 `Mode` 改成 `BridgeMode.Production`，然后构建前端：

```powershell
pnpm --filter example-vite-vue build
dotnet build .\examples\BasicOverlayMod\BasicOverlayMod.csproj -c Release
```

SDK 会托管 `webui/dist`，并支持 SPA fallback。
