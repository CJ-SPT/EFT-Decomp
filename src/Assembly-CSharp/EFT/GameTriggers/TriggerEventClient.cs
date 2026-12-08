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

[Token(Token = "0x2003384")]
[Obfuscation(Exclude = true)]
public class TriggerEventClient : SyncEventFromClient
{
    [Token(Token = "0x4010882")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private int TriggerId__BackingField;

    [Token(Token = "0x170032AD")]
    public int TriggerId
    {
        [Token(Token = "0x601387B")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601387B nativeRVA=0x8093C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TriggerId__BackingField;
        }
        [Token(Token = "0x601387C")]
        [Address(RVA = "0x8093D0", Offset = "0x807DD0", VA = "0x1808093D0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0601387C nativeRVA=0x8093D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.TriggerId__BackingField = value;
        }
    }

    [Token(Token = "0x601387D")]
    [Address(RVA = "0x12648A0", Offset = "0x12632A0", VA = "0x1812648A0", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601387D token=0x601387D RVA=0x12648A0");
    }

    [Token(Token = "0x601387E")]
    [Address(RVA = "0x1264920", Offset = "0x1263320", VA = "0x181264920", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601387E token=0x601387E RVA=0x1264920");
    }

    [Token(Token = "0x601387F")]
    [Address(RVA = "0x12649A0", Offset = "0x12633A0", VA = "0x1812649A0", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601387F token=0x601387F RVA=0x12649A0");
    }

    [Token(Token = "0x6013880")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public TriggerEventClient()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013880 token=0x6013880 RVA=0x6C2000");
    }
}
