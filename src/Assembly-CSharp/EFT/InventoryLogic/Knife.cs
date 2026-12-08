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

[Token(Token = "0x2002EC8")]
public class Knife : Item
{
    [Token(Token = "0x2002EC9")]
    [CompilerGenerated]
    private sealed class _003Cget_ItemInteractionButtons_003Ed__5
        : IEnumerable<EItemInfoButton>,
            IEnumerable,
            IEnumerator<EItemInfoButton>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x400F864")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400F865")]
        [FieldOffset(Offset = "0x14")]
        private EItemInfoButton _003C_003E2__current;

        [Token(Token = "0x400F866")]
        [FieldOffset(Offset = "0x18")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400F867")]
        [FieldOffset(Offset = "0x20")]
        public Knife _003C_003E4__this;

        [Token(Token = "0x400F868")]
        [FieldOffset(Offset = "0x28")]
        private IEnumerator<EItemInfoButton> _003C_003E7__wrap1;

        [Token(Token = "0x17002D4A")]
        private EItemInfoButton System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EInventoryLogic_002EEItemInfoButton_003E_002ECurrent
        {
            [Token(Token = "0x6011F87")]
            [Address(RVA = "0x871A20", Offset = "0x870420", VA = "0x180871A20", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011F87 token=0x6011F87 RVA=0x871A20"); }
        }

        [Token(Token = "0x17002D4B")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6011F89")]
            [Address(RVA = "0x10DDEC0", Offset = "0x10DC8C0", VA = "0x1810DDEC0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011F89 token=0x6011F89 RVA=0x10DDEC0"); }
        }

        [Token(Token = "0x6011F83")]
        [Address(RVA = "0x1060EB0", Offset = "0x105F8B0", VA = "0x181060EB0")]
        [DebuggerHidden]
        public _003Cget_ItemInteractionButtons_003Ed__5(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011F83 token=0x6011F83 RVA=0x1060EB0");
        }

        [Token(Token = "0x6011F84")]
        [Address(RVA = "0x10DDA80", Offset = "0x10DC480", VA = "0x1810DDA80", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011F84 token=0x6011F84 RVA=0x10DDA80");
        }

        [Token(Token = "0x6011F85")]
        [Address(RVA = "0x10DDB50", Offset = "0x10DC550", VA = "0x1810DDB50", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011F85 token=0x6011F85 RVA=0x10DDB50");
        }

        [Token(Token = "0x6011F86")]
        [Address(RVA = "0x10DDE20", Offset = "0x10DC820", VA = "0x1810DDE20")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011F86 token=0x6011F86 RVA=0x10DDE20");
        }

        [Token(Token = "0x6011F88")]
        [Address(RVA = "0x10DDE80", Offset = "0x10DC880", VA = "0x1810DDE80", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011F88 token=0x6011F88 RVA=0x10DDE80");
        }

        [Token(Token = "0x6011F8A")]
        [Address(RVA = "0x10DDF10", Offset = "0x10DC910", VA = "0x1810DDF10", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<EItemInfoButton> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EInventoryLogic_002EEItemInfoButton_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011F8A token=0x6011F8A RVA=0x10DDF10");
        }

        [Token(Token = "0x6011F8B")]
        [Address(RVA = "0x10DDF10", Offset = "0x10DC910", VA = "0x1810DDF10", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011F8B token=0x6011F8B RVA=0x10DDF10");
        }
    }

    [Token(Token = "0x400F861")]
    [FieldOffset(Offset = "0x78")]
    [Component]
    public readonly SideEffectComponent SideEffect;

    [Token(Token = "0x400F862")]
    [FieldOffset(Offset = "0x80")]
    [Component]
    public readonly RepairableComponent Repairable;

    [Token(Token = "0x400F863")]
    [FieldOffset(Offset = "0x88")]
    [Component]
    public readonly KnifeComponent KnifeComponent;

    [Token(Token = "0x17002D49")]
    public override IEnumerable<EItemInfoButton> ItemInteractionButtons
    {
        [Token(Token = "0x6011F81")]
        [Address(RVA = "0x10DD9D0", Offset = "0x10DC3D0", VA = "0x1810DD9D0", Slot = "27")]
        [IteratorStateMachine(typeof(_003Cget_ItemInteractionButtons_003Ed__5))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011F81 token=0x6011F81 RVA=0x10DD9D0"); }
    }

    [Token(Token = "0x6011F80")]
    [Address(RVA = "0x10DD730", Offset = "0x10DC130", VA = "0x1810DD730")]
    public Knife(string id, KnifeTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011F80 token=0x6011F80 RVA=0x10DD730");
    }

    [Token(Token = "0x6011F82")]
    [Address(RVA = "0x10C02F0", Offset = "0x10BECF0", VA = "0x1810C02F0")]
    [CompilerGenerated]
    [DebuggerHidden]
    private IEnumerable<EItemInfoButton> _003C_003En__0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011F82 token=0x6011F82 RVA=0x10C02F0");
    }
}
