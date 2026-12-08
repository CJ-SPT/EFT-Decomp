// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000471")]
public class WedgeCloseDist : BaseWedgeLayer
{
    [Token(Token = "0x400178E")]
    [FieldOffset(Offset = "0xB0")]
    protected BotMeleeAssaultData _assaultData;

    [Token(Token = "0x400178F")]
    [FieldOffset(Offset = "0xB8")]
    private AIPeriodAction _provocationPeriod;

    [Token(Token = "0x4001790")]
    [FieldOffset(Offset = "0xC0")]
    private bool _holdOrDF;

    [Token(Token = "0x4001791")]
    [FieldOffset(Offset = "0xC4")]
    private float _endDogFight;

    [Token(Token = "0x4001792")]
    private const float DF_DIST = 5f;

    [Token(Token = "0x4001793")]
    [FieldOffset(Offset = "0xC8")]
    private List<EPhraseTrigger> _tgriggers;

    [Token(Token = "0x600215D")]
    [Address(RVA = "0x1A2F840", Offset = "0x1A2E240", VA = "0x181A2F840")]
    public WedgeCloseDist(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600215D token=0x600215D RVA=0x1A2F840");
    }

    [Token(Token = "0x600215E")]
    [Address(RVA = "0x1A2FD00", Offset = "0x1A2E700", VA = "0x181A2FD00")]
    private void Provocation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600215E token=0x600215E RVA=0x1A2FD00");
    }

    [Token(Token = "0x600215F")]
    [Address(RVA = "0x1A2FDC0", Offset = "0x1A2E7C0", VA = "0x181A2FDC0", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600215F token=0x600215F RVA=0x1A2FDC0");
    }

    [Token(Token = "0x6002160")]
    [Address(RVA = "0x1A30050", Offset = "0x1A2EA50", VA = "0x181A30050", Slot = "29")]
    protected override AICoreActionEnd EndRunToEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002160 token=0x6002160 RVA=0x1A30050");
    }

    [Token(Token = "0x6002161")]
    [Address(RVA = "0x1A30180", Offset = "0x1A2EB80", VA = "0x181A30180", Slot = "79")]
    protected override AICoreActionEnd EndGoToEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002161 token=0x6002161 RVA=0x1A30180");
    }

    [Token(Token = "0x6002162")]
    [Address(RVA = "0x1A302B0", Offset = "0x1A2ECB0", VA = "0x181A302B0", Slot = "25")]
    protected override AICoreActionEnd EndDogFight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002162 token=0x6002162 RVA=0x1A302B0");
    }

    [Token(Token = "0x6002163")]
    [Address(RVA = "0x1A30420", Offset = "0x1A2EE20", VA = "0x181A30420", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002163 token=0x6002163 RVA=0x1A30420");
    }

    [Token(Token = "0x6002164")]
    [Address(RVA = "0xF29F60", Offset = "0xF28960", VA = "0x180F29F60", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002164 token=0x6002164 RVA=0xF29F60");
    }

    [Token(Token = "0x6002165")]
    [Address(RVA = "0x1A306C0", Offset = "0x1A2F0C0", VA = "0x181A306C0", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002165 token=0x6002165 RVA=0x1A306C0");
    }
}
