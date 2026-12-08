// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20004AC")]
public class FollowerGluharAssaultLayersStrategy : GluharAbstractLayersStrategy
{
    [Token(Token = "0x4001936")]
    private const int ENEMY_LOGIC_ROLE = 1;

    [Token(Token = "0x4001937")]
    private const int PATROL_LOGIC = 2;

    [Token(Token = "0x4001938")]
    private const int TARGET_LOGIC = 3;

    [Token(Token = "0x4001939")]
    private const int GRENADE_DANGER = 5;

    [Token(Token = "0x400193A")]
    private const int ENEMY_LOGIC_SIMPLE = 7;

    [Token(Token = "0x400193B")]
    private const int ENEMY_LOGIC_KILLA = 8;

    [Token(Token = "0x400193C")]
    private const int PATROL_REQUEST = 9;

    [Token(Token = "0x400193D")]
    private const int FIGHT_REQUEST = 10;

    [Token(Token = "0x400193E")]
    private const int WARNS_LAYER = 11;

    [Token(Token = "0x400193F")]
    private const int MALFUNCTION_LAYER = 12;

    [Token(Token = "0x4001940")]
    private const int HOLD_OR_COVER_FIGHT = 15;

    [Token(Token = "0x4001941")]
    private const int TARGET_LOGIC_SIMPLE = 43;

    [Token(Token = "0x4001942")]
    [FieldOffset(Offset = "0x60")]
    private FollowerGluharAssaultFightLayer _enemyLogicRole;

    [Token(Token = "0x4001943")]
    [FieldOffset(Offset = "0x68")]
    private GluharTargetLayer target;

    [Token(Token = "0x4001944")]
    [FieldOffset(Offset = "0x70")]
    private GluharAsKillaLayer enemyLogicKilla;

    [Token(Token = "0x60022C5")]
    [Address(RVA = "0x1A7C5C0", Offset = "0x1A7AFC0", VA = "0x181A7C5C0")]
    public FollowerGluharAssaultLayersStrategy(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060022C5 token=0x60022C5 RVA=0x1A7C5C0");
    }

    [Token(Token = "0x60022C6")]
    [Address(RVA = "0x1A7CBF0", Offset = "0x1A7B5F0", VA = "0x181A7CBF0", Slot = "7")]
    protected override BotEventsPriority EventsPriority()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060022C6 token=0x60022C6 RVA=0x1A7CBF0");
    }

    [Token(Token = "0x60022C7")]
    [Address(RVA = "0x1A7CC60", Offset = "0x1A7B660", VA = "0x181A7CC60", Slot = "6")]
    public override string ShortName()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060022C7 token=0x60022C7 RVA=0x1A7CC60");
    }

    [Token(Token = "0x60022C8")]
    [Address(RVA = "0x1A7CCA0", Offset = "0x1A7B6A0", VA = "0x181A7CCA0", Slot = "9")]
    protected override void SetBoss(BossGluhar gluhar)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060022C8 token=0x60022C8 RVA=0x1A7CCA0");
    }

    [Token(Token = "0x60022C9")]
    [Address(RVA = "0x1A7CE00", Offset = "0x1A7B800", VA = "0x181A7CE00")]
    private void FindBoss()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060022C9 token=0x60022C9 RVA=0x1A7CE00");
    }

    [Token(Token = "0x60022CA")]
    [Address(RVA = "0x1A7CEF0", Offset = "0x1A7B8F0", VA = "0x181A7CEF0")]
    private void OnBossFinded(IBossToFollow bossToFollow)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060022CA token=0x60022CA RVA=0x1A7CEF0");
    }
}
