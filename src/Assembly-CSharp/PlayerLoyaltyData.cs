// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Counters;
using Il2CppDummyDll;

[Token(Token = "0x20005E9")]
public class PlayerLoyaltyData
{
    [Token(Token = "0x4002038")]
    private const float AGGRESSOR_PERIOD = 180f;

    [Token(Token = "0x4002039")]
    [FieldOffset(Offset = "0x10")]
    private double _endAggressor;

    [Token(Token = "0x400203A")]
    [FieldOffset(Offset = "0x18")]
    private readonly IPlayer _player;

    [Token(Token = "0x400203B")]
    [FieldOffset(Offset = "0x20")]
    private readonly Profile.FenceTraderInfo _loyaltySetting;

    [Token(Token = "0x400203C")]
    [FieldOffset(Offset = "0x28")]
    private int _regularScavKills;

    [Token(Token = "0x400203D")]
    [FieldOffset(Offset = "0x30")]
    private HashSet<string> _botPmcDamagedScavHashSet;

    [Token(Token = "0x400203E")]
    [FieldOffset(Offset = "0x38")]
    private float _botPmcAggressorStreak;

    [Token(Token = "0x400203F")]
    [FieldOffset(Offset = "0x40")]
    private (double standing, EFenceStandingSource source) _aggressorBonus;

    [Token(Token = "0x4002040")]
    [FieldOffset(Offset = "0x50")]
    private readonly Dictionary<string, bool> _enemies;

