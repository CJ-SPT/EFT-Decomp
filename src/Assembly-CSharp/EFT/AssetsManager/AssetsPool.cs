// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Diz.Jobs;
using Diz.Resources;
using Il2CppDummyDll;
using JsonType;
using UnityEngine;

namespace EFT.AssetsManager;

[Token(Token = "0x2004128")]
public class AssetsPool<TAssetPoolObject> : AbstractAssetsPool<TAssetPoolObject>
    where TAssetPoolObject : AssetPoolObject
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2004129")]
    [CompilerGenerated]
    private struct _003CCreate_003Ed__2 : IAsyncStateMachine
    {
        [Token(Token = "0x4015300")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4015301")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4015302")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public IEasyAssets easyAssets;

        [Token(Token = "0x4015303")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ResourceKey resourceKey;

        [Token(Token = "0x4015304")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Transform parentTransform;

        [Token(Token = "0x4015305")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ResourceTypeInfo resourceType;

        [Token(Token = "0x4015306")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ObjectsFactory.AssemblyType assemblyType;

        [Token(Token = "0x4015307")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public TaskCompletionSource<IAssetPool> completionSource;

        [Token(Token = "0x4015308")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int poolSize;

        [Token(Token = "0x4015309")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public YieldDelegate yield;

        [Token(Token = "0x401530A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public CancellationToken ct;

        [Token(Token = "0x401530B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6018D51")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D51 token=0x6018D51 RVA=unavailable");
        }

        [Token(Token = "0x6018D52")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D52 token=0x6018D52 RVA=unavailable");
        }
    }

    [Token(Token = "0x40152FE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected readonly IEasyAssets EasyAssets;

    [Token(Token = "0x40152FF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected string _poolShortName;

    [Token(Token = "0x17003DD6")]
    protected override string PoolFullName
    {
        [Token(Token = "0x6018D4E")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D4E token=0x6018D4E RVA=unavailable"); }
    }

    [Token(Token = "0x17003DD7")]
    public override string PoolShortName
    {
        [Token(Token = "0x6018D4F")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D4F token=0x6018D4F RVA=unavailable"); }
    }

    [Token(Token = "0x6018D4C")]
    [AsyncStateMachine(typeof(AssetsPool<>._003CCreate_003Ed__2))]
    public static Task Create(
        IEasyAssets easyAssets,
        ResourceKey resourceKey,
        int poolSize,
        Transform parentTransform,
        ResourceTypeInfo resourceType,
        ObjectsFactory.AssemblyType assemblyType,
        CancellationToken ct,
        TaskCompletionSource<IAssetPool> completionSource,
        YieldDelegate yield
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D4C token=0x6018D4C RVA=unavailable");
    }

    [Token(Token = "0x6018D4D")]
    protected AssetsPool(
        IEasyAssets easyAssets,
        ResourceKey resourceKey,
        Transform parentTransform,
        ResourceTypeInfo resourceType,
        ObjectsFactory.AssemblyType assemblyType
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D4D token=0x6018D4D RVA=unavailable");
    }

    [Token(Token = "0x6018D50")]
    protected override GameObject GetOriginalGameObject(Transform parent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D50 token=0x6018D50 RVA=unavailable");
    }
}
