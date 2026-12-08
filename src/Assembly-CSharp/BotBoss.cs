// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000300")]
public class BotBoss : BotData, IBossToFollow
{
    [Token(Token = "0x4000FA8")]
    [FieldOffset(Offset = "0x18")]
    protected BotBossFollowers _followers;

    [Token(Token = "0x4000FA9")]
    [FieldOffset(Offset = "0x20")]
    private IPatrolMove _patrolMove;

    [Token(Token = "0x4000FAA")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Action<BotOwner, List<IBotOwner>> m_OnBossDead;

    [Token(Token = "0x4000FAB")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private Action<BotOwner> m_OnBecomeBoss;

    [Token(Token = "0x4000FAC")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private Action<IBotOwner, FollowerStatusChange> m_OnFollowerStatusChange;

    [Token(Token = "0x4000FAD")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private bool IamBoss__BackingField;

    [Token(Token = "0x4000FAE")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private ABossLogic BossLogic__BackingField;

    [Token(Token = "0x4000FAF")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private bool NeedProtection__BackingField;

    [Token(Token = "0x1700045C")]
    public bool IamBoss
    {
        [Token(Token = "0x60012EA")]
        [Address(RVA = "0x756830", Offset = "0x755230", VA = "0x180756830")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060012EA nativeRVA=0x756830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IamBoss__BackingField;
        }
        [Token(Token = "0x60012EB")]
        [Address(RVA = "0x756840", Offset = "0x755240", VA = "0x180756840")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060012EB nativeRVA=0x756840.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IamBoss__BackingField = value;
        }
    }

    [Token(Token = "0x1700045D")]
    public bool AllowRequestSelf
    {
        [Token(Token = "0x60012EC")]
        [Address(RVA = "0x756850", Offset = "0x755250", VA = "0x180756850")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012EC token=0x60012EC RVA=0x756850"); }
    }

    [Token(Token = "0x1700045E")]
    public ABossLogic BossLogic
    {
        [Token(Token = "0x60012ED")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060012ED nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BossLogic__BackingField;
        }
        [Token(Token = "0x60012EE")]
        [Address(RVA = "0x718790", Offset = "0x717190", VA = "0x180718790")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012EE token=0x60012EE RVA=0x718790"); }
    }

    [Token(Token = "0x1700045F")]
    public bool NeedProtection
    {
        [Token(Token = "0x60012EF")]
        [Address(RVA = "0x7187F0", Offset = "0x7171F0", VA = "0x1807187F0", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060012EF nativeRVA=0x7187F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.NeedProtection__BackingField;
        }
        [Token(Token = "0x60012F0")]
        [Address(RVA = "0x718800", Offset = "0x717200", VA = "0x180718800")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060012F0 nativeRVA=0x718800.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.NeedProtection__BackingField = value;
        }
    }

    [Token(Token = "0x17000460")]
    public PatrollingData PatrollingData
    {
        [Token(Token = "0x60012F1")]
        [Address(RVA = "0x756890", Offset = "0x755290", VA = "0x180756890", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012F1 token=0x60012F1 RVA=0x756890"); }
    }

    [Token(Token = "0x17000461")]
    public bool IsAI
    {
        [Token(Token = "0x60012F2")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "10")]
        get
        {
            // Reimplemented token=0x060012F2 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x17000462")]
    public BotOwner Owner
    {
        [Token(Token = "0x60012F3")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012F3 token=0x60012F3 RVA=0x747140"); }
    }

    [Token(Token = "0x17000463")]
    public Vector3 PositionOrTargetCover
    {
        [Token(Token = "0x60012F4")]
        [Address(RVA = "0x7568B0", Offset = "0x7552B0", VA = "0x1807568B0", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012F4 token=0x60012F4 RVA=0x7568B0"); }
    }

    [Token(Token = "0x17000464")]
    public Vector3 PositionIfInCover
    {
        [Token(Token = "0x60012F5")]
        [Address(RVA = "0x756980", Offset = "0x755380", VA = "0x180756980", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012F5 token=0x60012F5 RVA=0x756980"); }
    }

    [Token(Token = "0x17000465")]
    public Vector3 Position
    {
        [Token(Token = "0x60012F6")]
        [Address(RVA = "0x746CE0", Offset = "0x7456E0", VA = "0x180746CE0", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012F6 token=0x60012F6 RVA=0x746CE0"); }
    }

    [Token(Token = "0x17000466")]
    public float MoveSpeed
    {
        [Token(Token = "0x60012F7")]
        [Address(RVA = "0x756A50", Offset = "0x755450", VA = "0x180756A50", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012F7 token=0x60012F7 RVA=0x756A50"); }
    }

    [Token(Token = "0x17000467")]
    public List<string> DebugInfoFollower
    {
        [Token(Token = "0x60012F8")]
        [Address(RVA = "0x756A80", Offset = "0x755480", VA = "0x180756A80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012F8 token=0x60012F8 RVA=0x756A80"); }
    }

    [Token(Token = "0x17000468")]
    public List<IBotOwner> Followers
    {
        [Token(Token = "0x60012F9")]
        [Address(RVA = "0x756AB0", Offset = "0x7554B0", VA = "0x180756AB0", Slot = "11")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012F9 token=0x60012F9 RVA=0x756AB0"); }
    }

    [Token(Token = "0x17000469")]
    public int FollowersTargetCount
    {
        [Token(Token = "0x60012FA")]
        [Address(RVA = "0x756AE0", Offset = "0x7554E0", VA = "0x180756AE0", Slot = "12")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012FA token=0x60012FA RVA=0x756AE0"); }
    }

    [Token(Token = "0x1700046A")]
    public bool IsAlive
    {
        [Token(Token = "0x60012FB")]
        [Address(RVA = "0x756B10", Offset = "0x755510", VA = "0x180756B10", Slot = "13")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012FB token=0x60012FB RVA=0x756B10"); }
    }

    [Token(Token = "0x1700046B")]
    public int Id
    {
        [Token(Token = "0x60012FC")]
        [Address(RVA = "0x756B80", Offset = "0x755580", VA = "0x180756B80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012FC token=0x60012FC RVA=0x756B80"); }
    }

    [Token(Token = "0x1700046C")]
    public int TargetFollowersCount
    {
        [Token(Token = "0x60012FD")]
        [Address(RVA = "0x756AE0", Offset = "0x7554E0", VA = "0x180756AE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012FD token=0x60012FD RVA=0x756AE0"); }
    }

    [Token(Token = "0x14000028")]
    public event Action<BotOwner, List<IBotOwner>> OnBossDead
    {
        [Token(Token = "0x60012E4")]
        [Address(RVA = "0x7561D0", Offset = "0x754BD0", VA = "0x1807561D0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012E4 token=0x60012E4 RVA=0x7561D0"); }
        [Token(Token = "0x60012E5")]
        [Address(RVA = "0x7562E0", Offset = "0x754CE0", VA = "0x1807562E0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012E5 token=0x60012E5 RVA=0x7562E0"); }
    }

    [Token(Token = "0x14000029")]
    public event Action<BotOwner> OnBecomeBoss
    {
        [Token(Token = "0x60012E6")]
        [Address(RVA = "0x7563F0", Offset = "0x754DF0", VA = "0x1807563F0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012E6 token=0x60012E6 RVA=0x7563F0"); }
        [Token(Token = "0x60012E7")]
        [Address(RVA = "0x756500", Offset = "0x754F00", VA = "0x180756500")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012E7 token=0x60012E7 RVA=0x756500"); }
    }

    [Token(Token = "0x1400002A")]
    public event Action<IBotOwner, FollowerStatusChange> OnFollowerStatusChange
    {
        [Token(Token = "0x60012E8")]
        [Address(RVA = "0x756610", Offset = "0x755010", VA = "0x180756610")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012E8 token=0x60012E8 RVA=0x756610"); }
        [Token(Token = "0x60012E9")]
        [Address(RVA = "0x756720", Offset = "0x755120", VA = "0x180756720")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012E9 token=0x60012E9 RVA=0x756720"); }
    }

    [Token(Token = "0x60012E3")]
    [Address(RVA = "0x756170", Offset = "0x754B70", VA = "0x180756170")]
    public static bool IsFollowerSuitableForBoss(WildSpawnType follower, WildSpawnType boss)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012E3 token=0x60012E3 RVA=0x756170");
    }

    [Token(Token = "0x60012FE")]
    [Address(RVA = "0x756BA0", Offset = "0x7555A0", VA = "0x180756BA0")]
    public BotBoss(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012FE token=0x60012FE RVA=0x756BA0");
    }

    [Token(Token = "0x60012FF")]
    [Address(RVA = "0x756DD0", Offset = "0x7557D0", VA = "0x180756DD0", Slot = "19")]
    public PatrolPoint GetPatrolPosByIndex(int botFollowerIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012FF token=0x60012FF RVA=0x756DD0");
    }

    [Token(Token = "0x6001300")]
    [Address(RVA = "0x756E70", Offset = "0x755870", VA = "0x180756E70", Slot = "20")]
    public ABossLogic GetBossLogic()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001300 token=0x6001300 RVA=0x756E70");
    }

    [Token(Token = "0x6001301")]
    [Address(RVA = "0x756EA0", Offset = "0x7558A0", VA = "0x180756EA0")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001301 token=0x6001301 RVA=0x756EA0");
    }

    [Token(Token = "0x6001302")]
    [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "16")]
    public IPlayer Player()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001302 token=0x6001302 RVA=0x747140");
    }

    [Token(Token = "0x6001303")]
    [Address(RVA = "0x756F00", Offset = "0x755900", VA = "0x180756F00", Slot = "17")]
    public EnemyInfo CurEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001303 token=0x6001303 RVA=0x756F00");
    }

    [Token(Token = "0x6001304")]
    [Address(RVA = "0x756F30", Offset = "0x755930", VA = "0x180756F30", Slot = "18")]
    public IBotOwner GetFirstFollower(bool withGrenade)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001304 token=0x6001304 RVA=0x756F30");
    }

    [Token(Token = "0x6001305")]
    [Address(RVA = "0x7570E0", Offset = "0x755AE0", VA = "0x1807570E0")]
    public void SetBoss(int followersCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001305 token=0x6001305 RVA=0x7570E0");
    }

    [Token(Token = "0x6001306")]
    [Address(RVA = "0x7572D0", Offset = "0x755CD0", VA = "0x1807572D0")]
    public bool HaveFollowers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001306 token=0x6001306 RVA=0x7572D0");
    }

    [Token(Token = "0x6001307")]
    [Address(RVA = "0x757330", Offset = "0x755D30", VA = "0x180757330", Slot = "14")]
    public void RemoveFollower(BotOwner botFollower)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001307 token=0x6001307 RVA=0x757330");
    }

    [Token(Token = "0x6001308")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "15")]
    public bool IsMe(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001308 token=0x6001308 RVA=0x6C3680");
    }

    [Token(Token = "0x6001309")]
    [Address(RVA = "0x757670", Offset = "0x756070", VA = "0x180757670")]
    public void DeletePlayer(Player getPlayer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001309 token=0x6001309 RVA=0x757670");
    }

    [Token(Token = "0x600130A")]
    [Address(RVA = "0x7576F0", Offset = "0x7560F0", VA = "0x1807576F0")]
    public bool OfferSelf(IBotOwner offer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600130A token=0x600130A RVA=0x7576F0");
    }

    [Token(Token = "0x600130B")]
    [Address(RVA = "0x758090", Offset = "0x756A90", VA = "0x180758090")]
    private void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600130B token=0x600130B RVA=0x758090");
    }

    [Token(Token = "0x600130C")]
    [Address(RVA = "0x7591A0", Offset = "0x757BA0", VA = "0x1807591A0")]
    private void SetPatrolMode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600130C token=0x600130C RVA=0x7591A0");
    }

    [Token(Token = "0x600130D")]
    [Address(RVA = "0x7591D0", Offset = "0x757BD0", VA = "0x1807591D0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600130D token=0x600130D RVA=0x7591D0");
    }
}
