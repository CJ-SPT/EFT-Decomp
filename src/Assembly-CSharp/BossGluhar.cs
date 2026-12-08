// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using EFT.MovingPlatforms;
using Il2CppDummyDll;

[Token(Token = "0x20002DC")]
public class BossGluhar : ABossLogic
{
    [Token(Token = "0x4000ECA")]
    private const int CLUHAR_ATTACK_ = 4;

    [Token(Token = "0x4000ECB")]
    private const string GLUHAR_PATROL = "BossGluhar";

    [Token(Token = "0x4000ECC")]
    private const string GLUHAR_PATROL_ALT = "BossGluharAlt";

    [Token(Token = "0x4000ECD")]
    private const string TRAIN_BOUNDS = "TrainBounds";

    [Token(Token = "0x4000ECE")]
    [FieldOffset(Offset = "0x20")]
    public bool TrainSecure;

    [Token(Token = "0x4000ECF")]
    [FieldOffset(Offset = "0x21")]
    public bool _assaultFollowersShallAttack;

    [Token(Token = "0x4000ED0")]
    [FieldOffset(Offset = "0x22")]
    private readonly bool _wannaAttack;

    [Token(Token = "0x4000ED1")]
    [FieldOffset(Offset = "0x23")]
    private bool _securityWannaAttack;

    [Token(Token = "0x4000ED2")]
    [FieldOffset(Offset = "0x24")]
    private float _logicUpdate;

    [Token(Token = "0x4000ED3")]
    [FieldOffset(Offset = "0x28")]
    private float _nextCheckOn;

    [Token(Token = "0x4000ED4")]
    [FieldOffset(Offset = "0x30")]
    private readonly Dictionary<int, bool> _covers;

