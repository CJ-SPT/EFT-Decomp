// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.UI.DragAndDrop;

[Token(Token = "0x2003EE2")]
public sealed class CaptchaGridItemView : BaseSelectableItemView
{
    [Token(Token = "0x17003C43")]
    protected override bool Examined
    {
        [Token(Token = "0x6017F2A")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "26")]
        get
        {
            // Reimplemented token=0x06017F2A nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x6017F2B")]
    [Address(RVA = "0x1859BB0", Offset = "0x18585B0", VA = "0x181859BB0")]
    public static CaptchaGridItemView Create(
        Item item,
        SelectableItemContext sourceItemContext,
        ItemRotation rotation,
        ItemController itemController,
        IItemOwner itemOwner,
        ItemUiContext itemUiContext
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F2B token=0x6017F2B RVA=0x1859BB0");
    }

    [Token(Token = "0x6017F2C")]
    [Address(RVA = "0x1859D80", Offset = "0x1858780", VA = "0x181859D80")]
    private CaptchaGridItemView NewCaptchaItemView(
        Item item,
        SelectableItemContext sourceItemContext,
        ItemRotation rotation,
        ItemController itemController,
        IItemOwner itemOwner,
        ItemUiContext itemUiContext
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F2C token=0x6017F2C RVA=0x1859D80");
    }

    [Token(Token = "0x6017F2D")]
    [Address(RVA = "0x1859EA0", Offset = "0x18588A0", VA = "0x181859EA0", Slot = "37")]
    public override void UpdateInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F2D token=0x6017F2D RVA=0x1859EA0");
    }

    [Token(Token = "0x6017F2E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "67")]
    protected override void ShowTooltip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F2E token=0x6017F2E RVA=0x6C2000");
    }

    [Token(Token = "0x6017F2F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "68")]
    protected override void HideTooltip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F2F token=0x6017F2F RVA=0x6C2000");
    }

    [Token(Token = "0x6017F30")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "72")]
    protected override void SetAvailability(bool available, string tooltip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F30 token=0x6017F30 RVA=0x6C2000");
    }

    [Token(Token = "0x6017F31")]
    [Address(RVA = "0x14DAA50", Offset = "0x14D9450", VA = "0x1814DAA50")]
    public CaptchaGridItemView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F31 token=0x6017F31 RVA=0x14DAA50");
    }
}
