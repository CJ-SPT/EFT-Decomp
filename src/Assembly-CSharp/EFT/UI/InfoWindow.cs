// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.Trading;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x20038E2")]
[UsedImplicitly]
public sealed class InfoWindow : Window<WindowContext>, IAddHandler, IItemRelatedView, IRemoveHandler, IRefreshHandler
{
    [Token(Token = "0x20038E3")]
    [CompilerGenerated]
    private sealed class _003CResizeTag_003Ed__16 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4012487")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4012488")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4012489")]
        [FieldOffset(Offset = "0x20")]
        public InfoWindow _003C_003E4__this;

        [Token(Token = "0x17003883")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6015C28")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C28 token=0x6015C28 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003884")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6015C2A")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C2A token=0x6015C2A RVA=0x765DD0"); }
        }

        [Token(Token = "0x6015C25")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CResizeTag_003Ed__16(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C25 token=0x6015C25 RVA=0x6C2010");
        }

        [Token(Token = "0x6015C26")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C26 token=0x6015C26 RVA=0x6C2000");
        }

        [Token(Token = "0x6015C27")]
        [Address(RVA = "0x1548B30", Offset = "0x1547530", VA = "0x181548B30", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C27 token=0x6015C27 RVA=0x1548B30");
        }

        [Token(Token = "0x6015C29")]
        [Address(RVA = "0x1548C70", Offset = "0x1547670", VA = "0x181548C70", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C29 token=0x6015C29 RVA=0x1548C70");
        }
    }

    [Token(Token = "0x401247E")]
    private const float MIN_ALLOWED_TAG_SIZE = 40f;

    [Token(Token = "0x401247F")]
    private const float TAG_TEXT_SIDE_MARGIN = 12f;

    [Token(Token = "0x4012480")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private ItemSpecificationPanel _itemSpecificationPanel;

    [Token(Token = "0x4012481")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private TextMeshProUGUI _tagName;

    [Token(Token = "0x4012482")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private Image _tagColor;

    [Token(Token = "0x4012483")]
    [FieldOffset(Offset = "0xD8")]
    private Item _item;

    [Token(Token = "0x4012484")]
    [FieldOffset(Offset = "0xE0")]
    private ItemContext _itemContext;

    [Token(Token = "0x4012485")]
    [FieldOffset(Offset = "0xE8")]
    private IItemOwner _itemOwner;

    [Token(Token = "0x4012486")]
    [FieldOffset(Offset = "0xF0")]
    private Trader _trader;

    [Token(Token = "0x6015C1B")]
    [Address(RVA = "0x1547C40", Offset = "0x1546640", VA = "0x181547C40")]
    public WindowContext Show(
        ItemContext itemContext,
        IItemOwner itemController,
        Trader trader,
        ItemUiContext itemUiContext,
        ContextInteractions<EItemInfoButton> contextInteractions
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C1B token=0x6015C1B RVA=0x1547C40");
    }

    [Token(Token = "0x6015C1C")]
    [Address(RVA = "0x1548010", Offset = "0x1546A10", VA = "0x181548010")]
    private void OnAssortmentChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C1C token=0x6015C1C RVA=0x1548010");
    }

    [Token(Token = "0x6015C1D")]
    [Address(RVA = "0x15481B0", Offset = "0x1546BB0", VA = "0x1815481B0")]
    private void OnItemPrepared(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C1D token=0x6015C1D RVA=0x15481B0");
    }

    [Token(Token = "0x6015C1E")]
    [Address(RVA = "0x15481D0", Offset = "0x1546BD0", VA = "0x1815481D0", Slot = "41")]
    private void EFT_002EIAddHandler_002EOnItemAdded(AddItemEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C1E token=0x6015C1E RVA=0x15481D0");
    }

    [Token(Token = "0x6015C1F")]
    [Address(RVA = "0x1548290", Offset = "0x1546C90", VA = "0x181548290", Slot = "42")]
    private void EFT_002EIRemoveHandler_002EOnItemRemoved(RemoveItemEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C1F token=0x6015C1F RVA=0x1548290");
    }

    [Token(Token = "0x6015C20")]
    [Address(RVA = "0x15482D0", Offset = "0x1546CD0", VA = "0x1815482D0", Slot = "43")]
    private void EFT_002EIRefreshHandler_002EOnRefreshItem(RefreshItemEventArgs obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C20 token=0x6015C20 RVA=0x15482D0");
    }

    [Token(Token = "0x6015C21")]
    [Address(RVA = "0x15482E0", Offset = "0x1546CE0", VA = "0x1815482E0")]
    private void UpdateTag()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C21 token=0x6015C21 RVA=0x15482E0");
    }

    [Token(Token = "0x6015C22")]
    [Address(RVA = "0x1548610", Offset = "0x1547010", VA = "0x181548610")]
    [IteratorStateMachine(typeof(_003CResizeTag_003Ed__16))]
    private IEnumerator ResizeTag()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C22 token=0x6015C22 RVA=0x1548610");
    }

    [Token(Token = "0x6015C23")]
    [Address(RVA = "0x15486B0", Offset = "0x15470B0", VA = "0x1815486B0", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C23 token=0x6015C23 RVA=0x15486B0");
    }

    [Token(Token = "0x6015C24")]
    [Address(RVA = "0x1548AB0", Offset = "0x15474B0", VA = "0x181548AB0")]
    public InfoWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C24 token=0x6015C24 RVA=0x1548AB0");
    }
}
