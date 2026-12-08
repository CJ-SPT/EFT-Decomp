// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20002EF")]
public class BossSectactPriestEvent : ABossLogic
{
    [Token(Token = "0x4000F53")]
    [FieldOffset(Offset = "0x20")]
    private readonly Dictionary<int, bool> _idOfGroupToHold;

    [Token(Token = "0x4000F54")]
    [FieldOffset(Offset = "0x28")]
    private readonly Dictionary<int, Vector3> _idOfPlace;

    [Token(Token = "0x4000F55")]
    [FieldOffset(Offset = "0x30")]
    private float _nextPossibleRefreshCountOfSummon;

    [Token(Token = "0x4000F56")]
    [FieldOffset(Offset = "0x34")]
    private bool isFightNow;

    [Token(Token = "0x17000450")]
    private BotHalloweenEvent _botHalloween
    {
        [Token(Token = "0x6001218")]
        [Address(RVA = "0x745300", Offset = "0x743D00", VA = "0x180745300")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001218 token=0x6001218 RVA=0x745300"); }
    }

    [Token(Token = "0x17000451")]
    private AIPlaceInfoHalloweenCircle _targetCircle
    {
        [Token(Token = "0x6001219")]
        [Address(RVA = "0x745340", Offset = "0x743D40", VA = "0x180745340")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001219 token=0x6001219 RVA=0x745340"); }
    }

    [Token(Token = "0x17000452")]
    private Vector3 _centerVector
    {
        [Token(Token = "0x600121A")]
        [Address(RVA = "0x745380", Offset = "0x743D80", VA = "0x180745380")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600121A token=0x600121A RVA=0x745380"); }
    }

    [Token(Token = "0x17000453")]
    private bool _isEventRaised
    {
        [Token(Token = "0x600121B")]
        [Address(RVA = "0x7454A0", Offset = "0x743EA0", VA = "0x1807454A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600121B token=0x600121B RVA=0x7454A0"); }
    }

    [Token(Token = "0x600121C")]
    [Address(RVA = "0x7454E0", Offset = "0x743EE0", VA = "0x1807454E0")]
    public BossSectactPriestEvent(BotOwner owner, BotBoss bossLogic)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600121C token=0x600121C RVA=0x7454E0");
    }

    [Token(Token = "0x600121D")]
    [Address(RVA = "0x745660", Offset = "0x744060", VA = "0x180745660")]
    public void StartRitual()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600121D token=0x600121D RVA=0x745660");
    }

    [Token(Token = "0x600121E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "4")]
    public override void SetPatrolMode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600121E token=0x600121E RVA=0x6C2000");
    }

    [Token(Token = "0x600121F")]
    [Address(RVA = "0x7456A0", Offset = "0x7440A0", VA = "0x1807456A0", Slot = "5")]
    public override void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600121F token=0x600121F RVA=0x7456A0");
    }

    [Token(Token = "0x6001220")]
    [Address(RVA = "0x7457A0", Offset = "0x7441A0", VA = "0x1807457A0", Slot = "6")]
    public override void BossLogicUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001220 token=0x6001220 RVA=0x7457A0");
    }

    [Token(Token = "0x6001221")]
    [Address(RVA = "0x7458F0", Offset = "0x7442F0", VA = "0x1807458F0")]
    public bool ShouldCast(int id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001221 token=0x6001221 RVA=0x7458F0");
    }

    [Token(Token = "0x6001222")]
    [Address(RVA = "0x745380", Offset = "0x743D80", VA = "0x180745380")]
    public Vector3 GetSummonCenter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001222 token=0x6001222 RVA=0x745380");
    }

    [Token(Token = "0x6001223")]
    [Address(RVA = "0x7459C0", Offset = "0x7443C0", VA = "0x1807459C0")]
    public Vector3 GetPosition(int ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001223 token=0x6001223 RVA=0x7459C0");
    }

    [Token(Token = "0x6001224")]
    [Address(RVA = "0x745AB0", Offset = "0x7444B0", VA = "0x180745AB0")]
    private void OnFollowerStatusChange(IBotOwner bot, FollowerStatusChange status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001224 token=0x6001224 RVA=0x745AB0");
    }

    [Token(Token = "0x6001225")]
    [Address(RVA = "0x745D40", Offset = "0x744740", VA = "0x180745D40")]
    private void RefreshMemberToHold()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001225 token=0x6001225 RVA=0x745D40");
    }

    [Token(Token = "0x6001226")]
    [Address(RVA = "0x745F70", Offset = "0x744970", VA = "0x180745F70")]
    private int TargetSummonCoutn()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001226 token=0x6001226 RVA=0x745F70");
    }

    [Token(Token = "0x6001227")]
    [Address(RVA = "0x746060", Offset = "0x744A60", VA = "0x180746060")]
    private int Checkbot(int isHolder, IBotOwner bot, int placeIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001227 token=0x6001227 RVA=0x746060");
    }

    [Token(Token = "0x6001228")]
    [Address(RVA = "0x7464F0", Offset = "0x744EF0", VA = "0x1807464F0", Slot = "8")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001228 token=0x6001228 RVA=0x7464F0");
    }
}
