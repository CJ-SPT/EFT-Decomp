// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using BitPacking;
using Il2CppDummyDll;

namespace EFT.GlobalEvents;

[Token(Token = "0x20032BD")]
[Obfuscation(Exclude = true)]
public class ChangeSpectatingTeammateEventFromClient : SyncEventFromClient
{
    [Token(Token = "0x40105DA")]
    public const int NoSkipTargetRaidId = -1;

    [Token(Token = "0x40105DB")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private int PlayerRaidID__BackingField;

    [Token(Token = "0x40105DC")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private bool NextSpectatingIndex__BackingField;

    [Token(Token = "0x40105DD")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private int SkipTargetRaidID__BackingField;

    [Token(Token = "0x17003171")]
    public int PlayerRaidID
    {
        [Token(Token = "0x60133B0")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060133B0 nativeRVA=0x8093C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayerRaidID__BackingField;
        }
        [Token(Token = "0x60133B1")]
        [Address(RVA = "0x8093D0", Offset = "0x807DD0", VA = "0x1808093D0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060133B1 nativeRVA=0x8093D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PlayerRaidID__BackingField = value;
        }
    }

    [Token(Token = "0x17003172")]
    public bool NextSpectatingIndex
    {
        [Token(Token = "0x60133B2")]
        [Address(RVA = "0x6C3560", Offset = "0x6C1F60", VA = "0x1806C3560")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060133B2 nativeRVA=0x6C3560.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.NextSpectatingIndex__BackingField;
        }
        [Token(Token = "0x60133B3")]
        [Address(RVA = "0x6C3570", Offset = "0x6C1F70", VA = "0x1806C3570")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060133B3 nativeRVA=0x6C3570.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.NextSpectatingIndex__BackingField = value;
        }
    }

    [Token(Token = "0x17003173")]
    public int SkipTargetRaidID
    {
        [Token(Token = "0x60133B4")]
        [Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060133B4 nativeRVA=0x75EB90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SkipTargetRaidID__BackingField;
        }
        [Token(Token = "0x60133B5")]
        [Address(RVA = "0x75EBA0", Offset = "0x75D5A0", VA = "0x18075EBA0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060133B5 nativeRVA=0x75EBA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.SkipTargetRaidID__BackingField = value;
        }
    }

    [Token(Token = "0x60133B6")]
    [Address(RVA = "0x1223990", Offset = "0x1222390", VA = "0x181223990")]
    public void Invoke(int playerRaidId, bool nextSpectatingIndex, int skipTargetRaidId = -1)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133B6 token=0x60133B6 RVA=0x1223990");
    }

    [Token(Token = "0x60133B7")]
    [Address(RVA = "0x12239B0", Offset = "0x12223B0", VA = "0x1812239B0", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133B7 token=0x60133B7 RVA=0x12239B0");
    }

    [Token(Token = "0x60133B8")]
    [Address(RVA = "0x1223A50", Offset = "0x1222450", VA = "0x181223A50", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133B8 token=0x60133B8 RVA=0x1223A50");
    }

    [Token(Token = "0x60133B9")]
    [Address(RVA = "0x1223AF0", Offset = "0x12224F0", VA = "0x181223AF0", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133B9 token=0x60133B9 RVA=0x1223AF0");
    }

    [Token(Token = "0x60133BA")]
    [Address(RVA = "0x1223B10", Offset = "0x1222510", VA = "0x181223B10")]
    public ChangeSpectatingTeammateEventFromClient()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133BA token=0x60133BA RVA=0x1223B10");
    }
}
