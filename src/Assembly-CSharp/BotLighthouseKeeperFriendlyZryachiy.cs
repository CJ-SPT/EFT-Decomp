// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Ballistics;
using EFT.Game.Spawning;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000364")]
public class BotLighthouseKeeperFriendlyZryachiy : BotTraderServiceFriendlyBase
{
    [Token(Token = "0x40011C8")]
    [FieldOffset(Offset = "0x38")]
    private BotOwner _zryachiy;

    [Token(Token = "0x40011C9")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private bool Disposed__BackingField;

    [Token(Token = "0x170004F2")]
    public bool Disposed
    {
        [Token(Token = "0x600163E")]
        [Address(RVA = "0x756830", Offset = "0x755230", VA = "0x180756830")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600163E nativeRVA=0x756830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Disposed__BackingField;
        }
        [Token(Token = "0x600163F")]
        [Address(RVA = "0x756840", Offset = "0x755240", VA = "0x180756840")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600163F nativeRVA=0x756840.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Disposed__BackingField = value;
        }
    }

    [Token(Token = "0x6001640")]
    [Address(RVA = "0xC17850", Offset = "0xC16250", VA = "0x180C17850")]
    public BotLighthouseKeeperFriendlyZryachiy(BotLighthouseKeeperServices services, IPlayersCollection allBots, Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001640 token=0x6001640 RVA=0xC17850");
    }

    [Token(Token = "0x6001641")]
    [Address(RVA = "0xC17B80", Offset = "0xC16580", VA = "0x180C17B80", Slot = "5")]
    protected override void ActivateService(Player playerServiceOwner, bool reactivate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001641 token=0x6001641 RVA=0xC17B80");
    }

    [Token(Token = "0x6001642")]
    [Address(RVA = "0xC17B90", Offset = "0xC16590", VA = "0x180C17B90")]
    public void OnFriendlyZryachiyActivated(Player playerServiceOwner, bool reactivate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001642 token=0x6001642 RVA=0xC17B90");
    }

    [Token(Token = "0x6001643")]
    [Address(RVA = "0xC180B0", Offset = "0xC16AB0", VA = "0x180C180B0")]
    private void OnKillHitFriendlyZryachiy(IPlayer killer, IPlayer target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001643 token=0x6001643 RVA=0xC180B0");
    }

    [Token(Token = "0x6001644")]
    [Address(RVA = "0xC18710", Offset = "0xC17110", VA = "0x180C18710")]
    private bool TargetIsNeutralPlayerInLighthouseZoneWithGreenTransmitter(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001644 token=0x6001644 RVA=0xC18710");
    }

    [Token(Token = "0x6001645")]
    [Address(RVA = "0xC18820", Offset = "0xC17220", VA = "0x180C18820")]
    private void OnBeingHitFriendlyZryachiy(DamageInfo damageInfo, Player victim)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001645 token=0x6001645 RVA=0xC18820");
    }

    [Token(Token = "0x6001646")]
    [Address(RVA = "0xC18E20", Offset = "0xC17820", VA = "0x180C18E20")]
    private void ProcessTargetAttackFriendlyTeammate(DamageInfo damageInfo, Player victim)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001646 token=0x6001646 RVA=0xC18E20");
    }

    [Token(Token = "0x6001647")]
    [Address(RVA = "0xC18FE0", Offset = "0xC179E0", VA = "0x180C18FE0")]
    private void ProcessFriendlyTeammateAttackTarget(DamageInfo damageInfo, Player victim)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001647 token=0x6001647 RVA=0xC18FE0");
    }

    [Token(Token = "0x6001648")]
    [Address(RVA = "0xC19200", Offset = "0xC17C00", VA = "0x180C19200")]
    private void ProcessTargetAttackFriendlyPlayer(DamageInfo damageInfo, Player victim)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001648 token=0x6001648 RVA=0xC19200");
    }

    [Token(Token = "0x6001649")]
    [Address(RVA = "0xC19960", Offset = "0xC18360", VA = "0x180C19960")]
    private void ProcessFriendlyPlayerAttackTarget(DamageInfo damageInfo, Player victim)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001649 token=0x6001649 RVA=0xC19960");
    }

    [Token(Token = "0x600164A")]
    [Address(RVA = "0xC19C20", Offset = "0xC18620", VA = "0x180C19C20", Slot = "4")]
    protected override bool OutOfRange(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600164A token=0x600164A RVA=0xC19C20");
    }

    [Token(Token = "0x600164B")]
    [Address(RVA = "0xC19D60", Offset = "0xC18760", VA = "0x180C19D60")]
    private bool IgnoreTargetCauseZryachiyFriendly(int aggressorId, int targetId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600164B token=0x600164B RVA=0xC19D60");
    }

    [Token(Token = "0x600164C")]
    [Address(RVA = "0xC1A140", Offset = "0xC18B40", VA = "0x180C1A140")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600164C token=0x600164C RVA=0xC1A140");
    }
}
