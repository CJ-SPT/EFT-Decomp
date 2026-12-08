// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace Diz.DependencyManager;

[Token(Token = "0x2000006")]
public sealed class DependencyGraph<T>
    where T : ILoadable
{
    [Token(Token = "0x2000007")]
    public abstract class TokenBase : IDependencyToken
    {
        [Token(Token = "0x400000E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        protected readonly TaskCompletionSource<object> _loadingJob;

        [Token(Token = "0x400000F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        [CanBeNull]
        protected IProgress<float> _progressReporter;

        [Token(Token = "0x4000010")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        protected bool _released;

        [Token(Token = "0x4000011")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        [CompilerGenerated]
        private bool Finished__BackingField;

        [Token(Token = "0x4000012")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        [CompilerGenerated]
        private float Progress__BackingField;

        [Token(Token = "0x17000001")]
        public Task LoadingJob
        {
            [Token(Token = "0x6000018")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000018 token=0x6000018 RVA=unavailable"); }
        }

        [Token(Token = "0x17000002")]
        public bool Finished
        {
            [Token(Token = "0x6000019")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000019 token=0x6000019 RVA=unavailable"); }
            [Token(Token = "0x600001A")]
            [CompilerGenerated]
            protected set
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001A token=0x600001A RVA=unavailable");
            }
        }

        [Token(Token = "0x17000003")]
        public float Progress
        {
            [Token(Token = "0x600001B")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001B token=0x600001B RVA=unavailable"); }
            [Token(Token = "0x600001C")]
            [CompilerGenerated]
            protected set
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001C token=0x600001C RVA=unavailable");
            }
        }

        [Token(Token = "0x17000004")]
        internal bool Active
        {
            [Token(Token = "0x600001D")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001D token=0x600001D RVA=unavailable"); }
        }

        [Token(Token = "0x6000017")]
        protected TokenBase([CanBeNull] IProgress<float> progressReporter)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000017 token=0x6000017 RVA=unavailable");
        }

        [Token(Token = "0x600001E")]
        public void Release()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001E token=0x600001E RVA=unavailable");
        }

        [Token(Token = "0x600001F")]
        protected abstract void ReleaseInternal();

        [Token(Token = "0x6000020")]
        internal abstract void UpdateProgress();
    }

    [Token(Token = "0x2000008")]
    public sealed class TokenContainer : TokenBase
    {
        [Token(Token = "0x4000013")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private CancellationToken _cancellationToken;

        [Token(Token = "0x4000014")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        [CompilerGenerated]
        private Dictionary<string, Token> TokenDict__BackingField;

        [Token(Token = "0x4000015")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private readonly HashSet<Node<T>> _uniqueNodes;

        [Token(Token = "0x17000005")]
        public Dictionary<string, Token> TokenDict
        {
            [Token(Token = "0x6000021")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000021 token=0x6000021 RVA=unavailable"); }
            [Token(Token = "0x6000022")]
            [CompilerGenerated]
            private set
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000022 token=0x6000022 RVA=unavailable");
            }
        }

        [Token(Token = "0x6000023")]
        internal TokenContainer(
            Dictionary<string, Token> tokens,
            [CanBeNull] IProgress<float> progressReporter,
            CancellationToken cancellationToken
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000023 token=0x6000023 RVA=unavailable");
        }

        [Token(Token = "0x6000024")]
        protected override void ReleaseInternal()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000024 token=0x6000024 RVA=unavailable");
        }

        [Token(Token = "0x6000025")]
        internal override void UpdateProgress()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000025 token=0x6000025 RVA=unavailable");
        }
    }

    [Token(Token = "0x2000009")]
    public sealed class Token : TokenBase
    {
        [Serializable]
        [Token(Token = "0x200000A")]
        [CompilerGenerated]
        private sealed class _003C_003Ec
        {
            [Token(Token = "0x4000019")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public static readonly _003C_003Ec _003C_003E9;

            [Token(Token = "0x400001A")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public static Func<Node<T>, string> _003C_003E9__6_0;

            [Token(Token = "0x600002A")]
            static _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002A token=0x600002A RVA=unavailable");
            }

            [Token(Token = "0x600002B")]
            public _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002B token=0x600002B RVA=unavailable");
            }

            [Token(Token = "0x600002C")]
            internal string _003CToString_003Eb__6_0(Node<T> node)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002C token=0x600002C RVA=unavailable");
            }
        }

        [Token(Token = "0x4000016")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        internal readonly List<Node<T>> Nodes;

        [Token(Token = "0x4000017")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        internal readonly CancellationToken CancellationToken;

        [Token(Token = "0x4000018")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private readonly DependencyGraph<T> _graph;

        [Token(Token = "0x6000026")]
        internal Token(
            DependencyGraph<T> graph,
            List<Node<T>> nodes,
            [CanBeNull] IProgress<float> progressReporter,
            CancellationToken cancellationToken
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000026 token=0x6000026 RVA=unavailable");
        }

        [Token(Token = "0x6000027")]
        protected override void ReleaseInternal()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000027 token=0x6000027 RVA=unavailable");
        }

        [Token(Token = "0x6000028")]
        internal override void UpdateProgress()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000028 token=0x6000028 RVA=unavailable");
        }

        [Token(Token = "0x6000029")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000029 token=0x6000029 RVA=unavailable");
        }
    }

    [Token(Token = "0x200000B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass2_0
    {
        [Token(Token = "0x400001B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Func<string, bool> shouldExclude;

        [Token(Token = "0x400001C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public DependencyGraph<T> _003C_003E4__this;

        [Token(Token = "0x600002D")]
        public _003C_003Ec__DisplayClass2_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002D token=0x600002D RVA=unavailable");
        }
    }

    [Token(Token = "0x200000C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass2_1
    {
        [Token(Token = "0x400001D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public T loadable;

        [Token(Token = "0x400001E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public _003C_003Ec__DisplayClass2_0 CS_0024_003C_003E8__locals1;

        [Token(Token = "0x600002E")]
        public _003C_003Ec__DisplayClass2_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002E token=0x600002E RVA=unavailable");
        }

        [Token(Token = "0x600002F")]
        internal IEnumerable<Node<T>> _003C_002Ector_003Eb__0(string x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002F token=0x600002F RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200000D")]
    [CompilerGenerated]
    private struct _003CRetainRecursiveAsync_003Ed__17 : IAsyncStateMachine
    {
        [Token(Token = "0x400001F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4000020")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4000021")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public CancellationToken ct;

        [Token(Token = "0x4000022")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public List<Node<T>> nodes;

        [Token(Token = "0x4000023")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Node<T> node;

        [Token(Token = "0x4000024")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x4000025")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private int _003Ci_003E5__2;

        [Token(Token = "0x4000026")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x6000030")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000030 token=0x6000030 RVA=unavailable");
        }

        [Token(Token = "0x6000031")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000031 token=0x6000031 RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200000E")]
    [CompilerGenerated]
    private struct _003CRetainSeparateAsync_003Ed__20 : IAsyncStateMachine
    {
        [Token(Token = "0x4000027")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4000028")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder<TokenContainer> _003C_003Et__builder;

        [Token(Token = "0x4000029")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public IEnumerable<string> keys;

        [Token(Token = "0x400002A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public CancellationToken ct;

        [Token(Token = "0x400002B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public DependencyGraph<T> _003C_003E4__this;

        [Token(Token = "0x400002C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public IProgress<float> progress;

        [Token(Token = "0x400002D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private List<Node<T>> _003Cnodes_003E5__2;

        [Token(Token = "0x400002E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private Dictionary<string, Token> _003CtokenDict_003E5__3;

        [Token(Token = "0x400002F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private float _003CcycleCount_003E5__4;

        [Token(Token = "0x4000030")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private float _003CkeysCountForProgress_003E5__5;

        [Token(Token = "0x4000031")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private IEnumerator<string> _003C_003E7__wrap5;

        [Token(Token = "0x4000032")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private string _003Ckey_003E5__7;

        [Token(Token = "0x4000033")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6000032")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000032 token=0x6000032 RVA=unavailable");
        }

        [Token(Token = "0x6000033")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000033 token=0x6000033 RVA=unavailable");
        }
    }

    [Token(Token = "0x4000003")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    public readonly Dictionary<string, Node<T>> Nodes;

    [Token(Token = "0x4000004")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly string _defaultKey;

    [Token(Token = "0x4000005")]
    private const long RETAIN_ASYNC_FRAME_BUDGET_MS = 8L;

    [Token(Token = "0x4000006")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly Stopwatch _retainAsyncFrameStopwatch;

    [Token(Token = "0x4000007")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly List<TokenBase> _activeTokens;

    [Token(Token = "0x4000008")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly List<TokenBase> _tokensToAdd;

    [Token(Token = "0x4000009")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly List<Node<T>> _inputRetains;

    [Token(Token = "0x400000A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly List<Node<T>> _inputReleases;

    [Token(Token = "0x400000B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly List<Node<T>> _refCountChanges;

    [Token(Token = "0x400000C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly List<Node<T>> _pendingLoads;

    [Token(Token = "0x400000D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly List<Node<T>> _pendingUnloads;

    [Token(Token = "0x6000006")]
    public DependencyGraph(T[] loadables, string defaultKey, [CanBeNull] Func<string, bool> shouldExclude)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000006 token=0x6000006 RVA=unavailable");
    }

    [Token(Token = "0x6000007")]
    public Token Retain(string key, [Optional] [CanBeNull] IProgress<float> progress)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000007 token=0x6000007 RVA=unavailable");
    }

    [Token(Token = "0x6000008")]
    private static void RetainRecursive(Node<T> node, List<Node<T>> nodes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000008 token=0x6000008 RVA=unavailable");
    }

    [Token(Token = "0x6000009")]
    [AsyncStateMachine(typeof(DependencyGraph<>._003CRetainRecursiveAsync_003Ed__17))]
    private static Task RetainRecursiveAsync(Node<T> node, List<Node<T>> nodes, CancellationToken ct)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000009 token=0x6000009 RVA=unavailable");
    }

    [Token(Token = "0x600000A")]
    public Token Retain(IEnumerable<string> keys, [CanBeNull] IProgress<float> progress, [Optional] CancellationToken ct)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000A token=0x600000A RVA=unavailable");
    }

    [Token(Token = "0x600000B")]
    public TokenContainer RetainSeparate(IEnumerable<string> keys, [CanBeNull] IProgress<float> progress, [Optional] CancellationToken ct)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000B token=0x600000B RVA=unavailable");
    }

    [Token(Token = "0x600000C")]
    [AsyncStateMachine(typeof(DependencyGraph<>._003CRetainSeparateAsync_003Ed__20))]
    public Task<TokenContainer> RetainSeparateAsync(
        IEnumerable<string> keys,
        [CanBeNull] IProgress<float> progress,
        [Optional] CancellationToken ct
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000C token=0x600000C RVA=unavailable");
    }

    [Token(Token = "0x600000D")]
    internal void Release(ICollection<Node<T>> nodes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000D token=0x600000D RVA=unavailable");
    }

    [Token(Token = "0x600000E")]
    private static void CollectDependencies(
        List<Node<T>> input,
        List<Node<T>> temp,
        List<Node<T>> output,
        [CanBeNull] Func<string, bool> shouldExclude
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000E token=0x600000E RVA=unavailable");
    }

    [Token(Token = "0x600000F")]
    private static void UpdateRefCounts(List<Node<T>> retains, List<Node<T>> releases, List<Node<T>> refCountChanges)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000F token=0x600000F RVA=unavailable");
    }

    [Token(Token = "0x6000010")]
    private static void ProcessRefCountChanges(List<Node<T>> refCountChanges, List<Node<T>> pendingLoads, List<Node<T>> pendingUnloads)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000010 token=0x6000010 RVA=unavailable");
    }

    [Token(Token = "0x6000011")]
    private static void ProcessPendingLoads(List<Node<T>> pendingLoads)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000011 token=0x6000011 RVA=unavailable");
    }

    [Token(Token = "0x6000012")]
    private static void ProcessPendingUnloads(List<Node<T>> pendingUnloads, List<Node<T>> refCountChanges)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000012 token=0x6000012 RVA=unavailable");
    }

    [Token(Token = "0x6000013")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000013 token=0x6000013 RVA=unavailable");
    }

    [Token(Token = "0x6000014")]
    public Node<T> GetNode([NotNull] string key)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000014 token=0x6000014 RVA=unavailable");
    }

    [Token(Token = "0x6000015")]
    public Node<T> GetDefaultNode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000015 token=0x6000015 RVA=unavailable");
    }

    [Token(Token = "0x6000016")]
    static DependencyGraph()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000016 token=0x6000016 RVA=unavailable");
    }
}
