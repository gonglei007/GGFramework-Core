using System;
using System.Threading;

namespace GGFramework.Core
{
    /// <summary>A snapshot of the generation that owns an asynchronous result.</summary>
    public readonly struct GenerationToken
    {
        private readonly GenerationScope scope;
        private readonly object marker;

        internal GenerationToken(GenerationScope scope, object marker)
        {
            this.scope = scope;
            this.marker = marker;
        }

        /// <summary>Whether the owning scope still accepts results from this generation.</summary>
        public bool IsCurrent => scope != null && scope.IsCurrent(marker);
    }

    /// <summary>Invalidates stale results when an owner changes generations or is disposed.</summary>
    public sealed class GenerationScope : IDisposable
    {
        // A distinct marker per generation avoids wraparound and keeps Capture allocation-free.
        private object marker = new object();

        /// <summary>Capture the current generation to check before applying a result.</summary>
        public GenerationToken Capture()
        {
            object current = Volatile.Read(ref marker);
            if (current == null) throw new ObjectDisposedException(nameof(GenerationScope));
            return new GenerationToken(this, current);
        }

        /// <summary>Invalidate earlier tokens and return a token for the new generation.</summary>
        public GenerationToken Advance()
        {
            object next = new object();
            while (true)
            {
                object current = Volatile.Read(ref marker);
                if (current == null) throw new ObjectDisposedException(nameof(GenerationScope));
                if (ReferenceEquals(Interlocked.CompareExchange(ref marker, next, current), current))
                    return new GenerationToken(this, next);
            }
        }

        /// <summary>Invalidate all tokens permanently. This does not cancel the underlying work.</summary>
        public void Dispose() => Interlocked.Exchange(ref marker, null);

        internal bool IsCurrent(object expected) => ReferenceEquals(Volatile.Read(ref marker), expected);
    }
}
