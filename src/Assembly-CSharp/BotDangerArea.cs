// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x200031F")]
public class BotDangerArea : BotData
{
    [Token(Token = "0x400100B")]
    private const float HORIZONTAL_POSIBLE_OFFSET = 3f;

    [Token(Token = "0x400100C")]
    [FieldOffset(Offset = "0x18")]
    private float _nextCheckAssaultPosibility;

    [Token(Token = "0x400100D")]
    [FieldOffset(Offset = "0x20")]
    private readonly Dictionary<int, List<CustomNavigationPoint>> _blockedCovers;

    [Token(Token = "0x600140E")]
    [Address(RVA = "0x8C20F0", Offset = "0x8C0AF0", VA = "0x1808C20F0")]
    public BotDangerArea(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600140E token=0x600140E RVA=0x8C20F0");
    }

    [Token(Token = "0x600140F")]
    [Address(RVA = "0x8C2210", Offset = "0x8C0C10", VA = "0x1808C2210")]
    public void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600140F token=0x600140F RVA=0x8C2210");
    }

    [Token(Token = "0x6001410")]
    [Address(RVA = "0x8C25C0", Offset = "0x8C0FC0", VA = "0x1808C25C0")]
    private void CheckAllActiveZones(HashSet<AIDangerArea> activeAreas)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001410 token=0x6001410 RVA=0x8C25C0");
    }

    [Token(Token = "0x6001411")]
    [Address(RVA = "0x8C2720", Offset = "0x8C1120", VA = "0x1808C2720")]
    private void BlockCovers(AIDangerArea aiDangerArea)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001411 token=0x6001411 RVA=0x8C2720");
    }

    [Token(Token = "0x6001412")]
    [Address(RVA = "0x8C2990", Offset = "0x8C1390", VA = "0x1808C2990")]
    private void OnDangerAreaRemoved(AIDangerArea obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001412 token=0x6001412 RVA=0x8C2990");
    }

    [Token(Token = "0x6001413")]
    [Address(RVA = "0x8C29A0", Offset = "0x8C13A0", VA = "0x1808C29A0")]
    private void UnBlockCovers(AIDangerArea aiDangerArea)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001413 token=0x6001413 RVA=0x8C29A0");
    }

    [Token(Token = "0x6001414")]
    [Address(RVA = "0x8C2C90", Offset = "0x8C1690", VA = "0x1808C2C90")]
    private void OnDangerAreaCreated(AIDangerArea obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001414 token=0x6001414 RVA=0x8C2C90");
    }

    [Token(Token = "0x6001415")]
    [Address(RVA = "0x8C2CA0", Offset = "0x8C16A0", VA = "0x1808C2CA0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001415 token=0x6001415 RVA=0x8C2CA0");
    }
}
