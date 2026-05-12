# Repository Layout

根目录保留这些文件是为了让 SDK、示例模组和前端客户端能一起构建。

```text
ADOFAIWebBridge.sln      .NET 解决方案
package.json             pnpm workspace 根脚本
pnpm-workspace.yaml      前端 workspace 配置
pnpm-lock.yaml           锁定前端依赖版本
src/                     C# SDK
web/                     TypeScript client 和示例前端
examples/                可运行示例模组
docs/                    文档
```

## 开发者通常只关心什么

如果只是使用 SDK：

- 看 `docs/UsingInYourMod.md`
- 引用或复制 `src/ADOFAIWebBridge`
- 复制或引用 `web/client`

如果想跑示例：

- 构建 `examples/BasicOverlayMod`
- 运行 `web/example-vite-vue`

## 为什么不把所有东西放进一个 src

ADOFAIWebBridge 同时包含 C# SDK、前端 client、示例模组、示例 WebUI。分开目录能避免开发者误把示例代码当作 SDK 核心。
