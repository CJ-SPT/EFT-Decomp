// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using EFT.Ballistics;
using Il2CppDummyDll;

[Token(Token = "0x20004BC")]
public class PmcBearLayersStrategy : BaseBrain
{
    [Token(Token = "0x40019CD")]
    private const int ENEMY_LOGIC = 1;

    [Token(Token = "0x40019CE")]
    private const int PATROL_LOGIC = 2;

    [Token(Token = "0x40019CF")]
    private const int TARGET_LOGIC = 3;

    [Token(Token = "0x40019D0")]
    private const int PATROL_REQUEST = 4;

    [Token(Token = "0x40019D1")]
    private const int GRENADE_DANGER = 5;

    [Token(Token = "0x40019D2")]
    private const int ENEMY_LOGIC2 = 6;

    [Token(Token = "0x40019D3")]
    private const int PATROL_FOLLOWER_LOGIC = 7;

    [Token(Token = "0x40019D4")]
    private const int PATROL_UTILITY = 8;

    [Token(Token = "0x40019D5")]
    private const int FIGHT_REQUEST = 9;

    [Token(Token = "0x40019D6")]
    private const int EXFILTRATION = 10;

    [Token(Token = "0x40019D7")]
    private const int MALFUNCTION_LAYER = 12;

    [Token(Token = "0x40019D8")]
    private const int PURSUIT_BASE = 13;

    [Token(Token = "0x40019D9")]
    private const int LOOT_PATROL = 14;

    [Token(Token = "0x40019DA")]
    private const int WARNS_LAYER = 15;

    [Token(Token = "0x6002316")]
    [Address(RVA = "0x1A83630", Offset = "0x1A82030", VA = "0x181A83630")]
    public PmcBearLayersStrategy(BotOwner owner, bool withPursuit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002316 token=0x6002316 RVA=0x1A83630");
    }

    [Token(Token = "0x6002317")]
    [Address(RVA = "0x1A83D20", Offset = "0x1A82720", VA = "0x181A83D20", Slot = "7")]
    protected override BotEventsPriority EventsPriority()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002317 token=0x6002317 RVA=0x1A83D20");
    }

    [Token(Token = "0x6002318")]
    [Address(RVA = "0x1A83D90", Offset = "0x1A82790", VA = "0x181A83D90")]
    private void OnScavDamage(DamageInfo damageInfo, Player victim)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002318 token=0x6002318 RVA=0x1A83D90");
    }

    [Token(Token = "0x6002319")]
    [Address(RVA = "0x1A83FC0", Offset = "0x1A829C0", VA = "0x181A83FC0")]
    private void OnBossKilled(IPlayer killer, IPlayer target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002319 token=0x6002319 RVA=0x1A83FC0");
    }

    [Token(Token = "0x600231A")]
    [Address(RVA = "0x1A84280", Offset = "0x1A82C80", VA = "0x181A84280", Slot = "6")]
    public override string ShortName()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600231A token=0x600231A RVA=0x1A84280");
    }
}
