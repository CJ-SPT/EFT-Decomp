// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000160")]
public class AimingToFlash : Aiming
{
    [Token(Token = "0x1700026D")]
    protected override bool _checkIsReady
    {
        [Token(Token = "0x60008FC")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "8")]
        get
        {
            // Reimplemented token=0x060008FC nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x60008FD")]
    [Address(RVA = "0x1B6E7B0", Offset = "0x1B6D1B0", VA = "0x181B6E7B0")]
    public AimingToFlash(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008FD token=0x60008FD RVA=0x1B6E7B0");
    }

    [Token(Token = "0x60008FE")]
    [Address(RVA = "0x1CD35F0", Offset = "0x1CD1FF0", VA = "0x181CD35F0", Slot = "10")]
    protected override BotAimTarget? GetTarget()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008FE token=0x60008FE RVA=0x1CD35F0");
    }
}
