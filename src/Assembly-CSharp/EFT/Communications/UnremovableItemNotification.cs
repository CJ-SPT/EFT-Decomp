// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.Communications;

[Token(Token = "0x2002408")]
public sealed class UnremovableItemNotification : Notification
{
    [Token(Token = "0x400CCB2")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private readonly string Description__BackingField;

    [Token(Token = "0x170020BC")]
    public override string Description
    {
        [Token(Token = "0x600E3D5")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E3D5 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Description__BackingField;
        }
    }

    [Token(Token = "0x170020BD")]
    public override ENotificationIconType Icon
    {
        [Token(Token = "0x600E3D6")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E3D6 token=0x600E3D6 RVA=0xB5B000"); }
    }

    [Token(Token = "0x600E3D7")]
    [Address(RVA = "0xCA03D0", Offset = "0xC9EDD0", VA = "0x180CA03D0")]
    public static string GetLocalizedDescription()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E3D7 token=0x600E3D7 RVA=0xCA03D0");
    }

    [Token(Token = "0x600E3D8")]
    [Address(RVA = "0xCA04A0", Offset = "0xC9EEA0", VA = "0x180CA04A0")]
    public UnremovableItemNotification()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E3D8 token=0x600E3D8 RVA=0xCA04A0");
    }
}
