# Audio 已迁移到 GGAudio

在 `Packages/manifest.json` 的 `dependencies` 中替换原音频包的值，重新打开 Unity 并提交生成的 `packages-lock.json`。使用磁盘安装的项目可改选 GGAudio 根目录的 `package.json`。无需修改 C# 或程序集引用，避免同时安装两份源码。

```json
"com.gonglei.ggframework.core.audio": "https://github.com/gonglei007/GGFramework-GGAudio.git#v0.1.0-preview.2"
```

[独立预览版](https://github.com/gonglei007/GGFramework-GGAudio/releases/tag/v0.1.0-preview.2) · [音频使用说明](https://github.com/gonglei007/GGFramework-GGAudio#快速开始) · [历史 Windows 与 Android 记录](https://github.com/gonglei007/GGFramework-GGAudio/tree/v0.1.0-preview.2/Documentation~)

回退时恢复升级前的清单和锁文件。原 Demo 使用的 [Core 固定提交](https://github.com/gonglei007/GGFramework-Core/tree/10dcb4e05dfaed3fdb683028c5400360c44bd49d/Optional~/Audio)仍可安装。请勿再使用跟随 Core 主分支的音频路径。

## Play caller-owned clips

[复用声部并管理音乐暂停与续播](https://github.com/gonglei007/GGFramework-GGAudio#play-caller-owned-clips)

## Play transient audio

[临时片段的所有权与 PCM16 WAV](https://github.com/gonglei007/GGFramework-GGAudio#play-transient-audio)

## Run tests

[启用独立包的 15 项 Play Mode 测试](https://github.com/gonglei007/GGFramework-GGAudio#run-tests)
