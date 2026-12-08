// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using EFT.Ballistics;
using Il2CppDummyDll;

[Token(Token = "0x2000485")]
public class BlackDivisionLayersStrategy : BaseBrain
{
    [Token(Token = "0x40017FE")]
    public const int GRENADE_DANGER = 1;

    [Token(Token = "0x40017FF")]
    public const int ASSAULT_LOGIC = 2;

    [Token(Token = "0x4001800")]
    public const int PATROL_LOGIC = 3;

    [Token(Token = "0x4001801")]
    public const int DEFENCE_LOGIC = 4;

    [Token(Token = "0x4001802")]
    public const int SUPRESS_ASSAULT_LOGIC = 5;

    [Token(Token = "0x4001803")]
    public const int FLANK = 6;

    [Token(Token = "0x4001804")]
    public const int PATROL_FOLLOWER_LOGIC = 7;

    [Token(Token = "0x4001805")]
    public const int DISTANCE_TO_CHEAT_VISIBILITY = 9;

    [Token(Token = "0x4001806")]
    public const int PATROL_DEAD_BODY = 10;

    [Token(Token = "0x4001807")]
    public const int PATROL_LOGIC_DEF = 12;

    [Token(Token = "0x4001808")]
    public const int PATROL_STAY_AT_POS_LOGIC = 11;

    [Token(Token = "0x4001809")]
    public const int FIGHT_LOGIC = 13;

    [Token(Token = "0x400180A")]
    public const int PURSUIT_LAYER = 14;

    [Token(Token = "0x400180B")]
    public const int FIGHT_REQUEST = 16;

    [Token(Token = "0x400180C")]
    public const int PATROL_HIDE = 15;

    [Token(Token = "0x400180D")]
    public const int CONTROL_BUILDING_LOGIC = 17;

    [Token(Token = "0x400180E")]
    [FieldOffset(Offset = "0x58")]
    private AIPeriodAction _period;

    [Token(Token = "0x400180F")]
    [FieldOffset(Offset = "0x60")]
    protected BossFinder<BossBlackDivision> _boss;

    [Token(Token = "0x6002205")]
    [Address(RVA = "0x1A683A0", Offset = "0x1A66DA0", VA = "0x181A683A0")]
    private void SetEnemyInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002205 token=0x6002205 RVA=0x1A683A0");
    }

    [Token(Token = "0x6002206")]
    [Address(RVA = "0x1A685C0", Offset = "0x1A66FC0", VA = "0x181A685C0")]
    public BlackDivisionLayersStrategy(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002206 token=0x6002206 RVA=0x1A685C0");
    }

    [Token(Token = "0x6002207")]
    [Address(RVA = "0x1A69510", Offset = "0x1A67F10", VA = "0x181A69510")]
    private void OnFind()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002207 token=0x6002207 RVA=0x1A69510");
    }

    [Token(Token = "0x6002208")]
    [Address(RVA = "0x1A69560", Offset = "0x1A67F60", VA = "0x181A69560")]
    private void OnFindBoss(BossBlackDivision bossBlk)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002208 token=0x6002208 RVA=0x1A69560");
    }

    [Token(Token = "0x6002209")]
    [Address(RVA = "0x1A69A60", Offset = "0x1A68460", VA = "0x181A69A60")]
    private void OnDoSuppressAssault(BossBlackDivision arg1, IPlayer trg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002209 token=0x6002209 RVA=0x1A69A60");
    }

    [Token(Token = "0x600220A")]
    [Address(RVA = "0x1A69B30", Offset = "0x1A68530", VA = "0x181A69B30")]
    private void OnDoAssault(BossBlackDivision obj, IPlayer trg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600220A token=0x600220A RVA=0x1A69B30");
    }

    [Token(Token = "0x600220B")]
    [Address(RVA = "0x1A69C00", Offset = "0x1A68600", VA = "0x181A69C00")]
    private void OnDoFlank(BossBlackDivision obj, IPlayer trg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600220B token=0x600220B RVA=0x1A69C00");
    }

    [Token(Token = "0x600220C")]
    [Address(RVA = "0x1A69CD0", Offset = "0x1A686D0", VA = "0x181A69CD0")]
    private void OnDoDefence(BossBlackDivision obj, IPlayer trg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600220C token=0x600220C RVA=0x1A69CD0");
    }

    [Token(Token = "0x600220D")]
    [Address(RVA = "0x1A69D90", Offset = "0x1A68790", VA = "0x181A69D90")]
    private void OnGetHit(DamageInfo arg1, EBodyPart arg2, float arg3)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600220D token=0x600220D RVA=0x1A69D90");
    }

    [Token(Token = "0x600220E")]
    [Address(RVA = "0x1A69EF0", Offset = "0x1A688F0", VA = "0x181A69EF0")]
    public void Defence()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600220E token=0x600220E RVA=0x1A69EF0");
    }

    [Token(Token = "0x600220F")]
    [Address(RVA = "0x1A69F60", Offset = "0x1A68960", VA = "0x181A69F60")]
    public void Assault()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600220F token=0x600220F RVA=0x1A69F60");
    }

    [Token(Token = "0x6002210")]
    [Address(RVA = "0x1A69FE0", Offset = "0x1A689E0", VA = "0x181A69FE0")]
    public void Flank()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002210 token=0x6002210 RVA=0x1A69FE0");
    }

    [Token(Token = "0x6002211")]
    [Address(RVA = "0x1A6A060", Offset = "0x1A68A60", VA = "0x181A6A060")]
    public void SuppressAssault()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002211 token=0x6002211 RVA=0x1A6A060");
    }

    [Token(Token = "0x6002212")]
    [Address(RVA = "0x1A6A0E0", Offset = "0x1A68AE0", VA = "0x181A6A0E0", Slot = "6")]
    public override string ShortName()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002212 token=0x6002212 RVA=0x1A6A0E0");
    }

    [Token(Token = "0x6002213")]
    [Address(RVA = "0x1A6A120", Offset = "0x1A68B20", VA = "0x181A6A120", Slot = "4")]
    public override void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002213 token=0x6002213 RVA=0x1A6A120");
    }

    [Token(Token = "0x6002214")]
    [Address(RVA = "0x1A6A170", Offset = "0x1A68B70", VA = "0x181A6A170", Slot = "5")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002214 token=0x6002214 RVA=0x1A6A170");
    }

    [Token(Token = "0x6002215")]
    [Address(RVA = "0x1A6A520", Offset = "0x1A68F20", VA = "0x181A6A520", Slot = "7")]
    protected override BotEventsPriority EventsPriority()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002215 token=0x6002215 RVA=0x1A6A520");
    }
}
