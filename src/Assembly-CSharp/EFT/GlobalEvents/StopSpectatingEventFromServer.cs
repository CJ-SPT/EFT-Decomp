// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using BitPacking;
using Il2CppDummyDll;

namespace EFT.GlobalEvents;

[Token(Token = "0x20032C6")]
[Obfuscation(Exclude = true)]
public class StopSpectatingEventFromServer : SyncEventFromClient
{
    [Token(Token = "0x40105F2")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private int PlayerRaidID__BackingField;

    [Token(Token = "0x17003182")]
    public int PlayerRaidID
    {
        [Token(Token = "0x60133F7")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060133F7 nativeRVA=0x8093C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayerRaidID__BackingField;
        }
        [Token(Token = "0x60133F8")]
        [Address(RVA = "0x8093D0", Offset = "0x807DD0", VA = "0x1808093D0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060133F8 nativeRVA=0x8093D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PlayerRaidID__BackingField = value;
        }
    }

    [Token(Token = "0x60133F9")]
    [Address(RVA = "0x12250C0", Offset = "0x1223AC0", VA = "0x1812250C0")]
    public void Invoke(int playerRaidId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133F9 token=0x60133F9 RVA=0x12250C0");
    }

    [Token(Token = "0x60133FA")]
    [Address(RVA = "0x1225190", Offset = "0x1223B90", VA = "0x181225190", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133FA token=0x60133FA RVA=0x1225190");
    }

    [Token(Token = "0x60133FB")]
    [Address(RVA = "0x12251F0", Offset = "0x1223BF0", VA = "0x1812251F0", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133FB token=0x60133FB RVA=0x12251F0");
    }

    [Token(Token = "0x60133FC")]
    [Address(RVA = "0xC10160", Offset = "0xC0EB60", VA = "0x180C10160", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133FC token=0x60133FC RVA=0xC10160");
    }

    [Token(Token = "0x60133FD")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public StopSpectatingEventFromServer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133FD token=0x60133FD RVA=0x6C2000");
    }
}
