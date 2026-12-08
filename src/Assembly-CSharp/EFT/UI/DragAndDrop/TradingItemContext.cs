// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.UI.DragAndDrop;

[Token(Token = "0x2003F12")]
public sealed class TradingItemContext : InventorySelectableItemContext
{
    [Token(Token = "0x4014687")]
    [FieldOffset(Offset = "0x0")]
    private static readonly EItemInfoButton[] _restrictedInteractions;

    [Token(Token = "0x4014688")]
    [FieldOffset(Offset = "0x90")]
    public readonly ETradingSide TradeSide;

    [Token(Token = "0x4014689")]
    [FieldOffset(Offset = "0x94")]
    private readonly bool _restrictExternalActions;

    [Token(Token = "0x401468A")]
    [FieldOffset(Offset = "0x98")]
    private ETradeMode _tradeMode;

    [Token(Token = "0x401468B")]
    [FieldOffset(Offset = "0xA0")]
    private readonly TradingItemContext _source;

    [Token(Token = "0x401468C")]
    [FieldOffset(Offset = "0xA8")]
    private readonly Action<ETradeMode> _changeMode;

    [Token(Token = "0x17003C85")]
    public ETradeMode TradeMode
    {
        [Token(Token = "0x60180EB")]
        [Address(RVA = "0x187C080", Offset = "0x187AA80", VA = "0x18187C080")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180EB token=0x60180EB RVA=0x187C080"); }
        [Token(Token = "0x60180EC")]
        [Address(RVA = "0xA3E410", Offset = "0xA3CE10", VA = "0x180A3E410")]
        set
        {
            // Reimplemented token=0x060180EC nativeRVA=0xA3E410.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._tradeMode = value;
        }
    }

    [Token(Token = "0x60180ED")]
    [Address(RVA = "0x187C0A0", Offset = "0x187AAA0", VA = "0x18187C0A0")]
    public TradingItemContext(
        Stash item,
        ETradeMode tradeMode,
        EItemViewType viewType,
        bool restrictExternalActions,
        Action<ETradeMode> changeMode
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180ED token=0x60180ED RVA=0x187C0A0");
    }

    [Token(Token = "0x60180EE")]
    [Address(RVA = "0x187C260", Offset = "0x187AC60", VA = "0x18187C260")]
    private TradingItemContext(Item item, TradingItemContext sourceContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180EE token=0x60180EE RVA=0x187C260");
    }

    [Token(Token = "0x60180EF")]
    [Address(RVA = "0x187C3A0", Offset = "0x187ADA0", VA = "0x18187C3A0", Slot = "13")]
    public override ItemContext CreateChild(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180EF token=0x60180EF RVA=0x187C3A0");
    }

    [Token(Token = "0x60180F0")]
    [Address(RVA = "0x187C510", Offset = "0x187AF10", VA = "0x18187C510", Slot = "16")]
    public override bool IsInteractionAllowed(EItemInfoButton button)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180F0 token=0x60180F0 RVA=0x187C510");
    }

    [Token(Token = "0x60180F1")]
    [Address(RVA = "0x187C5B0", Offset = "0x187AFB0", VA = "0x18187C5B0")]
    public void ChangeMode(ETradeMode mode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180F1 token=0x60180F1 RVA=0x187C5B0");
    }

    [Token(Token = "0x60180F2")]
    [Address(RVA = "0x187C5F0", Offset = "0x187AFF0", VA = "0x18187C5F0")]
    static TradingItemContext()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180F2 token=0x60180F2 RVA=0x187C5F0");
    }
}
