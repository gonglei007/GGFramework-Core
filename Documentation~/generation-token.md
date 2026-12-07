# 代次令牌

`GenerationScope` 表示一个页面、关卡或会话的异步结果归属。`Capture()` 取得当前代次的快照，
同一代次可以发起多个任务。`Advance()` 进入新代次并立即使旧快照失效。`Dispose()` 永久失效整个作用域。
默认构造的 `GenerationToken` 无效，释放后的作用域不能再次捕获或推进。

```csharp
using GGFramework.Core;

var page = new GenerationScope();
var token = page.Capture();
BeginLoad(result =>
{
    MainThreadDispatcher.Post(() =>
    {
        if (token.IsCurrent)
            ApplyToPage(result);
        else
            ReleaseIfOwned(result);
    });
});

// 在 Unity 主线程切到下一页时推进代次。
page.Advance();
// 退出界面宿主时释放作用域。
// page.Dispose();
```

令牌只判断结果归属。网络请求、协程或资源加载仍可能完成，需要取消 I/O 时请另用任务自身的取消接口。
失效结果的资源所有权也由调用方处理。例如，释放自己持有的资源租约，而 Unity 导入资源按其加载器的规则处理。

捕获、推进、释放和查询可跨线程调用。`IsCurrent` 是读取时的判断，和后续 UI 写入不会合并成一个原子操作。
在 Unity 应把检查和状态写入放在同一个主线程回调中，并在该线程推进页面代次。