    [Token(Token = "0x4000ED5")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private Action<BotOwner> m_OnScoutWannaAttack;

    [Token(Token = "0x4000ED6")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private bool HaveTrainInfo__BackingField;

    [Token(Token = "0x4000ED7")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private AIPlaceInfo TrainBounds__BackingField;

    [Token(Token = "0x4000ED8")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private int GoodCovers__BackingField;

    [Token(Token = "0x4000ED9")]
    [FieldOffset(Offset = "0x54")]
    [CompilerGenerated]
    private bool BossShallAttack__BackingField;

    [Token(Token = "0x4000EDA")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private int SecurityCount__BackingField;

    [Token(Token = "0x17000431")]
    public bool HaveTrainInfo
    {
        [Token(Token = "0x600113E")]
        [Address(RVA = "0x756830", Offset = "0x755230", VA = "0x180756830")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600113E nativeRVA=0x756830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HaveTrainInfo__BackingField;
        }
        [Token(Token = "0x600113F")]
        [Address(RVA = "0x756840", Offset = "0x755240", VA = "0x180756840")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600113F nativeRVA=0x756840.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.HaveTrainInfo__BackingField = value;
        }
    }

    [Token(Token = "0x17000432")]
    public AIPlaceInfo TrainBounds
    {
        [Token(Token = "0x6001140")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001140 nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TrainBounds__BackingField;
        }
        [Token(Token = "0x6001141")]
        [Address(RVA = "0x718790", Offset = "0x717190", VA = "0x180718790")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001141 token=0x6001141 RVA=0x718790"); }
    }

    [Token(Token = "0x17000433")]
    public int GoodCovers
    {
        [Token(Token = "0x6001142")]
        [Address(RVA = "0x73EC80", Offset = "0x73D680", VA = "0x18073EC80")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001142 nativeRVA=0x73EC80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GoodCovers__BackingField;
        }
        [Token(Token = "0x6001143")]
        [Address(RVA = "0x8F0E30", Offset = "0x8EF830", VA = "0x1808F0E30")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06001143 nativeRVA=0x8F0E30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.GoodCovers__BackingField = value;
        }
    }

    [Token(Token = "0x17000434")]
    public AIPlaceInfo CorePlace
    {
        [Token(Token = "0x6001144")]
        [Address(RVA = "0x2454800", Offset = "0x2453200", VA = "0x182454800")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001144 token=0x6001144 RVA=0x2454800"); }
    }

    [Token(Token = "0x17000435")]
    public bool FightAtZone
    {
        [Token(Token = "0x6001145")]
        [Address(RVA = "0x2454870", Offset = "0x2453270", VA = "0x182454870")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001145 token=0x6001145 RVA=0x2454870"); }
    }

    [Token(Token = "0x17000436")]
    public bool BossShallAttack
    {
        [Token(Token = "0x6001146")]
        [Address(RVA = "0x1A08CF0", Offset = "0x1A076F0", VA = "0x181A08CF0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001146 nativeRVA=0x1A08CF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BossShallAttack__BackingField;
        }
        [Token(Token = "0x6001147")]
        [Address(RVA = "0x1A08D00", Offset = "0x1A07700", VA = "0x181A08D00")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06001147 nativeRVA=0x1A08D00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.BossShallAttack__BackingField = value;
        }
    }

    [Token(Token = "0x17000437")]
    public bool AssaultFollowersShallAttack
    {
        [Token(Token = "0x6001148")]
        [Address(RVA = "0x6C3770", Offset = "0x6C2170", VA = "0x1806C3770")]
        get
        {
            // Reimplemented token=0x06001148 nativeRVA=0x6C3770.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._assaultFollowersShallAttack;
        }
        [Token(Token = "0x6001149")]
        [Address(RVA = "0x2454960", Offset = "0x2453360", VA = "0x182454960")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001149 token=0x6001149 RVA=0x2454960"); }
    }

    [Token(Token = "0x17000438")]
    public bool SecurityFightAtHomeEnought
    {
        [Token(Token = "0x600114A")]
        [Address(RVA = "0x2454A80", Offset = "0x2453480", VA = "0x182454A80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600114A token=0x600114A RVA=0x2454A80"); }
    }

    [Token(Token = "0x17000439")]
    public bool IsInSector
    {
        [Token(Token = "0x600114B")]
        [Address(RVA = "0x2454A90", Offset = "0x2453490", VA = "0x182454A90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600114B token=0x600114B RVA=0x2454A90"); }
    }

    [Token(Token = "0x1700043A")]
    public bool SecurityWannaAttack
    {
        [Token(Token = "0x600114C")]
        [Address(RVA = "0x2454BB0", Offset = "0x24535B0", VA = "0x182454BB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600114C token=0x600114C RVA=0x2454BB0"); }
        [Token(Token = "0x600114D")]
        [Address(RVA = "0x2454DA0", Offset = "0x24537A0", VA = "0x182454DA0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600114D token=0x600114D RVA=0x2454DA0"); }
    }

    [Token(Token = "0x1700043B")]
    public int SecurityCount
    {
        [Token(Token = "0x600114E")]
        [Address(RVA = "0xCB3470", Offset = "0xCB1E70", VA = "0x180CB3470")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600114E nativeRVA=0xCB3470.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SecurityCount__BackingField;
        }
        [Token(Token = "0x600114F")]
        [Address(RVA = "0xCC40B0", Offset = "0xCC2AB0", VA = "0x180CC40B0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600114F nativeRVA=0xCC40B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.SecurityCount__BackingField = value;
        }
    }

    [Token(Token = "0x1400001B")]
    public event Action<BotOwner> OnScoutWannaAttack
    {
        [Token(Token = "0x600113C")]
        [Address(RVA = "0x24545E0", Offset = "0x2452FE0", VA = "0x1824545E0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600113C token=0x600113C RVA=0x24545E0"); }
        [Token(Token = "0x600113D")]
        [Address(RVA = "0x24546F0", Offset = "0x24530F0", VA = "0x1824546F0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600113D token=0x600113D RVA=0x24546F0"); }
    }

    [Token(Token = "0x6001150")]
    [Address(RVA = "0x2454F10", Offset = "0x2453910", VA = "0x182454F10")]
    public BossGluhar(BotOwner owner, BotBoss bossLogic)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001150 token=0x6001150 RVA=0x2454F10");
    }

    [Token(Token = "0x6001151")]
    [Address(RVA = "0x24551B0", Offset = "0x2453BB0", VA = "0x1824551B0", Slot = "4")]
    public override void SetPatrolMode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001151 token=0x6001151 RVA=0x24551B0");
    }

    [Token(Token = "0x6001152")]
    [Address(RVA = "0x24552A0", Offset = "0x2453CA0", VA = "0x1824552A0", Slot = "5")]
    public override void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001152 token=0x6001152 RVA=0x24552A0");
    }

    [Token(Token = "0x6001153")]
    [Address(RVA = "0x24555E0", Offset = "0x2453FE0", VA = "0x1824555E0", Slot = "6")]
    public override void BossLogicUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001153 token=0x6001153 RVA=0x24555E0");
    }

    [Token(Token = "0x6001154")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0")]
    public EnemyInfo FindDangerEnemyFor(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001154 token=0x6001154 RVA=0x6C36F0");
    }

    [Token(Token = "0x6001155")]
    [Address(RVA = "0x24556A0", Offset = "0x24540A0", VA = "0x1824556A0")]
    public bool SeenLessTimeBoss(float delta)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001155 token=0x6001155 RVA=0x24556A0");
    }

    [Token(Token = "0x6001156")]
    [Address(RVA = "0x2455750", Offset = "0x2454150", VA = "0x182455750")]
    public bool SeenLessTimeFollowersSecurity(float delta, out int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001156 token=0x6001156 RVA=0x2455750");
    }

    [Token(Token = "0x6001157")]
    [Address(RVA = "0x1D2F470", Offset = "0x1D2DE70", VA = "0x181D2F470")]
    public void OneScoutDoAttack(BotOwner scoutAttack)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001157 token=0x6001157 RVA=0x1D2F470");
    }

    [Token(Token = "0x6001158")]
    [Address(RVA = "0x2455AA0", Offset = "0x24544A0", VA = "0x182455AA0")]
    public void SetHaveCover(int id, bool haveCover)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001158 token=0x6001158 RVA=0x2455AA0");
    }

    [Token(Token = "0x6001159")]
    [Address(RVA = "0x2455C00", Offset = "0x2454600", VA = "0x182455C00")]
    private void OnTrainCome(Locomotive.ETravelState obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001159 token=0x6001159 RVA=0x2455C00");
    }

    [Token(Token = "0x600115A")]
    [Address(RVA = "0x2455D90", Offset = "0x2454790", VA = "0x182455D90")]
    private void OnFollowerStatusChange(IBotOwner follower, FollowerStatusChange status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600115A token=0x600115A RVA=0x2455D90");
    }

    [Token(Token = "0x600115B")]
    [Address(RVA = "0x2456310", Offset = "0x2454D10", VA = "0x182456310")]
    private void UpdateIndexes()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600115B token=0x600115B RVA=0x2456310");
    }

    [Token(Token = "0x600115C")]
    [Address(RVA = "0x2456610", Offset = "0x2455010", VA = "0x182456610")]
    private void OnCurrentCheck(int obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600115C token=0x600115C RVA=0x2456610");
    }

    [Token(Token = "0x600115D")]
    [Address(RVA = "0x24567F0", Offset = "0x24551F0", VA = "0x1824567F0", Slot = "8")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600115D token=0x600115D RVA=0x24567F0");
    }
}
