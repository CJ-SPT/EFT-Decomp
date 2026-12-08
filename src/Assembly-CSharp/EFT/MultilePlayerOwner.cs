// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InputSystem;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2002182")]
public class MultilePlayerOwner : InputNode
{
    [Token(Token = "0x2002183")]
    protected enum EState
    {
        [Token(Token = "0x400C135")]
        None,

        [Token(Token = "0x400C136")]
        Started,

        [Token(Token = "0x400C137")]
        Stopped,
    }

    [Token(Token = "0x400C131")]
    [FieldOffset(Offset = "0x70")]
    private List<ExtendedPlayerOwner> _playerOwners;

    [Token(Token = "0x400C132")]
    [FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private IInputTree InputTree__BackingField;

    [Token(Token = "0x400C133")]
    [FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private EState State__BackingField;

    [Token(Token = "0x17001EDB")]
    public IInputTree InputTree
    {
        [Token(Token = "0x600D88F")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600D88F nativeRVA=0x722900.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.InputTree__BackingField;
        }
        [Token(Token = "0x600D890")]
        [Address(RVA = "0x722910", Offset = "0x721310", VA = "0x180722910")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D890 token=0x600D890 RVA=0x722910"); }
    }

    [Token(Token = "0x17001EDC")]
    protected EState State
    {
        [Token(Token = "0x600D891")]
        [Address(RVA = "0xBAC3F0", Offset = "0xBAADF0", VA = "0x180BAC3F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600D891 nativeRVA=0xBAC3F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.State__BackingField;
        }
        [Token(Token = "0x600D892")]
        [Address(RVA = "0xBAC400", Offset = "0xBAAE00", VA = "0x180BAC400")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600D892 nativeRVA=0xBAC400.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.State__BackingField = value;
        }
    }

    [Token(Token = "0x600D88E")]
    [Address(RVA = "0xBAC080", Offset = "0xBAAA80", VA = "0x180BAC080")]
    internal static MultilePlayerOwner Create(Player[] players, IInputTree inputTree)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D88E token=0x600D88E RVA=0xBAC080");
    }

    [Token(Token = "0x600D893")]
    [Address(RVA = "0xBAC410", Offset = "0xBAAE10", VA = "0x180BAC410", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D893 token=0x600D893 RVA=0xBAC410");
    }

    [Token(Token = "0x600D894")]
    [Address(RVA = "0xBAC600", Offset = "0xBAB000", VA = "0x180BAC600", Slot = "12")]
    protected override void TranslateAxes(ref float[] axes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D894 token=0x600D894 RVA=0xBAC600");
    }

    [Token(Token = "0x600D895")]
    [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "13")]
    protected override ECursorResult ShouldLockCursor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D895 token=0x600D895 RVA=0xB5B000");
    }

    [Token(Token = "0x600D896")]
    [Address(RVA = "0xBAC6E0", Offset = "0xBAB0E0", VA = "0x180BAC6E0")]
    internal void Run()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D896 token=0x600D896 RVA=0xBAC6E0");
    }

    [Token(Token = "0x600D897")]
    [Address(RVA = "0xBAC880", Offset = "0xBAB280", VA = "0x180BAC880", Slot = "14")]
    internal virtual void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D897 token=0x600D897 RVA=0xBAC880");
    }

    [Token(Token = "0x600D898")]
    [Address(RVA = "0xBAC8E0", Offset = "0xBAB2E0", VA = "0x180BAC8E0")]
    public MultilePlayerOwner()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D898 token=0x600D898 RVA=0xBAC8E0");
    }
}
