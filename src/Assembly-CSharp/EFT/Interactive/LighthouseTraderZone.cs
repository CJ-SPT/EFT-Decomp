// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Ballistics;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x2003590")]
public class LighthouseTraderZone : BaseRestrictableZone, IInteractive
{
    [Token(Token = "0x4011239")]
    [FieldOffset(Offset = "0x38")]
    private PhysicsTriggerHandler _triggerHandler;

    [Token(Token = "0x401123A")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private static Action<int, bool> m_OnPlayerAllowStatusChanged;

    [Token(Token = "0x401123B")]
    [FieldOffset(Offset = "0x40")]
    private EquipmentSlot[] pocketSlots;

    [Token(Token = "0x401123C")]
    [FieldOffset(Offset = "0x48")]
    private WildSpawnType[] _zoneDefenderRoles;

    [Token(Token = "0x401123D")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private readonly string Description__BackingField;

    [Token(Token = "0x170035A9")]
    public string Description
    {
        [Token(Token = "0x60148A1")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060148A1 nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Description__BackingField;
        }
    }

    [Token(Token = "0x1400041D")]
    public static event Action<int, bool> OnPlayerAllowStatusChanged
    {
        [Token(Token = "0x601489F")]
        [Address(RVA = "0x139AE60", Offset = "0x1399860", VA = "0x18139AE60")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601489F token=0x601489F RVA=0x139AE60"); }
        [Token(Token = "0x60148A0")]
        [Address(RVA = "0x139AF90", Offset = "0x1399990", VA = "0x18139AF90")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148A0 token=0x60148A0 RVA=0x139AF90"); }
    }

    [Token(Token = "0x60148A2")]
    [Address(RVA = "0x139B0C0", Offset = "0x1399AC0", VA = "0x18139B0C0")]
    private void OnEnterZone(Collider col)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148A2 token=0x60148A2 RVA=0x139B0C0");
    }

    [Token(Token = "0x60148A3")]
    [Address(RVA = "0x139B210", Offset = "0x1399C10", VA = "0x18139B210")]
    private void OnLeaveZone(Collider col)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148A3 token=0x60148A3 RVA=0x139B210");
    }

    [Token(Token = "0x60148A4")]
    [Address(RVA = "0x139B360", Offset = "0x1399D60", VA = "0x18139B360")]
    private void CheckForDestroyZone(EGameType gameType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148A4 token=0x60148A4 RVA=0x139B360");
    }

    [Token(Token = "0x60148A5")]
    [Address(RVA = "0x139B460", Offset = "0x1399E60", VA = "0x18139B460")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148A5 token=0x60148A5 RVA=0x139B460");
    }

    [Token(Token = "0x60148A6")]
    [Address(RVA = "0x139B890", Offset = "0x139A290", VA = "0x18139B890")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148A6 token=0x60148A6 RVA=0x139B890");
    }

    [Token(Token = "0x60148A7")]
    [Address(RVA = "0x139BA70", Offset = "0x139A470", VA = "0x18139BA70", Slot = "4")]
    public override bool IsAllowedPlayer(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148A7 token=0x60148A7 RVA=0x139BA70");
    }

    [Token(Token = "0x60148A8")]
    [Address(RVA = "0x139BAD0", Offset = "0x139A4D0", VA = "0x18139BAD0")]
    private bool IsValidAiPlayer(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148A8 token=0x60148A8 RVA=0x139BAD0");
    }

    [Token(Token = "0x60148A9")]
    [Address(RVA = "0x139BBE0", Offset = "0x139A5E0", VA = "0x18139BBE0")]
    private bool IsValidPlayer(RadioTransmitterHandler handler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148A9 token=0x60148A9 RVA=0x139BBE0");
    }

    [Token(Token = "0x60148AA")]
    [Address(RVA = "0x139BC20", Offset = "0x139A620", VA = "0x18139BC20", Slot = "5")]
    protected override void AddPlayer(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148AA token=0x60148AA RVA=0x139BC20");
    }

    [Token(Token = "0x60148AB")]
    [Address(RVA = "0x139C130", Offset = "0x139AB30", VA = "0x18139C130", Slot = "6")]
    protected override void RemovePlayer(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148AB token=0x60148AB RVA=0x139C130");
    }

    [Token(Token = "0x60148AC")]
    [Address(RVA = "0x139C4C0", Offset = "0x139AEC0", VA = "0x18139C4C0")]
    private bool IsZoneDefender(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148AC token=0x60148AC RVA=0x139C4C0");
    }

    [Token(Token = "0x60148AD")]
    [Address(RVA = "0x139C610", Offset = "0x139B010", VA = "0x18139C610")]
    private void SetAgressor(Player victim, IPlayer agressor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148AD token=0x60148AD RVA=0x139C610");
    }

    [Token(Token = "0x60148AE")]
    [Address(RVA = "0x139C830", Offset = "0x139B230", VA = "0x18139C830")]
    private void OnPlayerDieInZone(Player player, IPlayer lastAgressor, DamageInfo damage, EBodyPart part)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148AE token=0x60148AE RVA=0x139C830");
    }

    [Token(Token = "0x60148AF")]
    [Address(RVA = "0x139CAC0", Offset = "0x139B4C0", VA = "0x18139CAC0")]
    private void OnAllTeammatesChangeRadioTransmitterState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148AF token=0x60148AF RVA=0x139CAC0");
    }

    [Token(Token = "0x60148B0")]
    [Address(RVA = "0x139CAC0", Offset = "0x139B4C0", VA = "0x18139CAC0")]
    private void OnPlayerChangeRadioTransmitterStatus(RadioTransmitterStatus newStatus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148B0 token=0x60148B0 RVA=0x139CAC0");
    }

    [Token(Token = "0x60148B1")]
    [Address(RVA = "0x139CAD0", Offset = "0x139B4D0", VA = "0x18139CAD0")]
    private void RecalculatePlayersAllow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148B1 token=0x60148B1 RVA=0x139CAD0");
    }

    [Token(Token = "0x60148B2")]
    [Address(RVA = "0x139CAC0", Offset = "0x139B4C0", VA = "0x18139CAC0")]
    private void UpdatePlayerAllowedStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148B2 token=0x60148B2 RVA=0x139CAC0");
    }

    [Token(Token = "0x60148B3")]
    [Address(RVA = "0x139CEF0", Offset = "0x139B8F0", VA = "0x18139CEF0")]
    public LighthouseTraderZone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148B3 token=0x60148B3 RVA=0x139CEF0");
    }
}