    [Token(Token = "0x4002041")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private bool CanBeFreeKilled__BackingField;

    [Token(Token = "0x4002042")]
    [FieldOffset(Offset = "0x59")]
    private bool _isPveOffline;

    [Token(Token = "0x17000735")]
    public float BotPmcAggressorStreak
    {
        [Token(Token = "0x6002C98")]
        [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00")]
        get
        {
            // Reimplemented token=0x06002C98 nativeRVA=0x715F00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._botPmcAggressorStreak;
        }
    }

    [Token(Token = "0x17000736")]
    public bool ReactOnMarkOnUnknowns
    {
        [Token(Token = "0x6002C99")]
        [Address(RVA = "0x1B79030", Offset = "0x1B77A30", VA = "0x181B79030")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C99 token=0x6002C99 RVA=0x1B79030"); }
    }

    [Token(Token = "0x17000737")]
    public virtual bool HostileScavs
    {
        [Token(Token = "0x6002C9A")]
        [Address(RVA = "0x1B79060", Offset = "0x1B77A60", VA = "0x181B79060", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C9A token=0x6002C9A RVA=0x1B79060"); }
    }

    [Token(Token = "0x17000738")]
    public virtual bool BossNoAttack
    {
        [Token(Token = "0x6002C9B")]
        [Address(RVA = "0x1B79090", Offset = "0x1B77A90", VA = "0x181B79090", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C9B token=0x6002C9B RVA=0x1B79090"); }
    }

    [Token(Token = "0x17000739")]
    public float ChanceApplyStopRequest
    {
        [Token(Token = "0x6002C9C")]
        [Address(RVA = "0x1B790C0", Offset = "0x1B77AC0", VA = "0x181B790C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C9C token=0x6002C9C RVA=0x1B790C0"); }
    }

    [Token(Token = "0x1700073A")]
    public float ChanceApplyGetInCoverRequest
    {
        [Token(Token = "0x6002C9D")]
        [Address(RVA = "0x1B79100", Offset = "0x1B77B00", VA = "0x181B79100")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C9D token=0x6002C9D RVA=0x1B79100"); }
    }

    [Token(Token = "0x1700073B")]
    public float ChanceApplySilenceRequest
    {
        [Token(Token = "0x6002C9E")]
        [Address(RVA = "0x1B79140", Offset = "0x1B77B40", VA = "0x181B79140")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C9E token=0x6002C9E RVA=0x1B79140"); }
    }

    [Token(Token = "0x1700073C")]
    public float ChanceApplySpreadoutRequest
    {
        [Token(Token = "0x6002C9F")]
        [Address(RVA = "0x1B79180", Offset = "0x1B77B80", VA = "0x181B79180")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C9F token=0x6002C9F RVA=0x1B79180"); }
    }

    [Token(Token = "0x1700073D")]
    public float ChanceApplyHelpRequest
    {
        [Token(Token = "0x6002CA0")]
        [Address(RVA = "0x1B791C0", Offset = "0x1B77BC0", VA = "0x181B791C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CA0 token=0x6002CA0 RVA=0x1B791C0"); }
    }

    [Token(Token = "0x1700073E")]
    public float ChanceApplyFollowRequest
    {
        [Token(Token = "0x6002CA1")]
        [Address(RVA = "0x1B79200", Offset = "0x1B77C00", VA = "0x181B79200")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CA1 token=0x6002CA1 RVA=0x1B79200"); }
    }

    [Token(Token = "0x1700073F")]
    public bool ScavAttackSupport
    {
        [Token(Token = "0x6002CA2")]
        [Address(RVA = "0x1B79240", Offset = "0x1B77C40", VA = "0x181B79240")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CA2 token=0x6002CA2 RVA=0x1B79240"); }
    }

    [Token(Token = "0x17000740")]
    public bool IsAggressor
    {
        [Token(Token = "0x6002CA3")]
        [Address(RVA = "0x1B79270", Offset = "0x1B77C70", VA = "0x181B79270")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CA3 token=0x6002CA3 RVA=0x1B79270"); }
    }

    [Token(Token = "0x17000741")]
    public bool CanBeFreeKilled
    {
        [Token(Token = "0x6002CA4")]
        [Address(RVA = "0xC20910", Offset = "0xC1F310", VA = "0x180C20910")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002CA4 nativeRVA=0xC20910.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CanBeFreeKilled__BackingField;
        }
        [Token(Token = "0x6002CA5")]
        [Address(RVA = "0xC20920", Offset = "0xC1F320", VA = "0x180C20920")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002CA5 nativeRVA=0xC20920.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CanBeFreeKilled__BackingField = value;
        }
    }

    [Token(Token = "0x6002CA6")]
    [Address(RVA = "0x1B79320", Offset = "0x1B77D20", VA = "0x181B79320")]
    public PlayerLoyaltyData(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CA6 token=0x6002CA6 RVA=0x1B79320");
    }

    [Token(Token = "0x6002CA7")]
    [Address(RVA = "0x1B79610", Offset = "0x1B78010", VA = "0x181B79610")]
    public void KillEnemy(Player victim)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CA7 token=0x6002CA7 RVA=0x1B79610");
    }

    [Token(Token = "0x6002CA8")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void MarkAsAggressor(IPlayer victim)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CA8 token=0x6002CA8 RVA=0x6C2000");
    }

    [Token(Token = "0x6002CA9")]
    [Address(RVA = "0x1B79770", Offset = "0x1B78170", VA = "0x181B79770")]
    public void TryAddDamagedScavToHashSet(IPlayer victim)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CA9 token=0x6002CA9 RVA=0x1B79770");
    }

    [Token(Token = "0x6002CAA")]
    [Address(RVA = "0x1B79B90", Offset = "0x1B78590", VA = "0x181B79B90")]
    public bool WasAttackedBy(IPlayer person)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CAA token=0x6002CAA RVA=0x1B79B90");
    }

    [Token(Token = "0x6002CAB")]
    [Address(RVA = "0xA55B80", Offset = "0xA54580", VA = "0x180A55B80")]
    public void MarkAsCanBeFreeKilled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CAB token=0x6002CAB RVA=0xA55B80");
    }

    [Token(Token = "0x6002CAC")]
    [Address(RVA = "0x1B79C70", Offset = "0x1B78670", VA = "0x181B79C70")]
    private void LogKill(Player victim, string title, double standingDelta)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CAC token=0x6002CAC RVA=0x1B79C70");
    }

    [Token(Token = "0x6002CAD")]
    [Address(RVA = "0x1B7A2D0", Offset = "0x1B78CD0", VA = "0x181B7A2D0")]
    private void MyPlayerIsSavage(Player victim)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CAD token=0x6002CAD RVA=0x1B7A2D0");
    }

    [Token(Token = "0x6002CAE")]
    [Address(RVA = "0x1B7A7D0", Offset = "0x1B791D0", VA = "0x181B7A7D0")]
    private void GifterKill(Player victim)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CAE token=0x6002CAE RVA=0x1B7A7D0");
    }

    [Token(Token = "0x6002CAF")]
    [Address(RVA = "0x1B7A9A0", Offset = "0x1B793A0", VA = "0x181B7A9A0")]
    private void KillAsSavage(double standingDelta, EFenceStandingSource standingSource)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CAF token=0x6002CAF RVA=0x1B7A9A0");
    }

    [Token(Token = "0x6002CB0")]
    [Address(RVA = "0x1B7AB40", Offset = "0x1B79540", VA = "0x181B7AB40")]
    private void SetAsAggressor(ProfileSettings victimSettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CB0 token=0x6002CB0 RVA=0x1B7AB40");
    }

    [Token(Token = "0x6002CB1")]
    [Address(RVA = "0x1B7ADB0", Offset = "0x1B797B0", VA = "0x181B7ADB0")]
    private void KillBotPmcAggressor(PlayerLoyaltyData loyaltyData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CB1 token=0x6002CB1 RVA=0x1B7ADB0");
    }

    [Token(Token = "0x6002CB2")]
    [Address(RVA = "0x1B7B130", Offset = "0x1B79B30", VA = "0x181B7B130")]
    private void KillAggressor(PlayerLoyaltyData loyaltyData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CB2 token=0x6002CB2 RVA=0x1B7B130");
    }
}
