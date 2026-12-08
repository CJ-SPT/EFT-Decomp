// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using BitPacking;
using Il2CppDummyDll;

namespace EFT.GlobalEvents;

[Token(Token = "0x20032B2")]
[Obfuscation(Exclude = true)]
public sealed class PasscodeAttemptEvent : SyncEventFromClient
{
    [Token(Token = "0x40105BF")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private string PasscodeId__BackingField;

    [Token(Token = "0x40105C0")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private string Input__BackingField;

    [Token(Token = "0x40105C1")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private int TerminalNetId__BackingField;

    [Token(Token = "0x1700315F")]
    public string PasscodeId
    {
        [Token(Token = "0x601336D")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601336D nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PasscodeId__BackingField;
        }
        [Token(Token = "0x601336E")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601336E token=0x601336E RVA=0x710A20"); }
    }

    [Token(Token = "0x17003160")]
    public string Input
    {
        [Token(Token = "0x601336F")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601336F nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Input__BackingField;
        }
        [Token(Token = "0x6013370")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013370 token=0x6013370 RVA=0x7246B0"); }
    }

    [Token(Token = "0x17003161")]
    public int TerminalNetId
    {
        [Token(Token = "0x6013371")]
        [Address(RVA = "0x7C63F0", Offset = "0x7C4DF0", VA = "0x1807C63F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013371 nativeRVA=0x7C63F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TerminalNetId__BackingField;
        }
        [Token(Token = "0x6013372")]
        [Address(RVA = "0x7C6400", Offset = "0x7C4E00", VA = "0x1807C6400")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013372 nativeRVA=0x7C6400.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.TerminalNetId__BackingField = value;
        }
    }

    [Token(Token = "0x6013373")]
    [Address(RVA = "0x1222220", Offset = "0x1220C20", VA = "0x181222220")]
    public void Invoke(string passcodeId, int terminalNetId, string input)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013373 token=0x6013373 RVA=0x1222220");
    }

    [Token(Token = "0x6013374")]
    [Address(RVA = "0x12222F0", Offset = "0x1220CF0", VA = "0x1812222F0", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013374 token=0x6013374 RVA=0x12222F0");
    }

    [Token(Token = "0x6013375")]
    [Address(RVA = "0x1222390", Offset = "0x1220D90", VA = "0x181222390", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013375 token=0x6013375 RVA=0x1222390");
    }

    [Token(Token = "0x6013376")]
    [Address(RVA = "0x1222520", Offset = "0x1220F20", VA = "0x181222520", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013376 token=0x6013376 RVA=0x1222520");
    }

    [Token(Token = "0x6013377")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public PasscodeAttemptEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013377 token=0x6013377 RVA=0x6C2000");
    }
}
