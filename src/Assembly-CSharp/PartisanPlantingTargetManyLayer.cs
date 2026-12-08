// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000439")]
public class PartisanPlantingTargetManyLayer : PartisanBasePlantingLayer
{
    [Token(Token = "0x200043A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass7_0
    {
        [Token(Token = "0x40015C0")]
        [FieldOffset(Offset = "0x10")]
        public EnemyInfo enemy;

        [Token(Token = "0x6001E73")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass7_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E73 token=0x6001E73 RVA=0x6C2000");
        }

        [Token(Token = "0x6001E74")]
        [Address(RVA = "0x1581E10", Offset = "0x1580810", VA = "0x181581E10")]
        internal bool _003CGetDecision_003Eg__GoodPoint_007C0(GroupPoint arg)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E74 token=0x6001E74 RVA=0x1581E10");
        }
    }

    [Token(Token = "0x40015BB")]
    [FieldOffset(Offset = "0xB0")]
    private float _lastTimeFoundGood;

    [Token(Token = "0x40015BC")]
    [FieldOffset(Offset = "0xB4")]
    private float _stopUntil;

    [Token(Token = "0x40015BD")]
    public const float SDIST_TO_STOP_ON_HEAR = 2025f;

    [Token(Token = "0x40015BE")]
    [FieldOffset(Offset = "0xB8")]
    private CustomNavigationPoint _cachePoint;

    [Token(Token = "0x40015BF")]
    [FieldOffset(Offset = "0xC0")]
    private HashSet<CustomNavigationPoint> _cachePoints;

    [Token(Token = "0x6001E69")]
    [Address(RVA = "0x1581F10", Offset = "0x1580910", VA = "0x181581F10")]
    public PartisanPlantingTargetManyLayer(BotOwner bot, int priority, AvoidDangerLayer avoidLayerToCheck)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E69 token=0x6001E69 RVA=0x1581F10");
    }

    [Token(Token = "0x6001E6A")]
    [Address(RVA = "0x1582020", Offset = "0x1580A20", VA = "0x181582020", Slot = "114")]
    public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E6A token=0x6001E6A RVA=0x1582020");
    }

    [Token(Token = "0x6001E6B")]
    [Address(RVA = "0x15820D0", Offset = "0x1580AD0", VA = "0x1815820D0", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E6B token=0x6001E6B RVA=0x15820D0");
    }

    [Token(Token = "0x6001E6C")]
    [Address(RVA = "0x1582920", Offset = "0x1581320", VA = "0x181582920", Slot = "59")]
    protected override AICoreActionEnd EndGoToCoverPointTactical()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E6C token=0x6001E6C RVA=0x1582920");
    }

    [Token(Token = "0x6001E6D")]
    [Address(RVA = "0x1582BD0", Offset = "0x15815D0", VA = "0x181582BD0", Slot = "36")]
    protected override AICoreActionEnd EndMoveStealthy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E6D token=0x6001E6D RVA=0x1582BD0");
    }

    [Token(Token = "0x6001E6E")]
    [Address(RVA = "0x1582D70", Offset = "0x1581770", VA = "0x181582D70", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E6E token=0x6001E6E RVA=0x1582D70");
    }

    [Token(Token = "0x6001E6F")]
    [Address(RVA = "0x1582E80", Offset = "0x1581880", VA = "0x181582E80", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E6F token=0x6001E6F RVA=0x1582E80");
    }

    [Token(Token = "0x6001E70")]
    [Address(RVA = "0x1583040", Offset = "0x1581A40", VA = "0x181583040", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E70 token=0x6001E70 RVA=0x1583040");
    }

    [Token(Token = "0x6001E71")]
    [Address(RVA = "0x1583080", Offset = "0x1581A80", VA = "0x181583080", Slot = "17")]
    protected override AICoreActionEnd EndGoToPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E71 token=0x6001E71 RVA=0x1583080");
    }

    [Token(Token = "0x6001E72")]
    [Address(RVA = "0x1583170", Offset = "0x1581B70", VA = "0x181583170", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E72 token=0x6001E72 RVA=0x1583170");
    }
}
