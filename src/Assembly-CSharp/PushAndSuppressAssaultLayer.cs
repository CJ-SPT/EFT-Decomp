// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20003B4")]
public class PushAndSuppressAssaultLayer : WithCutDistLayer
{
    [Token(Token = "0x4001376")]
    [FieldOffset(Offset = "0xA8")]
    private float _lastSuppress;

    [Token(Token = "0x4001377")]
    [FieldOffset(Offset = "0xAC")]
    private bool _withSupperss;

    [Token(Token = "0x4001378")]
    [FieldOffset(Offset = "0xB0")]
    private float DIST_TO_ATTACK;

    [Token(Token = "0x17000552")]
    private float HIDE_DIST
    {
        [Token(Token = "0x6001913")]
        [Address(RVA = "0xF28BA0", Offset = "0xF275A0", VA = "0x180F28BA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001913 token=0x6001913 RVA=0xF28BA0"); }
    }

    [Token(Token = "0x17000553")]
    private float PUSH_ENEMY_DIST
    {
        [Token(Token = "0x6001914")]
        [Address(RVA = "0xF28BE0", Offset = "0xF275E0", VA = "0x180F28BE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001914 token=0x6001914 RVA=0xF28BE0"); }
    }

    [Token(Token = "0x6001915")]
    [Address(RVA = "0xF28C20", Offset = "0xF27620", VA = "0x180F28C20")]
    public PushAndSuppressAssaultLayer(BotOwner bot, int priority, float attackDist = 20f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001915 token=0x6001915 RVA=0xF28C20");
    }

    [Token(Token = "0x6001916")]
    [Address(RVA = "0xF28C60", Offset = "0xF27660", VA = "0x180F28C60", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001916 token=0x6001916 RVA=0xF28C60");
    }

    [Token(Token = "0x6001917")]
    [Address(RVA = "0xF296B0", Offset = "0xF280B0", VA = "0x180F296B0", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001917 token=0x6001917 RVA=0xF296B0");
    }

    [Token(Token = "0x6001918")]
    [Address(RVA = "0xF299C0", Offset = "0xF283C0", VA = "0x180F299C0", Slot = "45")]
    protected override AICoreActionEnd EndShootFromPlace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001918 token=0x6001918 RVA=0xF299C0");
    }

    [Token(Token = "0x6001919")]
    [Address(RVA = "0xF299F0", Offset = "0xF283F0", VA = "0x180F299F0", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001919 token=0x6001919 RVA=0xF299F0");
    }

    [Token(Token = "0x600191A")]
    [Address(RVA = "0xF29C80", Offset = "0xF28680", VA = "0x180F29C80", Slot = "30")]
    protected override AICoreActionEnd EndSuppressFire()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600191A token=0x600191A RVA=0xF29C80");
    }

    [Token(Token = "0x600191B")]
    [Address(RVA = "0xF29D90", Offset = "0xF28790", VA = "0x180F29D90", Slot = "37")]
    protected override AICoreActionEnd EndAttackMovingFlank()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600191B token=0x600191B RVA=0xF29D90");
    }

    [Token(Token = "0x600191C")]
    [Address(RVA = "0xF29F30", Offset = "0xF28930", VA = "0x180F29F30", Slot = "29")]
    protected override AICoreActionEnd EndRunToEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600191C token=0x600191C RVA=0xF29F30");
    }

    [Token(Token = "0x600191D")]
    [Address(RVA = "0xF29F60", Offset = "0xF28960", VA = "0x180F29F60", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600191D token=0x600191D RVA=0xF29F60");
    }

    [Token(Token = "0x600191E")]
    [Address(RVA = "0xF284F0", Offset = "0xF26EF0", VA = "0x180F284F0", Slot = "114")]
    public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600191E token=0x600191E RVA=0xF284F0");
    }

    [Token(Token = "0x600191F")]
    [Address(RVA = "0xF29F90", Offset = "0xF28990", VA = "0x180F29F90", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600191F token=0x600191F RVA=0xF29F90");
    }
}
