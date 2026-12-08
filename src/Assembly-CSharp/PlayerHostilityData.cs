// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000655")]
public class PlayerHostilityData
{
    [Token(Token = "0x4002337")]
    private const float FRIENDLY_SECTANTS_AMULET_CHECK_PERIOD = 5f;

    [Token(Token = "0x4002338")]
    [FieldOffset(Offset = "0x10")]
    private float _nextFriendlySectantsCheckTime;

    [Token(Token = "0x4002339")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private IPlayer Player__BackingField;

    [Token(Token = "0x400233A")]
    [FieldOffset(Offset = "0x20")]
    private readonly int _seed;

    [Token(Token = "0x400233B")]
    [FieldOffset(Offset = "0x24")]
    public bool IsPlayerWithLighthouseKeeperServicesKillNeutralPlayerInLighthouseZoneWithGreenTransmitter;

    [Token(Token = "0x400233C")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private IReadOnlyList<IPlayer> GroupMembers__BackingField;

    [Token(Token = "0x400233D")]
    [FieldOffset(Offset = "0x30")]
    public bool IsFriendlyExUsecOwner;

    [Token(Token = "0x400233E")]
    [FieldOffset(Offset = "0x31")]
    public bool IsFriendlyExUsecTeammate;

    [Token(Token = "0x400233F")]
    [FieldOffset(Offset = "0x32")]
    public bool IsPlayerMarkedByFriendlyExUsecOwner;

    [Token(Token = "0x4002340")]
    [FieldOffset(Offset = "0x33")]
    public bool IsPlayerMarkedByFriendlyExUsecTeammate;

    [Token(Token = "0x4002341")]
    [FieldOffset(Offset = "0x34")]
    public bool IsPlayerAggressorForFriendlyExUsecOwner;

    [Token(Token = "0x4002342")]
    [FieldOffset(Offset = "0x35")]
    public bool IsPlayerAggressorForFriendlyExUsecTeammate;

    [Token(Token = "0x4002343")]
    [FieldOffset(Offset = "0x38")]
    public float LastTimePlayerAttackExUsecBot;

    [Token(Token = "0x4002344")]
    [FieldOffset(Offset = "0x3C")]
    public bool IsPlayerExUsecKiller;

    [Token(Token = "0x4002345")]
    [FieldOffset(Offset = "0x3D")]
    public bool IsPlayerExUsecKillersTeammate;

    [Token(Token = "0x4002346")]
    [FieldOffset(Offset = "0x3E")]
    public bool IsPlayerLighthouseKeeperBetrayerOrTeammate;

    [Token(Token = "0x4002347")]
    [FieldOffset(Offset = "0x3F")]
    public bool IsFriendlyZryachiyOwner;

    [Token(Token = "0x4002348")]
    [FieldOffset(Offset = "0x40")]
    public bool IsFriendlyZryachiyTeammate;

    [Token(Token = "0x4002349")]
    [FieldOffset(Offset = "0x44")]
    public float LastTimePlayerAttackZryachiy;

    [Token(Token = "0x400234A")]
    [FieldOffset(Offset = "0x48")]
    public bool IsPlayerMarkedByFriendlyZryachiyOwner;

    [Token(Token = "0x400234B")]
    [FieldOffset(Offset = "0x49")]
    public bool IsPlayerMarkedByFriendlyZryachiyTeammate;

    [Token(Token = "0x400234C")]
    [FieldOffset(Offset = "0x4A")]
    public bool IsPlayerAggressorForFriendlyZryachiyOwner;

    [Token(Token = "0x400234D")]
    [FieldOffset(Offset = "0x4B")]
    public bool IsPlayerAggressorForFriendlyZryachiyTeammate;

    [Token(Token = "0x400234E")]
    [FieldOffset(Offset = "0x4C")]
    public bool IsPlayerZryachiyKiller;

    [Token(Token = "0x400234F")]
    [FieldOffset(Offset = "0x4D")]
    public bool IsPlayerZryachiyKillersTeammate;

    [Token(Token = "0x4002350")]
    [FieldOffset(Offset = "0x4E")]
    public bool IsPlayerHitFriendlySectants;

    [Token(Token = "0x4002351")]
    [FieldOffset(Offset = "0x4F")]
    public bool IsPlayerHaveSectantsAmulet;

    [Token(Token = "0x4002352")]
    [FieldOffset(Offset = "0x50")]
    public bool BtrBetrayer;

    [Token(Token = "0x4002353")]
    [FieldOffset(Offset = "0x51")]
    public bool KillaTagillaPairSyncedEnemy;

    [Token(Token = "0x4002354")]
    [FieldOffset(Offset = "0x52")]
    public bool TagillaFoundEnemy;

    [Token(Token = "0x4002355")]
    [FieldOffset(Offset = "0x53")]
    public bool AggroTagillaAlarm;

    [Token(Token = "0x4002356")]
    [FieldOffset(Offset = "0x54")]
    public bool PartisanBadKarma;

    [Token(Token = "0x4002357")]
    [FieldOffset(Offset = "0x55")]
    public bool IsPlayerAggressorForZryachiyOrFollowers;

    [Token(Token = "0x4002358")]
    [FieldOffset(Offset = "0x56")]
    public bool IsPlayerExUsecAggressor;

    [Token(Token = "0x4002359")]
    [FieldOffset(Offset = "0x57")]
    public bool IsPlayerExUsecFreeAggressor;

    [Token(Token = "0x400235A")]
    [FieldOffset(Offset = "0x58")]
    public bool IsPlayerUsecPlayerAggressorInExUsecRadius;

    [Token(Token = "0x400235B")]
    [FieldOffset(Offset = "0x60")]
    public Dictionary<int, int> GetOffGesturesCount;

    [Token(Token = "0x400235C")]
    [FieldOffset(Offset = "0x68")]
    public HashSet<string> botZoneRevengeZones;

    [Token(Token = "0x400235D")]
    [FieldOffset(Offset = "0x70")]
    public bool RavangeZryachiyActivate;

    [Token(Token = "0x400235E")]
    [FieldOffset(Offset = "0x71")]
    public bool GifterKill;

    [Token(Token = "0x400235F")]
    [FieldOffset(Offset = "0x72")]
    public bool CallForHelpTarget;

    [Token(Token = "0x17000829")]
    public IPlayer Player
    {
        [Token(Token = "0x6003047")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06003047 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Player__BackingField;
        }
        [Token(Token = "0x6003048")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003048 token=0x6003048 RVA=0x759C30"); }
    }

    [Token(Token = "0x1700082A")]
    public int RolledEnemyChance
    {
        [Token(Token = "0x6003049")]
        [Address(RVA = "0x1BAD520", Offset = "0x1BABF20", VA = "0x181BAD520")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003049 token=0x6003049 RVA=0x1BAD520"); }
    }

    [Token(Token = "0x1700082B")]
    public virtual int UsecRaidRemainKills
    {
        [Token(Token = "0x600304A")]
        [Address(RVA = "0x1BAD5A0", Offset = "0x1BABFA0", VA = "0x181BAD5A0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600304A token=0x600304A RVA=0x1BAD5A0"); }
    }

    [Token(Token = "0x1700082C")]
    public IReadOnlyList<IPlayer> GroupMembers
    {
        [Token(Token = "0x600304B")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600304B nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GroupMembers__BackingField;
        }
        [Token(Token = "0x600304C")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600304C token=0x600304C RVA=0x7246B0"); }
    }

    [Token(Token = "0x600304D")]
    [Address(RVA = "0x1BAD6D0", Offset = "0x1BAC0D0", VA = "0x181BAD6D0")]
    public PlayerHostilityData(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600304D token=0x600304D RVA=0x1BAD6D0");
    }

    [Token(Token = "0x600304E")]
    [Address(RVA = "0x1BADC60", Offset = "0x1BAC660", VA = "0x181BADC60")]
    public PlayerHostilityData(IPlayer player, int seed, List<IPlayer> groupMembers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600304E token=0x600304E RVA=0x1BADC60");
    }

    [Token(Token = "0x600304F")]
    [Address(RVA = "0x1BADF50", Offset = "0x1BAC950", VA = "0x181BADF50")]
    public void IncGetOffGesture(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600304F token=0x600304F RVA=0x1BADF50");
    }
}
