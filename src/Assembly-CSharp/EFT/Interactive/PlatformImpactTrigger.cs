// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.MovingPlatforms;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x2003589")]
public sealed class PlatformImpactTrigger : DamageTrigger
{
    [Token(Token = "0x4011223")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private Locomotive Locomotive;

    [Token(Token = "0x4011224")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private AnimationCurve DamagePerSpeed;

    [Token(Token = "0x4011225")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private readonly string Description__BackingField;

    [Token(Token = "0x170035A5")]
    public override string Description
    {
        [Token(Token = "0x601487A")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830", Slot = "10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601487A nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Description__BackingField;
        }
    }

    [Token(Token = "0x170035A6")]
    protected override bool IsStatic
    {
        [Token(Token = "0x601487B")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "11")]
        get
        {
            // Reimplemented token=0x0601487B nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x601487C")]
    [Address(RVA = "0x1398D20", Offset = "0x1397720", VA = "0x181398D20", Slot = "12")]
    protected override void ProceedDamage(IObserverToPlayerBridge player, BodyPartCollider bodyPart)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601487C token=0x601487C RVA=0x1398D20");
    }

    [Token(Token = "0x601487D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "13")]
    protected override void AddPenalty(IObserverToPlayerBridge player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601487D token=0x601487D RVA=0x6C2000");
    }

    [Token(Token = "0x601487E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "14")]
    protected override void RemovePenalty(IObserverToPlayerBridge player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601487E token=0x601487E RVA=0x6C2000");
    }

    [Token(Token = "0x601487F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "15")]
    protected override void PlaySound(Collider playerCollider, bool useOcclusion = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601487F token=0x601487F RVA=0x6C2000");
    }

    [Token(Token = "0x6014880")]
    [Address(RVA = "0x1398E30", Offset = "0x1397830", VA = "0x181398E30")]
    public PlatformImpactTrigger()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014880 token=0x6014880 RVA=0x1398E30");
    }
}
