# GGFramework Core

GGFramework 的共享基础库，以独立 UPM 包维护单例、协程与任务、对象池、状态机、事件总线、主线程派发及通用工具；零第三方依赖。

[![Unity 2021.3+](https://img.shields.io/badge/Unity-2021.3%2B-222222?logo=unity)](https://github.com/gonglei007/GGFramework-Core/blob/v0.3.0/package.json) [![Core v0.3.0](https://img.shields.io/badge/Core-v0.3.0-15803d)](https://github.com/gonglei007/GGFramework-Core/tree/v0.3.0) [![Core v0.4.0-preview.3](https://img.shields.io/badge/Core-v0.4.0--preview.3-2563eb)](https://github.com/gonglei007/GGFramework-Core/tree/v0.4.0-preview.3)

**[发布状态](https://github.com/gonglei007/GGFramework-Docs/blob/main/roadmap/package-status.md#core)**　主包稳定版为 `v0.3.0`，Demo 使用预览版。`1.0.0` 候选待放行，存档与安全存储已迁至 GGData，音频由 GGAudio 独立维护。

## 项目导航

[Demo 体验](https://github.com/gonglei007/GGFramework-Demo) · [架构文档](https://github.com/gonglei007/GGFramework-Docs) · **Core** · [GGData](https://github.com/gonglei007/GGFramework-GGData#快速开始) · [GGAudio](https://github.com/gonglei007/GGFramework-GGAudio#快速开始) · [GGResource](https://github.com/gonglei007/GGFramework-GGResource) · [GGNetwork](https://github.com/gonglei007/GGFramework-GGNetwork) · [GGUI](https://github.com/gonglei007/GGFramework-GGUI) · [GGUser](https://github.com/gonglei007/GGFramework-GGUser)

> **先体验整体框架**：[打开独立 Demo](https://github.com/gonglei007/GGFramework-Demo#快速开始)，体验资源、HTTP、UI、用户 SDK 与 Lua 的集成流程。[操作指南](https://github.com/gonglei007/GGFramework-Demo/blob/main/documents/showcase-guide.md) · [验收记录](https://github.com/gonglei007/GGFramework-Demo/blob/main/documents/showcase-verification.md)。

## 模块关系

Core 是五个 Unity 工程共同引用的基础层。各工程按自己的 manifest 固定版本；当前稳定发布为 **v0.3.0**，Demo 体验使用预览标签 **v0.4.0-preview.3**，其他模块的实际锁定版本见对应模块的 README。模块业务代码和第三方适配实现由各自仓库维护。

完整依赖图、工程锁定版本和源码副本边界由[架构文档中心](https://github.com/gonglei007/GGFramework-Docs#模块关系)统一维护。 [框架迭代计划与当前任务](https://github.com/gonglei007/GGFramework-Docs/blob/main/roadmap/project-milestone-backlog.md)

## 快速开始

| 要体验的功能 | 版本 | 下一步 |
| --- | --- | --- |
| 事件总线、对象池、状态机、协程与主线程派发 | 稳定版 `v0.3.0` | 按下方示例发布一个事件，在 Console 查看结果。 |
| 缓存、请求队列与代次令牌 | Demo 固定的 `v0.4.0-preview.3` | [缓存与队列 API](Documentation~/resource-management.md) · [代次令牌 API](Documentation~/generation-token.md) · [运行测试](#运行测试) |
| 旧网络 UTF-8 GZip 文本 | `v0.4.0-preview.3` | [GZip API](#040-preview3gzip-文本编解码) |
| 音频声部与存档文件 | GGAudio 和 GGData Persistence | [音频安装与测试](https://github.com/gonglei007/GGFramework-GGAudio#快速开始) · [Persistence 安装与测试](https://github.com/gonglei007/GGFramework-GGData#快速开始) · [Demo 操作](https://github.com/gonglei007/GGFramework-Demo/blob/main/documents/optional-core-showcase.md) |

1. 安装 Git，并确保 Unity Hub 启动的编辑器能找到 Git。Core 包声明最低 Unity **2021.3**，统一体验工程使用 **6000.7.0f1**。
2. 将下列依赖条目合并到现有 Unity 工程的 `Packages/manifest.json`，等待 Package Manager 完成解析：

```json
{
  "dependencies": {
    "com.gonglei.ggframework.core": "https://github.com/gonglei007/GGFramework-Core.git#v0.3.0"
  }
}
```

3. 创建 `CoreHello.cs` 并挂到场景对象，播放后 Console 输出 `1`：

```csharp
using UnityEngine;
using GGFramework.Core;

public sealed class CoreHello : MonoBehaviour
{
    private void Start()
    {
        var events = new EventBus();
        events.Subscribe<int>(value => Debug.Log(value));
        events.Publish(1);
    }
}
```

4. 通过[独立 Demo](https://github.com/gonglei007/GGFramework-Demo#快速开始)运行对象池、状态机和主线程回调示例；包测试的开启方式见[运行测试](#运行测试)。[版本变更](CHANGELOG.md)记录各次发布；稳定接入示例固定使用已发布标签。

## Phase 1 范围

仅纳入**零第三方依赖**的基础类，可独立编译、不与任何消费方工程耦合：

| 类 | 命名空间 | 规范来源 | 说明 |
|---|---|---|---|
| `Singleton<T>` / `SingletonLifetime` | 全局 | GGUser 版 | 含非泛型 `SingletonLifetime.IsQuitting`，修复每个闭合泛型各持独立退出标志导致的幽灵对象问题 |
| `CoroutineUtil` | 全局 | 四仓库一致 | 协程封装，依赖 `Singleton<CoroutineUtil>` |
| `TaskSystem` / `GTask` | `GGFramework.GGTask` | GGNetwork 版 | 线程/任务管理 |

**不纳入 Core**（含第三方耦合；Phase 3 已定案：改为「副本对齐」而非拆为可选子程序集，详见 `GGFramework-Docs` 的 ADR-0003）：`GameDebugger`（耦合 CodeStage.AdvancedFPSCounter）、旧 ZIP 归档接口（耦合 SharpZipLib）、`UIAdaptor`/`LogAdaptor`（命名空间专属 + SimpleJson 依赖）。日志和第三方集成由宿主管理。GGNetwork 与 GGUI 使用 Unity 日志，Demo 的旧 `GameDebugger` 继续服务 Prefab 和 Lua。纯 UTF-8 GZip 文本由 Core 的 `GZipText` 提供。

## v0.2.0 增补：对象池 / 状态机 / 事件总线

面向贴纸游戏 Unity 移植暴露出的通用需求（详见 `GGFramework-Docs` 的 `roadmap/sticker-game-unity-porting.md` §4.1.3），在 Core 增补三个**零第三方依赖**的基础模块，统一位于 `GGFramework.Core` 命名空间（避开 `UnityEngine.Pool.ObjectPool<T>`、`MonsterLove.StateMachine` 等类型的二义性）：

| 类 | 文件 | 说明 |
|---|---|---|
| `Pool<T>` | `Runtime/ObjectPool.cs` | 泛型对象池（纯 POCO）：工厂委托创建，取出/归还触发 `onGet`/`onRelease` 重置回调，支持预热与 `maxSize` |
| `GameObjectPool` | `Runtime/ObjectPool.cs` | GameObject 专用池：基于预制体克隆，取出 `SetActive(true)`、归还挂回池根；EditMode 下用 `DestroyImmediate` 销毁 |
| `StateMachine<TState>` | `Runtime/StateMachine.cs` | 枚举驱动的轻量 FSM：`Configure` 注册进入/退出/更新回调、`ChangeState`、`Update(dt)` 转发、转移守卫；对标替代 GGUser 借用的第三方 MonsterLove |
| `EventBus` | `Runtime/EventBus.cs` | 类型安全发布/订阅：`Subscribe<T>`/`Unsubscribe<T>`/`Publish<T>`，快照派发（订阅者去重、派发中改订阅安全、单处理器异常隔离）；实例化设计便于测试，可由消费方用 `Singleton<T>` 包装为全局单点 |

> v0.2.0 为**纯加法**变更，不改动既有 `Singleton`/`CoroutineUtil`/`TaskSystem`，因此仍锁定 `#v0.1.1` 的消费方不受影响；需要三件套的工程可将 UPM 引用升到 `#v0.2.0`。

## v0.3.0 增补：主线程派发 / 平台路径 / 通用工具

从业务项目（WJSanGuo2）提炼出的三项**零第三方依赖**通用基础设施，填补 Core 现有能力空白，统一位于 `GGFramework.Core` 命名空间：

| 类 | 文件 | 说明 |
|---|---|---|
| `MainThreadDispatcher` | `Runtime/MainThreadDispatcher.cs` | 主线程派发器：静态 `ConcurrentQueue<Action>` + MonoBehaviour 每帧泵，`Post`（在主线程立即执行、否则入队）/`Enqueue`/`ProcessQueue`（异常隔离）/`IsMainThread`/`PendingCount`；派发 API 全静态，EditMode 测试无需 GameObject 即可驱动。修正原版仅靠静态字段初始化器捕获主线程 ID 的隐患 |
| `PersistentPathResolver` | `Runtime/PersistentPathResolver.cs` | 跨设备可写持久化路径解析：`IsDirectoryWritable` 写探针、Android 分区存储下 `Internal`/`External` 回退、best-first 的 `Candidates`/`Best`、`FileExists`；编辑器与非 Android 回退 `Application.persistentDataPath` |
| `FormatUtil` | `Runtime/FormatUtil.cs` | 通用格式化/编码纯函数：`DataSize`（字节→"1.5 MB"）、`UnixTimestampMs`、`Md5Hex`（小写 32 位十六进制） |
| `NetUtil` | `Runtime/NetUtil.cs` | 通用网络纯函数：`HostFromUrl`、`ResolveHostAddress`（带超时的同步 DNS）、`Sign`（查询参数按 key 排序后 MD5 签名）；已剔除原版的 MonoBehaviour 基类、SimpleJson 依赖与业务/编辑器专属方法 |

> v0.3.0 新增上述基础设施，并包含下文的任务系统兼容性修复，保留既有公开 API。已发布稳定标签 `v0.3.0`；Demo 体验现固定到 `v0.4.0-preview.3`，锁定旧版本的其他消费方不受影响。完整变更见 [CHANGELOG](CHANGELOG.md)。

## 目录结构

```
GGFramework-Core/            (仓库根即包根)
├── package.json
├── Runtime/
│   ├── GGFramework.Core.Runtime.asmdef
│   ├── Singleton.cs
│   ├── CoroutineUtil.cs
│   ├── TaskSystem.cs
│   ├── ObjectPool.cs        (Pool<T> / GameObjectPool)
│   ├── StateMachine.cs      (StateMachine<TState>)
│   ├── EventBus.cs          (EventBus)
│   ├── MainThreadDispatcher.cs   (MainThreadDispatcher)
│   ├── PersistentPathResolver.cs (PersistentPathResolver)
│   ├── FormatUtil.cs        (FormatUtil)
│   ├── NetUtil.cs           (NetUtil)
│   ├── BudgetedResourceCache.cs (加权 LRU 与范围保护，预览版)
│   └── ResourceRequestQueue.cs  (请求准入与取消租约，预览版)
├── Tests/
│   ├── GGFramework.Core.Tests.asmdef   (EditMode, UNITY_INCLUDE_TESTS)
│   ├── CoreStructureTests.cs
│   ├── SingletonLifetimeTests.cs
│   ├── GTaskTests.cs
│   ├── TaskSystemTests.cs
│   ├── ObjectPoolTests.cs
│   ├── StateMachineTests.cs
│   ├── EventBusTests.cs
│   ├── MainThreadDispatcherTests.cs
│   ├── PersistentPathResolverTests.cs
│   ├── FormatUtilTests.cs
│   ├── NetUtilTests.cs
│   ├── ResourceManagementScenarios.cs (NUnit / SDK 共享契约)
│   └── ResourceManagementTests.cs
├── Tests~/ResourceContracts/ (独立 SDK 测试入口，Unity 忽略)
└── Documentation~/resource-management.md (资源管理接入契约)
```

## 存放位置与接入方式

本包为**独立仓库**（`GGFramework-Core`），仓库根即 UPM 包根，与任何消费方工程解耦，是纯加法、可逆的"安全基础层"。

消费方经 UPM git URL 引用（仓库根即包根，无需 `?path=`）。Demo 固定使用预览标签 **v0.4.0-preview.3**；开发者只需安装 Git 并克隆 Demo，Unity Package Manager 会自动获取 Core，无需同级检出本仓库。其他模块维持各自 manifest 中的版本声明。

```json
"com.gonglei.ggframework.core": "https://github.com/gonglei007/GGFramework-Core.git#v0.3.0"
```

## 运行测试

包内 `Tests/` 是 UPM 包测试程序集，**默认不会被消费工程编译/运行**。要在某工程里执行 Core 的 EditMode 测试，须在该工程的 `Packages/manifest.json` 中把本包加入 `testables`：

```json
{
  "dependencies": {
    "com.gonglei.ggframework.core": "https://github.com/gonglei007/GGFramework-Core.git#v0.3.0"
  },
  "testables": [ "com.gonglei.ggframework.core" ]
}
```

随后在 Test Runner 窗口或用命令行 `-runTests -testPlatform EditMode` 运行包测试。`v0.4.0-preview.3` 包含 115 项 EditMode 测试，覆盖代次令牌和 GZip 文本编解码。使用 Demo 的固定标签可验证实际消费版本。

Demo 已启用 `testables`，可直接用它运行固定预览版本的包测试。需要修改 Core 源码时，开发者可以自行将依赖临时改为本地路径；对于 `GGFramework/<消费仓库>/<Unity工程>/Packages/manifest.json` 的同级仓库布局，该路径为 `file:../../../GGFramework-Core`（Unity 从 `Packages` 目录解析），默认发布配置不使用本地路径。

资源缓存 / 队列也提供不依赖 Unity 的独立入口，需要 .NET 10 SDK。在 Core 仓库根目录运行：

```powershell
dotnet run --project "Tests~/ResourceContracts/ResourceContracts.csproj" --configuration Release
```

此入口只运行两项新增基础设施的 38 个契约场景，不替代全量 Unity 回归。[独立测试说明](Tests~/ResourceContracts/README.md)列出环境与退出码，[资源接入文档](Documentation~/resource-management.md)说明宿主边界。

### Demo 集成修复

任务系统现在会在宿主销毁时退出后台队列循环，`Init` 重复调用不会创建多个队列泵；队列忙时短暂休眠，避免空转。超时的任务可以继续结束，系统不会对仍在运行的 Task 调用 `Dispose`。`GTask` 在启动线程前登记完成回调，修复快速任务丢失回调的竞态。超时只允许队列继续推进，不会强制取消工作函数；工作函数应自行处理取消或终止。

> **Phase 2 关键约束**：`Singleton`/`CoroutineUtil` 位于全局命名空间。消费方一旦引用 Core，又同时保留本地 `Assembly-CSharp` 中的同名副本，会触发类型二义性编译错误。因此"引用 Core"必须与"删除本地副本"同批完成，不能分步。

## 0.4.0-preview.3：GZip 文本编解码

`GGFramework.Core.GZipText` 使用 .NET `GZipStream` 处理 UTF-8 文本。`Compress` 返回 GZip 字节，`Decompress` 读取 GZip 字节，`DecompressBase64` 读取旧网络协议使用的 Base64 GZip 字符串。

```csharp
byte[] payload = GGFramework.Core.GZipText.Compress("你好");
string text = GGFramework.Core.GZipText.Decompress(payload);
```

## 0.4.0-preview.2：代次令牌

页面、关卡或会话切换时，用 `GenerationScope` 推进代次。异步结果回到主线程后检查 `GenerationToken.IsCurrent` 再更新状态。详见 [代次令牌接入指南](Documentation~/generation-token.md)。

## 0.4.0-preview.1：资源缓存与请求准入（预览版）

`BudgetedResourceCache<TKey, TValue>` 提供加权 LRU、范围保护和预算回收；`ResourceRequestQueue<TKey, TRequest>` 提供键去重、FIFO 并发准入及取消租约。两者都是单线程纯托管基础设施，实际 I/O、Unity 对象释放和界面绑定由宿主提供。

缓存保护是整个使用范围的布尔标记，不是多消费者引用计数；队列取消只使租约失效，宿主还需终止 I/O 并释放过时结果。释放回调和请求工厂的重入有明确限制。完整 API、生命周期顺序与可运行示例见[资源管理接入文档](Documentation~/resource-management.md)。

预览能力接入方式（稳定 API 的上方示例仍固定到 v0.3.0）：

```json
"com.gonglei.ggframework.core": "https://github.com/gonglei007/GGFramework-Core.git#v0.4.0-preview.1"
```

稳定发布仍为 `v0.3.0`；已发布带注释预览标签 [`v0.4.0-preview.1`](https://github.com/gonglei007/GGFramework-Core/tree/v0.4.0-preview.1)。Demo 的资源预算 / 请求队列页展示范围保护、LRU、同键去重、FIFO 准入与取消后迟到结果隔离。采用项目须固定标签并记录锁文件中的提交 SHA，不能把预览版号当作验证结果。版本范围见 [CHANGELOG](CHANGELOG.md)，实际环境与结果见[预览版验证记录](Documentation~/preview-0.4.0-validation.md)。

## 自动化 Unity 回归与 CI

Unity 回归在包外生成独立宿主，测试门槛以本仓[回归契约](ci/unity-regression.json)为准。Demo 测试使用其 [manifest](https://github.com/gonglei007/GGFramework-Demo/blob/main/unity_project/Packages/manifest.json) 固定的 Core 预览标签。

- 从已审查的 Demo 仓库根目录，按[一次性 Windows runner 使用说明](https://github.com/gonglei007/GGFramework-Demo/blob/main/tools/ci/README.md#ci-触发与-runner-启动)运行 [Start-OneShotRunner.ps1](https://github.com/gonglei007/GGFramework-Demo/blob/main/tools/ci/Start-OneShotRunner.ps1)。先用 `-ShowPaths` 预览 SSD 工作目录和 UPM 缓存，再指定 `-Repository gonglei007/GGFramework-Core` 和 `-Commit`（本次运行在目标仓库的完整提交 SHA）。每轮结束后自动注销 runner，不安装服务或上传 Unity 许可证。
- **CI 执行器**固定使用 [Demo `285e4c5`](https://github.com/gonglei007/GGFramework-Demo/tree/285e4c50eb0d8df8690527396999ea7cc7ee8d45/tools/ci)。[本地复现与报告说明](https://github.com/gonglei007/GGFramework-Demo/blob/285e4c50eb0d8df8690527396999ea7cc7ee8d45/tools/ci/README.md)与该版本对应。契约检查通过后，仍需核对目标提交的 Unity 作业及报告。

## 可选持久化与安全存储

[GGData Persistence](https://github.com/gonglei007/GGFramework-GGData/releases/tag/persistence-v0.1.0-preview.2) 负责写入冲突、上一版备份、账号目录和待处理操作。[SecureStorage](https://github.com/gonglei007/GGFramework-GGData/tree/612b956ad348851c8afccf3b1899fc3fa4f208ae/SecureStorage) 在其上提供可选的平台密钥和旧档迁移，尚未独立发布。两包均可脱离 Core 使用。

Core 保留 `PersistentPathResolver`，由宿主决定存档根目录。配置表与游戏存档能力归入 [GGData 后续迭代](https://github.com/gonglei007/GGFramework-Docs/blob/main/roadmap/feature-iterations.md#i2-配置驱动)，不增加 Core 运行时依赖。

[Persistence 迁移与回退](Optional~/Persistence/README.md) · [SecureStorage 迁移说明](Optional~/SecureStorage/README.md) · [历史文件契约与游戏验收](https://github.com/gonglei007/GGFramework-GGData/blob/612b956ad348851c8afccf3b1899fc3fa4f208ae/Persistence/validation-20261120.md)

<a id="可选-unity-音源归属预览"></a>

## 音频迁移到 GGAudio

音效声部、音乐暂停续播、临时片段和 PCM16 WAV 编解码由 [GGAudio](https://github.com/gonglei007/GGFramework-GGAudio/releases/tag/v0.1.0-preview.2) 独立发布。原有包 ID、命名空间、程序集与资源 GUID 保持不变。[从 Optional~/Audio 迁移或回退](Optional~/Audio/README.md) · [历史验收记录](https://github.com/gonglei007/GGFramework-GGAudio/tree/v0.1.0-preview.2/Documentation~)
