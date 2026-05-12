# 在你的模组中使用

这份文档说明其他 ADOFAI/UMM 模组开发者如何把 ADOFAIWebBridge 接入自己的项目。

## 需要复制或引用的内容

第一版是源码模板，不发布 NuGet/npm。推荐做法：

1. 把 `src/ADOFAIWebBridge` 作为源码项目放进你的解决方案，或者直接引用它生成的 `ADOFAIWebBridge.dll`。
2. 把 `web/client/src/index.ts` 复制到你的前端项目，或把 `web/client` 作为 workspace 包引用。
3. 你的模组发布目录需要带上这些运行时 DLL：

```text
ADOFAIWebBridge.dll
EmbedIO.dll
Newtonsoft.Json.dll
Swan.Lite.dll
System.ValueTuple.dll
```

## 推荐目录

```text
YourMod/
  YourMod.dll
  Info.json
  ADOFAIWebBridge.dll
  EmbedIO.dll
  Newtonsoft.Json.dll
  Swan.Lite.dll
  System.ValueTuple.dll
  webui/
    dist/
      index.html
      assets/
```

## C# 接入

在 UMM 入口里创建 bridge：

```csharp
bridge = WebBridge.ForUMM(modEntry, new WebBridgeOptions
{
    ModId = "com.yourname.your-mod",
    DisplayName = "Your Mod",
    WebRoot = "webui/dist",
    PreferredPort = 39800,
    DevServerUrl = "http://127.0.0.1:5173/",
    Mode = BridgeMode.Production,
    UseSteamOverlay = true,
    RequireToken = true
});

bridge.RegisterCommands(typeof(YourCommands));
bridge.Start();
```

注册命令：

```csharp
public static class YourCommands
{
    [WebCommand("settings.get")]
    public static object GetSettings()
    {
        return new { volume = 80 };
    }

    [WebCommand("settings.save")]
    public static object SaveSettings(SaveSettingsArgs args)
    {
        return new { ok = true };
    }
}
```

打开 WebUI：

```csharp
if (Input.GetKeyDown(KeyCode.F8))
{
    bridge.OpenSteamOverlay();
}
```

C# 推事件：

```csharp
bridge.Emit("game.state", new
{
    scene = "Level",
    playing = true
});
```

## UMM 入口避坑

有些 UMM/游戏环境会在 `Load` 之前扫描模组导出类型。如果你的入口类公开字段直接使用 `WebBridge` 类型，可能出现依赖加载过早的问题。

稳妥做法：

- 在 `Main.Load` 最开始安装 `AssemblyResolve`，从 `modEntry.Path` 加载依赖。
- 或参考 `examples/BasicOverlayMod`，让入口层用反射加载 SDK。
- 真正的业务命令类仍然可以使用 `[WebCommand]`。

## 前端接入

安装或复制 TS client 后：

```ts
import { createBridgeClient } from "@adofai-web-bridge/client";

const bridge = createBridgeClient();

const settings = await bridge.invoke("settings.get");

bridge.listen("game.state", (state) => {
  console.log(state);
});
```

开发时，Vite 代理 `/rpc` 到 C#：

```ts
server: {
  proxy: {
    "/rpc": {
      target: "ws://127.0.0.1:39800",
      ws: true
    }
  }
}
```

生产时，把前端构建产物复制到 `webui/dist`。

## 开发和发布模式

开发模式：

```csharp
Mode = BridgeMode.Development
DevServerUrl = "http://127.0.0.1:5173/"
```

发布模式：

```csharp
Mode = BridgeMode.Production
WebRoot = "webui/dist"
```

开发模式需要运行 `pnpm dev`；发布模式不需要。
