// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20003DE")]
public sealed class CivilianAvoidDangerLayer : AvoidDangerLayer
{
    [Token(Token = "0x6001AC0")]
    [Address(RVA = "0xF206C0", Offset = "0xF1F0C0", VA = "0x180F206C0")]
    public CivilianAvoidDangerLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AC0 token=0x6001AC0 RVA=0xF206C0");
    }

    [Token(Token = "0x6001AC1")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "117")]
    protected override bool CanFightUnderArtillery()
    {
        // Reimplemented token=0x06001AC1 nativeRVA=0x6C3680.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return false;
    }
}
