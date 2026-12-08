// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x200184E")]
public sealed class ThirdPersonCustomizationFilter : BaseCustomizationFilter
{
    [Token(Token = "0x400913A")]
    [FieldOffset(Offset = "0x0")]
    public static readonly ThirdPersonCustomizationFilter Default;

    [Token(Token = "0x400913B")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly HashSet<EBodyModelPart> AllowedParts__BackingField;

    [Token(Token = "0x170017C7")]
    protected override HashSet<EBodyModelPart> AllowedParts
    {
        [Token(Token = "0x6009B2D")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "5")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009B2D nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AllowedParts__BackingField;
        }
    }

    [Token(Token = "0x6009B2E")]
    [Address(RVA = "0x25472C0", Offset = "0x2545CC0", VA = "0x1825472C0")]
    public ThirdPersonCustomizationFilter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B2E token=0x6009B2E RVA=0x25472C0");
    }

    [Token(Token = "0x6009B2F")]
    [Address(RVA = "0x2547430", Offset = "0x2545E30", VA = "0x182547430")]
    static ThirdPersonCustomizationFilter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B2F token=0x6009B2F RVA=0x2547430");
    }
}
