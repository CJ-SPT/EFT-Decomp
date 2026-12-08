// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.Communications;

[Token(Token = "0x2002409")]
public sealed class ContainUnremovableItemNotification : Notification
{
    [Token(Token = "0x400CCB3")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private readonly string Description__BackingField;

    [Token(Token = "0x170020BE")]
    public override string Description
    {
        [Token(Token = "0x600E3D9")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E3D9 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Description__BackingField;
        }
    }

    [Token(Token = "0x170020BF")]
    public override ENotificationIconType Icon
    {
        [Token(Token = "0x600E3DA")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E3DA token=0x600E3DA RVA=0xB5B000"); }
    }

    [Token(Token = "0x600E3DB")]
    [Address(RVA = "0xCA0590", Offset = "0xC9EF90", VA = "0x180CA0590")]
    public static string GetLocalizedDescription()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E3DB token=0x600E3DB RVA=0xCA0590");
    }

    [Token(Token = "0x600E3DC")]
    [Address(RVA = "0xCA0660", Offset = "0xC9F060", VA = "0x180CA0660")]
    public ContainUnremovableItemNotification()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E3DC token=0x600E3DC RVA=0xCA0660");
    }
}
