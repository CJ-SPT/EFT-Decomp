// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002EEC")]
public class MedKit : Meds
{
    [Token(Token = "0x2002EED")]
    [CompilerGenerated]
    private sealed class _003Cget_ItemInteractionButtons_003Ed__2
        : IEnumerable<EItemInfoButton>,
            IEnumerable,
            IEnumerator<EItemInfoButton>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x400F8C9")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400F8CA")]
        [FieldOffset(Offset = "0x14")]
        private EItemInfoButton _003C_003E2__current;

        [Token(Token = "0x400F8CB")]
        [FieldOffset(Offset = "0x18")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400F8CC")]
        [FieldOffset(Offset = "0x20")]
        public MedKit _003C_003E4__this;

        [Token(Token = "0x400F8CD")]
        [FieldOffset(Offset = "0x28")]
        private IEnumerator<EItemInfoButton> _003C_003E7__wrap1;

        [Token(Token = "0x17002D8D")]
        private EItemInfoButton System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EInventoryLogic_002EEItemInfoButton_003E_002ECurrent
        {
            [Token(Token = "0x6012053")]
            [Address(RVA = "0x871A20", Offset = "0x870420", VA = "0x180871A20", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012053 token=0x6012053 RVA=0x871A20"); }
        }

        [Token(Token = "0x17002D8E")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6012055")]
            [Address(RVA = "0x10E7050", Offset = "0x10E5A50", VA = "0x1810E7050", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012055 token=0x6012055 RVA=0x10E7050"); }
        }

        [Token(Token = "0x601204F")]
        [Address(RVA = "0x1060EB0", Offset = "0x105F8B0", VA = "0x181060EB0")]
        [DebuggerHidden]
        public _003Cget_ItemInteractionButtons_003Ed__2(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601204F token=0x601204F RVA=0x1060EB0");
        }

        [Token(Token = "0x6012050")]
        [Address(RVA = "0x10E6BE0", Offset = "0x10E55E0", VA = "0x1810E6BE0", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012050 token=0x6012050 RVA=0x10E6BE0");
        }

        [Token(Token = "0x6012051")]
        [Address(RVA = "0x10E6CB0", Offset = "0x10E56B0", VA = "0x1810E6CB0", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012051 token=0x6012051 RVA=0x10E6CB0");
        }

        [Token(Token = "0x6012052")]
        [Address(RVA = "0x10E6FB0", Offset = "0x10E59B0", VA = "0x1810E6FB0")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012052 token=0x6012052 RVA=0x10E6FB0");
        }

        [Token(Token = "0x6012054")]
        [Address(RVA = "0x10E7010", Offset = "0x10E5A10", VA = "0x1810E7010", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012054 token=0x6012054 RVA=0x10E7010");
        }

        [Token(Token = "0x6012056")]
        [Address(RVA = "0x10E70A0", Offset = "0x10E5AA0", VA = "0x1810E70A0", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<EItemInfoButton> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EInventoryLogic_002EEItemInfoButton_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012056 token=0x6012056 RVA=0x10E70A0");
        }

        [Token(Token = "0x6012057")]
        [Address(RVA = "0x10E70A0", Offset = "0x10E5AA0", VA = "0x1810E70A0", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012057 token=0x6012057 RVA=0x10E70A0");
        }
    }

    [Token(Token = "0x17002D8C")]
    public override IEnumerable<EItemInfoButton> ItemInteractionButtons
    {
        [Token(Token = "0x601204D")]
        [Address(RVA = "0x10E6AE0", Offset = "0x10E54E0", VA = "0x1810E6AE0", Slot = "27")]
        [IteratorStateMachine(typeof(_003Cget_ItemInteractionButtons_003Ed__2))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601204D token=0x601204D RVA=0x10E6AE0"); }
    }

    [Token(Token = "0x601204C")]
    [Address(RVA = "0x10E6AD0", Offset = "0x10E54D0", VA = "0x1810E6AD0")]
    public MedKit(string id, MedKitTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601204C token=0x601204C RVA=0x10E6AD0");
    }

    [Token(Token = "0x601204E")]
    [Address(RVA = "0x10E6B90", Offset = "0x10E5590", VA = "0x1810E6B90")]
    [CompilerGenerated]
    [DebuggerHidden]
    private IEnumerable<EItemInfoButton> _003C_003En__0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601204E token=0x601204E RVA=0x10E6B90");
    }
}
