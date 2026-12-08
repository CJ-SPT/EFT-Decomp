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
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.AssetsManager;

[Token(Token = "0x200412A")]
public class PremadeAssetsPool<TAssetPoolObject> : AbstractAssetsPool<TAssetPoolObject>
    where TAssetPoolObject : AssetPoolObject
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200412B")]
    [CompilerGenerated]
    private struct _003CCreate_003Ed__1 : IAsyncStateMachine
    {
        [Token(Token = "0x401530D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401530E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x401530F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public TAssetPoolObject originalObject;

        [Token(Token = "0x4015310")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Transform parentTransform;

        [Token(Token = "0x4015311")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public TaskCompletionSource<IAssetPool> completionSource;

        [Token(Token = "0x4015312")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int poolSize;

        [Token(Token = "0x4015313")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public YieldDelegate yield;

        [Token(Token = "0x4015314")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public CancellationToken ct;

        [Token(Token = "0x4015315")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6018D58")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D58 token=0x6018D58 RVA=unavailable");
        }

        [Token(Token = "0x6018D59")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D59 token=0x6018D59 RVA=unavailable");
        }
    }

    [Token(Token = "0x401530C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected TAssetPoolObject OriginalObject;

    [Token(Token = "0x17003DD8")]
    protected override string PoolFullName
    {
        [Token(Token = "0x6018D55")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D55 token=0x6018D55 RVA=unavailable"); }
    }

    [Token(Token = "0x17003DD9")]
    public override string PoolShortName
    {
        [Token(Token = "0x6018D56")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D56 token=0x6018D56 RVA=unavailable"); }
    }

    [Token(Token = "0x6018D53")]
    [AsyncStateMachine(typeof(PremadeAssetsPool<>._003CCreate_003Ed__1))]
    public static Task Create(
        TAssetPoolObject originalObject,
        int poolSize,
        Transform parentTransform,
        TaskCompletionSource<IAssetPool> completionSource,
        YieldDelegate yield,
        CancellationToken ct
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D53 token=0x6018D53 RVA=unavailable");
    }

    [Token(Token = "0x6018D54")]
    protected PremadeAssetsPool(TAssetPoolObject originalObject, Transform parentTransform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D54 token=0x6018D54 RVA=unavailable");
    }

    [Token(Token = "0x6018D57")]
    protected override GameObject GetOriginalGameObject(Transform parent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D57 token=0x6018D57 RVA=unavailable");
    }
}
