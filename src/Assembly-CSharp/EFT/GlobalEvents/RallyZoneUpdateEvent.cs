// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using BitPacking;
using Il2CppDummyDll;

namespace EFT.GlobalEvents;

[Token(Token = "0x2003276")]
[Obfuscation(Exclude = true)]
public sealed class RallyZoneUpdateEvent : SyncEventFromServer
{
    [Token(Token = "0x401054A")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private int ZoneId__BackingField;

    [Token(Token = "0x401054B")]
    [FieldOffset(Offset = "0x1C")]
    [CompilerGenerated]
    private byte PlayersInZone__BackingField;

    [Token(Token = "0x401054C")]
    [FieldOffset(Offset = "0x1D")]
    [CompilerGenerated]
    private byte TotalAlive__BackingField;

    [Token(Token = "0x17003125")]
    public int ZoneId
    {
        [Token(Token = "0x6013246")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013246 nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ZoneId__BackingField;
        }
        [Token(Token = "0x6013247")]
        [Address(RVA = "0x7D6760", Offset = "0x7D5160", VA = "0x1807D6760")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013247 nativeRVA=0x7D6760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ZoneId__BackingField = value;
        }
    }

    [Token(Token = "0x17003126")]
    public byte PlayersInZone
    {
        [Token(Token = "0x6013248")]
        [Address(RVA = "0x804E80", Offset = "0x803880", VA = "0x180804E80")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013248 nativeRVA=0x804E80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayersInZone__BackingField;
        }
        [Token(Token = "0x6013249")]
        [Address(RVA = "0x804E90", Offset = "0x803890", VA = "0x180804E90")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013249 nativeRVA=0x804E90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PlayersInZone__BackingField = value;
        }
    }

    [Token(Token = "0x17003127")]
    public byte TotalAlive
    {
        [Token(Token = "0x601324A")]
        [Address(RVA = "0xC1C430", Offset = "0xC1AE30", VA = "0x180C1C430")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601324A nativeRVA=0xC1C430.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TotalAlive__BackingField;
        }
        [Token(Token = "0x601324B")]
        [Address(RVA = "0xC1C440", Offset = "0xC1AE40", VA = "0x180C1C440")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0601324B nativeRVA=0xC1C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.TotalAlive__BackingField = value;
        }
    }

    [Token(Token = "0x601324C")]
    [Address(RVA = "0x121AEE0", Offset = "0x12198E0", VA = "0x18121AEE0")]
    public void Invoke(int zoneId, byte playersInZone, byte totalAlive)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601324C token=0x601324C RVA=0x121AEE0");
    }

    [Token(Token = "0x601324D")]
    [Address(RVA = "0x121AF00", Offset = "0x1219900", VA = "0x18121AF00", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601324D token=0x601324D RVA=0x121AF00");
    }

    [Token(Token = "0x601324E")]
    [Address(RVA = "0x121AFA0", Offset = "0x12199A0", VA = "0x18121AFA0", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601324E token=0x601324E RVA=0x121AFA0");
    }

    [Token(Token = "0x601324F")]
    [Address(RVA = "0x121B040", Offset = "0x1219A40", VA = "0x18121B040", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601324F token=0x601324F RVA=0x121B040");
    }

    [Token(Token = "0x6013250")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public RallyZoneUpdateEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013250 token=0x6013250 RVA=0x6C2000");
    }
}
