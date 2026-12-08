// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT;

[Token(Token = "0x20016E9")]
public sealed class RaidDialogEntryOccupancySyncMessage : ISerializableMessage
{
    [Token(Token = "0x40088FF")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private string PointId__BackingField;

    [Token(Token = "0x4008900")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private int OccupantRaidID__BackingField;

    [Token(Token = "0x1700163B")]
    public string PointId
    {
        [Token(Token = "0x6009544")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009544 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PointId__BackingField;
        }
        [Token(Token = "0x6009545")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009545 token=0x6009545 RVA=0x700780"); }
    }

    [Token(Token = "0x1700163C")]
    public int OccupantRaidID
    {
        [Token(Token = "0x6009546")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009546 nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.OccupantRaidID__BackingField;
        }
        [Token(Token = "0x6009547")]
        [Address(RVA = "0x7D6760", Offset = "0x7D5160", VA = "0x1807D6760")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06009547 nativeRVA=0x7D6760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.OccupantRaidID__BackingField = value;
        }
    }

    [Token(Token = "0x6009548")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public RaidDialogEntryOccupancySyncMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009548 token=0x6009548 RVA=0x6C2000");
    }

    [Token(Token = "0x6009549")]
    [Address(RVA = "0xAC5950", Offset = "0xAC4350", VA = "0x180AC5950")]
    public RaidDialogEntryOccupancySyncMessage(string pointId, int occupantRaidID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009549 token=0x6009549 RVA=0xAC5950");
    }

    [Token(Token = "0x600954A")]
    [Address(RVA = "0x24F5B00", Offset = "0x24F4500", VA = "0x1824F5B00", Slot = "4")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600954A token=0x600954A RVA=0x24F5B00");
    }

    [Token(Token = "0x600954B")]
    [Address(RVA = "0x24F5B90", Offset = "0x24F4590", VA = "0x1824F5B90", Slot = "5")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600954B token=0x600954B RVA=0x24F5B90");
    }
}
