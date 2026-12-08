// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000165")]
public class AimingToSuppressionPoint : Aiming
{
    [Token(Token = "0x1700026F")]
    protected override bool _checkIsReady
    {
        [Token(Token = "0x6000909")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "8")]
        get
        {
            // Reimplemented token=0x06000909 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x600090A")]
    [Address(RVA = "0x1B6E7B0", Offset = "0x1B6D1B0", VA = "0x181B6E7B0")]
    public AimingToSuppressionPoint(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600090A token=0x600090A RVA=0x1B6E7B0");
    }

    [Token(Token = "0x600090B")]
    [Address(RVA = "0x1CD3990", Offset = "0x1CD2390", VA = "0x181CD3990", Slot = "10")]
    protected override BotAimTarget? GetTarget()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600090B token=0x600090B RVA=0x1CD3990");
    }
}
