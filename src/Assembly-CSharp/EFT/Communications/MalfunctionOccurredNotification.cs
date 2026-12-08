// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.Communications;

[Token(Token = "0x20023FD")]
public sealed class MalfunctionOccurredNotification : Notification
{
    [Token(Token = "0x400CCAD")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private readonly string Description__BackingField;

    [Token(Token = "0x170020A5")]
    public override string Description
    {
        [Token(Token = "0x600E3B0")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E3B0 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Description__BackingField;
        }
    }

    [Token(Token = "0x170020A6")]
    public override ENotificationIconType Icon
    {
        [Token(Token = "0x600E3B1")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E3B1 token=0x600E3B1 RVA=0xB5B000"); }
    }

    [Token(Token = "0x600E3B2")]
    [Address(RVA = "0xC9FA20", Offset = "0xC9E420", VA = "0x180C9FA20")]
    private static string GetLocalizedDescription(Weapon.EMalfunctionState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E3B2 token=0x600E3B2 RVA=0xC9FA20");
    }

    [Token(Token = "0x600E3B3")]
    [Address(RVA = "0xC9FB00", Offset = "0xC9E500", VA = "0x180C9FB00")]
    public MalfunctionOccurredNotification(Weapon.EMalfunctionState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E3B3 token=0x600E3B3 RVA=0xC9FB00");
    }
}
