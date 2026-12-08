// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002DA4")]
public class RecorderHandler
{
    [Token(Token = "0x400F548")]
    [FieldOffset(Offset = "0x10")]
    public ERecorderHandsAction CurrentAction;

    [Token(Token = "0x400F549")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Item Tape__BackingField;

    [Token(Token = "0x400F54A")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Item PreviousTape__BackingField;

    [Token(Token = "0x400F54B")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private readonly Action InsertHandler__BackingField;

    [Token(Token = "0x400F54C")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private readonly Action EjectHandler__BackingField;

    [Token(Token = "0x400F54D")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private readonly Action PressButtonHandler__BackingField;

    [Token(Token = "0x400F54E")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private readonly Action BreakHandler__BackingField;

    [Token(Token = "0x17002BA7")]
    public Item Tape
    {
        [Token(Token = "0x60119CB")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060119CB nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Tape__BackingField;
        }
        [Token(Token = "0x60119CC")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060119CC token=0x60119CC RVA=0x759C30"); }
    }

    [Token(Token = "0x17002BA8")]
    public Item PreviousTape
    {
        [Token(Token = "0x60119CD")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060119CD nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PreviousTape__BackingField;
        }
        [Token(Token = "0x60119CE")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060119CE token=0x60119CE RVA=0x710A20"); }
    }

    [Token(Token = "0x17002BA9")]
    public bool IsPushButton
    {
        [Token(Token = "0x60119CF")]
        [Address(RVA = "0x10732A0", Offset = "0x1071CA0", VA = "0x1810732A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060119CF token=0x60119CF RVA=0x10732A0"); }
    }

    [Token(Token = "0x17002BAA")]
    public bool InsertTape
    {
        [Token(Token = "0x60119D0")]
        [Address(RVA = "0x10732C0", Offset = "0x1071CC0", VA = "0x1810732C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060119D0 token=0x60119D0 RVA=0x10732C0"); }
    }

    [Token(Token = "0x17002BAB")]
    public bool EjectTape
    {
        [Token(Token = "0x60119D1")]
        [Address(RVA = "0x10732D0", Offset = "0x1071CD0", VA = "0x1810732D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060119D1 token=0x60119D1 RVA=0x10732D0"); }
    }

    [Token(Token = "0x17002BAC")]
    public Action InsertHandler
    {
        [Token(Token = "0x60119D2")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060119D2 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.InsertHandler__BackingField;
        }
    }

    [Token(Token = "0x17002BAD")]
    public Action EjectHandler
    {
        [Token(Token = "0x60119D3")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060119D3 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EjectHandler__BackingField;
        }
    }

    [Token(Token = "0x17002BAE")]
    public Action PressButtonHandler
    {
        [Token(Token = "0x60119D4")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060119D4 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PressButtonHandler__BackingField;
        }
    }

    [Token(Token = "0x17002BAF")]
    public Action BreakHandler
    {
        [Token(Token = "0x60119D5")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060119D5 nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BreakHandler__BackingField;
        }
    }

    [Token(Token = "0x60119D6")]
    [Address(RVA = "0x10732E0", Offset = "0x1071CE0", VA = "0x1810732E0")]
    public static RecorderHandler CreateEmptyHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060119D6 token=0x60119D6 RVA=0x10732E0");
    }

    [Token(Token = "0x60119D7")]
    [Address(RVA = "0x1073390", Offset = "0x1071D90", VA = "0x181073390")]
    public RecorderHandler(
        Action playHandler,
        Item tape,
        [CanBeNull] Item prevTape,
        bool insertTape,
        bool ejectTape,
        Action insertHandler,
        Action ejectHandler,
        Action breakHandler
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060119D7 token=0x60119D7 RVA=0x1073390");
    }

    [Token(Token = "0x60119D8")]
    [Address(RVA = "0x10735E0", Offset = "0x1071FE0", VA = "0x1810735E0")]
    public RecorderHandler(Action stopHandler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060119D8 token=0x60119D8 RVA=0x10735E0");
    }
}
