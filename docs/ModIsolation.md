# Mod Isolation

多个模组同时使用 ADOFAIWebBridge 时，必须遵守隔离规则。

## ModId

每个模组必须有唯一 `ModId`：

```text
com.author.mod-name
```

SDK 会用 `ModId` 稳定计算默认端口。如果端口被占用，会从首选端口向后探测。

## 命令命名

单个模组独立服务器中可以使用短命令名：

```text
settings.save
game.getStatus
```

为了方便未来迁移到共享宿主，建议带上模块前缀：

```text
myMod.settings.save
myMod.game.getStatus
```

## Steam Lobby Metadata

如果模组使用 Steam Lobby，metadata key 必须命名空间化：

```text
myMod.version
myMod.mode
```

不要写通用 key，例如 `version`、`owner`、`mode`。

## 静态资源

每个模组使用自己的 `webui/dist`。不要把多个模组的前端构建产物放到同一个目录。
