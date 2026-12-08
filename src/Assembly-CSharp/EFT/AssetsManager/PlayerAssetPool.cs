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
using UnityEngine;

namespace EFT.AssetsManager;

[Token(Token = "0x20040EF")]
public sealed class PlayerAssetPool : AssetsPool<PlayerPoolObject>
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20040F0")]
    [CompilerGenerated]
    private struct _003CCreate_003Ed__0 : IAsyncStateMachine
    {
        [Token(Token = "0x4015218")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4015219")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<PlayerAssetPool> _003C_003Et__builder;

        [Token(Token = "0x401521A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public IEasyAssets easyAssets;

        [Token(Token = "0x401521B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ResourceKey resourceKey;

        [Token(Token = "0x401521C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Transform parentTransform;

        [Token(Token = "0x401521D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public ObjectsFactory.AssemblyType assemblyType;

        [Token(Token = "0x401521E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
        public int poolSize;

        [Token(Token = "0x401521F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public YieldDelegate yield;

        [Token(Token = "0x4015220")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public CancellationToken ct;

        [Token(Token = "0x4015221")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private PlayerAssetPool _003Cpool_003E5__2;

        [Token(Token = "0x4015222")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6018C46")]
        [Address(RVA = "0x19A3AA0", Offset = "0x19A24A0", VA = "0x1819A3AA0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C46 token=0x6018C46 RVA=0x19A3AA0");
        }

        [Token(Token = "0x6018C47")]
        [Address(RVA = "0x19A3EB0", Offset = "0x19A28B0", VA = "0x1819A3EB0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C47 token=0x6018C47 RVA=0x19A3EB0");
        }
    }

    [Token(Token = "0x17003DB9")]
    protected override string ContainerObjectName
    {
        [Token(Token = "0x6018C45")]
        [Address(RVA = "0x19A3A30", Offset = "0x19A2430", VA = "0x1819A3A30", Slot = "22")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C45 token=0x6018C45 RVA=0x19A3A30"); }
    }

    [Token(Token = "0x6018C43")]
    [Address(RVA = "0x19A3670", Offset = "0x19A2070", VA = "0x1819A3670")]
    [AsyncStateMachine(typeof(_003CCreate_003Ed__0))]
    public static Task<PlayerAssetPool> Create(
        IEasyAssets easyAssets,
        ResourceKey resourceKey,
        int poolSize,
        Transform parentTransform,
        ObjectsFactory.AssemblyType assemblyType,
        YieldDelegate yield,
        CancellationToken ct
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C43 token=0x6018C43 RVA=0x19A3670");
    }

    [Token(Token = "0x6018C44")]
    [Address(RVA = "0x19A3980", Offset = "0x19A2380", VA = "0x1819A3980")]
    private PlayerAssetPool(
        IEasyAssets easyAssets,
        ResourceKey resourceKey,
        Transform parentTransform,
        ObjectsFactory.AssemblyType assemblyType
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C44 token=0x6018C44 RVA=0x19A3980");
    }
}
