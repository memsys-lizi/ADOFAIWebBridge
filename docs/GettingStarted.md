# Getting Started

## 目标

用 ADOFAIWebBridge 创建一个 ADOFAI 模组：C# 负责游戏逻辑，Web 前端负责 Steam Overlay UI。

如果你已经有自己的模组项目，优先阅读 [UsingInYourMod](UsingInYourMod.md)。

## C# 模组入口

```csharp
bridge = WebBridge.ForUMM(modEntry, new WebBridgeOptions
{
    ModId = "com.example.my-overlay",
    DisplayName = "My Overlay",
    WebRoot = "webui/dist",
    PreferredPort = 39800,
    DevServerUrl = "http://127.0.0.1:5173/",
    Mode = BridgeMode.Production,
    UseSteamOverlay = true,
    RequireToken = true
});

bridge.RegisterCommands(typeof(MyCommands));
bridge.Start();
```

打开 Steam Overlay：

```csharp
bridge.OpenSteamOverlay();
```

推送事件：

```csharp
bridge.Emit("game.beat", new { beat = 128 });
```

## 暴露 C# 命令

```csharp
public static class MyCommands
{
    [WebCommand("game.getStatus")]
    public static object GetStatus()
    {
        return new { playing = true, bpm = 180 };
    }
}
```

## 前端调用

```ts
import { createBridgeClient } from "@adofai-web-bridge/client";

const bridge = createBridgeClient();

const status = await bridge.invoke("game.getStatus");

bridge.listen("game.beat", (beat) => {
  console.log(beat);
});
```

## 生产构建

```powershell
pnpm --filter example-vite-vue build
dotnet build .\examples\BasicOverlayMod\BasicOverlayMod.csproj -c Release
```

示例模组会把 `web/example-vite-vue/dist` 复制到 `out/webui/dist`。
