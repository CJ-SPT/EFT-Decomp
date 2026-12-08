// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000311")]
public class BotAmbushData : BotData
{
    [Token(Token = "0x4000FD4")]
    private const int MAX_AMBUSH_DANGER_LEVEL = 1;

    [Token(Token = "0x4000FD5")]
    [FieldOffset(Offset = "0x18")]
    private CustomNavigationPoint _coverInMiddle;

    [Token(Token = "0x6001397")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public BotAmbushData(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001397 token=0x6001397 RVA=0x700780");
    }

    [Token(Token = "0x6001398")]
    [Address(RVA = "0x8BB470", Offset = "0x8B9E70", VA = "0x1808BB470")]
    public bool TryGetAmbushPoint(out CustomNavigationPoint ambushPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001398 token=0x6001398 RVA=0x8BB470");
    }

    [Token(Token = "0x6001399")]
    [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
    public void SetCoverAtMiddle(CustomNavigationPoint coverInMiddle)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001399 token=0x6001399 RVA=0x759C30");
    }

    [Token(Token = "0x600139A")]
    [Address(RVA = "0x8BB630", Offset = "0x8BA030", VA = "0x1808BB630")]
    public CoverSearchData GetCoverSearchData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600139A token=0x600139A RVA=0x8BB630");
    }

    [Token(Token = "0x600139B")]
    [Address(RVA = "0x8BBBD0", Offset = "0x8BA5D0", VA = "0x1808BBBD0")]
    public bool HaveCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600139B token=0x600139B RVA=0x8BBBD0");
    }
}
