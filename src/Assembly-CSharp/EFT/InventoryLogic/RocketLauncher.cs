// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002F3C")]
public class RocketLauncher : Weapon
{
    [Token(Token = "0x17002DF2")]
    public override bool CanLoadAmmo
    {
        [Token(Token = "0x6012163")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "49")]
        get
        {
            // Reimplemented token=0x06012163 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x6012164")]
    [Address(RVA = "0x10EF0B0", Offset = "0x10EDAB0", VA = "0x1810EF0B0")]
    public RocketLauncher(string id, RocketLauncherTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012164 token=0x6012164 RVA=0x10EF0B0");
    }
}
