// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20004BE")]
public class PmcBotBlackDivSeasonLayersStrategy : BaseBrain
{
    [Token(Token = "0x40019DB")]
    private const int ENEMY_LOGIC = 1;

    [Token(Token = "0x40019DC")]
    private const int PATROL_LOGIC = 2;

    [Token(Token = "0x40019DD")]
    private const int TARGET_LOGIC = 3;

    [Token(Token = "0x40019DE")]
    private const int PATROL_REQUEST = 4;

    [Token(Token = "0x40019DF")]
    private const int GRENADE_DANGER = 5;

    [Token(Token = "0x40019E0")]
    private const int ENEMY_LOGIC2 = 6;

    [Token(Token = "0x40019E1")]
    private const int PATROL_FOLLOWER_LOGIC = 7;

    [Token(Token = "0x40019E2")]
    private const int PATROL_UTILITY = 8;

    [Token(Token = "0x40019E3")]
    private const int FIGHT_REQUEST = 9;

    [Token(Token = "0x40019E4")]
    private const int MALFUNCTION_LAYER = 12;

    [Token(Token = "0x40019E5")]
    private const int PURSUIT_BASE = 13;

    [Token(Token = "0x40019E6")]
    private const int WARNS_LAYER = 14;

    [Token(Token = "0x40019E7")]
    private const int BD_PATROL = 15;

    [Token(Token = "0x40019E8")]
    private const float CHEAT_VISION_DIST = 15f;

    [Token(Token = "0x40019E9")]
    private const float CHEAT_VISION_PERIOD = 1f;

    [Token(Token = "0x40019EA")]
    [FieldOffset(Offset = "0x58")]
    private float _nextCheatVisionCheckTime;

    [Token(Token = "0x40019EB")]
    [FieldOffset(Offset = "0x60")]
    private Player _targetToLook;

    [Token(Token = "0x600231E")]
    [Address(RVA = "0x1A84370", Offset = "0x1A82D70", VA = "0x181A84370")]
    public PmcBotBlackDivSeasonLayersStrategy(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600231E token=0x600231E RVA=0x1A84370");
    }

    [Token(Token = "0x600231F")]
    [Address(RVA = "0x1A84690", Offset = "0x1A83090", VA = "0x181A84690", Slot = "7")]
    protected override BotEventsPriority EventsPriority()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600231F token=0x600231F RVA=0x1A84690");
    }

    [Token(Token = "0x6002320")]
    [Address(RVA = "0x1A846F0", Offset = "0x1A830F0", VA = "0x181A846F0", Slot = "6")]
    public override string ShortName()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002320 token=0x6002320 RVA=0x1A846F0");
    }

    [Token(Token = "0x6002321")]
    [Address(RVA = "0x1A84730", Offset = "0x1A83130", VA = "0x181A84730", Slot = "4")]
    public override void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002321 token=0x6002321 RVA=0x1A84730");
    }

    [Token(Token = "0x6002322")]
    [Address(RVA = "0x1A84A30", Offset = "0x1A83430", VA = "0x181A84A30")]
    public void CheatVisionCheck()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002322 token=0x6002322 RVA=0x1A84A30");
    }
}
