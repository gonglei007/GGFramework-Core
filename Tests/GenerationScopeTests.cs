using System;
using System.Threading;
using System.Threading.Tasks;
using GGFramework.Core;
using NUnit.Framework;

public sealed class GenerationScopeTests
{
    [Test]
    public void DefaultTokenIsInvalid()
    {
        Assert.That(default(GenerationToken).IsCurrent, Is.False);
    }

    [Test]
    public void CaptureSharesGenerationAndAdvanceInvalidatesEverySnapshot()
    {
        using var scope = new GenerationScope();
        var first = scope.Capture();
        var second = scope.Capture();
        Assert.That(first.IsCurrent && second.IsCurrent, Is.True);

        var next = scope.Advance();
        Assert.That(first.IsCurrent || second.IsCurrent, Is.False);
        Assert.That(next.IsCurrent && scope.Capture().IsCurrent, Is.True);
        scope.Advance();
        Assert.That(next.IsCurrent, Is.False);
    }

    [Test]
    public void IndependentOwnersCannotInvalidateEachOther()
    {
        using var first = new GenerationScope();
        using var second = new GenerationScope();
        var other = second.Capture();
        first.Advance();
        first.Dispose();
        Assert.That(other.IsCurrent, Is.True);
    }

    [Test]
    public void DisposePermanentlyInvalidatesSnapshots()
    {
        var scope = new GenerationScope();
        var before = scope.Capture();
        scope.Dispose();
        scope.Dispose();
        Assert.That(before.IsCurrent, Is.False);
        Assert.Throws<ObjectDisposedException>(() => scope.Capture());
        Assert.Throws<ObjectDisposedException>(() => scope.Advance());
    }

    [Test]
    public async Task BackgroundResultCannotUpdateAnOwnerAfterAdvance()
    {
        using var scope = new GenerationScope();
        var before = scope.Capture();
        var payload = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
        var queued = Task.Run(async () =>
        {
            var result = await payload.Task;
            return before.IsCurrent ? result : null;
        });

        var current = scope.Advance();
        payload.SetResult("old result");
        Assert.That(await queued, Is.Null);
        Assert.That(current.IsCurrent, Is.True);
    }

    [Test]
    public async Task DisposeRacingAdvanceCannotReopenTheScope()
    {
        var scope = new GenerationScope();
        using var release = new ManualResetEventSlim(false);
        var advancing = Task.Run(() =>
        {
            release.Wait();
            try { return scope.Advance(); }
            catch (ObjectDisposedException) { return default; }
        });
        release.Set();
        scope.Dispose();
        Assert.That((await advancing).IsCurrent, Is.False);
        Assert.Throws<ObjectDisposedException>(() => scope.Capture());
    }
}
