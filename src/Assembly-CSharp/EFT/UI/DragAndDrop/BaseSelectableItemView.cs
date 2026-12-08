// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.UI.Insurance;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI.DragAndDrop;

[Token(Token = "0x2003EE1")]
public abstract class BaseSelectableItemView : StaticGridItemView
{
    [Token(Token = "0x4014586")]
    [FieldOffset(Offset = "0x2E0")]
    [SerializeField]
    private GameObject _selectedMark;

    [Token(Token = "0x4014587")]
    [FieldOffset(Offset = "0x2E8")]
    [SerializeField]
    private GameObject _selectedBackground;

    [Token(Token = "0x4014588")]
    [FieldOffset(Offset = "0x2F0")]
    [CompilerGenerated]
    private SelectableItemContext SelectableContext__BackingField;

    [Token(Token = "0x17003C42")]
    protected SelectableItemContext SelectableContext
    {
        [Token(Token = "0x6017F1F")]
        [Address(RVA = "0x80ABD0", Offset = "0x8095D0", VA = "0x18080ABD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06017F1F nativeRVA=0x80ABD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SelectableContext__BackingField;
        }
        [Token(Token = "0x6017F20")]
        [Address(RVA = "0x80ABE0", Offset = "0x8095E0", VA = "0x18080ABE0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F20 token=0x6017F20 RVA=0x80ABE0"); }
    }

    [Token(Token = "0x6017F21")]
    [Address(RVA = "0x18593D0", Offset = "0x1857DD0", VA = "0x1818593D0")]
    protected void NewBaseSelectableItemView(
        Item item,
        SelectableItemContext sourceItemContext,
        ItemRotation rotation,
        ItemController itemController,
        IItemOwner itemOwner,
        FilterPanel filterPanel,
        IContainerView container,
        ItemUiContext itemUiContext,
        InsuranceCompany insurance
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F21 token=0x6017F21 RVA=0x18593D0");
    }

    [Token(Token = "0x6017F22")]
    protected abstract void SetAvailability(bool available, string tooltip);

    [Token(Token = "0x6017F23")]
    [Address(RVA = "0x1859700", Offset = "0x1858100", VA = "0x181859700", Slot = "73")]
    protected virtual void SetItemSelected(bool selected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F23 token=0x6017F23 RVA=0x1859700");
    }

    [Token(Token = "0x6017F24")]
    [Address(RVA = "0x1859750", Offset = "0x1858150", VA = "0x181859750", Slot = "63")]
    protected override void OnRefreshItem(RefreshItemEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F24 token=0x6017F24 RVA=0x1859750");
    }

    [Token(Token = "0x6017F25")]
    [Address(RVA = "0x1859970", Offset = "0x1858370", VA = "0x181859970", Slot = "45")]
    protected override void OnClick(PointerEventData.InputButton button, Vector2 position, bool doubleClick)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F25 token=0x6017F25 RVA=0x1859970");
    }

    [Token(Token = "0x6017F26")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "31")]
    public override void UpdateRemoveError(bool ignoreMalfunctions = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F26 token=0x6017F26 RVA=0x6C2000");
    }

    [Token(Token = "0x6017F27")]
    [Address(RVA = "0x1859AA0", Offset = "0x18584A0", VA = "0x181859AA0", Slot = "48")]
    public override void Kill()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F27 token=0x6017F27 RVA=0x1859AA0");
    }

    [Token(Token = "0x6017F28")]
    [Address(RVA = "0x14DAA50", Offset = "0x14D9450", VA = "0x1814DAA50")]
    protected BaseSelectableItemView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F28 token=0x6017F28 RVA=0x14DAA50");
    }

    [Token(Token = "0x6017F29")]
    [Address(RVA = "0x1859B10", Offset = "0x1858510", VA = "0x181859B10")]
    [CompilerGenerated]
    private void _003CNewBaseSelectableItemView_003Eb__6_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F29 token=0x6017F29 RVA=0x1859B10");
    }
}
