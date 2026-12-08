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
using Diz.Jobs;
using Il2CppDummyDll;
using JsonType;
using UnityEngine;

namespace EFT.AssetsManager;

[Token(Token = "0x200412C")]
public abstract class AbstractAssetsPool<TAssetPoolObject> : IAssetPool, IDisposable
    where TAssetPoolObject : AssetPoolObject
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200412D")]
    [CompilerGenerated]
    private struct _003CAddRequiredComponents_003Ed__57 : IAsyncStateMachine
    {
        [Token(Token = "0x401532B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401532C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x401532D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AbstractAssetsPool<TAssetPoolObject> _003C_003E4__this;

        [Token(Token = "0x401532E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public JobYield yield;

        [Token(Token = "0x401532F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public GameObject gameObject;

        [Token(Token = "0x4015330")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private AssetsPoolStaticConfig.ComponentConfig[] _003C_003E7__wrap1;

        [Token(Token = "0x4015331")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private int _003C_003E7__wrap2;

        [Token(Token = "0x4015332")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private AssetsPoolStaticConfig.ComponentConfig _003CcomponentConfig_003E5__4;

        [Token(Token = "0x4015333")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6018D82")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D82 token=0x6018D82 RVA=unavailable");
        }

        [Token(Token = "0x6018D83")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D83 token=0x6018D83 RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200412E")]
    [CompilerGenerated]
    private struct _003CCreatePoolObject_003Ed__64 : IAsyncStateMachine
    {
        [Token(Token = "0x4015334")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4015335")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4015336")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public JobYield jobYield;

        [Token(Token = "0x4015337")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AbstractAssetsPool<TAssetPoolObject> _003C_003E4__this;

        [Token(Token = "0x4015338")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private JobYield.Token _003C_003E7__wrap1;

        [Token(Token = "0x4015339")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6018D84")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D84 token=0x6018D84 RVA=unavailable");
        }

        [Token(Token = "0x6018D85")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D85 token=0x6018D85 RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200412F")]
    [CompilerGenerated]
    private struct _003CCreatePoolObjectBody_003Ed__65 : IAsyncStateMachine
    {
        [Token(Token = "0x401533A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401533B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x401533C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public JobYield jobYield;

        [Token(Token = "0x401533D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AbstractAssetsPool<TAssetPoolObject> _003C_003E4__this;

        [Token(Token = "0x401533E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TAssetPoolObject _003CpoolObject_003E5__2;

        [Token(Token = "0x401533F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6018D86")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D86 token=0x6018D86 RVA=unavailable");
        }

        [Token(Token = "0x6018D87")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D87 token=0x6018D87 RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2004130")]
    [CompilerGenerated]
    private struct _003CExpandPool_003Ed__61 : IAsyncStateMachine
    {
        [Token(Token = "0x4015340")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4015341")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4015342")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x4015343")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AbstractAssetsPool<TAssetPoolObject> _003C_003E4__this;

        [Token(Token = "0x4015344")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int objectsCount;

        [Token(Token = "0x4015345")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public YieldDelegate yield;

        [Token(Token = "0x4015346")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public string reason;

        [Token(Token = "0x4015347")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private bool _003CfirstIteration_003E5__2;

        [Token(Token = "0x4015348")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private object _003C_003Eu__1;

        [Token(Token = "0x4015349")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x6018D88")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D88 token=0x6018D88 RVA=unavailable");
        }

        [Token(Token = "0x6018D89")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D89 token=0x6018D89 RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2004131")]
    [CompilerGenerated]
    private struct _003CInitAndFillPoolsAsync_003Ed__62 : IAsyncStateMachine
    {
        [Token(Token = "0x401534A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401534B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x401534C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x401534D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AbstractAssetsPool<TAssetPoolObject> _003C_003E4__this;

        [Token(Token = "0x401534E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public YieldDelegate yield;

        [Token(Token = "0x401534F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int objectsCount;

        [Token(Token = "0x4015350")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6018D8A")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D8A token=0x6018D8A RVA=unavailable");
        }

        [Token(Token = "0x6018D8B")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D8B token=0x6018D8B RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2004132")]
    [CompilerGenerated]
    private struct _003CRunInitialStage_003Ed__55 : IAsyncStateMachine
    {
        [Token(Token = "0x4015351")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4015352")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4015353")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AbstractAssetsPool<TAssetPoolObject> _003C_003E4__this;

        [Token(Token = "0x4015354")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public JobYield jobYield;

        [Token(Token = "0x4015355")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private JobYield.Token _003C_003E7__wrap1;

        [Token(Token = "0x4015356")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6018D8C")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D8C token=0x6018D8C RVA=unavailable");
        }

        [Token(Token = "0x6018D8D")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D8D token=0x6018D8D RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2004133")]
    [CompilerGenerated]
    private struct _003CRunInitialStageBody_003Ed__56 : IAsyncStateMachine
    {
        [Token(Token = "0x4015357")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4015358")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4015359")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public JobYield jobYield;

        [Token(Token = "0x401535A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AbstractAssetsPool<TAssetPoolObject> _003C_003E4__this;

        [Token(Token = "0x401535B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private GameObject _003CroleModelGameObject_003E5__2;

        [Token(Token = "0x401535C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TAssetPoolObject _003CroleModelAssetPoolObject_003E5__3;

        [Token(Token = "0x401535D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6018D8E")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D8E token=0x6018D8E RVA=unavailable");
        }

        [Token(Token = "0x6018D8F")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D8F token=0x6018D8F RVA=unavailable");
        }
    }

    [Token(Token = "0x4015316")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected Transform ParentTransform;

    [Token(Token = "0x4015317")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private ResourceKey ResourceKey__BackingField;

    [Token(Token = "0x4015318")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private ResourceTypeInfo ResourceType__BackingField;

    [Token(Token = "0x4015319")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected ObjectsFactory.AssemblyType AssemblyType;

    [Token(Token = "0x401531A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected Stack<TAssetPoolObject> ObjectsPool;

    [Token(Token = "0x401531B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected GameObject RoleModelGameObject;

    [Token(Token = "0x401531C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected TAssetPoolObject RoleModelAssetPoolObject;

    [Token(Token = "0x401531D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private bool IsWillBeDestroyedByParent__BackingField;

    [Token(Token = "0x401531E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private bool DontDestroy__BackingField;

    [Token(Token = "0x401531F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private bool IsDisposed__BackingField;

    [Token(Token = "0x4015320")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected int QueuedExpandCount;

    [Token(Token = "0x4015321")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private int TotalCreatedObjectsCount__BackingField;

    [Token(Token = "0x4015322")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private PoolContainerObject ParentObject__BackingField;

    [Token(Token = "0x4015323")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private bool _initialized;

    [Token(Token = "0x4015324")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected JobYield _initialStageJob;

    [Token(Token = "0x4015325")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected JobYield _createPoolObjectJob;

    [Token(Token = "0x4015326")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected JobYield _createPoolObjectJobImmediate;

    [Token(Token = "0x4015327")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private bool _isExpandPoolInProgress;

    [Token(Token = "0x4015328")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private int _forcedRequestsCount;

    [Token(Token = "0x4015329")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private GameObject _inactiveGameObject;

    [Token(Token = "0x401532A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly Vector3 UNSEEN_PLACE;

    [Token(Token = "0x17003DDA")]
    public ResourceKey ResourceKey
    {
        [Token(Token = "0x6018D5A")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D5A token=0x6018D5A RVA=unavailable"); }
        [Token(Token = "0x6018D5B")]
        [CompilerGenerated]
        protected set
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D5B token=0x6018D5B RVA=unavailable");
        }
    }

    [Token(Token = "0x17003DDB")]
    public ResourceTypeInfo ResourceType
    {
        [Token(Token = "0x6018D5C")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D5C token=0x6018D5C RVA=unavailable"); }
        [Token(Token = "0x6018D5D")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D5D token=0x6018D5D RVA=unavailable"); }
    }

    [Token(Token = "0x17003DDC")]
    public bool IsWillBeDestroyedByParent
    {
        [Token(Token = "0x6018D5E")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D5E token=0x6018D5E RVA=unavailable"); }
        [Token(Token = "0x6018D5F")]
        [CompilerGenerated]
        protected set
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D5F token=0x6018D5F RVA=unavailable");
        }
    }

    [Token(Token = "0x17003DDD")]
    public bool DontDestroy
    {
        [Token(Token = "0x6018D60")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D60 token=0x6018D60 RVA=unavailable"); }
        [Token(Token = "0x6018D61")]
        [CompilerGenerated]
        protected set
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D61 token=0x6018D61 RVA=unavailable");
        }
    }

    [Token(Token = "0x17003DDE")]
    public bool IsDisposed
    {
        [Token(Token = "0x6018D62")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D62 token=0x6018D62 RVA=unavailable"); }
        [Token(Token = "0x6018D63")]
        [CompilerGenerated]
        protected set
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D63 token=0x6018D63 RVA=unavailable");
        }
    }

    [Token(Token = "0x17003DDF")]
    public int TotalCreatedObjectsCount
    {
        [Token(Token = "0x6018D64")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D64 token=0x6018D64 RVA=unavailable"); }
        [Token(Token = "0x6018D65")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D65 token=0x6018D65 RVA=unavailable"); }
    }

    [Token(Token = "0x17003DE0")]
    public int CurrentPoolSize
    {
        [Token(Token = "0x6018D66")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D66 token=0x6018D66 RVA=unavailable"); }
    }

    [Token(Token = "0x17003DE1")]
    public int FuturePoolSize
    {
        [Token(Token = "0x6018D67")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D67 token=0x6018D67 RVA=unavailable"); }
    }

    [Token(Token = "0x17003DE2")]
    protected abstract string PoolFullName
    {
        [Token(Token = "0x6018D68")]
        get;
    }

    [Token(Token = "0x17003DE3")]
    public abstract string PoolShortName
    {
        [Token(Token = "0x6018D69")]
        get;
    }

    [Token(Token = "0x17003DE4")]
    public PoolContainerObject ParentObject
    {
        [Token(Token = "0x6018D6B")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D6B token=0x6018D6B RVA=unavailable"); }
        [Token(Token = "0x6018D6C")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D6C token=0x6018D6C RVA=unavailable"); }
    }

    [Token(Token = "0x17003DE5")]
    private GameObject InactiveGameObject
    {
        [Token(Token = "0x6018D6D")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D6D token=0x6018D6D RVA=unavailable"); }
    }

    [Token(Token = "0x17003DE6")]
    private bool IsGameObjectActiveInPool
    {
        [Token(Token = "0x6018D6E")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D6E token=0x6018D6E RVA=unavailable"); }
    }

    [Token(Token = "0x17003DE7")]
    protected virtual string ContainerObjectName
    {
        [Token(Token = "0x6018D73")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D73 token=0x6018D73 RVA=unavailable"); }
    }

    [Token(Token = "0x6018D6A")]
    protected abstract GameObject GetOriginalGameObject(Transform parent);

    [Token(Token = "0x6018D6F")]
    [AsyncStateMachine(typeof(AbstractAssetsPool<>._003CRunInitialStage_003Ed__55))]
    private Task RunInitialStage(JobYield jobYield)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D6F token=0x6018D6F RVA=unavailable");
    }

    [Token(Token = "0x6018D70")]
    [AsyncStateMachine(typeof(AbstractAssetsPool<>._003CRunInitialStageBody_003Ed__56))]
    private Task RunInitialStageBody(JobYield jobYield)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D70 token=0x6018D70 RVA=unavailable");
    }

    [Token(Token = "0x6018D71")]
    [AsyncStateMachine(typeof(AbstractAssetsPool<>._003CAddRequiredComponents_003Ed__57))]
    private Task AddRequiredComponents(GameObject gameObject, JobYield yield)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D71 token=0x6018D71 RVA=unavailable");
    }

    [Token(Token = "0x6018D72")]
    private void EnsureInitialStageIsCompleted()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D72 token=0x6018D72 RVA=unavailable");
    }

    [Token(Token = "0x6018D74")]
    [AsyncStateMachine(typeof(AbstractAssetsPool<>._003CExpandPool_003Ed__61))]
    public Task ExpandPool(int objectsCount, YieldDelegate yield, [Optional] CancellationToken cancellationToken, string reason = "")
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D74 token=0x6018D74 RVA=unavailable");
    }

    [Token(Token = "0x6018D75")]
    [AsyncStateMachine(typeof(AbstractAssetsPool<>._003CInitAndFillPoolsAsync_003Ed__62))]
    protected Task InitAndFillPoolsAsync(
        int objectsCount,
        Transform parentTransform,
        YieldDelegate yield,
        CancellationToken cancellationToken
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D75 token=0x6018D75 RVA=unavailable");
    }

    [Token(Token = "0x6018D76")]
    protected AbstractAssetsPool(Transform parentTransform, ResourceTypeInfo resourceType, ObjectsFactory.AssemblyType assemblyType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D76 token=0x6018D76 RVA=unavailable");
    }

    [Token(Token = "0x6018D77")]
    [AsyncStateMachine(typeof(AbstractAssetsPool<>._003CCreatePoolObject_003Ed__64))]
    private Task CreatePoolObject(JobYield jobYield)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D77 token=0x6018D77 RVA=unavailable");
    }

    [Token(Token = "0x6018D78")]
    [AsyncStateMachine(typeof(AbstractAssetsPool<>._003CCreatePoolObjectBody_003Ed__65))]
    private Task CreatePoolObjectBody(JobYield jobYield)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D78 token=0x6018D78 RVA=unavailable");
    }

    [Token(Token = "0x6018D79")]
    protected void Push(TAssetPoolObject poolObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D79 token=0x6018D79 RVA=unavailable");
    }

    [Token(Token = "0x6018D7A")]
    public GameObject PopOrCreate(bool poolShouldNotBeEmpty = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D7A token=0x6018D7A RVA=unavailable");
    }

    [Token(Token = "0x6018D7B")]
    public void ReturnPoolObjects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D7B token=0x6018D7B RVA=unavailable");
    }

    [Token(Token = "0x6018D7C")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D7C token=0x6018D7C RVA=unavailable");
    }

    [Token(Token = "0x6018D7D")]
    public void QuickDispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D7D token=0x6018D7D RVA=unavailable");
    }

    [Token(Token = "0x6018D7E")]
    private void CommonDispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D7E token=0x6018D7E RVA=unavailable");
    }

    [Token(Token = "0x6018D7F")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D7F token=0x6018D7F RVA=unavailable");
    }

    [Token(Token = "0x6018D80")]
    private void EFT_002EAssetsManager_002EIAssetPool_002EPush(AssetPoolObject poolObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D80 token=0x6018D80 RVA=unavailable");
    }

    [Token(Token = "0x6018D81")]
    static AbstractAssetsPool()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D81 token=0x6018D81 RVA=unavailable");
    }
}
