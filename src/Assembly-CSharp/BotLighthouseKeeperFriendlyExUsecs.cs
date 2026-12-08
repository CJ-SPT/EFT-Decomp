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

[Token(Token = "0x2000362")]
public class BotLighthouseKeeperFriendlyExUsecs : BotTraderServiceFriendlyBase
{
    [Token(Token = "0x40011C4")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private bool Disposed__BackingField;

    [Token(Token = "0x170004F1")]
    public bool Disposed
    {
        [Token(Token = "0x6001627")]
        [Address(RVA = "0x73CB70", Offset = "0x73B570", VA = "0x18073CB70")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001627 nativeRVA=0x73CB70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Disposed__BackingField;
        }
        [Token(Token = "0x6001628")]
        [Address(RVA = "0x73CB80", Offset = "0x73B580", VA = "0x18073CB80")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06001628 nativeRVA=0x73CB80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Disposed__BackingField = value;
        }
    }

    [Token(Token = "0x6001629")]
    [Address(RVA = "0xC14030", Offset = "0xC12A30", VA = "0x180C14030")]
    public BotLighthouseKeeperFriendlyExUsecs(BotLighthouseKeeperServices services, IPlayersCollection allBots, Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001629 token=0x6001629 RVA=0xC14030");
    }

    [Token(Token = "0x600162A")]
    [Address(RVA = "0xC14130", Offset = "0xC12B30", VA = "0x180C14130", Slot = "5")]
    protected override void ActivateService(Player playerServiceOwner, bool reactivate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600162A token=0x600162A RVA=0xC14130");
    }

    [Token(Token = "0x600162B")]
    [Address(RVA = "0xC14140", Offset = "0xC12B40", VA = "0x180C14140")]
    public void OnFriendlyExUsecActivated(Player playerServiceOwner, bool reactivate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600162B token=0x600162B RVA=0xC14140");
    }

    [Token(Token = "0x600162C")]
    [Address(RVA = "0xC14660", Offset = "0xC13060", VA = "0x180C14660")]
    private void OnKillFriendlyExUsec(IPlayer killer, IPlayer target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600162C token=0x600162C RVA=0xC14660");
    }

    [Token(Token = "0x600162D")]
    [Address(RVA = "0xC14DE0", Offset = "0xC137E0", VA = "0x180C14DE0")]
    private bool TargetIsNeutralPlayerInLighthouseZoneWithGreenTransmitter(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600162D token=0x600162D RVA=0xC14DE0");
    }

    [Token(Token = "0x600162E")]
    [Address(RVA = "0xC14EE0", Offset = "0xC138E0", VA = "0x180C14EE0")]
    private void OnBeingHitFriendlyExUsec(DamageInfo damageInfo, Player victim)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600162E token=0x600162E RVA=0xC14EE0");
    }

    [Token(Token = "0x600162F")]
    [Address(RVA = "0xC154E0", Offset = "0xC13EE0", VA = "0x180C154E0")]
    private void ProcessTargetAttackFriendlyTeammate(DamageInfo damageInfo, Player victim)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600162F token=0x600162F RVA=0xC154E0");
    }

    [Token(Token = "0x6001630")]
    [Address(RVA = "0xC156A0", Offset = "0xC140A0", VA = "0x180C156A0")]
    private void ProcessFriendlyTeammateAttackTarget(DamageInfo damageInfo, Player victim)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001630 token=0x6001630 RVA=0xC156A0");
    }

    [Token(Token = "0x6001631")]
    [Address(RVA = "0xC158C0", Offset = "0xC142C0", VA = "0x180C158C0")]
    private void ProcessTargetAttackFriendlyPlayer(DamageInfo damageInfo, Player victim)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001631 token=0x6001631 RVA=0xC158C0");
    }

    [Token(Token = "0x6001632")]
    [Address(RVA = "0xC16170", Offset = "0xC14B70", VA = "0x180C16170")]
    private void ProcessFriendlyPlayerAttackTarget(DamageInfo damageInfo, Player victim)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001632 token=0x6001632 RVA=0xC16170");
    }

    [Token(Token = "0x6001633")]
    [Address(RVA = "0xC16480", Offset = "0xC14E80", VA = "0x180C16480", Slot = "4")]
    protected override bool OutOfRange(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001633 token=0x6001633 RVA=0xC16480");
    }

    [Token(Token = "0x6001634")]
    [Address(RVA = "0xC16760", Offset = "0xC15160", VA = "0x180C16760")]
    public bool IgnoreTargetCauseExUsecFriendly(int aggressorId, int targetId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001634 token=0x6001634 RVA=0xC16760");
    }

    [Token(Token = "0x6001635")]
    [Address(RVA = "0xC16B40", Offset = "0xC15540", VA = "0x180C16B40")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001635 token=0x6001635 RVA=0xC16B40");
    }
}
