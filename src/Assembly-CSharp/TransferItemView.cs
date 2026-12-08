// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Diz.Binding;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.DragAndDrop;
using EFT.UI.Insurance;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;

[Token(Token = "0x2000C56")]
public class TransferItemView : GridItemView
{
    [Serializable]
    [Token(Token = "0x2000C57")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40049D9")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40049DA")]
        [FieldOffset(Offset = "0x8")]
        public static Func<float, bool, bool, float> _003C_003E9__6_0;

        [Token(Token = "0x6005689")]
        [Address(RVA = "0x1F036C0", Offset = "0x1F020C0", VA = "0x181F036C0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005689 token=0x6005689 RVA=0x1F036C0");
        }

        [Token(Token = "0x600568A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600568A token=0x600568A RVA=0x6C2000");
        }

        [Token(Token = "0x600568B")]
        [Address(RVA = "0x1F03760", Offset = "0x1F02160", VA = "0x181F03760")]
        internal float _003Cget_Transparency_003Eb__6_0(float baseTransparent, bool isSelectedForTransfer, bool isTransferAllowed)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600568B token=0x600568B RVA=0x1F03760");
        }
    }

    [Token(Token = "0x2000C58")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass8_0
    {
        [Token(Token = "0x40049DB")]
        [FieldOffset(Offset = "0x10")]
        public TransferItemView _003C_003E4__this;

        [Token(Token = "0x40049DC")]
        [FieldOffset(Offset = "0x18")]
        public ReferenceItemContext sourceContext;

        [Token(Token = "0x600568C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass8_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600568C token=0x600568C RVA=0x6C2000");
        }

        [Token(Token = "0x600568D")]
        [Address(RVA = "0x1F03780", Offset = "0x1F02180", VA = "0x181F03780")]
        internal void _003CNewTransferItemView_003Eb__0(bool x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600568D token=0x600568D RVA=0x1F03780");
        }
    }

    [Token(Token = "0x40049D4")]
    [FieldOffset(Offset = "0x2E0")]
    [SerializeField]
    private GameObject _stashSelectedImage;

    [Token(Token = "0x40049D5")]
    [FieldOffset(Offset = "0x2E8")]
    [SerializeField]
    private GameObject _transferSelectedImage;

    [Token(Token = "0x40049D6")]
    [FieldOffset(Offset = "0x2F0")]
    private readonly BindableState<bool> _isSelectedForTransfer;

    [Token(Token = "0x40049D7")]
    [FieldOffset(Offset = "0x2F8")]
    private readonly BindableState<bool> _isTransferAllowed;

    [Token(Token = "0x40049D8")]
    [FieldOffset(Offset = "0x300")]
    private SelectableItemContext _selectableItemContext;

    [Token(Token = "0x17000D43")]
    protected override IBindable<float> Transparency
    {
        [Token(Token = "0x600567B")]
        [Address(RVA = "0x1F02680", Offset = "0x1F01080", VA = "0x181F02680", Slot = "25")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600567B token=0x600567B RVA=0x1F02680"); }
    }

    [Token(Token = "0x600567C")]
    [Address(RVA = "0x1F02820", Offset = "0x1F01220", VA = "0x181F02820")]
    public static TransferItemView Create(
        Item item,
        ReferenceItemContext sourceContext,
        ItemRotation rotation,
        ItemController inventoryController,
        IItemOwner itemOwner,
        FilterPanel filterPanel,
        IContainerView container,
        ItemUiContext itemUiContext,
        InsuranceCompany insurance
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600567C token=0x600567C RVA=0x1F02820");
    }

    [Token(Token = "0x600567D")]
    [Address(RVA = "0x1F02930", Offset = "0x1F01330", VA = "0x181F02930")]
    private TransferItemView NewTransferItemView(
        Item item,
        ReferenceItemContext sourceContext,
        ItemRotation rotation,
        ItemController itemController,
        IItemOwner itemOwner,
        FilterPanel filterPanel,
        IContainerView container,
        ItemUiContext itemUiContext,
        InsuranceCompany insurance
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600567D token=0x600567D RVA=0x1F02930");
    }

    [Token(Token = "0x600567E")]
    [Address(RVA = "0x80ACB0", Offset = "0x8096B0", VA = "0x18080ACB0", Slot = "28")]
    protected override ItemContext CreateNewItemContext(ItemContext sourceContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600567E token=0x600567E RVA=0x80ACB0");
    }

    [Token(Token = "0x600567F")]
    [Address(RVA = "0x1F02D10", Offset = "0x1F01710", VA = "0x181F02D10", Slot = "67")]
    protected override void ShowTooltip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600567F token=0x600567F RVA=0x1F02D10");
    }

    [Token(Token = "0x6005680")]
    [Address(RVA = "0x1F02FF0", Offset = "0x1F019F0", VA = "0x181F02FF0")]
    private void ItemChanged(ItemEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005680 token=0x6005680 RVA=0x1F02FF0");
    }

    [Token(Token = "0x6005681")]
    [Address(RVA = "0x1F03100", Offset = "0x1F01B00", VA = "0x181F03100", Slot = "64")]
    protected override void OnItemAdded(AddItemEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005681 token=0x6005681 RVA=0x1F03100");
    }

    [Token(Token = "0x6005682")]
    [Address(RVA = "0x1F03130", Offset = "0x1F01B30", VA = "0x181F03130", Slot = "65")]
    protected override void OnItemRemoved(RemoveItemEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005682 token=0x6005682 RVA=0x1F03130");
    }

    [Token(Token = "0x6005683")]
    [Address(RVA = "0x1F031A0", Offset = "0x1F01BA0", VA = "0x181F031A0", Slot = "35")]
    protected override void UpdateStaticInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005683 token=0x6005683 RVA=0x1F031A0");
    }

    [Token(Token = "0x6005684")]
    [Address(RVA = "0x1F031C0", Offset = "0x1F01BC0", VA = "0x181F031C0")]
    private void UpdateItemTransferAvailability()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005684 token=0x6005684 RVA=0x1F031C0");
    }

    [Token(Token = "0x6005685")]
    [Address(RVA = "0x1F03260", Offset = "0x1F01C60", VA = "0x181F03260", Slot = "62")]
    protected override void ChangeSelectedStatus(bool selected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005685 token=0x6005685 RVA=0x1F03260");
    }

    [Token(Token = "0x6005686")]
    [Address(RVA = "0x1F03390", Offset = "0x1F01D90", VA = "0x181F03390", Slot = "45")]
    protected override void OnClick(PointerEventData.InputButton button, Vector2 position, bool doubleClick)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005686 token=0x6005686 RVA=0x1F03390");
    }

    [Token(Token = "0x6005687")]
    [Address(RVA = "0x1F034B0", Offset = "0x1F01EB0", VA = "0x181F034B0", Slot = "48")]
    public override void Kill()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005687 token=0x6005687 RVA=0x1F034B0");
    }

    [Token(Token = "0x6005688")]
    [Address(RVA = "0x1F03520", Offset = "0x1F01F20", VA = "0x181F03520")]
    public TransferItemView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005688 token=0x6005688 RVA=0x1F03520");
    }
}
