// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.Communications;

[Token(Token = "0x20023FB")]
public sealed class MalfunctionRepairRequiredNotification : Notification
{
    [Token(Token = "0x400CCAB")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private readonly string Description__BackingField;

    [Token(Token = "0x170020A1")]
    public override string Description
    {
        [Token(Token = "0x600E3A8")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E3A8 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Description__BackingField;
        }
    }

    [Token(Token = "0x170020A2")]
    public override ENotificationIconType Icon
    {
        [Token(Token = "0x600E3A9")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E3A9 token=0x600E3A9 RVA=0xB5B000"); }
    }

    [Token(Token = "0x600E3AA")]
    [Address(RVA = "0xC9F650", Offset = "0xC9E050", VA = "0x180C9F650")]
    public static string GetLocalizedDescription(Weapon.EMalfunctionState state, bool withKey = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E3AA token=0x600E3AA RVA=0xC9F650");
    }

    [Token(Token = "0x600E3AB")]
    [Address(RVA = "0xC9F7D0", Offset = "0xC9E1D0", VA = "0x180C9F7D0")]
    public MalfunctionRepairRequiredNotification(Weapon.EMalfunctionState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E3AB token=0x600E3AB RVA=0xC9F7D0");
    }
}
