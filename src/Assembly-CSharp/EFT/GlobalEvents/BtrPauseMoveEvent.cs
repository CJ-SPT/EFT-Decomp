// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using BitPacking;
using Il2CppDummyDll;

namespace EFT.GlobalEvents;

[Token(Token = "0x2003288")]
[Obfuscation(Exclude = true)]
public class BtrPauseMoveEvent : SyncEventFromServer
{
    [Token(Token = "0x4010576")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private bool PauseOn__BackingField;

    [Token(Token = "0x1700313F")]
    public bool PauseOn
    {
        [Token(Token = "0x60132C0")]
        [Address(RVA = "0x8BBC40", Offset = "0x8BA640", VA = "0x1808BBC40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060132C0 nativeRVA=0x8BBC40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PauseOn__BackingField;
        }
        [Token(Token = "0x60132C1")]
        [Address(RVA = "0x9624D0", Offset = "0x960ED0", VA = "0x1809624D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060132C1 nativeRVA=0x9624D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PauseOn__BackingField = value;
        }
    }

    [Token(Token = "0x60132C2")]
    [Address(RVA = "0x121EF40", Offset = "0x121D940", VA = "0x18121EF40")]
    public void Invoke(bool pauseOn)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132C2 token=0x60132C2 RVA=0x121EF40");
    }

    [Token(Token = "0x60132C3")]
    [Address(RVA = "0x121F300", Offset = "0x121DD00", VA = "0x18121F300", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132C3 token=0x60132C3 RVA=0x121F300");
    }

    [Token(Token = "0x60132C4")]
    [Address(RVA = "0x121F360", Offset = "0x121DD60", VA = "0x18121F360", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132C4 token=0x60132C4 RVA=0x121F360");
    }

    [Token(Token = "0x60132C5")]
    [Address(RVA = "0x8BC6C0", Offset = "0x8BB0C0", VA = "0x1808BC6C0", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132C5 token=0x60132C5 RVA=0x8BC6C0");
    }

    [Token(Token = "0x60132C6")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public BtrPauseMoveEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132C6 token=0x60132C6 RVA=0x6C2000");
    }
}
