# 可选 Audio：Windows 接入验证

日期：2026-11-20；状态：draft、未发布。此记录覆盖本次 Windows 阶段，Android 新组合仍在构建，不证明整个游戏框架接入已完成。

来源基础提交为 `7e0fa45c3b514fde135d04f5449a2e0bc9202b4a`，实际 Audio 为该检出未提交的新增可选源码。消费包 `com.gonglei.ggframework.core.audio-0.1.0-preview.1.tgz` SHA-256 为 `a00312bccbb5b89b65a9164ca73e68e7188b20e1badc588d73a8c3ff092bb879`，14 个归档文件已与规范源逐字节核对。默认 Core 包不启用它，既有缓存／队列主包未更新。

Unity 6000.3.13f1、Windows：隔离工程 `D:\Works\GGValidation\audio-core-tests-20261120` 的 `results.xml` 记录 10/10 PlayMode 契约通过，覆盖原生 AudioSource 复用、音乐暂停续播、独立音效／音乐开关、焦点与后台组合、输出音量及实例释放。没有使用 mock 音源，不据此声称其他 Unity 版本已验证。

实际游戏候选 `D:\Works\GGValidation\sticker-audio-20261120` 的 Windows 开发 Player 在 720×1280 和 390×844 各通过 22 份专项报告、1,069 项检查，含 20 项新音源检查、十关普通／困难模式的 20 张截图。两轮耗时为 257.5941953 秒及 301.142286 秒。构建输入摘要为 `e99ad594e6c40f12a29cc7eb0d68e0615794e6381bd07d59ff784e7ff544dba4`，实际 `GGFramework.Core.Audio.Runtime.dll` 摘要为 `8bd6a47e6cdb3d268c37dd38ee3a79ba13284ac47e9c1f83289dc5443b40dace`。

来源及明细保存在消费仓 `RecoveryEvidence/ggframework-audio-windows-c1-20261120.json`、`ggframework-audio-package-c1-20261120.json` 和 `ggframework-audio-identity-guards-c1-20261120.json`。9 项构建身份检查通过且全部注入字节已恢复；1,196 项当前源码／资源／包输入与测试候选一致。消费仓检出基础提交为 `2b54b91d06289f871c6ab03304dbfbe71fafad69`，当前集成也尚未提交，不能把这两个基础提交单独当作可复现的新功能提交。

游戏的采样音效、背景音乐、合成参数、素材加载和释放、音量目录、语音打断策略保持游戏所有。检查证明原生解码与播放状态／时间线；没有完成实体扬声器、麦克风、物理触摸、iPhone 或当前新音频组合的 Android／发布包验收。游戏仍为 5 本贴纸书、5 个造景、713 张贴纸，未同步新的产品规则或重生成预期。
