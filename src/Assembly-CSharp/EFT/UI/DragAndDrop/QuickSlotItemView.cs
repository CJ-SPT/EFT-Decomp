// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI.DragAndDrop;

[Token(Token = "0x2003F01")]
[UsedImplicitly]
public sealed class QuickSlotItemView : ItemView, IRefreshHandler, IItemRelatedView, IAddHandler, IRemoveHandler
{
    [Token(Token = "0x4014651")]
    [FieldOffset(Offset = "0x238")]
    [SerializeField]
    private TextMeshProUGUI _resourceValue;

    [Token(Token = "0x4014652")]
    [FieldOffset(Offset = "0x240")]
    private EBoundItem _boundIndex;

    [Token(Token = "0x4014653")]
    [FieldOffset(Offset = "0x248")]
    private InventoryController _inventoryController;

    [Token(Token = "0x17003C77")]
    protected override bool IsInteractable
    {
        [Token(Token = "0x6018070")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "22")]
        get
        {
            // Reimplemented token=0x06018070 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x601806F")]
    [Address(RVA = "0x1874650", Offset = "0x1873050", VA = "0x181874650")]
    public static QuickSlotItemView Create(
        Item item,
        EBoundItem boundIndex,
        InventoryController inventoryController,
        ItemUiContext itemUiContext
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601806F token=0x601806F RVA=0x1874650");
    }

    [Token(Token = "0x6018071")]
    [Address(RVA = "0x1874740", Offset = "0x1873140", VA = "0x181874740")]
    private QuickSlotItemView NewQuickSlotItemView(
        Item item,
        EBoundItem boundIndex,
        ItemRotation rotation,
        InventoryController inventoryController,
        ItemUiContext itemUiContext
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018071 token=0x6018071 RVA=0x1874740");
    }

    [Token(Token = "0x6018072")]
    [Address(RVA = "0x1874A10", Offset = "0x1873410", VA = "0x181874A10", Slot = "46")]
    protected override void UpdateScale()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018072 token=0x6018072 RVA=0x1874A10");
    }

    [Token(Token = "0x6018073")]
    [Address(RVA = "0x1874F90", Offset = "0x1873990", VA = "0x181874F90", Slot = "41")]
    public override void OnEndDrag(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018073 token=0x6018073 RVA=0x1874F90");
    }

    [Token(Token = "0x6018074")]
    [Address(RVA = "0x18750E0", Offset = "0x1873AE0", VA = "0x1818750E0", Slot = "49")]
    private void EFT_002EIRefreshHandler_002EOnRefreshItem(RefreshItemEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018074 token=0x6018074 RVA=0x18750E0");
    }

    [Token(Token = "0x6018075")]
    [Address(RVA = "0x1875170", Offset = "0x1873B70", VA = "0x181875170", Slot = "50")]
    private void EFT_002EIAddHandler_002EOnItemAdded(AddItemEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018075 token=0x6018075 RVA=0x1875170");
    }

    [Token(Token = "0x6018076")]
    [Address(RVA = "0x18751E0", Offset = "0x1873BE0", VA = "0x1818751E0", Slot = "51")]
    private void EFT_002EIRemoveHandler_002EOnItemRemoved(RemoveItemEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018076 token=0x6018076 RVA=0x18751E0");
    }

    [Token(Token = "0x6018077")]
    [Address(RVA = "0x1875260", Offset = "0x1873C60", VA = "0x181875260", Slot = "37")]
    public override void UpdateInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018077 token=0x6018077 RVA=0x1875260");
    }

    [Token(Token = "0x6018078")]
    [Address(RVA = "0x18753D0", Offset = "0x1873DD0", VA = "0x1818753D0")]
    private static bool TryGetResourceText(Item item, out string text)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018078 token=0x6018078 RVA=0x18753D0");
    }

    [Token(Token = "0x6018079")]
    [Address(RVA = "0x1875BA0", Offset = "0x18745A0", VA = "0x181875BA0", Slot = "48")]
    public override void Kill()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018079 token=0x6018079 RVA=0x1875BA0");
    }

    [Token(Token = "0x601807A")]
    [Address(RVA = "0x1875C70", Offset = "0x1874670", VA = "0x181875C70")]
    private bool IsCompatibleItem(Item item, ItemAddress address)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601807A token=0x601807A RVA=0x1875C70");
    }

    [Token(Token = "0x601807B")]
    [Address(RVA = "0x1875D50", Offset = "0x1874750", VA = "0x181875D50")]
    private void RefreshSlot(bool refreshIcon = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601807B token=0x601807B RVA=0x1875D50");
    }

    [Token(Token = "0x601807C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "33")]
    protected override void RegisterItemView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601807C token=0x601807C RVA=0x6C2000");
    }

    [Token(Token = "0x601807D")]
    [Address(RVA = "0x1875DB0", Offset = "0x18747B0", VA = "0x181875DB0")]
    public QuickSlotItemView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601807D token=0x601807D RVA=0x1875DB0");
    }
}
