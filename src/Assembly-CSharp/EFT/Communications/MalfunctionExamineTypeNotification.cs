// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.Communications;

[Token(Token = "0x20023FC")]
public sealed class MalfunctionExamineTypeNotification : Notification
{
    [Token(Token = "0x400CCAC")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private readonly string Description__BackingField;

    [Token(Token = "0x170020A3")]
    public override string Description
    {
        [Token(Token = "0x600E3AC")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E3AC nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Description__BackingField;
        }
    }

    [Token(Token = "0x170020A4")]
    public override ENotificationIconType Icon
    {
        [Token(Token = "0x600E3AD")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E3AD token=0x600E3AD RVA=0xB5B000"); }
    }

    [Token(Token = "0x600E3AE")]
    [Address(RVA = "0xC9F860", Offset = "0xC9E260", VA = "0x180C9F860")]
    public static string GetLocalizedDescription(bool withKey = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E3AE token=0x600E3AE RVA=0xC9F860");
    }

    [Token(Token = "0x600E3AF")]
    [Address(RVA = "0xC9F9B0", Offset = "0xC9E3B0", VA = "0x180C9F9B0")]
    public MalfunctionExamineTypeNotification()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E3AF token=0x600E3AF RVA=0xC9F9B0");
    }
}
