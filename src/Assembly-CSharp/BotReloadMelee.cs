// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using EFT.InventoryLogic;
using Il2CppDummyDll;

[Token(Token = "0x200037B")]
public class BotReloadMelee : BotReload
{
    [Token(Token = "0x60016E8")]
    [Address(RVA = "0xD961D0", Offset = "0xD94BD0", VA = "0x180D961D0")]
    public BotReloadMelee(BotOwner owner, Weapon weapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016E8 token=0x60016E8 RVA=0xD961D0");
    }

    [Token(Token = "0x60016E9")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "4")]
    public override bool FightShallReload()
    {
        // Reimplemented token=0x060016E9 nativeRVA=0x6C3680.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return false;
    }

    [Token(Token = "0x60016EA")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    public override void Reload()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016EA token=0x60016EA RVA=0x6C2000");
    }

    [Token(Token = "0x60016EB")]
    [Address(RVA = "0xD96240", Offset = "0xD94C40", VA = "0x180D96240", Slot = "5")]
    public override bool CanReload(bool withCheckByPeriod, out Magazine foundMag, out List<Ammo> ammoForInternalReload)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016EB token=0x60016EB RVA=0xD96240");
    }
}
