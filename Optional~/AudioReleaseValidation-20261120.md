# 可选 Audio：发布配置组成与正常登录启动

2026-11-20；draft／未发布。此记录不表示完整发布包游戏体验或整个框架接入目标完成。[Windows](AudioValidation-20261120.md)与[Android 开发包](AudioAndroidValidation-20261120.md)的实际范围分别保留。

相同固定 Audio 包（SHA-256 `a00312bccbb5b89b65a9164ca73e68e7188b20e1badc588d73a8c3ff092bb879`）在 Unity 6000.3.13f1、Android ARM64／IL2CPP 正常发布配置构建通过，0 错误、3 警告。原正式构建器已恢复；7,998 个来源文件与游戏工作区逐项匹配，API 恢复后的设置与外层原字节恢复有各自备份。

原 APK 381,206,743 字节，摘要 `1ddfd4b6fa52362c4128b3fe36dfacadf82548694c678498459277de0d13db1c`。无损压缩后为 358,194,295 字节，摘要 `b7990738eba1ef8060a595e33671618d32fb4f147561b43bc9a741f7d489af10`，比上一存储候选优化包增加 4 KiB。两包均通过签名／16 KiB 对齐；保留条目解码字节相同、未删原生 Sprite，2,538 个资源、四场景／十关保持。最终优化包另验实际七模块 AOT、原生二进制及元数据组成通过。内部测试签名不代表商店发布签名。

私有 API 36 AVD 实际安装最终字节相同的 APK，普通启动无验证参数，run-as 被拒绝。PID 7726 的原生截图显示 Reference 品牌／纸面／背景和中文登录页，密码遮挡、显示、恢复遮挡及合成输入实际清空已查看。没有提交登录凭据。首次 Back／Escape 清理尝试未清空，失败截图保留；最终使用焦点提交方式确认空字段。完成后只停止该 QA 应用，未清数据。

消费仓收据为 RecoveryEvidence/ggframework-audio-release-c1-20261120.json、ggframework-audio-release-startup-c1-20261120.json 和 ggframework-audio-release-seal-c1-20261120.json。独立封存 `D:\Works\GGValidation\sticker-audio-android-20261120\Builds\GGFrameworkAudioRelease-c1-20261120` 共 77 文件，清单摘要 `8f44b8b72ebcffe15334a504f77f5f971d7776bf2b684feff5c167e1a28cbbd4`。当前规范模块与消费集成都未提交／推送，不把基础提交视为包含所有新增源码。

待验：授权测试会话下的完整发布体验；开发包小伴重登录慢段的受控复验；实体设备的帧时间、音频、麦克风与触摸，以及 iPhone。本批没有更改产品规则、素材或旧档路径，没有重生成预期或更新固定 Core 主包。
