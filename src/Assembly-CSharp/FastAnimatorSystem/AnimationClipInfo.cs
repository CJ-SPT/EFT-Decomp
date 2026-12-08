// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace FastAnimatorSystem;

[Token(Token = "0x20013E6")]
public sealed class AnimationClipInfo : AbstractMotion
{
    [Token(Token = "0x4007927")]
    [FieldOffset(Offset = "0x20")]
    public readonly bool IsLooping;

    [Token(Token = "0x4007928")]
    [FieldOffset(Offset = "0x24")]
    public readonly int ClipInstanceId;

    [Token(Token = "0x170012F4")]
    public override bool IsLooped
    {
        [Token(Token = "0x60080FD")]
        [Address(RVA = "0x6C3750", Offset = "0x6C2150", VA = "0x1806C3750", Slot = "4")]
        get
        {
            // Reimplemented token=0x060080FD nativeRVA=0x6C3750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsLooping;
        }
    }

    [Token(Token = "0x60080FA")]
    [Address(RVA = "0x2331440", Offset = "0x232FE40", VA = "0x182331440")]
    private AnimationClipInfo(float duration, string name, bool isLooping, int clipInstanceId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080FA token=0x60080FA RVA=0x2331440");
    }

    [Token(Token = "0x60080FB")]
    [Address(RVA = "0x23314B0", Offset = "0x232FEB0", VA = "0x1823314B0")]
    public static AnimationClipInfo Create(AnimationClip animClip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080FB token=0x60080FB RVA=0x23314B0");
    }

    [Token(Token = "0x60080FC")]
    [Address(RVA = "0x2331610", Offset = "0x2330010", VA = "0x182331610")]
    public static AnimationClipInfo Create(float duration, string name, bool isLooping, int instanceId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080FC token=0x60080FC RVA=0x2331610");
    }

    [Token(Token = "0x60080FE")]
    [Address(RVA = "0x23316E0", Offset = "0x23300E0", VA = "0x1823316E0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080FE token=0x60080FE RVA=0x23316E0");
    }
}
