# 可选 Audio：Android 开发包验证

日期：2026-11-20；draft／未发布。以下为实际开发 APK 的验证范围，不代替发布包、实体设备、iPhone 或性能等价验收。[Windows 阶段](AudioValidation-20261120.md)保留其当时的范围。

消费包仍为 `com.gonglei.ggframework.core.audio@0.1.0-preview.1`，归档 SHA-256 `a00312bccbb5b89b65a9164ca73e68e7188b20e1badc588d73a8c3ff092bb879`。14 个包文件与规范源一致；本次只增加包外验证记录，不重打已固定归档。来源基础提交 `7e0fa45c3b514fde135d04f5449a2e0bc9202b4a` 不包含尚未提交的 Audio 增量。

Unity 6000.3.13f1、ARM64／IL2CPP 开发 APK 构建成功，0 错误、3 警告。实际 APK 387,859,666 字节，SHA-256 `cc4cd7dafb540fc1fae02821e1f66dcc914e56a38e282f776c3fbff745787fb7`。签名、16 KiB 对齐、2,538 个原型资源的逐字节核对及七模块 AOT 注册／实际 APK 组成检查通过，包含 AudioChannels。

私有 API 36 x86_64 模拟器通过 ARM64 转译运行原包；同一个 PID 4189 完成 22 份专项、1,069 项检查和十关普通／困难模式的 20 张截图，包含 20 项新音源检查。初次预期传输中断与后续 ADB 观察超时均保留，续接没有重启已运行的游戏。退出日志未发现原生崩溃、NullReference／MissingReference／ObjectDisposed 未处理标记，并记录无遗留 JNI 代理。

本轮运行耗时 1,449.65 秒，历史存储候选为 574.66 秒。归档时间戳显示差异主要集中在小伴重新登录专项（51 秒与 838 秒）；峰值分配分别为 459,096,150 与 459,055,668 字节。此为非受控归档诊断，未证明原因或性能等价；新音频专项在归档的秒级时间戳内完成，不能据此排除其他影响。

完整来源、八份固定预期、设置 API 序列化与外层原字节恢复、原始 APK／AOT 和原运行证据，见消费仓 RecoveryEvidence 中的 `ggframework-audio-android-build-c1-20261120.json`、`ggframework-audio-android-native-c1-20261120.json`、`ggframework-audio-native-phase-timing-c1-20261120.json` 和 `ggframework-audio-android-dev-seal-c1-20261120.json`。独立封存 `D:\Works\GGValidation\sticker-audio-android-20261120\Builds\GGFrameworkAudioAndroidDev-c1-20261120` 共 249 文件，清单摘要 `6422cdc1ad98f170453bcdcd9630feaa3f46e8f3cb75b161316dca3a8a12901d`；源码以既有 Windows 音频封存加明确 Android 开发构建器增量还原。

游戏继续保持十关／713 张贴纸，素材、JSON、UID 和语音业务策略未改变。正常发布配置正在另行构建；实体扬声器、麦克风、触摸、目标设备帧时间、正常登录后的完整发布体验及 iPhone 尚未验证。
