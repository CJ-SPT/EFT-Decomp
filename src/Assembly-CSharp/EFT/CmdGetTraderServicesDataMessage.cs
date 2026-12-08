// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT;

[Token(Token = "0x20016E8")]
public sealed class CmdGetTraderServicesDataMessage : ISerializableMessage
{
    [Token(Token = "0x40088FD")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private string PlayerProfileID__BackingField;

    [Token(Token = "0x40088FE")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private string TraderId__BackingField;

    [Token(Token = "0x17001639")]
    public string PlayerProfileID
    {
        [Token(Token = "0x600953C")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600953C nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayerProfileID__BackingField;
        }
        [Token(Token = "0x600953D")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600953D token=0x600953D RVA=0x700780"); }
    }

    [Token(Token = "0x1700163A")]
    public string TraderId
    {
        [Token(Token = "0x600953E")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600953E nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TraderId__BackingField;
        }
        [Token(Token = "0x600953F")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600953F token=0x600953F RVA=0x759C30"); }
    }

    [Token(Token = "0x6009540")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public CmdGetTraderServicesDataMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009540 token=0x6009540 RVA=0x6C2000");
    }

    [Token(Token = "0x6009541")]
    [Address(RVA = "0x6FF8D0", Offset = "0x6FE2D0", VA = "0x1806FF8D0")]
    public CmdGetTraderServicesDataMessage(string playerProfileID, string traderId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009541 token=0x6009541 RVA=0x6FF8D0");
    }

    [Token(Token = "0x6009542")]
    [Address(RVA = "0x24F59D0", Offset = "0x24F43D0", VA = "0x1824F59D0", Slot = "4")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009542 token=0x6009542 RVA=0x24F59D0");
    }

    [Token(Token = "0x6009543")]
    [Address(RVA = "0x24F5A10", Offset = "0x24F4410", VA = "0x1824F5A10", Slot = "5")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009543 token=0x6009543 RVA=0x24F5A10");
    }
}
