// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using BitPacking;
using Il2CppDummyDll;

namespace EFT.GlobalEvents;

[Token(Token = "0x200328C")]
[Obfuscation(Exclude = true)]
public class BtrViewReadyEvent : SyncEventFromClient
{
    [Token(Token = "0x401057C")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private int PlayerRaidId__BackingField;

    [Token(Token = "0x17003143")]
    public int PlayerRaidId
    {
        [Token(Token = "0x60132DB")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060132DB nativeRVA=0x8093C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayerRaidId__BackingField;
        }
        [Token(Token = "0x60132DC")]
        [Address(RVA = "0x8093D0", Offset = "0x807DD0", VA = "0x1808093D0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060132DC nativeRVA=0x8093D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PlayerRaidId__BackingField = value;
        }
    }

    [Token(Token = "0x60132DD")]
    [Address(RVA = "0x121FBB0", Offset = "0x121E5B0", VA = "0x18121FBB0")]
    public void Invoke(int playerRaidId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132DD token=0x60132DD RVA=0x121FBB0");
    }

    [Token(Token = "0x60132DE")]
    [Address(RVA = "0xC10160", Offset = "0xC0EB60", VA = "0x180C10160", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132DE token=0x60132DE RVA=0xC10160");
    }

    [Token(Token = "0x60132DF")]
    [Address(RVA = "0x121FBC0", Offset = "0x121E5C0", VA = "0x18121FBC0", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132DF token=0x60132DF RVA=0x121FBC0");
    }

    [Token(Token = "0x60132E0")]
    [Address(RVA = "0x121FC20", Offset = "0x121E620", VA = "0x18121FC20", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132E0 token=0x60132E0 RVA=0x121FC20");
    }

    [Token(Token = "0x60132E1")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public BtrViewReadyEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132E1 token=0x60132E1 RVA=0x6C2000");
    }
}
