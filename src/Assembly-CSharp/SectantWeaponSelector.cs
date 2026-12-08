// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000396")]
public class SectantWeaponSelector : BotWeaponSelector
{
    [Token(Token = "0x1700053E")]
    public override bool ShouldChnageFromMeleeOnHold
    {
        [Token(Token = "0x60017D6")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "4")]
        get
        {
            // Reimplemented token=0x060017D6 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x60017D7")]
    [Address(RVA = "0xC1F4E0", Offset = "0xC1DEE0", VA = "0x180C1F4E0")]
    public SectantWeaponSelector(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017D7 token=0x60017D7 RVA=0xC1F4E0");
    }
}
