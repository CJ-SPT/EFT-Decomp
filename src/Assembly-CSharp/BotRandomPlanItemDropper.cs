// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using EFT.InventoryLogic;
using Il2CppDummyDll;

[Token(Token = "0x20005AB")]
public class BotRandomPlanItemDropper : BotData
{
    [Token(Token = "0x4001EF1")]
    [FieldOffset(Offset = "0x18")]
    private float _activateTime;

    [Token(Token = "0x4001EF2")]
    [FieldOffset(Offset = "0x1C")]
    private float _nextTimePossible;

    [Token(Token = "0x4001EF3")]
    private const float NO_DROP_SEC_FROM_START = 60f;

    [Token(Token = "0x4001EF4")]
    private const float CHANCE_TO_DROP = 160f;

    [Token(Token = "0x4001EF5")]
    [FieldOffset(Offset = "0x20")]
    protected readonly List<Item> _cacheItemsList;

    [Token(Token = "0x6002A28")]
    [Address(RVA = "0x1B2CCE0", Offset = "0x1B2B6E0", VA = "0x181B2CCE0")]
    protected BotRandomPlanItemDropper(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A28 token=0x6002A28 RVA=0x1B2CCE0");
    }

    [Token(Token = "0x6002A29")]
    [Address(RVA = "0x1B2CE00", Offset = "0x1B2B800", VA = "0x181B2CE00")]
    public static BotRandomPlanItemDropper Create(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A29 token=0x6002A29 RVA=0x1B2CE00");
    }

    [Token(Token = "0x6002A2A")]
    [Address(RVA = "0x1B2CEB0", Offset = "0x1B2B8B0", VA = "0x181B2CEB0")]
    public void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A2A token=0x6002A2A RVA=0x1B2CEB0");
    }

    [Token(Token = "0x6002A2B")]
    [Address(RVA = "0x1B2CF80", Offset = "0x1B2B980", VA = "0x181B2CF80")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A2B token=0x6002A2B RVA=0x1B2CF80");
    }

    [Token(Token = "0x6002A2C")]
    [Address(RVA = "0x1B2D030", Offset = "0x1B2BA30", VA = "0x181B2D030")]
    private void OnStartPeacefulMove(BotsPairData obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A2C token=0x6002A2C RVA=0x1B2D030");
    }

    [Token(Token = "0x6002A2D")]
    [Address(RVA = "0x1B2D1E0", Offset = "0x1B2BBE0", VA = "0x181B2D1E0", Slot = "4")]
    protected virtual Item FindItemToDropToBot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A2D token=0x6002A2D RVA=0x1B2D1E0");
    }
}
