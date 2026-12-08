// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using BitPacking;
using Il2CppDummyDll;

namespace EFT.GlobalEvents;

[Token(Token = "0x20032B3")]
[Obfuscation(Exclude = true)]
public sealed class PasscodeAttemptResultEvent : SyncEventFromServer
{
    [Token(Token = "0x40105C2")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private int PlayerRaidId__BackingField;

    [Token(Token = "0x40105C3")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private string PasscodeId__BackingField;

    [Token(Token = "0x40105C4")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private int TerminalNetId__BackingField;

    [Token(Token = "0x40105C5")]
    [FieldOffset(Offset = "0x2C")]
    [CompilerGenerated]
    private bool Successful__BackingField;

    [Token(Token = "0x17003162")]
    public int PlayerRaidId
    {
        [Token(Token = "0x6013378")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013378 nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayerRaidId__BackingField;
        }
        [Token(Token = "0x6013379")]
        [Address(RVA = "0x7D6760", Offset = "0x7D5160", VA = "0x1807D6760")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013379 nativeRVA=0x7D6760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PlayerRaidId__BackingField = value;
        }
    }

    [Token(Token = "0x17003163")]
    public string PasscodeId
    {
        [Token(Token = "0x601337A")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601337A nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PasscodeId__BackingField;
        }
        [Token(Token = "0x601337B")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601337B token=0x601337B RVA=0x710A20"); }
    }

    [Token(Token = "0x17003164")]
    public int TerminalNetId
    {
        [Token(Token = "0x601337C")]
        [Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601337C nativeRVA=0x75EB90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TerminalNetId__BackingField;
        }
        [Token(Token = "0x601337D")]
        [Address(RVA = "0x75EBA0", Offset = "0x75D5A0", VA = "0x18075EBA0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0601337D nativeRVA=0x75EBA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.TerminalNetId__BackingField = value;
        }
    }

    [Token(Token = "0x17003165")]
    public bool Successful
    {
        [Token(Token = "0x601337E")]
        [Address(RVA = "0xDACED0", Offset = "0xDAB8D0", VA = "0x180DACED0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601337E nativeRVA=0xDACED0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Successful__BackingField;
        }
        [Token(Token = "0x601337F")]
        [Address(RVA = "0xE2FEF0", Offset = "0xE2E8F0", VA = "0x180E2FEF0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0601337F nativeRVA=0xE2FEF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Successful__BackingField = value;
        }
    }

    [Token(Token = "0x6013380")]
    [Address(RVA = "0x1222600", Offset = "0x1221000", VA = "0x181222600")]
    public void Invoke(int playerRaidId, string passcodeId, bool successful, int terminalNetId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013380 token=0x6013380 RVA=0x1222600");
    }

    [Token(Token = "0x6013381")]
    [Address(RVA = "0x1222670", Offset = "0x1221070", VA = "0x181222670", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013381 token=0x6013381 RVA=0x1222670");
    }

    [Token(Token = "0x6013382")]
    [Address(RVA = "0x1222730", Offset = "0x1221130", VA = "0x181222730", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013382 token=0x6013382 RVA=0x1222730");
    }

    [Token(Token = "0x6013383")]
    [Address(RVA = "0x1222860", Offset = "0x1221260", VA = "0x181222860", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013383 token=0x6013383 RVA=0x1222860");
    }

    [Token(Token = "0x6013384")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public PasscodeAttemptResultEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013384 token=0x6013384 RVA=0x6C2000");
    }
}
