// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using BitPacking;
using Il2CppDummyDll;

namespace EFT.GlobalEvents;

[Token(Token = "0x20032C0")]
[Obfuscation(Exclude = true)]
public class SpectatingEnableEvent : SyncEventFromClient
{
    [Token(Token = "0x40105E3")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private int PlayerRaidID__BackingField;

    [Token(Token = "0x40105E4")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private bool Enable__BackingField;

    [Token(Token = "0x17003178")]
    public int PlayerRaidID
    {
        [Token(Token = "0x60133CB")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060133CB nativeRVA=0x8093C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayerRaidID__BackingField;
        }
        [Token(Token = "0x60133CC")]
        [Address(RVA = "0x8093D0", Offset = "0x807DD0", VA = "0x1808093D0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060133CC nativeRVA=0x8093D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PlayerRaidID__BackingField = value;
        }
    }

    [Token(Token = "0x17003179")]
    public bool Enable
    {
        [Token(Token = "0x60133CD")]
        [Address(RVA = "0x6C3560", Offset = "0x6C1F60", VA = "0x1806C3560")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060133CD nativeRVA=0x6C3560.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Enable__BackingField;
        }
        [Token(Token = "0x60133CE")]
        [Address(RVA = "0x6C3570", Offset = "0x6C1F70", VA = "0x1806C3570")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060133CE nativeRVA=0x6C3570.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Enable__BackingField = value;
        }
    }

    [Token(Token = "0x60133CF")]
    [Address(RVA = "0x1224390", Offset = "0x1222D90", VA = "0x181224390")]
    public void Invoke(int playerRaidId, bool enable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133CF token=0x60133CF RVA=0x1224390");
    }

    [Token(Token = "0x60133D0")]
    [Address(RVA = "0x12243A0", Offset = "0x1222DA0", VA = "0x1812243A0", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133D0 token=0x60133D0 RVA=0x12243A0");
    }

    [Token(Token = "0x60133D1")]
    [Address(RVA = "0x1224420", Offset = "0x1222E20", VA = "0x181224420", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133D1 token=0x60133D1 RVA=0x1224420");
    }

    [Token(Token = "0x60133D2")]
    [Address(RVA = "0x12244A0", Offset = "0x1222EA0", VA = "0x1812244A0", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133D2 token=0x60133D2 RVA=0x12244A0");
    }

    [Token(Token = "0x60133D3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public SpectatingEnableEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133D3 token=0x60133D3 RVA=0x6C2000");
    }
}
