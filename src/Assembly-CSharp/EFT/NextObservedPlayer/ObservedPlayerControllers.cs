// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A8E")]
public class ObservedPlayerControllers : Dictionary<int, ObservedPlayerController>
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002A8F")]
    [CompilerGenerated]
    private struct _003CCreateInstance_003Ed__2 : IAsyncStateMachine
    {
        [Token(Token = "0x400EB39")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400EB3A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400EB3B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ObservedPlayerControllers _003C_003E4__this;

        [Token(Token = "0x400EB3C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public int id;

        [Token(Token = "0x400EB3D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public ObservedPlayerSpawnMessage message;

        [Token(Token = "0x400EB3E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
        private Task<ObservedPlayerController> _003Ctask_003E5__2;

        [Token(Token = "0x400EB3F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
        private TaskAwaiter<ObservedPlayerController> _003C_003Eu__1;

        [Token(Token = "0x6010A6B")]
        [Address(RVA = "0xF7CD30", Offset = "0xF7B730", VA = "0x180F7CD30", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A6B token=0x6010A6B RVA=0xF7CD30");
        }

        [Token(Token = "0x6010A6C")]
        [Address(RVA = "0xF7D400", Offset = "0xF7BE00", VA = "0x180F7D400", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A6C token=0x6010A6C RVA=0xF7D400");
        }
    }

    [Token(Token = "0x400EB38")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private ObservedPlayerControllerFactory _factory;

    [Token(Token = "0x6010A68")]
    [Address(RVA = "0xF7C960", Offset = "0xF7B360", VA = "0x180F7C960")]
    public ObservedPlayerControllers(ObservedPlayerControllerFactory factory)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A68 token=0x6010A68 RVA=0xF7C960");
    }

    [Token(Token = "0x6010A69")]
    [Address(RVA = "0xF7CA00", Offset = "0xF7B400", VA = "0x180F7CA00")]
    [AsyncStateMachine(typeof(_003CCreateInstance_003Ed__2))]
    public Task CreateInstance(int id, ObservedPlayerSpawnMessage message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A69 token=0x6010A69 RVA=0xF7CA00");
    }

    [Token(Token = "0x6010A6A")]
    [Address(RVA = "0xF7CC90", Offset = "0xF7B690", VA = "0x180F7CC90")]
    public void RemoveInstance(int id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A6A token=0x6010A6A RVA=0xF7CC90");
    }
}
