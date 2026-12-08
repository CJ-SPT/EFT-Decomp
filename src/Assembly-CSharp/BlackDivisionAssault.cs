// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20003C0")]
public class BlackDivisionAssault : BlackDivisionAbstract
{
    [Token(Token = "0x400138F")]
    public const float ASSAULT_DIST = 30f;

    [Token(Token = "0x4001390")]
    [FieldOffset(Offset = "0x98")]
    private float _nextCheckCoverInMiddle;

    [Token(Token = "0x4001391")]
    [FieldOffset(Offset = "0x9C")]
    private float _coverPeriodEnds;

    [Token(Token = "0x4001392")]
    [FieldOffset(Offset = "0xA0")]
    private PeriodicCheck _canStartAssault;

    [Token(Token = "0x4001393")]
    [FieldOffset(Offset = "0xA8")]
    private PeriodicCheck _сanMoveToNextCover;

    [Token(Token = "0x4001394")]
    [FieldOffset(Offset = "0xB0")]
    protected CustomNavigationPoint _coverInMiddle;

    [Token(Token = "0x4001395")]
    [FieldOffset(Offset = "0xB8")]
    protected int PERIOD_TO_HEAL;

    [Token(Token = "0x4001396")]
    [FieldOffset(Offset = "0xBC")]
    private float _gotoEnemyStart;

    [Token(Token = "0x4001397")]
    [FieldOffset(Offset = "0xC0")]
    private int _cantFindCoef;

    [Token(Token = "0x60019D2")]
    [Address(RVA = "0xF341D0", Offset = "0xF32BD0", VA = "0x180F341D0")]
    public BlackDivisionAssault(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019D2 token=0x60019D2 RVA=0xF341D0");
    }

    [Token(Token = "0x60019D3")]
    [Address(RVA = "0xF34450", Offset = "0xF32E50", VA = "0x180F34450", Slot = "114")]
    public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019D3 token=0x60019D3 RVA=0xF34450");
    }

    [Token(Token = "0x60019D4")]
    [Address(RVA = "0xF34550", Offset = "0xF32F50", VA = "0x180F34550")]
    protected void RecheckCoverAtMiddle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019D4 token=0x60019D4 RVA=0xF34550");
    }

    [Token(Token = "0x60019D5")]
    [Address(RVA = "0xF34AB0", Offset = "0xF334B0", VA = "0x180F34AB0")]
    protected CoverSearchData ShootData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019D5 token=0x60019D5 RVA=0xF34AB0");
    }

    [Token(Token = "0x60019D6")]
    [Address(RVA = "0xF35020", Offset = "0xF33A20", VA = "0x180F35020", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019D6 token=0x60019D6 RVA=0xF35020");
    }

    [Token(Token = "0x60019D7")]
    [Address(RVA = "0xF35770", Offset = "0xF34170", VA = "0x180F35770")]
    private bool IsAnyOneSee()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019D7 token=0x60019D7 RVA=0xF35770");
    }

    [Token(Token = "0x60019D8")]
    [Address(RVA = "0xF358F0", Offset = "0xF342F0", VA = "0x180F358F0", Slot = "79")]
    protected override AICoreActionEnd EndGoToEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019D8 token=0x60019D8 RVA=0xF358F0");
    }

    [Token(Token = "0x60019D9")]
    [Address(RVA = "0xF35A10", Offset = "0xF34410", VA = "0x180F35A10", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019D9 token=0x60019D9 RVA=0xF35A10");
    }

    [Token(Token = "0x60019DA")]
    [Address(RVA = "0xF35B50", Offset = "0xF34550", VA = "0x180F35B50")]
    private bool ShouldHeal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019DA token=0x60019DA RVA=0xF35B50");
    }

    [Token(Token = "0x60019DB")]
    [Address(RVA = "0xF35C70", Offset = "0xF34670", VA = "0x180F35C70")]
    private bool CanIRunAssault()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019DB token=0x60019DB RVA=0xF35C70");
    }

    [Token(Token = "0x60019DC")]
    [Address(RVA = "0xF35DE0", Offset = "0xF347E0", VA = "0x180F35DE0")]
    private bool CanStartAssault()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019DC token=0x60019DC RVA=0xF35DE0");
    }

    [Token(Token = "0x60019DD")]
    [Address(RVA = "0xF35E40", Offset = "0xF34840", VA = "0x180F35E40", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019DD token=0x60019DD RVA=0xF35E40");
    }

    [Token(Token = "0x60019DE")]
    [Address(RVA = "0xF36120", Offset = "0xF34B20", VA = "0x180F36120", Slot = "45")]
    protected override AICoreActionEnd EndShootFromPlace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019DE token=0x60019DE RVA=0xF36120");
    }

    [Token(Token = "0x60019DF")]
    [Address(RVA = "0xF361B0", Offset = "0xF34BB0", VA = "0x180F361B0")]
    private bool CanMoveToNextCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019DF token=0x60019DF RVA=0xF361B0");
    }

    [Token(Token = "0x60019E0")]
    [Address(RVA = "0xF36620", Offset = "0xF35020", VA = "0x180F36620", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019E0 token=0x60019E0 RVA=0xF36620");
    }

    [Token(Token = "0x60019E1")]
    [Address(RVA = "0xF366A0", Offset = "0xF350A0", VA = "0x180F366A0", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019E1 token=0x60019E1 RVA=0xF366A0");
    }
}
