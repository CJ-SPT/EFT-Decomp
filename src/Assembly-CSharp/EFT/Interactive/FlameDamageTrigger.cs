// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x2003548")]
public class FlameDamageTrigger : DamageTrigger
{
    [Token(Token = "0x40110C6")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private readonly string Description__BackingField;

    [Token(Token = "0x17003552")]
    public override string Description
    {
        [Token(Token = "0x60146CC")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750", Slot = "10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060146CC nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Description__BackingField;
        }
    }

    [Token(Token = "0x17003553")]
    protected override bool IsStatic
    {
        [Token(Token = "0x60146CD")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "11")]
        get
        {
            // Reimplemented token=0x060146CD nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x60146CE")]
    [Address(RVA = "0x137DB90", Offset = "0x137C590", VA = "0x18137DB90", Slot = "12")]
    protected override void ProceedDamage(IObserverToPlayerBridge player, BodyPartCollider bodyPart)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146CE token=0x60146CE RVA=0x137DB90");
    }

    [Token(Token = "0x60146CF")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "13")]
    protected override void AddPenalty(IObserverToPlayerBridge player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146CF token=0x60146CF RVA=0x6C2000");
    }

    [Token(Token = "0x60146D0")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "14")]
    protected override void RemovePenalty(IObserverToPlayerBridge player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146D0 token=0x60146D0 RVA=0x6C2000");
    }

    [Token(Token = "0x60146D1")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "15")]
    protected override void PlaySound(Collider playerCollider, bool useOcclusion = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146D1 token=0x60146D1 RVA=0x6C2000");
    }

    [Token(Token = "0x60146D2")]
    [Address(RVA = "0x137DBB0", Offset = "0x137C5B0", VA = "0x18137DBB0")]
    public FlameDamageTrigger()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146D2 token=0x60146D2 RVA=0x137DBB0");
    }
}
