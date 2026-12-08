// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000163")]
public class AimingToSmoke : Aiming
{
    [Token(Token = "0x1700026E")]
    protected override bool _checkIsReady
    {
        [Token(Token = "0x6000904")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "8")]
        get
        {
            // Reimplemented token=0x06000904 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x6000905")]
    [Address(RVA = "0x1B6E7B0", Offset = "0x1B6D1B0", VA = "0x181B6E7B0")]
    public AimingToSmoke(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000905 token=0x6000905 RVA=0x1B6E7B0");
    }

    [Token(Token = "0x6000906")]
    [Address(RVA = "0x1CD37A0", Offset = "0x1CD21A0", VA = "0x181CD37A0", Slot = "10")]
    protected override BotAimTarget? GetTarget()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000906 token=0x6000906 RVA=0x1CD37A0");
    }
}
