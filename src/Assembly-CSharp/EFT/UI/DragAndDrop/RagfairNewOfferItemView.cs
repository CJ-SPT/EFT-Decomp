// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Diz.Binding;
using EFT.InventoryLogic;
using EFT.UI.Insurance;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI.DragAndDrop;

[Token(Token = "0x2003F03")]
public sealed class RagfairNewOfferItemView : GridItemView
{
    [Token(Token = "0x4014655")]
    [FieldOffset(Offset = "0x2E0")]
    [SerializeField]
    private GameObject _selectedMark;

    [Token(Token = "0x4014656")]
    [FieldOffset(Offset = "0x2E8")]
    [SerializeField]
    private GameObject _selectedBackground;

    [Token(Token = "0x4014657")]
    [FieldOffset(Offset = "0x2F0")]
    private bool _selected;

    [Token(Token = "0x4014658")]
    [FieldOffset(Offset = "0x2F1")]
    private bool _canSelect;

    [Token(Token = "0x4014659")]
    [FieldOffset(Offset = "0x2F8")]
    private readonly BindableState<bool> _canBeOffered;

    [Token(Token = "0x401465A")]
    [FieldOffset(Offset = "0x300")]
    private readonly BindableState<bool> _lockedBecauseOfOfferCellsCount;

    [Token(Token = "0x401465B")]
    [FieldOffset(Offset = "0x308")]
    private RagfairNewOfferContext _offerContext;

    [Token(Token = "0x17003C79")]
    private bool CanSelect
    {
        [Token(Token = "0x6018082")]
        [Address(RVA = "0x18760C0", Offset = "0x1874AC0", VA = "0x1818760C0")]
        get
        {
            // Reimplemented token=0x06018082 nativeRVA=0x18760C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._canSelect;
        }
    }

    [Token(Token = "0x17003C7A")]
    protected override IBindable<float> Transparency
    {
        [Token(Token = "0x6018083")]
        [Address(RVA = "0x18760D0", Offset = "0x1874AD0", VA = "0x1818760D0", Slot = "25")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018083 token=0x6018083 RVA=0x18760D0"); }
    }

    [Token(Token = "0x17003C7B")]
    private bool SuitsAsContainer
    {
        [Token(Token = "0x6018084")]
        [Address(RVA = "0x18761A0", Offset = "0x1874BA0", VA = "0x1818761A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018084 token=0x6018084 RVA=0x18761A0"); }
    }

    [Token(Token = "0x6018085")]
    [Address(RVA = "0x1876220", Offset = "0x1874C20", VA = "0x181876220")]
    public static RagfairNewOfferItemView Create(
        Item item,
        NewOfferItemContext sourceContext,
        ItemRotation rotation,
        ItemController itemController,
        IItemOwner itemOwner,
        [CanBeNull] FilterPanel filterPanel,
        [CanBeNull] IContainerView container,
        ItemUiContext itemUiContext,
        InsuranceCompany insurance,
        bool canSelect
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018085 token=0x6018085 RVA=0x1876220");
    }

    [Token(Token = "0x6018086")]
    [Address(RVA = "0x1876360", Offset = "0x1874D60", VA = "0x181876360")]
    private RagfairNewOfferItemView NewItemView(
        Item item,
        NewOfferItemContext sourceContext,
        ItemRotation rotation,
        ItemController itemController,
        IItemOwner itemOwner,
        [CanBeNull] FilterPanel filterPanel,
        [CanBeNull] IContainerView container,
        ItemUiContext itemUiContext,
        InsuranceCompany insurance,
        bool canSelect
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018086 token=0x6018086 RVA=0x1876360");
    }

    [Token(Token = "0x6018087")]
    [Address(RVA = "0x18767D0", Offset = "0x18751D0", VA = "0x1818767D0", Slot = "64")]
    protected override void OnItemAdded(AddItemEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018087 token=0x6018087 RVA=0x18767D0");
    }

    [Token(Token = "0x6018088")]
    [Address(RVA = "0x18768D0", Offset = "0x18752D0", VA = "0x1818768D0", Slot = "65")]
    protected override void OnItemRemoved(RemoveItemEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018088 token=0x6018088 RVA=0x18768D0");
    }

    [Token(Token = "0x6018089")]
    [Address(RVA = "0x1876A00", Offset = "0x1875400", VA = "0x181876A00")]
    private void CheckIfOfferTakesMaxCells(bool isMaxCellsCount, Item templateItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018089 token=0x6018089 RVA=0x1876A00");
    }

    [Token(Token = "0x601808A")]
    [Address(RVA = "0x1876A70", Offset = "0x1875470", VA = "0x181876A70")]
    private void OnItemSelectedStatus(Item item, bool selected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601808A token=0x601808A RVA=0x1876A70");
    }

    [Token(Token = "0x601808B")]
    [Address(RVA = "0x1876AE0", Offset = "0x18754E0", VA = "0x181876AE0")]
    private void SetSelectedStatus(bool selected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601808B token=0x601808B RVA=0x1876AE0");
    }

    [Token(Token = "0x601808C")]
    [Address(RVA = "0x1876B40", Offset = "0x1875540", VA = "0x181876B40")]
    private void SetEmptyState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601808C token=0x601808C RVA=0x1876B40");
    }

    [Token(Token = "0x601808D")]
    [Address(RVA = "0x1876C00", Offset = "0x1875600", VA = "0x181876C00", Slot = "43")]
    public override void OnPointerEnter(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601808D token=0x601808D RVA=0x1876C00");
    }

    [Token(Token = "0x601808E")]
    [Address(RVA = "0x1876CC0", Offset = "0x18756C0", VA = "0x181876CC0", Slot = "45")]
    protected override void OnClick(PointerEventData.InputButton button, Vector2 position, bool doubleClick)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601808E token=0x601808E RVA=0x1876CC0");
    }

    [Token(Token = "0x601808F")]
    [Address(RVA = "0x1876E00", Offset = "0x1875800", VA = "0x181876E00", Slot = "41")]
    public override void OnEndDrag(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601808F token=0x601808F RVA=0x1876E00");
    }

    [Token(Token = "0x6018090")]
    [Address(RVA = "0x1876EF0", Offset = "0x18758F0", VA = "0x181876EF0", Slot = "48")]
    public override void Kill()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018090 token=0x6018090 RVA=0x1876EF0");
    }

    [Token(Token = "0x6018091")]
    [Address(RVA = "0x1877180", Offset = "0x1875B80", VA = "0x181877180")]
    public RagfairNewOfferItemView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018091 token=0x6018091 RVA=0x1877180");
    }

    [Token(Token = "0x6018092")]
    [Address(RVA = "0x1877320", Offset = "0x1875D20", VA = "0x181877320")]
    [CompilerGenerated]
    private float _003Cget_Transparency_003Eb__10_0(float baseTransparent, bool canBeOffered, bool maxCountReached)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018092 token=0x6018092 RVA=0x1877320");
    }
}
