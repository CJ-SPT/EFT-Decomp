// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.Interactive;

[Token(Token = "0x2003545")]
public class DoorSwitch : Door
{
    [Token(Token = "0x2003546")]
    [CompilerGenerated]
    private sealed class _003CSmoothDoorOpenCoroutine_003Ed__1 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x40110BF")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40110C0")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x40110C1")]
        [FieldOffset(Offset = "0x20")]
        public DoorSwitch _003C_003E4__this;

        [Token(Token = "0x40110C2")]
        [FieldOffset(Offset = "0x28")]
        public EDoorState state;

        [Token(Token = "0x40110C3")]
        [FieldOffset(Offset = "0x29")]
        public bool isLocalInteraction;

        [Token(Token = "0x40110C4")]
        [FieldOffset(Offset = "0x2C")]
        public float speed;

        [Token(Token = "0x17003550")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x60146C6")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146C6 token=0x60146C6 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003551")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60146C8")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146C8 token=0x60146C8 RVA=0x765DD0"); }
        }

        [Token(Token = "0x60146C3")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CSmoothDoorOpenCoroutine_003Ed__1(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146C3 token=0x60146C3 RVA=0x6C2010");
        }

        [Token(Token = "0x60146C4")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146C4 token=0x60146C4 RVA=0x6C2000");
        }

        [Token(Token = "0x60146C5")]
        [Address(RVA = "0x137D810", Offset = "0x137C210", VA = "0x18137D810", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146C5 token=0x60146C5 RVA=0x137D810");
        }

        [Token(Token = "0x60146C7")]
        [Address(RVA = "0x137D9C0", Offset = "0x137C3C0", VA = "0x18137D9C0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146C7 token=0x60146C7 RVA=0x137D9C0");
        }
    }

    [Token(Token = "0x40110BE")]
    [FieldOffset(Offset = "0x268")]
    public Switch SwitchToTrigger;

    [Token(Token = "0x1700354F")]
    public bool HasAuthority
    {
        [Token(Token = "0x60146C0")]
        [Address(RVA = "0x137D7D0", Offset = "0x137C1D0", VA = "0x18137D7D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146C0 token=0x60146C0 RVA=0x137D7D0"); }
    }

    [Token(Token = "0x60146BF")]
    [Address(RVA = "0x137D700", Offset = "0x137C100", VA = "0x18137D700", Slot = "56")]
    [IteratorStateMachine(typeof(_003CSmoothDoorOpenCoroutine_003Ed__1))]
    protected override IEnumerator SmoothDoorOpenCoroutine(EDoorState state, bool isLocalInteraction, float speed = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146BF token=0x60146BF RVA=0x137D700");
    }

    [Token(Token = "0x60146C1")]
    [Address(RVA = "0x137D7F0", Offset = "0x137C1F0", VA = "0x18137D7F0")]
    public DoorSwitch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146C1 token=0x60146C1 RVA=0x137D7F0");
    }

    [Token(Token = "0x60146C2")]
    [Address(RVA = "0x137D800", Offset = "0x137C200", VA = "0x18137D800")]
    [CompilerGenerated]
    [DebuggerHidden]
    private IEnumerator _003C_003En__0(EDoorState state, bool isLocalInteraction, float speed = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146C2 token=0x60146C2 RVA=0x137D800");
    }
}
