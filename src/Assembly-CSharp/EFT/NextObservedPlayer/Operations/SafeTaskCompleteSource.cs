// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;

namespace EFT.NextObservedPlayer.Operations;

[Token(Token = "0x2002B67")]
public class SafeTaskCompleteSource : TaskCompletionSource<bool>
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002B68")]
    [CompilerGenerated]
    private struct _003CCompleteByTimeout_003Ed__2 : IAsyncStateMachine
    {
        [Token(Token = "0x400EFD9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400EFDA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400EFDB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public float t;

        [Token(Token = "0x400EFDC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public SafeTaskCompleteSource _003C_003E4__this;

        [Token(Token = "0x400EFDD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Action callback;

        [Token(Token = "0x400EFDE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public string name;

        [Token(Token = "0x400EFDF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6010FD6")]
        [Address(RVA = "0xFF31A0", Offset = "0xFF1BA0", VA = "0x180FF31A0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FD6 token=0x6010FD6 RVA=0xFF31A0");
        }

        [Token(Token = "0x6010FD7")]
        [Address(RVA = "0xFF3600", Offset = "0xFF2000", VA = "0x180FF3600", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FD7 token=0x6010FD7 RVA=0xFF3600");
        }
    }

    [Token(Token = "0x6010FD2")]
    [Address(RVA = "0xFF2D80", Offset = "0xFF1780", VA = "0x180FF2D80")]
    public void Complete()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FD2 token=0x6010FD2 RVA=0xFF2D80");
    }

    [Token(Token = "0x6010FD3")]
    [Address(RVA = "0xFF2DE0", Offset = "0xFF17E0", VA = "0x180FF2DE0")]
    public SafeTaskCompleteSource WithCompleteByTimeout(string name, float t, [Optional] Action callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FD3 token=0x6010FD3 RVA=0xFF2DE0");
    }

    [Token(Token = "0x6010FD4")]
    [Address(RVA = "0xFF2ED0", Offset = "0xFF18D0", VA = "0x180FF2ED0")]
    [AsyncStateMachine(typeof(_003CCompleteByTimeout_003Ed__2))]
    private Task CompleteByTimeout(string name, float t, [Optional] Action callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FD4 token=0x6010FD4 RVA=0xFF2ED0");
    }

    [Token(Token = "0x6010FD5")]
    [Address(RVA = "0xFF3160", Offset = "0xFF1B60", VA = "0x180FF3160")]
    public SafeTaskCompleteSource()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FD5 token=0x6010FD5 RVA=0xFF3160");
    }
}
