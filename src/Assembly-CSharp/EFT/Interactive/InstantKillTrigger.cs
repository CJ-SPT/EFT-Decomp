// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x200354D")]
public class InstantKillTrigger : DamageTrigger
{
    [Token(Token = "0x40110D5")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private readonly string Description__BackingField;

    [Token(Token = "0x1700355D")]
    public override string Description
    {
        [Token(Token = "0x60146F7")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750", Slot = "10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060146F7 nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Description__BackingField;
        }
    }

    [Token(Token = "0x1700355E")]
    protected override bool IsStatic
    {
        [Token(Token = "0x60146F8")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "11")]
        get
        {
            // Reimplemented token=0x060146F8 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x60146F9")]
    [Address(RVA = "0x137F520", Offset = "0x137DF20", VA = "0x18137F520", Slot = "12")]
    protected override void ProceedDamage(IObserverToPlayerBridge player, BodyPartCollider bodyPart)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146F9 token=0x60146F9 RVA=0x137F520");
    }

    [Token(Token = "0x60146FA")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "13")]
    protected override void AddPenalty(IObserverToPlayerBridge player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146FA token=0x60146FA RVA=0x6C2000");
    }

    [Token(Token = "0x60146FB")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "14")]
    protected override void RemovePenalty(IObserverToPlayerBridge player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146FB token=0x60146FB RVA=0x6C2000");
    }

    [Token(Token = "0x60146FC")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "15")]
    protected override void PlaySound(Collider playerCollider, bool useOcclusion = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146FC token=0x60146FC RVA=0x6C2000");
    }

    [Token(Token = "0x60146FD")]
    [Address(RVA = "0x137F540", Offset = "0x137DF40", VA = "0x18137F540")]
    public InstantKillTrigger()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146FD token=0x60146FD RVA=0x137F540");
    }
}
