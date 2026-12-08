// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

[Token(Token = "0x2000419")]
public class BossKojaniyLayer : FightKojaniyAbstractLayer
{
    [Token(Token = "0x6001D15")]
    [Address(RVA = "0xF206C0", Offset = "0xF1F0C0", VA = "0x180F206C0")]
    public BossKojaniyLayer([NotNull] BotOwner owner, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D15 token=0x6001D15 RVA=0xF206C0");
    }

    [Token(Token = "0x6001D16")]
    [Address(RVA = "0x13F0730", Offset = "0x13EF130", VA = "0x1813F0730", Slot = "10")]
    protected override void OnActivate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D16 token=0x6001D16 RVA=0x13F0730");
    }

    [Token(Token = "0x6001D17")]
    [Address(RVA = "0x13F08A0", Offset = "0x13EF2A0", VA = "0x1813F08A0")]
    private void OnBecomeBoss(BotOwner obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D17 token=0x6001D17 RVA=0x13F08A0");
    }

    [Token(Token = "0x6001D18")]
    [Address(RVA = "0xF29F60", Offset = "0xF28960", VA = "0x180F29F60", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D18 token=0x6001D18 RVA=0xF29F60");
    }

    [Token(Token = "0x6001D19")]
    [Address(RVA = "0x13F0910", Offset = "0x13EF310", VA = "0x1813F0910", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D19 token=0x6001D19 RVA=0x13F0910");
    }

    [Token(Token = "0x6001D1A")]
    [Address(RVA = "0x13F0950", Offset = "0x13EF350", VA = "0x1813F0950", Slot = "119")]
    protected override bool IsEverybodyRun()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D1A token=0x6001D1A RVA=0x13F0950");
    }

    [Token(Token = "0x6001D1B")]
    [Address(RVA = "0x13F0C20", Offset = "0x13EF620", VA = "0x1813F0C20", Slot = "118")]
    protected override Vector3 GetTargetToLook()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D1B token=0x6001D1B RVA=0x13F0C20");
    }

    [Token(Token = "0x6001D1C")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680")]
    protected bool IsBossDead()
    {
        // Reimplemented token=0x06001D1C nativeRVA=0x6C3680.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return false;
    }

    [Token(Token = "0x6001D1D")]
    [Address(RVA = "0x13F0CA0", Offset = "0x13EF6A0", VA = "0x1813F0CA0", Slot = "117")]
    protected override bool ShallAttack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D1D token=0x6001D1D RVA=0x13F0CA0");
    }

    [Token(Token = "0x6001D1E")]
    [Address(RVA = "0x13F0D00", Offset = "0x13EF700", VA = "0x1813F0D00", Slot = "14")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D1E token=0x6001D1E RVA=0x13F0D00");
    }
}
