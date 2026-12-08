// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000426")]
public class KolontayForceAttackLayer : KolontayAbstractFightLayer
{
    [Token(Token = "0x4001561")]
    [FieldOffset(Offset = "0xA0")]
    private bool _protectingNow;

    [Token(Token = "0x4001562")]
    private const bool _useSlowAttack = true;

    [Token(Token = "0x4001563")]
    [FieldOffset(Offset = "0xA8")]
    private readonly BossFinder<BossKolontay> _bossLogic;

    [Token(Token = "0x4001564")]
    [FieldOffset(Offset = "0xB0")]
    private float _lastUseAM;

    [Token(Token = "0x4001565")]
    [FieldOffset(Offset = "0xB8")]
    protected CustomNavigationPoint _coverInMiddle;

    [Token(Token = "0x4001566")]
    [FieldOffset(Offset = "0xC0")]
    private float _nextCheckCoverInMiddle;

    [Token(Token = "0x6001DB2")]
    [Address(RVA = "0x156EE70", Offset = "0x156D870", VA = "0x18156EE70")]
    public KolontayForceAttackLayer(BotOwner bot, int priority, float distToAttack)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DB2 token=0x6001DB2 RVA=0x156EE70");
    }

    [Token(Token = "0x6001DB3")]
    [Address(RVA = "0x156EFE0", Offset = "0x156D9E0", VA = "0x18156EFE0", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DB3 token=0x6001DB3 RVA=0x156EFE0");
    }

    [Token(Token = "0x6001DB4")]
    [Address(RVA = "0x156F0E0", Offset = "0x156DAE0", VA = "0x18156F0E0")]
    protected void RecheckCoverForAttack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DB4 token=0x6001DB4 RVA=0x156F0E0");
    }

    [Token(Token = "0x6001DB5")]
    [Address(RVA = "0x156F570", Offset = "0x156DF70", VA = "0x18156F570", Slot = "114")]
    public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DB5 token=0x6001DB5 RVA=0x156F570");
    }

    [Token(Token = "0x6001DB6")]
    [Address(RVA = "0x156F690", Offset = "0x156E090", VA = "0x18156F690", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DB6 token=0x6001DB6 RVA=0x156F690");
    }

    [Token(Token = "0x6001DB7")]
    [Address(RVA = "0xF25570", Offset = "0xF23F70", VA = "0x180F25570", Slot = "16")]
    protected override AICoreActionEnd EndAttackMovingWithSuppress()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DB7 token=0x6001DB7 RVA=0xF25570");
    }

    [Token(Token = "0x6001DB8")]
    [Address(RVA = "0x156F9E0", Offset = "0x156E3E0", VA = "0x18156F9E0", Slot = "79")]
    protected override AICoreActionEnd EndGoToEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DB8 token=0x6001DB8 RVA=0x156F9E0");
    }

    [Token(Token = "0x6001DB9")]
    [Address(RVA = "0x156FB50", Offset = "0x156E550", VA = "0x18156FB50")]
    protected CoverSearchData RecheckCoverDataForAttack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DB9 token=0x6001DB9 RVA=0x156FB50");
    }

    [Token(Token = "0x6001DBA")]
    [Address(RVA = "0x156FE80", Offset = "0x156E880", VA = "0x18156FE80", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DBA token=0x6001DBA RVA=0x156FE80");
    }

    [Token(Token = "0x6001DBB")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "32")]
    protected override AICoreActionEnd EndGoToCoverPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DBB token=0x6001DBB RVA=0xF21D40");
    }

    [Token(Token = "0x6001DBC")]
    [Address(RVA = "0x156FF70", Offset = "0x156E970", VA = "0x18156FF70", Slot = "30")]
    protected override AICoreActionEnd EndSuppressFire()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DBC token=0x6001DBC RVA=0x156FF70");
    }

    [Token(Token = "0x6001DBD")]
    [Address(RVA = "0x156FFA0", Offset = "0x156E9A0", VA = "0x18156FFA0", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DBD token=0x6001DBD RVA=0x156FFA0");
    }

    [Token(Token = "0x6001DBE")]
    [Address(RVA = "0x15701E0", Offset = "0x156EBE0", VA = "0x1815701E0", Slot = "46")]
    protected override AICoreActionEnd EndAttackMoving()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DBE token=0x6001DBE RVA=0x15701E0");
    }

    [Token(Token = "0x6001DBF")]
    [Address(RVA = "0x1570410", Offset = "0x156EE10", VA = "0x181570410", Slot = "25")]
    protected override AICoreActionEnd EndDogFight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DBF token=0x6001DBF RVA=0x1570410");
    }

    [Token(Token = "0x6001DC0")]
    [Address(RVA = "0x1570440", Offset = "0x156EE40", VA = "0x181570440", Slot = "45")]
    protected override AICoreActionEnd EndShootFromPlace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DC0 token=0x6001DC0 RVA=0x1570440");
    }

    [Token(Token = "0x6001DC1")]
    [Address(RVA = "0x7A1C00", Offset = "0x7A0600", VA = "0x1807A1C00")]
    public void SetProtect(bool protectBoss)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DC1 token=0x6001DC1 RVA=0x7A1C00");
    }

    [Token(Token = "0x6001DC2")]
    [Address(RVA = "0x1570660", Offset = "0x156F060", VA = "0x181570660", Slot = "14")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DC2 token=0x6001DC2 RVA=0x1570660");
    }

    [Token(Token = "0x6001DC3")]
    [Address(RVA = "0x15706C0", Offset = "0x156F0C0", VA = "0x1815706C0", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DC3 token=0x6001DC3 RVA=0x15706C0");
    }
}
