// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002FAB")]
public class SpecialWeapon : Weapon
{
    [Token(Token = "0x17002EBC")]
    public override bool CanBePickedUp
    {
        [Token(Token = "0x6012345")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "17")]
        get
        {
            // Reimplemented token=0x06012345 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x6012346")]
    [Address(RVA = "0x11032A0", Offset = "0x1101CA0", VA = "0x1811032A0")]
    public SpecialWeapon(string id, SpecialWeaponTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012346 token=0x6012346 RVA=0x11032A0");
    }
}
