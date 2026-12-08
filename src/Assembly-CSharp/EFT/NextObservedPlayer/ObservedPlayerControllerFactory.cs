// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A90")]
public class ObservedPlayerControllerFactory
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002A91")]
    [CompilerGenerated]
    private struct _003CCreateInstance_003Ed__0 : IAsyncStateMachine
    {
        [Token(Token = "0x400EB40")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400EB41")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<ObservedPlayerController> _003C_003Et__builder;

        [Token(Token = "0x400EB42")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public int id;

        [Token(Token = "0x400EB43")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ObservedPlayerSpawnMessage message;

        [Token(Token = "0x400EB44")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
        private Task<ObservedPlayerController> _003Ctask_003E5__2;

        [Token(Token = "0x400EB45")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
        private TaskAwaiter<ObservedPlayerController> _003C_003Eu__1;

        [Token(Token = "0x6010A6F")]
        [Address(RVA = "0xF7D670", Offset = "0xF7C070", VA = "0x180F7D670", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A6F token=0x6010A6F RVA=0xF7D670");
        }

        [Token(Token = "0x6010A70")]
        [Address(RVA = "0xF7DC70", Offset = "0xF7C670", VA = "0x180F7DC70", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A70 token=0x6010A70 RVA=0xF7DC70");
        }
    }

    [Token(Token = "0x6010A6D")]
    [Address(RVA = "0xF7D460", Offset = "0xF7BE60", VA = "0x180F7D460")]
    [AsyncStateMachine(typeof(_003CCreateInstance_003Ed__0))]
    public Task<ObservedPlayerController> CreateInstance(int id, ObservedPlayerSpawnMessage message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A6D token=0x6010A6D RVA=0xF7D460");
    }

    [Token(Token = "0x6010A6E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ObservedPlayerControllerFactory()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A6E token=0x6010A6E RVA=0x6C2000");
    }
}
