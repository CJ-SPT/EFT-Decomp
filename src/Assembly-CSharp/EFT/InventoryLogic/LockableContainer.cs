// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Diz.LanguageExtensions;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002ED5")]
public class LockableContainer : CompoundItem
{
    [Token(Token = "0x2002ED6")]
    [CompilerGenerated]
    private sealed class _003Cget_ItemInteractionButtons_003Ed__7
        : IEnumerable<EItemInfoButton>,
            IEnumerable,
            IEnumerator<EItemInfoButton>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x400F88D")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400F88E")]
        [FieldOffset(Offset = "0x14")]
        private EItemInfoButton _003C_003E2__current;

        [Token(Token = "0x400F88F")]
        [FieldOffset(Offset = "0x18")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400F890")]
        [FieldOffset(Offset = "0x20")]
        public LockableContainer _003C_003E4__this;

        [Token(Token = "0x400F891")]
        [FieldOffset(Offset = "0x28")]
        private IEnumerator<EItemInfoButton> _003C_003E7__wrap1;

        [Token(Token = "0x17002D6D")]
        private EItemInfoButton System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EInventoryLogic_002EEItemInfoButton_003E_002ECurrent
        {
            [Token(Token = "0x6011FDA")]
            [Address(RVA = "0x871A20", Offset = "0x870420", VA = "0x180871A20", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FDA token=0x6011FDA RVA=0x871A20"); }
        }

        [Token(Token = "0x17002D6E")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6011FDC")]
            [Address(RVA = "0x10E0ED0", Offset = "0x10DF8D0", VA = "0x1810E0ED0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FDC token=0x6011FDC RVA=0x10E0ED0"); }
        }

        [Token(Token = "0x6011FD6")]
        [Address(RVA = "0x1060EB0", Offset = "0x105F8B0", VA = "0x181060EB0")]
        [DebuggerHidden]
        public _003Cget_ItemInteractionButtons_003Ed__7(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FD6 token=0x6011FD6 RVA=0x1060EB0");
        }

        [Token(Token = "0x6011FD7")]
        [Address(RVA = "0x10E0A40", Offset = "0x10DF440", VA = "0x1810E0A40", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FD7 token=0x6011FD7 RVA=0x10E0A40");
        }

        [Token(Token = "0x6011FD8")]
        [Address(RVA = "0x10E0B10", Offset = "0x10DF510", VA = "0x1810E0B10", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FD8 token=0x6011FD8 RVA=0x10E0B10");
        }

        [Token(Token = "0x6011FD9")]
        [Address(RVA = "0x10E0E30", Offset = "0x10DF830", VA = "0x1810E0E30")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FD9 token=0x6011FD9 RVA=0x10E0E30");
        }

        [Token(Token = "0x6011FDB")]
        [Address(RVA = "0x10E0E90", Offset = "0x10DF890", VA = "0x1810E0E90", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FDB token=0x6011FDB RVA=0x10E0E90");
        }

        [Token(Token = "0x6011FDD")]
        [Address(RVA = "0x10E0F20", Offset = "0x10DF920", VA = "0x1810E0F20", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<EItemInfoButton> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EInventoryLogic_002EEItemInfoButton_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FDD token=0x6011FDD RVA=0x10E0F20");
        }

        [Token(Token = "0x6011FDE")]
        [Address(RVA = "0x10E0F20", Offset = "0x10DF920", VA = "0x1810E0F20", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FDE token=0x6011FDE RVA=0x10E0F20");
        }
    }

    [Token(Token = "0x400F88B")]
    [FieldOffset(Offset = "0x90")]
    [Component]
    public readonly LockableComponent Lockable;

    [Token(Token = "0x400F88C")]
    [FieldOffset(Offset = "0x98")]
    [Component]
    public readonly TagComponent Tag;

    [Token(Token = "0x17002D6B")]
    public override bool IsContainer
    {
        [Token(Token = "0x6011FD1")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "16")]
        get
        {
            // Reimplemented token=0x06011FD1 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x17002D6C")]
    public override IEnumerable<EItemInfoButton> ItemInteractionButtons
    {
        [Token(Token = "0x6011FD4")]
        [Address(RVA = "0x10E0990", Offset = "0x10DF390", VA = "0x1810E0990", Slot = "27")]
        [IteratorStateMachine(typeof(_003Cget_ItemInteractionButtons_003Ed__7))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FD4 token=0x6011FD4 RVA=0x10E0990"); }
    }

    [Token(Token = "0x6011FD2")]
    [Address(RVA = "0x10E06A0", Offset = "0x10DF0A0", VA = "0x1810E06A0")]
    public LockableContainer(string id, LockableContainerTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FD2 token=0x6011FD2 RVA=0x10E06A0");
    }

    [Token(Token = "0x6011FD3")]
    [Address(RVA = "0x10E0930", Offset = "0x10DF330", VA = "0x1810E0930", Slot = "37")]
    public override OperationResult Apply(ItemController itemController, Item item, int count, bool simulate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FD3 token=0x6011FD3 RVA=0x10E0930");
    }

    [Token(Token = "0x6011FD5")]
    [Address(RVA = "0x10C02F0", Offset = "0x10BECF0", VA = "0x1810C02F0")]
    [CompilerGenerated]
    [DebuggerHidden]
    private IEnumerable<EItemInfoButton> _003C_003En__0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FD5 token=0x6011FD5 RVA=0x10C02F0");
    }
}
