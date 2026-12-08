// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT;

[Token(Token = "0x20016E6")]
public sealed class CmdOnPlayerKeeperStatisticsChangedMessage : ISerializableMessage
{
    [Token(Token = "0x40088F9")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private string PlayerProfileID__BackingField;

    [Token(Token = "0x40088FA")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private string StatisticsType__BackingField;

    [Token(Token = "0x40088FB")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private int ValueToSet__BackingField;

    [Token(Token = "0x17001635")]
    public string PlayerProfileID
    {
        [Token(Token = "0x600952C")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600952C nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayerProfileID__BackingField;
        }
        [Token(Token = "0x600952D")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600952D token=0x600952D RVA=0x700780"); }
    }

    [Token(Token = "0x17001636")]
    public string StatisticsType
    {
        [Token(Token = "0x600952E")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600952E nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.StatisticsType__BackingField;
        }
        [Token(Token = "0x600952F")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600952F token=0x600952F RVA=0x759C30"); }
    }

    [Token(Token = "0x17001637")]
    public int ValueToSet
    {
        [Token(Token = "0x6009530")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009530 nativeRVA=0x8093C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ValueToSet__BackingField;
        }
        [Token(Token = "0x6009531")]
        [Address(RVA = "0x8093D0", Offset = "0x807DD0", VA = "0x1808093D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06009531 nativeRVA=0x8093D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ValueToSet__BackingField = value;
        }
    }

    [Token(Token = "0x6009532")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public CmdOnPlayerKeeperStatisticsChangedMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009532 token=0x6009532 RVA=0x6C2000");
    }

    [Token(Token = "0x6009533")]
    [Address(RVA = "0x116E500", Offset = "0x116CF00", VA = "0x18116E500")]
    public CmdOnPlayerKeeperStatisticsChangedMessage(string playerProfileID, string statisticsType, int valueToSet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009533 token=0x6009533 RVA=0x116E500");
    }

    [Token(Token = "0x6009534")]
    [Address(RVA = "0x24F5800", Offset = "0x24F4200", VA = "0x1824F5800", Slot = "4")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009534 token=0x6009534 RVA=0x24F5800");
    }

    [Token(Token = "0x6009535")]
    [Address(RVA = "0x24F58A0", Offset = "0x24F42A0", VA = "0x1824F58A0", Slot = "5")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009535 token=0x6009535 RVA=0x24F58A0");
    }
}
