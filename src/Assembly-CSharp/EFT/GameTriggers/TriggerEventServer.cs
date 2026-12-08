// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using BitPacking;
using EFT.GlobalEvents;
using Il2CppDummyDll;

namespace EFT.GameTriggers;

[Token(Token = "0x2003385")]
[Obfuscation(Exclude = true)]
public class TriggerEventServer : SyncEventFromServer
{
    [Token(Token = "0x4010883")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private int TriggerId__BackingField;

    [Token(Token = "0x4010884")]
    [FieldOffset(Offset = "0x1C")]
    [CompilerGenerated]
    private int OriginPlayerRaidId__BackingField;

    [Token(Token = "0x170032AE")]
    public int TriggerId
    {
        [Token(Token = "0x6013881")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013881 nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TriggerId__BackingField;
        }
        [Token(Token = "0x6013882")]
        [Address(RVA = "0x7D6760", Offset = "0x7D5160", VA = "0x1807D6760")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06013882 nativeRVA=0x7D6760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.TriggerId__BackingField = value;
        }
    }

    [Token(Token = "0x170032AF")]
    public int OriginPlayerRaidId
    {
        [Token(Token = "0x6013883")]
        [Address(RVA = "0x7DDD20", Offset = "0x7DC720", VA = "0x1807DDD20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013883 nativeRVA=0x7DDD20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.OriginPlayerRaidId__BackingField;
        }
        [Token(Token = "0x6013884")]
        [Address(RVA = "0x7DDD30", Offset = "0x7DC730", VA = "0x1807DDD30")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06013884 nativeRVA=0x7DDD30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.OriginPlayerRaidId__BackingField = value;
        }
    }

    [Token(Token = "0x6013885")]
    [Address(RVA = "0x12649B0", Offset = "0x12633B0", VA = "0x1812649B0", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013885 token=0x6013885 RVA=0x12649B0");
    }

    [Token(Token = "0x6013886")]
    [Address(RVA = "0x1264A30", Offset = "0x1263430", VA = "0x181264A30", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013886 token=0x6013886 RVA=0x1264A30");
    }

    [Token(Token = "0x6013887")]
    [Address(RVA = "0x9599E0", Offset = "0x9583E0", VA = "0x1809599E0", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013887 token=0x6013887 RVA=0x9599E0");
    }

    [Token(Token = "0x6013888")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public TriggerEventServer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013888 token=0x6013888 RVA=0x6C2000");
    }
}
