# ADOFAIWebBridge

ADOFAIWebBridge 是给 ADOFAI UnityModManager 模组使用的 WebUI 桥接 SDK。它让开发者用 C# 写游戏逻辑，用 Vite / Vue / TypeScript 写 Steam 叠加层 UI，并通过类似 Tauri 的 `invoke/listen` 模式通信。

## 给使用者

如果你要在自己的模组里接入这套能力，先看：

- [在你的模组中使用](docs/UsingInYourMod.md)
- [API 文档](docs/API.md)
- [开发调试](docs/Development.md)
- [仓库结构说明](docs/RepositoryLayout.md)

最小心智模型：

```text
你的 UMM Mod
  引用 ADOFAIWebBridge.dll
  启动本地服务器
  注册 C# 命令
  按快捷键打开 Steam Overlay

你的 WebUI
  Vite/Vue/React/Svelte 都可以
  使用 TS client 的 invoke/listen
  开发时走 Vite HMR
  发布时构建到 webui/dist
```

## 仓库结构

```text
src/ADOFAIWebBridge       C# SDK 源码
web/client                TypeScript 前端客户端
web/example-vite-vue      Vite + Vue 示例前端
examples/BasicOverlayMod  可运行的 UMM 示例模组
docs                      文档
```

根目录的 `package.json` / `pnpm-workspace.yaml` 是为了同时管理 `web/client` 和示例前端；`.sln` 是为了同时构建 SDK 和示例模组。

## 快速验证

```powershell
dotnet build .\ADOFAIWebBridge.sln -c Release
pnpm install
pnpm build
```

示例模组默认是生产模式，可以直接从游戏里打开已构建的 `webui/dist`。从 Steam 启动 ADOFAI，启用 `Basic Overlay Mod`，按 `F8` 打开 WebUI。

## 能力

- 本地 HTTP/WebSocket 服务
- 生产模式托管 `webui/dist`
- 开发模式打开 Vite dev server
- 前端 `invoke()` 调 C# 命令
- C# `Emit()` 推事件给前端
- Steam Overlay 打开 WebUI
- `ModId` 端口隔离
- localhost-only + session token

## 许可

MIT
