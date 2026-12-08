// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200049C")]
public class InfectedLayersStrategy : BaseBrain
{
    [Token(Token = "0x200049D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass14_0
    {
        [Token(Token = "0x40018BC")]
        [FieldOffset(Offset = "0x10")]
        public InfectedLayersStrategy _003C_003E4__this;

        [Token(Token = "0x40018BD")]
        [FieldOffset(Offset = "0x18")]
        public IEnumerable<Player> allPlayers;

        [Token(Token = "0x40018BE")]
        [FieldOffset(Offset = "0x20")]
        public float sDistTooClose;

        [Token(Token = "0x40018BF")]
        [FieldOffset(Offset = "0x24")]
        public Vector3 point;

        [Token(Token = "0x6002270")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass14_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002270 token=0x6002270 RVA=0x6C2000");
        }

        [Token(Token = "0x6002271")]
        [Address(RVA = "0x1A723F0", Offset = "0x1A70DF0", VA = "0x181A723F0")]
        internal bool _003CTeleportBotNearToTarget_003Eb__0(Player x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002271 token=0x6002271 RVA=0x1A723F0");
        }

        [Token(Token = "0x6002272")]
        [Address(RVA = "0x1A724A0", Offset = "0x1A70EA0", VA = "0x181A724A0")]
        internal bool _003CTeleportBotNearToTarget_003Eg__IsGoodPoint_007C1(GroupPoint pointToCheck)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002272 token=0x6002272 RVA=0x1A724A0");
        }
    }

    [Token(Token = "0x40018B2")]
    private const int ATTACK_LOGIC = 1;

    [Token(Token = "0x40018B3")]
    private const int TARGET_LOGIC = 2;

    [Token(Token = "0x40018B4")]
    private const int PATROL_LOGIC = 3;

    [Token(Token = "0x40018B5")]
    private const int WAIT_LOGIC = 5;

    [Token(Token = "0x40018B6")]
    private const int FIGHT_REQUEST = 6;

    [Token(Token = "0x40018B7")]
    private const int PATROL_REQUEST = 7;

    [Token(Token = "0x40018B8")]
    [FieldOffset(Offset = "0x58")]
    private BotHalloweenEventPursuit _activePursuit;

    [Token(Token = "0x40018B9")]
    [FieldOffset(Offset = "0x60")]
    private InfectedAttackLayer _attackLayer;

    [Token(Token = "0x40018BA")]
    [FieldOffset(Offset = "0x68")]
    private InfectedAttackLayer.EZombieMode zombieModeByDifficulty;

    [Token(Token = "0x40018BB")]
    [FieldOffset(Offset = "0x70")]
    private InfectedTargetLayer _infectedTargetLayer;

    [Token(Token = "0x1700058B")]
    public InfectedAttackLayer.EZombieMode CurrentZombieMode
    {
        [Token(Token = "0x6002267")]
        [Address(RVA = "0x1A711D0", Offset = "0x1A6FBD0", VA = "0x181A711D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002267 token=0x6002267 RVA=0x1A711D0"); }
    }

    [Token(Token = "0x6002266")]
    [Address(RVA = "0x1A70C50", Offset = "0x1A6F650", VA = "0x181A70C50")]
    public InfectedLayersStrategy(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002266 token=0x6002266 RVA=0x1A70C50");
    }

    [Token(Token = "0x6002268")]
    [Address(RVA = "0x1A711F0", Offset = "0x1A6FBF0", VA = "0x181A711F0", Slot = "4")]
    public override void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002268 token=0x6002268 RVA=0x1A711F0");
    }

    [Token(Token = "0x6002269")]
    [Address(RVA = "0x1A71360", Offset = "0x1A6FD60", VA = "0x181A71360")]
    private void TeleportBotNearToTarget(Vector3 point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002269 token=0x6002269 RVA=0x1A71360");
    }

    [Token(Token = "0x600226A")]
    [Address(RVA = "0x1A71F20", Offset = "0x1A70920", VA = "0x181A71F20")]
    public static InfectedAttackLayer.EZombieMode GetZombieModeByDifficulty(BotDifficulty difficulty)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600226A token=0x600226A RVA=0x1A71F20");
    }

    [Token(Token = "0x600226B")]
    [Address(RVA = "0x1A71FA0", Offset = "0x1A709A0", VA = "0x181A71FA0")]
    private void Call(Vector3 positionToCheck, float callRadiusSqr, BotHalloweenEventPursuit activePursuit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600226B token=0x600226B RVA=0x1A71FA0");
    }

    [Token(Token = "0x600226C")]
    [Address(RVA = "0x1A72180", Offset = "0x1A70B80", VA = "0x181A72180", Slot = "6")]
    public override string ShortName()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600226C token=0x600226C RVA=0x1A72180");
    }

    [Token(Token = "0x600226D")]
    [Address(RVA = "0x1A72240", Offset = "0x1A70C40", VA = "0x181A72240", Slot = "7")]
    protected override BotEventsPriority EventsPriority()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600226D token=0x600226D RVA=0x1A72240");
    }

    [Token(Token = "0x600226E")]
    [Address(RVA = "0x1A722A0", Offset = "0x1A70CA0", VA = "0x181A722A0")]
    public void SetCanAttack(bool canAttack)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600226E token=0x600226E RVA=0x1A722A0");
    }

    [Token(Token = "0x600226F")]
    [Address(RVA = "0x1A72320", Offset = "0x1A70D20", VA = "0x181A72320", Slot = "5")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600226F token=0x600226F RVA=0x1A72320");
    }
}
