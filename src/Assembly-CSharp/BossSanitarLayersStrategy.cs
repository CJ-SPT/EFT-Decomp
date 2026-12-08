// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000490")]
public class BossSanitarLayersStrategy : BaseBrain
{
    [Token(Token = "0x4001859")]
    private const int ENEMY_LOGIC = 1;

    [Token(Token = "0x400185A")]
    private const int PATROL_LOGIC = 2;

    [Token(Token = "0x400185B")]
    private const int TARGET_LOGIC = 3;

    [Token(Token = "0x400185C")]
    private const int PANIC_LOGIC = 4;

    [Token(Token = "0x400185D")]
    private const int GRENADE_DANGER = 5;

    [Token(Token = "0x400185E")]
    private const int SANITAR_LAYER = 6;

    [Token(Token = "0x400185F")]
    private const int SANITAR_TARGET_LOGIC = 7;

    [Token(Token = "0x4001860")]
    private const int PATROL_UTILITY = 8;

    [Token(Token = "0x4001861")]
    private const int WARNS_LAYER = 11;

    [Token(Token = "0x4001862")]
    private const int MALFUNCTION_LAYER = 12;

    [Token(Token = "0x4001863")]
    [FieldOffset(Offset = "0x58")]
    private readonly BossSanitarFightLayer _fightLayer;

    [Token(Token = "0x4001864")]
    [FieldOffset(Offset = "0x60")]
    private readonly SanitarTargetLayer _targetLayer;

    [Token(Token = "0x600223C")]
    [Address(RVA = "0x1A6D8C0", Offset = "0x1A6C2C0", VA = "0x181A6D8C0", Slot = "7")]
    protected override BotEventsPriority EventsPriority()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600223C token=0x600223C RVA=0x1A6D8C0");
    }

    [Token(Token = "0x600223D")]
    [Address(RVA = "0x1A6D930", Offset = "0x1A6C330", VA = "0x181A6D930")]
    public BossSanitarLayersStrategy(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600223D token=0x600223D RVA=0x1A6D930");
    }

    [Token(Token = "0x600223E")]
    [Address(RVA = "0x1A6DD10", Offset = "0x1A6C710", VA = "0x181A6DD10")]
    public void ForceRecalcShootPos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600223E token=0x600223E RVA=0x1A6DD10");
    }

    [Token(Token = "0x600223F")]
    [Address(RVA = "0x1A6DD30", Offset = "0x1A6C730", VA = "0x181A6DD30", Slot = "6")]
    public override string ShortName()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600223F token=0x600223F RVA=0x1A6DD30");
    }
}
