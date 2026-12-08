// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000181")]
public class BossBoarAttackMoving : AttackMovingWithSuppress
{
    [Token(Token = "0x4000867")]
    [FieldOffset(Offset = "0x70")]
    private float _period;

    [Token(Token = "0x4000868")]
    [FieldOffset(Offset = "0x74")]
    private bool _doShoot;

    [Token(Token = "0x6000969")]
    [Address(RVA = "0x1CDCBF0", Offset = "0x1CDB5F0", VA = "0x181CDCBF0")]
    public BossBoarAttackMoving(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000969 token=0x6000969 RVA=0x1CDCBF0");
    }

    [Token(Token = "0x600096A")]
    [Address(RVA = "0x1CDCE30", Offset = "0x1CDB830", VA = "0x181CDCE30", Slot = "10")]
    protected override void AimingAndShoot(CoreActionResultParams data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600096A token=0x600096A RVA=0x1CDCE30");
    }

    [Token(Token = "0x600096B")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "8")]
    protected override bool UseSenseEnemyPositionOnCoverSearch()
    {
        // Reimplemented token=0x0600096B nativeRVA=0x6C3680.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return false;
    }
}
