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

[Token(Token = "0x2003EFC")]
public sealed class ModdingSelectableItemView : SelectableItemView
{
    [Token(Token = "0x4014634")]
    [FieldOffset(Offset = "0x318")]
    [SerializeField]
    private GameObject _notAvailable;

    [Token(Token = "0x4014635")]
    [FieldOffset(Offset = "0x320")]
    [SerializeField]
    private GameObject _availableFromMerchants;

    [Token(Token = "0x4014636")]
    [FieldOffset(Offset = "0x328")]
    [SerializeField]
    private GameObject _infoIcons;

    [Token(Token = "0x4014637")]
    [FieldOffset(Offset = "0x330")]
    private ModdingSelectableItemContext _moddingContext;

    [Token(Token = "0x4014638")]
    [FieldOffset(Offset = "0x338")]
    [CompilerGenerated]
    private bool CanSelect__BackingField;

    [Token(Token = "0x17003C75")]
    private bool CanSelect
    {
        [Token(Token = "0x6018052")]
        [Address(RVA = "0x18726F0", Offset = "0x18710F0", VA = "0x1818726F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06018052 nativeRVA=0x18726F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CanSelect__BackingField;
        }
        [Token(Token = "0x6018053")]
        [Address(RVA = "0x1872700", Offset = "0x1871100", VA = "0x181872700")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06018053 nativeRVA=0x1872700.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CanSelect__BackingField = value;
        }
    }

    [Token(Token = "0x17003C76")]
    public override ItemRotation ItemRotation
    {
        [Token(Token = "0x6018054")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "23")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018054 token=0x6018054 RVA=0x6C36F0"); }
        [Token(Token = "0x6018055")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "24")]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018055 token=0x6018055 RVA=0x6C2000"); }
    }

    [Token(Token = "0x6018056")]
    [Address(RVA = "0x1872710", Offset = "0x1871110", VA = "0x181872710")]
    public static ModdingSelectableItemView Create(
        Item item,
        ModdingSelectableItemContext sourceContext,
        ItemRotation rotation,
        ItemController itemController,
        IItemOwner itemOwner,
        FilterPanel filterPanel,
        IContainerView container,
        ItemUiContext itemUiContext,
        InsuranceCompany insurance,
        bool canSelect
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018056 token=0x6018056 RVA=0x1872710");
    }

    [Token(Token = "0x6018057")]
    [Address(RVA = "0x1872840", Offset = "0x1871240", VA = "0x181872840")]
    private ModdingSelectableItemView NewModdingSelectableItemView(
        Item item,
        ModdingSelectableItemContext sourceContext,
        ItemRotation rotation,
        ItemController itemController,
        IItemOwner itemOwner,
        FilterPanel filterPanel,
        IContainerView container,
        ItemUiContext itemUiContext,
        InsuranceCompany insurance,
        bool canSelect
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018057 token=0x6018057 RVA=0x1872840");
    }

    [Token(Token = "0x6018058")]
    [Address(RVA = "0x1872A60", Offset = "0x1871460", VA = "0x181872A60", Slot = "43")]
    public override void OnPointerEnter(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018058 token=0x6018058 RVA=0x1872A60");
    }

    [Token(Token = "0x6018059")]
    [Address(RVA = "0x1872B00", Offset = "0x1871500", VA = "0x181872B00", Slot = "44")]
    public override void OnPointerExit(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018059 token=0x6018059 RVA=0x1872B00");
    }

    [Token(Token = "0x601805A")]
    [Address(RVA = "0x1872B40", Offset = "0x1871540", VA = "0x181872B40", Slot = "45")]
    protected override void OnClick(PointerEventData.InputButton button, Vector2 position, bool doubleClick)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601805A token=0x601805A RVA=0x1872B40");
    }

    [Token(Token = "0x601805B")]
    [Address(RVA = "0x14DAA50", Offset = "0x14D9450", VA = "0x1814DAA50")]
    public ModdingSelectableItemView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601805B token=0x601805B RVA=0x14DAA50");
    }
}
