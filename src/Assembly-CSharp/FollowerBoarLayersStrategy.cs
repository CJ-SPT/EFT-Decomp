// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20004A9")]
public class FollowerBoarLayersStrategy : BaseBrain
{
    [Token(Token = "0x4001922")]
    private const int ENEMY_LOGIC = 1;

    [Token(Token = "0x4001923")]
    private const int PATROL_LOGIC = 2;

    [Token(Token = "0x4001924")]
    private const int GRENADE_DANGER = 3;

    [Token(Token = "0x4001925")]
    private const int STATIONARY_LOGIC = 5;

    [Token(Token = "0x4001926")]
    private const int MALFUNCTION_LAYER = 6;

    [Token(Token = "0x4001927")]
    private const int FIGHT_REQUEST = 7;

    [Token(Token = "0x4001928")]
    private const int PEACE = 8;

    [Token(Token = "0x4001929")]
    private const int PATROL_LOGIC_NO_BOSS = 9;

    [Token(Token = "0x400192A")]
    private const int WARNS_LAYER = 11;

    [Token(Token = "0x400192B")]
    [FieldOffset(Offset = "0x58")]
    private string _name;

    [Token(Token = "0x60022BC")]
    [Address(RVA = "0x1A7BAB0", Offset = "0x1A7A4B0", VA = "0x181A7BAB0")]
    public FollowerBoarLayersStrategy(BotOwner owner, bool closePatrol)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060022BC token=0x60022BC RVA=0x1A7BAB0");
    }

    [Token(Token = "0x60022BD")]
    [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750", Slot = "6")]
    public override string ShortName()
    {
        // Reimplemented token=0x060022BD nativeRVA=0x722750.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._name;
    }

    [Token(Token = "0x60022BE")]
    [Address(RVA = "0x1A7BFB0", Offset = "0x1A7A9B0", VA = "0x181A7BFB0", Slot = "7")]
    protected override BotEventsPriority EventsPriority()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060022BE token=0x60022BE RVA=0x1A7BFB0");
    }
}
