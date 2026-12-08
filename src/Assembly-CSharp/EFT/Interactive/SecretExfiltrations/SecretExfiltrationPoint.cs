// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JsonType;

namespace EFT.Interactive.SecretExfiltrations;

[Token(Token = "0x200362A")]
public sealed class SecretExfiltrationPoint : ExfiltrationPoint
{
    [Token(Token = "0x4011540")]
    private const string REQUIREMENT_TIP = "EXFIL_Item";

    [Token(Token = "0x4011541")]
    [FieldOffset(Offset = "0xF8")]
    [CompilerGenerated]
    private bool EligibleForScav__BackingField;

    [Token(Token = "0x4011542")]
    [FieldOffset(Offset = "0xF9")]
    [CompilerGenerated]
    private bool EligibleForPmc__BackingField;

    [Token(Token = "0x4011543")]
    [FieldOffset(Offset = "0x100")]
    public Action<string, bool> OnPointFoundEvent;

    [Token(Token = "0x4011544")]
    [FieldOffset(Offset = "0x108")]
    private bool _itemTransferred;

    [Token(Token = "0x4011545")]
    [FieldOffset(Offset = "0x110")]
    private Player _localPlayer;

    [Token(Token = "0x17003668")]
    public bool EligibleForScav
    {
        [Token(Token = "0x6014C2F")]
        [Address(RVA = "0x777450", Offset = "0x775E50", VA = "0x180777450")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014C2F nativeRVA=0x777450.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EligibleForScav__BackingField;
        }
        [Token(Token = "0x6014C30")]
        [Address(RVA = "0x7C3D10", Offset = "0x7C2710", VA = "0x1807C3D10")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06014C30 nativeRVA=0x7C3D10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.EligibleForScav__BackingField = value;
        }
    }

    [Token(Token = "0x17003669")]
    public bool EligibleForPmc
    {
        [Token(Token = "0x6014C31")]
        [Address(RVA = "0x777510", Offset = "0x775F10", VA = "0x180777510")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014C31 nativeRVA=0x777510.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EligibleForPmc__BackingField;
        }
        [Token(Token = "0x6014C32")]
        [Address(RVA = "0x1401590", Offset = "0x13FFF90", VA = "0x181401590")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06014C32 nativeRVA=0x1401590.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.EligibleForPmc__BackingField = value;
        }
    }

    [Token(Token = "0x1700366A")]
    public bool ItemTransferred
    {
        [Token(Token = "0x6014C33")]
        [Address(RVA = "0x8D8CE0", Offset = "0x8D76E0", VA = "0x1808D8CE0")]
        get
        {
            // Reimplemented token=0x06014C33 nativeRVA=0x8D8CE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._itemTransferred;
        }
        [Token(Token = "0x6014C34")]
        [Address(RVA = "0x14015A0", Offset = "0x13FFFA0", VA = "0x1814015A0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C34 token=0x6014C34 RVA=0x14015A0"); }
    }

    [Token(Token = "0x1700366B")]
    public override EExfiltrationStatus Status
    {
        [Token(Token = "0x6014C35")]
        [Address(RVA = "0xC20910", Offset = "0xC1F310", VA = "0x180C20910", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C35 token=0x6014C35 RVA=0xC20910"); }
        [Token(Token = "0x6014C36")]
        [Address(RVA = "0x14017B0", Offset = "0x14001B0", VA = "0x1814017B0", Slot = "10")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C36 token=0x6014C36 RVA=0x14017B0"); }
    }

    [Token(Token = "0x1700366C")]
    public SecretExitTransferItemRequirement SecretTransferItemRequirement
    {
        [Token(Token = "0x6014C37")]
        [Address(RVA = "0x14017F0", Offset = "0x14001F0", VA = "0x1814017F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C37 token=0x6014C37 RVA=0x14017F0"); }
    }

    [Token(Token = "0x6014C38")]
    [Address(RVA = "0x1401860", Offset = "0x1400260", VA = "0x181401860")]
    public void LoadSettings(MongoID exfilId, BackendSecretExitTriggerSettings settings, bool authority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C38 token=0x6014C38 RVA=0x1401860");
    }

    [Token(Token = "0x6014C39")]
    [Address(RVA = "0x1401E20", Offset = "0x1400820", VA = "0x181401E20")]
    public void InitSecretExfilPoint(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C39 token=0x6014C39 RVA=0x1401E20");
    }

    [Token(Token = "0x6014C3A")]
    [Address(RVA = "0x1401FC0", Offset = "0x14009C0", VA = "0x181401FC0")]
    private void ShowExitOnItemPickup(AddItemEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C3A token=0x6014C3A RVA=0x1401FC0");
    }

    [Token(Token = "0x6014C3B")]
    [Address(RVA = "0x1402170", Offset = "0x1400B70", VA = "0x181402170")]
    public void ExternalDiscoverOfPoint(bool discoverFromTeam = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C3B token=0x6014C3B RVA=0x1402170");
    }

    [Token(Token = "0x6014C3C")]
    [Address(RVA = "0x14022C0", Offset = "0x1400CC0", VA = "0x1814022C0", Slot = "11")]
    public override bool InfiltrationMatch(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C3C token=0x6014C3C RVA=0x14022C0");
    }

    [Token(Token = "0x6014C3D")]
    [Address(RVA = "0x1402310", Offset = "0x1400D10", VA = "0x181402310", Slot = "13")]
    public override void OnItemTransferred(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C3D token=0x6014C3D RVA=0x1402310");
    }

    [Token(Token = "0x6014C3E")]
    [Address(RVA = "0x1402320", Offset = "0x1400D20", VA = "0x181402320", Slot = "14")]
    public override void Proceed(Player player, bool manuallyStarted = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C3E token=0x6014C3E RVA=0x1402320");
    }

    [Token(Token = "0x6014C3F")]
    [Address(RVA = "0x1402740", Offset = "0x1401140", VA = "0x181402740")]
    public SecretExfiltrationPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C3F token=0x6014C3F RVA=0x1402740");
    }
}
