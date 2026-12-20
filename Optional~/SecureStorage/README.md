# SecureStorage 已迁移到 GGData

[安装与迁移](https://github.com/gonglei007/GGFramework-GGData#安装与迁移) · [包说明](https://github.com/gonglei007/GGFramework-GGData/tree/612b956ad348851c8afccf3b1899fc3fa4f208ae/SecureStorage) · [迁移前的 Core 快照](https://github.com/gonglei007/GGFramework-Core/tree/3197cca882e5b6d23e3d75f1b9cdc185174902cc/Optional~/SecureStorage)

请保留原包 ID、命名空间、程序集和资源 GUID。旧工程可继续引用原先固定的提交。切换来源时替换原清单条目并刷新锁文件，避免同一包的两份源码同时导入。

实验性源码依赖 Persistence 0.1.0-preview.2 和 Android JNI。先备份整个存档目录。恢复旧包不会自动还原明文。请勿重复导入 iOS 插件。
