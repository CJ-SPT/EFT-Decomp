// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using EFT.Ballistics;
using Il2CppDummyDll;

[Token(Token = "0x20004C0")]
public class PmcUsecLayersStrategy : BaseBrain
{
    [Token(Token = "0x40019F8")]
    private const int ENEMY_LOGIC = 1;

    [Token(Token = "0x40019F9")]
    private const int PATROL_LOGIC = 2;

    [Token(Token = "0x40019FA")]
    private const int TARGET_LOGIC = 3;

    [Token(Token = "0x40019FB")]
    private const int PATROL_REQUEST = 4;

    [Token(Token = "0x40019FC")]
    private const int GRENADE_DANGER = 5;

    [Token(Token = "0x40019FD")]
    private const int ENEMY_LOGIC2 = 6;

    [Token(Token = "0x40019FE")]
    private const int PATROL_FOLLOWER_LOGIC = 7;

    [Token(Token = "0x40019FF")]
    private const int PATROL_UTILITY = 8;

    [Token(Token = "0x4001A00")]
    private const int FIGHT_REQUEST = 9;

    [Token(Token = "0x4001A01")]
    private const int EXFILTRATION = 10;

    [Token(Token = "0x4001A02")]
    private const int MALFUNCTION_LAYER = 12;

    [Token(Token = "0x4001A03")]
    private const int PURSUIT_BASE = 13;

    [Token(Token = "0x4001A04")]
    private const int LOOT_PATROL = 14;

    [Token(Token = "0x4001A05")]
    private const int WARNS_LAYER = 15;

    [Token(Token = "0x6002327")]
    [Address(RVA = "0x1A859D0", Offset = "0x1A843D0", VA = "0x181A859D0")]
    public PmcUsecLayersStrategy(BotOwner owner, bool withPursuit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002327 token=0x6002327 RVA=0x1A859D0");
    }

    [Token(Token = "0x6002328")]
    [Address(RVA = "0x1A860C0", Offset = "0x1A84AC0", VA = "0x181A860C0", Slot = "7")]
    protected override BotEventsPriority EventsPriority()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002328 token=0x6002328 RVA=0x1A860C0");
    }

    [Token(Token = "0x6002329")]
    [Address(RVA = "0x1A86130", Offset = "0x1A84B30", VA = "0x181A86130")]
    private void OnScavDamage(DamageInfo damageInfo, Player victim)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002329 token=0x6002329 RVA=0x1A86130");
    }

    [Token(Token = "0x600232A")]
    [Address(RVA = "0x1A86360", Offset = "0x1A84D60", VA = "0x181A86360")]
    private void OnBossKilled(IPlayer killer, IPlayer target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600232A token=0x600232A RVA=0x1A86360");
    }

    [Token(Token = "0x600232B")]
    [Address(RVA = "0x1A86620", Offset = "0x1A85020", VA = "0x181A86620", Slot = "6")]
    public override string ShortName()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600232B token=0x600232B RVA=0x1A86620");
    }
}
