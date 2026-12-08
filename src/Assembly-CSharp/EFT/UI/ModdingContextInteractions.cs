// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x20038C6")]
public sealed class ModdingContextInteractions : BaseItemContextInteractions
{
    [Token(Token = "0x20038C7")]
    [CompilerGenerated]
    private sealed class _003Cget_AvailableInteractions_003Ed__3
        : IEnumerable<EItemInfoButton>,
            IEnumerable,
            IEnumerator<EItemInfoButton>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x401241F")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4012420")]
        [FieldOffset(Offset = "0x14")]
        private EItemInfoButton _003C_003E2__current;

        [Token(Token = "0x4012421")]
        [FieldOffset(Offset = "0x18")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x4012422")]
        [FieldOffset(Offset = "0x20")]
        public ModdingContextInteractions _003C_003E4__this;

        [Token(Token = "0x4012423")]
        [FieldOffset(Offset = "0x28")]
        private IEnumerator<EItemInfoButton> _003C_003E7__wrap1;

        [Token(Token = "0x1700386E")]
        private EItemInfoButton System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EInventoryLogic_002EEItemInfoButton_003E_002ECurrent
        {
            [Token(Token = "0x6015BA2")]
            [Address(RVA = "0x871A20", Offset = "0x870420", VA = "0x180871A20", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015BA2 token=0x6015BA2 RVA=0x871A20"); }
        }

        [Token(Token = "0x1700386F")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6015BA4")]
            [Address(RVA = "0x153E630", Offset = "0x153D030", VA = "0x18153E630", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015BA4 token=0x6015BA4 RVA=0x153E630"); }
        }

        [Token(Token = "0x6015B9E")]
        [Address(RVA = "0x1060EB0", Offset = "0x105F8B0", VA = "0x181060EB0")]
        [DebuggerHidden]
        public _003Cget_AvailableInteractions_003Ed__3(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B9E token=0x6015B9E RVA=0x1060EB0");
        }

        [Token(Token = "0x6015B9F")]
        [Address(RVA = "0x153E150", Offset = "0x153CB50", VA = "0x18153E150", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B9F token=0x6015B9F RVA=0x153E150");
        }

        [Token(Token = "0x6015BA0")]
        [Address(RVA = "0x153E220", Offset = "0x153CC20", VA = "0x18153E220", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015BA0 token=0x6015BA0 RVA=0x153E220");
        }

        [Token(Token = "0x6015BA1")]
        [Address(RVA = "0x153E590", Offset = "0x153CF90", VA = "0x18153E590")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015BA1 token=0x6015BA1 RVA=0x153E590");
        }

        [Token(Token = "0x6015BA3")]
        [Address(RVA = "0x153E5F0", Offset = "0x153CFF0", VA = "0x18153E5F0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015BA3 token=0x6015BA3 RVA=0x153E5F0");
        }

        [Token(Token = "0x6015BA5")]
        [Address(RVA = "0x153E680", Offset = "0x153D080", VA = "0x18153E680", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<EItemInfoButton> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EInventoryLogic_002EEItemInfoButton_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015BA5 token=0x6015BA5 RVA=0x153E680");
        }

        [Token(Token = "0x6015BA6")]
        [Address(RVA = "0x153E680", Offset = "0x153D080", VA = "0x18153E680", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015BA6 token=0x6015BA6 RVA=0x153E680");
        }
    }

    [Token(Token = "0x401241D")]
    [FieldOffset(Offset = "0x0")]
    private static readonly IEnumerable<EItemInfoButton> _interactions;

    [Token(Token = "0x401241E")]
    [FieldOffset(Offset = "0x60")]
    private readonly ModdingSelectableItemContext _itemContext;

    [Token(Token = "0x1700386D")]
    protected override IEnumerable<EItemInfoButton> AvailableInteractions
    {
        [Token(Token = "0x6015B9B")]
        [Address(RVA = "0x153DDE0", Offset = "0x153C7E0", VA = "0x18153DDE0", Slot = "17")]
        [IteratorStateMachine(typeof(_003Cget_AvailableInteractions_003Ed__3))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B9B token=0x6015B9B RVA=0x153DDE0"); }
    }

    [Token(Token = "0x6015B9C")]
    [Address(RVA = "0x153DE90", Offset = "0x153C890", VA = "0x18153DE90")]
    public ModdingContextInteractions(ModdingSelectableItemContext itemContext, ItemUiContext itemUiContext, Action closeAction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B9C token=0x6015B9C RVA=0x153DE90");
    }

    [Token(Token = "0x6015B9D")]
    [Address(RVA = "0x153DF00", Offset = "0x153C900", VA = "0x18153DF00")]
    static ModdingContextInteractions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B9D token=0x6015B9D RVA=0x153DF00");
    }
}
