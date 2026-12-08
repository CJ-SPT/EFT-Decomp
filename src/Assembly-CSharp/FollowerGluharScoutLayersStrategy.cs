// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20004AE")]
public class FollowerGluharScoutLayersStrategy : GluharAbstractLayersStrategy
{
    [Token(Token = "0x4001950")]
    private const int ENEMY_LOGIC = 1;

    [Token(Token = "0x4001951")]
    private const int PATROL_LOGIC = 2;

    [Token(Token = "0x4001952")]
    private const int GRENADE_DANGER = 5;

    [Token(Token = "0x4001953")]
    private const int TARGET_LOGIC_SIMPLE = 6;

    [Token(Token = "0x4001954")]
    private const int ENEMY_LOGIC_SIMPLE = 7;

    [Token(Token = "0x4001955")]
    private const int PATROL_REQUEST = 9;

    [Token(Token = "0x4001956")]
    private const int FIGHT_REQUEST = 10;

    [Token(Token = "0x4001957")]
    private const int WARNS_LAYER = 11;

    [Token(Token = "0x4001958")]
    private const int MALFUNCTION_LAYER = 12;

    [Token(Token = "0x4001959")]
    [FieldOffset(Offset = "0x60")]
    private readonly FollowerGluharScoutFightLayer _killa;

    [Token(Token = "0x400195A")]
    [FieldOffset(Offset = "0x68")]
    private readonly float SDIST_TO_START_ATTACK;

    [Token(Token = "0x400195B")]
    [FieldOffset(Offset = "0x6C")]
    private bool _doDefence;

    [Token(Token = "0x400195C")]
    [FieldOffset(Offset = "0x6D")]
    private bool _shallAttack;

    [Token(Token = "0x400195D")]
    [FieldOffset(Offset = "0x70")]
    private float _nextAssaultCheck;

    [Token(Token = "0x400195E")]
    [FieldOffset(Offset = "0x74")]
    private float _checkUpdate;

    [Token(Token = "0x60022D1")]
    [Address(RVA = "0x1A7D690", Offset = "0x1A7C090", VA = "0x181A7D690")]
    public FollowerGluharScoutLayersStrategy(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060022D1 token=0x60022D1 RVA=0x1A7D690");
    }

    [Token(Token = "0x60022D2")]
    [Address(RVA = "0x1A7DAD0", Offset = "0x1A7C4D0", VA = "0x181A7DAD0", Slot = "7")]
    protected override BotEventsPriority EventsPriority()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060022D2 token=0x60022D2 RVA=0x1A7DAD0");
    }

    [Token(Token = "0x60022D3")]
    [Address(RVA = "0x1A7DB40", Offset = "0x1A7C540", VA = "0x181A7DB40", Slot = "4")]
    public override void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060022D3 token=0x60022D3 RVA=0x1A7DB40");
    }

    [Token(Token = "0x60022D4")]
    [Address(RVA = "0x1A7DC00", Offset = "0x1A7C600", VA = "0x181A7DC00", Slot = "6")]
    public override string ShortName()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060022D4 token=0x60022D4 RVA=0x1A7DC00");
    }

    [Token(Token = "0x60022D5")]
    [Address(RVA = "0x1A7DC40", Offset = "0x1A7C640", VA = "0x181A7DC40")]
    private void FindBoss()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060022D5 token=0x60022D5 RVA=0x1A7DC40");
    }

    [Token(Token = "0x60022D6")]
    [Address(RVA = "0x1A7DD20", Offset = "0x1A7C720", VA = "0x181A7DD20")]
    private new void SubFindBoss(IBossToFollow bossToFollow)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060022D6 token=0x60022D6 RVA=0x1A7DD20");
    }

    [Token(Token = "0x60022D7")]
    [Address(RVA = "0x1A7DFF0", Offset = "0x1A7C9F0", VA = "0x181A7DFF0")]
    private void OnScoutWannaAttack(BotOwner obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060022D7 token=0x60022D7 RVA=0x1A7DFF0");
    }

    [Token(Token = "0x60022D8")]
    [Address(RVA = "0x1A7E0A0", Offset = "0x1A7CAA0", VA = "0x181A7E0A0")]
    private void OnBossFinded(IBossToFollow bossToFollow)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060022D8 token=0x60022D8 RVA=0x1A7E0A0");
    }

    [Token(Token = "0x60022D9")]
    [Address(RVA = "0x1A7E160", Offset = "0x1A7CB60", VA = "0x181A7E160")]
    private void DoDefence()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060022D9 token=0x60022D9 RVA=0x1A7E160");
    }

    [Token(Token = "0x60022DA")]
    [Address(RVA = "0x1A7E1F0", Offset = "0x1A7CBF0", VA = "0x181A7E1F0")]
    private void CheckWantAttack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060022DA token=0x60022DA RVA=0x1A7E1F0");
    }
}
