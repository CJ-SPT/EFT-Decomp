// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using BitPacking;
using Il2CppDummyDll;

namespace EFT.GlobalEvents;

[Token(Token = "0x2003286")]
[Obfuscation(Exclude = true)]
public class BtrIncomingToDestinationGlobalEvent : SyncEventFromServer
{
    [Token(Token = "0x4010571")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private string PathID__BackingField;

    [Token(Token = "0x4010572")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private bool IsAnyPassengerInGroupWithAggressor__BackingField;

    [Token(Token = "0x4010573")]
    [FieldOffset(Offset = "0x21")]
    [CompilerGenerated]
    private bool IsAnyEnemyNearBtr__BackingField;

    [Token(Token = "0x1700313C")]
    public string PathID
    {
        [Token(Token = "0x60132B0")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060132B0 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PathID__BackingField;
        }
        [Token(Token = "0x60132B1")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132B1 token=0x60132B1 RVA=0x759C30"); }
    }

    [Token(Token = "0x1700313D")]
    public bool IsAnyPassengerInGroupWithAggressor
    {
        [Token(Token = "0x60132B2")]
        [Address(RVA = "0x6C3750", Offset = "0x6C2150", VA = "0x1806C3750")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060132B2 nativeRVA=0x6C3750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsAnyPassengerInGroupWithAggressor__BackingField;
        }
        [Token(Token = "0x60132B3")]
        [Address(RVA = "0x6C3760", Offset = "0x6C2160", VA = "0x1806C3760")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060132B3 nativeRVA=0x6C3760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsAnyPassengerInGroupWithAggressor__BackingField = value;
        }
    }

    [Token(Token = "0x1700313E")]
    public bool IsAnyEnemyNearBtr
    {
        [Token(Token = "0x60132B4")]
        [Address(RVA = "0x6C3770", Offset = "0x6C2170", VA = "0x1806C3770")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060132B4 nativeRVA=0x6C3770.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsAnyEnemyNearBtr__BackingField;
        }
        [Token(Token = "0x60132B5")]
        [Address(RVA = "0x6C3780", Offset = "0x6C2180", VA = "0x1806C3780")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060132B5 nativeRVA=0x6C3780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsAnyEnemyNearBtr__BackingField = value;
        }
    }

    [Token(Token = "0x60132B6")]
    [Address(RVA = "0x121EF50", Offset = "0x121D950", VA = "0x18121EF50")]
    public void Invoke(string pathID, bool isAnyPassengerInGroupWithAggressor, bool isAnyEnemyNearBtr)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132B6 token=0x60132B6 RVA=0x121EF50");
    }

    [Token(Token = "0x60132B7")]
    [Address(RVA = "0x121EFC0", Offset = "0x121D9C0", VA = "0x18121EFC0", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132B7 token=0x60132B7 RVA=0x121EFC0");
    }

    [Token(Token = "0x60132B8")]
    [Address(RVA = "0x121F060", Offset = "0x121DA60", VA = "0x18121F060", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132B8 token=0x60132B8 RVA=0x121F060");
    }

    [Token(Token = "0x60132B9")]
    [Address(RVA = "0x121F170", Offset = "0x121DB70", VA = "0x18121F170", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132B9 token=0x60132B9 RVA=0x121F170");
    }

    [Token(Token = "0x60132BA")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public BtrIncomingToDestinationGlobalEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132BA token=0x60132BA RVA=0x6C2000");
    }
}
