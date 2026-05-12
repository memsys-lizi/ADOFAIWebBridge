# ADOFAIWebBridge

ADOFAIWebBridge 是给 ADOFAI/UnityModManager 模组使用的 WebUI Bridge。它提供：

- `src-cs/ADOFAIWebBridge`：C# SDK，目标框架 `net481`。
- `src`：Vite + Vue + TypeScript WebUI 工程。
- WebSocket RPC：前端 `invoke`，C# `RegisterCommand`。
- C# 到前端事件推送：C# `Emit`，前端 `listen`。

## 安装依赖

```powershell
cd E:\Documents\.NET\ADOFAIWebBridge\src
pnpm install
```

## 开发前端

先让你的模组启动 Bridge，再启动 Vite：

```powershell
$env:VITE_BRIDGE_PORT="39800"
pnpm dev
```

`VITE_BRIDGE_PORT` 要和模组里的 `PreferredPort` 一致。

## 构建前端

```powershell
cd E:\Documents\.NET\ADOFAIWebBridge\src
pnpm build
```

使用方模组把这个目录复制到自己的输出目录：

```text
ADOFAIWebBridge\src\dist -> Mods\YourMod\webui\dist
```

## C# 接入

源码工程引用：

```xml
<ProjectReference Include="..\ADOFAIWebBridge\src-cs\ADOFAIWebBridge\ADOFAIWebBridge.csproj" PrivateAssets="all" />
```

包引用：

```xml
<PackageReference Include="ADOFAIWebBridge" Version="0.1.0" />
```

基础用法：

```csharp
var bridge = WebBridge.ForUMM(modEntry, new WebBridgeOptions
{
    ModId = "com.example.your-mod",
    DisplayName = "Your Mod",
    PreferredPort = 39800,
    WebRoot = Path.Combine(modEntry.Path, "webui", "dist"),
    DevServerUrl = "http://127.0.0.1:5173/",
    Mode = BridgeMode.Production
});

bridge.RegisterCommand("yourMod.getStatus", _ => new { ready = true });
bridge.Start();
```

## 前端调用

```ts
const result = await bridge.invoke("yourMod.getStatus")

bridge.listen("yourMod.changed", data => {
  console.log(data)
})
```

## 打包

```powershell
cd E:\Documents\.NET\ADOFAIWebBridge
dotnet pack .\src-cs\ADOFAIWebBridge\ADOFAIWebBridge.csproj -c Release
```
