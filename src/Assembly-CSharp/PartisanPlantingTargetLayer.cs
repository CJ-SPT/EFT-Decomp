// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000437")]
public class PartisanPlantingTargetLayer : PartisanBasePlantingLayer
{
    [Token(Token = "0x2000438")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass13_0
    {
        [Token(Token = "0x40015BA")]
        [FieldOffset(Offset = "0x10")]
        public EnemyInfo enemy;

        [Token(Token = "0x6001E67")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass13_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E67 token=0x6001E67 RVA=0x6C2000");
        }

        [Token(Token = "0x6001E68")]
        [Address(RVA = "0x1581E10", Offset = "0x1580810", VA = "0x181581E10")]
        internal bool _003CGetDecision_003Eg__GoodPoint_007C0(GroupPoint arg)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E68 token=0x6001E68 RVA=0x1581E10");
        }
    }

    [Token(Token = "0x40015AE")]
    [FieldOffset(Offset = "0xB0")]
    private float _minePlanted;

    [Token(Token = "0x40015AF")]
    [FieldOffset(Offset = "0xB4")]
    private bool _lastMoveStealthCauseEnemy;

    [Token(Token = "0x40015B0")]
    [FieldOffset(Offset = "0xB8")]
    private float WAIT_DEBUF_PUT_MINE;

    [Token(Token = "0x40015B1")]
    private const bool USE_TIME_TO_COMPARE = true;

    [Token(Token = "0x40015B2")]
    public const float WAIT_DANGER_PLACE = 30f;

    [Token(Token = "0x40015B3")]
    public const float WAIT_SIMPLE_PLACE = 10f;

    [Token(Token = "0x40015B4")]
    public const float SDIST_TO_STOP_ON_HEAR = 100f;

    [Token(Token = "0x40015B5")]
    public const float SDIST_TO_STOP_ON_HEAR_DANGER = 900f;

    [Token(Token = "0x40015B6")]
    public const float SDIST_ENEMY_GO_FAR = 6400f;

    [Token(Token = "0x40015B7")]
    [FieldOffset(Offset = "0xBC")]
    private float _lastTimeFoundGood;

    [Token(Token = "0x40015B8")]
    [FieldOffset(Offset = "0xC0")]
    private float _stopUntil;

    [Token(Token = "0x40015B9")]
    public const float PERIOD_STOP_ON_HEAR = 30f;

    [Token(Token = "0x6001E5E")]
    [Address(RVA = "0x1580700", Offset = "0x157F100", VA = "0x181580700")]
    public PartisanPlantingTargetLayer(BotOwner bot, int priority, AvoidDangerLayer avoidLayerToCheck)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E5E token=0x6001E5E RVA=0x1580700");
    }

    [Token(Token = "0x6001E5F")]
    [Address(RVA = "0x1580730", Offset = "0x157F130", VA = "0x181580730", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E5F token=0x6001E5F RVA=0x1580730");
    }

    [Token(Token = "0x6001E60")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "59")]
    protected override AICoreActionEnd EndGoToCoverPointTactical()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E60 token=0x6001E60 RVA=0xF21D40");
    }

    [Token(Token = "0x6001E61")]
    [Address(RVA = "0x1581370", Offset = "0x157FD70", VA = "0x181581370", Slot = "36")]
    protected override AICoreActionEnd EndMoveStealthy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E61 token=0x6001E61 RVA=0x1581370");
    }

    [Token(Token = "0x6001E62")]
    [Address(RVA = "0x1581510", Offset = "0x157FF10", VA = "0x181581510", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E62 token=0x6001E62 RVA=0x1581510");
    }

    [Token(Token = "0x6001E63")]
    [Address(RVA = "0x1581620", Offset = "0x1580020", VA = "0x181581620", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E63 token=0x6001E63 RVA=0x1581620");
    }

    [Token(Token = "0x6001E64")]
    [Address(RVA = "0x15817E0", Offset = "0x15801E0", VA = "0x1815817E0", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E64 token=0x6001E64 RVA=0x15817E0");
    }

    [Token(Token = "0x6001E65")]
    [Address(RVA = "0x1581820", Offset = "0x1580220", VA = "0x181581820", Slot = "17")]
    protected override AICoreActionEnd EndGoToPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E65 token=0x6001E65 RVA=0x1581820");
    }

    [Token(Token = "0x6001E66")]
    [Address(RVA = "0x1581910", Offset = "0x1580310", VA = "0x181581910", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E66 token=0x6001E66 RVA=0x1581910");
    }
}
