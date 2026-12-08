// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20004B0")]
public class FollowerSanitarLayersStrategy : BaseBrain
{
    [Token(Token = "0x4001969")]
    private const int ENEMY_LOGIC = 1;

    [Token(Token = "0x400196A")]
    private const int PATROL_LOGIC = 2;

    [Token(Token = "0x400196B")]
    private const int TARGET_LOGIC = 3;

    [Token(Token = "0x400196C")]
    private const int GRENADE_DANGER = 5;

    [Token(Token = "0x400196D")]
    private const int BULLY_LAYER = 6;

    [Token(Token = "0x400196E")]
    private const int FOLLOWER_TARGET_LOGIC = 7;

    [Token(Token = "0x400196F")]
    private const int PATROL_REQUEST = 9;

    [Token(Token = "0x4001970")]
    private const int PATROL_FOLLOWER_LOGIC = 10;

    [Token(Token = "0x4001971")]
    private const int FIGHT_REQUEST = 11;

    [Token(Token = "0x4001972")]
    private const int MALFUNCTION_LAYER = 12;

    [Token(Token = "0x4001973")]
    private const int WARNS_LAYER = 13;

    [Token(Token = "0x4001974")]
    [FieldOffset(Offset = "0x58")]
    private readonly FollowerSanitarFightLayer fightLayer;

    [Token(Token = "0x4001975")]
    [FieldOffset(Offset = "0x60")]
    private readonly SanitarTargetLayer targetLayer;

    [Token(Token = "0x1700058F")]
    public int Id
    {
        [Token(Token = "0x60022E1")]
        [Address(RVA = "0x1A7ECE0", Offset = "0x1A7D6E0", VA = "0x181A7ECE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060022E1 token=0x60022E1 RVA=0x1A7ECE0"); }
    }

    [Token(Token = "0x60022E2")]
    [Address(RVA = "0x1A7ED00", Offset = "0x1A7D700", VA = "0x181A7ED00")]
    public FollowerSanitarLayersStrategy(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060022E2 token=0x60022E2 RVA=0x1A7ED00");
    }

    [Token(Token = "0x60022E3")]
    [Address(RVA = "0x1A7F170", Offset = "0x1A7DB70", VA = "0x181A7F170", Slot = "7")]
    protected override BotEventsPriority EventsPriority()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060022E3 token=0x60022E3 RVA=0x1A7F170");
    }

    [Token(Token = "0x60022E4")]
    [Address(RVA = "0x1A6DD10", Offset = "0x1A6C710", VA = "0x181A6DD10")]
    public void ForceRecalcShootPos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060022E4 token=0x60022E4 RVA=0x1A6DD10");
    }

    [Token(Token = "0x60022E5")]
    [Address(RVA = "0x1A7F1E0", Offset = "0x1A7DBE0", VA = "0x181A7F1E0")]
    public void SetBossSanitar(IBossSanitar bossSanitar)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060022E5 token=0x60022E5 RVA=0x1A7F1E0");
    }

    [Token(Token = "0x60022E6")]
    [Address(RVA = "0x1A7F2D0", Offset = "0x1A7DCD0", VA = "0x181A7F2D0", Slot = "6")]
    public override string ShortName()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060022E6 token=0x60022E6 RVA=0x1A7F2D0");
    }
}
