// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002F48")]
public class SimpleContainer : CompoundItem
{
    [Token(Token = "0x2002F49")]
    [CompilerGenerated]
    private sealed class _003Cget_ItemInteractionButtons_003Ed__5
        : IEnumerable<EItemInfoButton>,
            IEnumerable,
            IEnumerator<EItemInfoButton>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x400F95F")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400F960")]
        [FieldOffset(Offset = "0x14")]
        private EItemInfoButton _003C_003E2__current;

        [Token(Token = "0x400F961")]
        [FieldOffset(Offset = "0x18")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400F962")]
        [FieldOffset(Offset = "0x20")]
        public SimpleContainer _003C_003E4__this;

        [Token(Token = "0x400F963")]
        [FieldOffset(Offset = "0x28")]
        private IEnumerator<EItemInfoButton> _003C_003E7__wrap1;

        [Token(Token = "0x17002E03")]
        private EItemInfoButton System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EInventoryLogic_002EEItemInfoButton_003E_002ECurrent
        {
            [Token(Token = "0x6012194")]
            [Address(RVA = "0x871A20", Offset = "0x870420", VA = "0x180871A20", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012194 token=0x6012194 RVA=0x871A20"); }
        }

        [Token(Token = "0x17002E04")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6012196")]
            [Address(RVA = "0x10F0B40", Offset = "0x10EF540", VA = "0x1810F0B40", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012196 token=0x6012196 RVA=0x10F0B40"); }
        }

        [Token(Token = "0x6012190")]
        [Address(RVA = "0x1060EB0", Offset = "0x105F8B0", VA = "0x181060EB0")]
        [DebuggerHidden]
        public _003Cget_ItemInteractionButtons_003Ed__5(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012190 token=0x6012190 RVA=0x1060EB0");
        }

        [Token(Token = "0x6012191")]
        [Address(RVA = "0x10F06B0", Offset = "0x10EF0B0", VA = "0x1810F06B0", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012191 token=0x6012191 RVA=0x10F06B0");
        }

        [Token(Token = "0x6012192")]
        [Address(RVA = "0x10F0780", Offset = "0x10EF180", VA = "0x1810F0780", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012192 token=0x6012192 RVA=0x10F0780");
        }

        [Token(Token = "0x6012193")]
        [Address(RVA = "0x10F0AA0", Offset = "0x10EF4A0", VA = "0x1810F0AA0")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012193 token=0x6012193 RVA=0x10F0AA0");
        }

        [Token(Token = "0x6012195")]
        [Address(RVA = "0x10F0B00", Offset = "0x10EF500", VA = "0x1810F0B00", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012195 token=0x6012195 RVA=0x10F0B00");
        }

        [Token(Token = "0x6012197")]
        [Address(RVA = "0x10F0B90", Offset = "0x10EF590", VA = "0x1810F0B90", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<EItemInfoButton> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EInventoryLogic_002EEItemInfoButton_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012197 token=0x6012197 RVA=0x10F0B90");
        }

        [Token(Token = "0x6012198")]
        [Address(RVA = "0x10F0B90", Offset = "0x10EF590", VA = "0x1810F0B90", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012198 token=0x6012198 RVA=0x10F0B90");
        }
    }

    [Token(Token = "0x400F95E")]
    [FieldOffset(Offset = "0x90")]
    [Component]
    public readonly TagComponent Tag;

    [Token(Token = "0x17002E01")]
    public override bool IsContainer
    {
        [Token(Token = "0x601218C")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "16")]
        get
        {
            // Reimplemented token=0x0601218C nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x17002E02")]
    public override IEnumerable<EItemInfoButton> ItemInteractionButtons
    {
        [Token(Token = "0x601218E")]
        [Address(RVA = "0x10F0600", Offset = "0x10EF000", VA = "0x1810F0600", Slot = "27")]
        [IteratorStateMachine(typeof(_003Cget_ItemInteractionButtons_003Ed__5))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601218E token=0x601218E RVA=0x10F0600"); }
    }

    [Token(Token = "0x601218D")]
    [Address(RVA = "0x10F04E0", Offset = "0x10EEEE0", VA = "0x1810F04E0")]
    public SimpleContainer(string id, SimpleContainerTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601218D token=0x601218D RVA=0x10F04E0");
    }

    [Token(Token = "0x601218F")]
    [Address(RVA = "0x10C02F0", Offset = "0x10BECF0", VA = "0x1810C02F0")]
    [CompilerGenerated]
    [DebuggerHidden]
    private IEnumerable<EItemInfoButton> _003C_003En__0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601218F token=0x601218F RVA=0x10C02F0");
    }
}
