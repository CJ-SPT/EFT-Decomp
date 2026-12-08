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

[Token(Token = "0x20040F1")]
public sealed class PlayerZombieAssetPool : AssetsPool<PlayerZombiePoolObject>
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20040F2")]
    [CompilerGenerated]
    private struct _003CCreate_003Ed__0 : IAsyncStateMachine
    {
        [Token(Token = "0x4015223")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4015224")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<PlayerZombieAssetPool> _003C_003Et__builder;

        [Token(Token = "0x4015225")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public IEasyAssets easyAssets;

        [Token(Token = "0x4015226")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ResourceKey resourceKey;

        [Token(Token = "0x4015227")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Transform parentTransform;

        [Token(Token = "0x4015228")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public ObjectsFactory.AssemblyType assemblyType;

        [Token(Token = "0x4015229")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
        public int poolSize;

        [Token(Token = "0x401522A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public YieldDelegate yield;

        [Token(Token = "0x401522B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public CancellationToken ct;

        [Token(Token = "0x401522C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private PlayerZombieAssetPool _003Cpool_003E5__2;

        [Token(Token = "0x401522D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6018C4B")]
        [Address(RVA = "0x19A4350", Offset = "0x19A2D50", VA = "0x1819A4350", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C4B token=0x6018C4B RVA=0x19A4350");
        }

        [Token(Token = "0x6018C4C")]
        [Address(RVA = "0x19A4760", Offset = "0x19A3160", VA = "0x1819A4760", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C4C token=0x6018C4C RVA=0x19A4760");
        }
    }

    [Token(Token = "0x17003DBA")]
    protected override string ContainerObjectName
    {
        [Token(Token = "0x6018C4A")]
        [Address(RVA = "0x19A42E0", Offset = "0x19A2CE0", VA = "0x1819A42E0", Slot = "22")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C4A token=0x6018C4A RVA=0x19A42E0"); }
    }

    [Token(Token = "0x6018C48")]
    [Address(RVA = "0x19A3F20", Offset = "0x19A2920", VA = "0x1819A3F20")]
    [AsyncStateMachine(typeof(_003CCreate_003Ed__0))]
    public static Task<PlayerZombieAssetPool> Create(
        IEasyAssets easyAssets,
        ResourceKey resourceKey,
        int poolSize,
        Transform parentTransform,
        ObjectsFactory.AssemblyType assemblyType,
        YieldDelegate yield,
        CancellationToken ct
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C48 token=0x6018C48 RVA=0x19A3F20");
    }

    [Token(Token = "0x6018C49")]
    [Address(RVA = "0x19A4230", Offset = "0x19A2C30", VA = "0x1819A4230")]
    private PlayerZombieAssetPool(
        IEasyAssets easyAssets,
        ResourceKey resourceKey,
        Transform parentTransform,
        ObjectsFactory.AssemblyType assemblyType
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C49 token=0x6018C49 RVA=0x19A4230");
    }
}
