// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using BitPacking;
using EFT.Interactive;
using Il2CppDummyDll;
using JsonType;

namespace EFT.GlobalEvents;

[Token(Token = "0x200327E")]
[Obfuscation(Exclude = true)]
public sealed class TransitUpdateEvent : SyncEventFromServer
{
    [Token(Token = "0x4010565")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private int PlayerRaidId__BackingField;

    [Token(Token = "0x4010566")]
    [FieldOffset(Offset = "0x1C")]
    [CompilerGenerated]
    private bool EventOnly__BackingField;

    [Token(Token = "0x4010567")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Dictionary<int, LocationSettings.Location.TransitParameters> Points__BackingField;

    [Token(Token = "0x17003135")]
    public int PlayerRaidId
    {
        [Token(Token = "0x6013285")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013285 nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayerRaidId__BackingField;
        }
        [Token(Token = "0x6013286")]
        [Address(RVA = "0x7D6760", Offset = "0x7D5160", VA = "0x1807D6760")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013286 nativeRVA=0x7D6760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PlayerRaidId__BackingField = value;
        }
    }

    [Token(Token = "0x17003136")]
    public bool EventOnly
    {
        [Token(Token = "0x6013287")]
        [Address(RVA = "0x804E80", Offset = "0x803880", VA = "0x180804E80")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013287 nativeRVA=0x804E80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EventOnly__BackingField;
        }
        [Token(Token = "0x6013288")]
        [Address(RVA = "0x804E90", Offset = "0x803890", VA = "0x180804E90")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013288 nativeRVA=0x804E90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.EventOnly__BackingField = value;
        }
    }

    [Token(Token = "0x17003137")]
    public Dictionary<int, LocationSettings.Location.TransitParameters> Points
    {
        [Token(Token = "0x6013289")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013289 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Points__BackingField;
        }
        [Token(Token = "0x601328A")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601328A token=0x601328A RVA=0x710A20"); }
    }

    [Token(Token = "0x601328B")]
    [Address(RVA = "0x121D950", Offset = "0x121C350", VA = "0x18121D950")]
    public void Invoke(int playerId, Dictionary<int, TransitPoint> pointsById, bool eventOnly)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601328B token=0x601328B RVA=0x121D950");
    }

    [Token(Token = "0x601328C")]
    [Address(RVA = "0x121DC60", Offset = "0x121C660", VA = "0x18121DC60", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601328C token=0x601328C RVA=0x121DC60");
    }

    [Token(Token = "0x601328D")]
    [Address(RVA = "0x121E1F0", Offset = "0x121CBF0", VA = "0x18121E1F0", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601328D token=0x601328D RVA=0x121E1F0");
    }

    [Token(Token = "0x601328E")]
    [Address(RVA = "0x121E600", Offset = "0x121D000", VA = "0x18121E600", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601328E token=0x601328E RVA=0x121E600");
    }

    [Token(Token = "0x601328F")]
    [Address(RVA = "0x121E660", Offset = "0x121D060", VA = "0x18121E660")]
    public TransitUpdateEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601328F token=0x601328F RVA=0x121E660");
    }
}
