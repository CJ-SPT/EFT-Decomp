// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using BitPacking;
using Il2CppDummyDll;

namespace EFT.GlobalEvents;

[Token(Token = "0x20032C5")]
[Obfuscation(Exclude = true)]
public class StopSpectatingEventFromClient : SyncEventFromClient
{
    [Token(Token = "0x40105F1")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private int PlayerRaidID__BackingField;

    [Token(Token = "0x17003181")]
    public int PlayerRaidID
    {
        [Token(Token = "0x60133F0")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060133F0 nativeRVA=0x8093C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayerRaidID__BackingField;
        }
        [Token(Token = "0x60133F1")]
        [Address(RVA = "0x8093D0", Offset = "0x807DD0", VA = "0x1808093D0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060133F1 nativeRVA=0x8093D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PlayerRaidID__BackingField = value;
        }
    }

    [Token(Token = "0x60133F2")]
    [Address(RVA = "0x12250C0", Offset = "0x1223AC0", VA = "0x1812250C0")]
    public void Invoke(int playerRaidId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133F2 token=0x60133F2 RVA=0x12250C0");
    }

    [Token(Token = "0x60133F3")]
    [Address(RVA = "0x12250D0", Offset = "0x1223AD0", VA = "0x1812250D0", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133F3 token=0x60133F3 RVA=0x12250D0");
    }

    [Token(Token = "0x60133F4")]
    [Address(RVA = "0x1225130", Offset = "0x1223B30", VA = "0x181225130", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133F4 token=0x60133F4 RVA=0x1225130");
    }

    [Token(Token = "0x60133F5")]
    [Address(RVA = "0xC10160", Offset = "0xC0EB60", VA = "0x180C10160", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133F5 token=0x60133F5 RVA=0xC10160");
    }

    [Token(Token = "0x60133F6")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public StopSpectatingEventFromClient()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133F6 token=0x60133F6 RVA=0x6C2000");
    }
}
