// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.Communications;

[Token(Token = "0x2002413")]
public sealed class SingletonWarningNotification : SingletonNotification
{
    [Token(Token = "0x400CCC8")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private readonly string Description__BackingField;

    [Token(Token = "0x170020C9")]
    public override ENotificationIconType Icon
    {
        [Token(Token = "0x600E3F9")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E3F9 token=0x600E3F9 RVA=0xB5B000"); }
    }

    [Token(Token = "0x170020CA")]
    public override string Description
    {
        [Token(Token = "0x600E3FA")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E3FA nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Description__BackingField;
        }
    }

    [Token(Token = "0x600E3FB")]
    [Address(RVA = "0xCA1E60", Offset = "0xCA0860", VA = "0x180CA1E60")]
    public SingletonWarningNotification(string description, ENotificationDurationType duration = ENotificationDurationType.Default)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E3FB token=0x600E3FB RVA=0xCA1E60");
    }
}
