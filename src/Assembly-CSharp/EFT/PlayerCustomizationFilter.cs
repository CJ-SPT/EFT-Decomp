// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x200184D")]
public sealed class PlayerCustomizationFilter : BaseCustomizationFilter
{
    [Token(Token = "0x4009138")]
    [FieldOffset(Offset = "0x0")]
    public static readonly PlayerCustomizationFilter Default;

    [Token(Token = "0x4009139")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly HashSet<EBodyModelPart> AllowedParts__BackingField;

    [Token(Token = "0x170017C6")]
    protected override HashSet<EBodyModelPart> AllowedParts
    {
        [Token(Token = "0x6009B2A")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "5")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009B2A nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AllowedParts__BackingField;
        }
    }

    [Token(Token = "0x6009B2B")]
    [Address(RVA = "0x25470A0", Offset = "0x2545AA0", VA = "0x1825470A0")]
    public PlayerCustomizationFilter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B2B token=0x6009B2B RVA=0x25470A0");
    }

    [Token(Token = "0x6009B2C")]
    [Address(RVA = "0x2547210", Offset = "0x2545C10", VA = "0x182547210")]
    static PlayerCustomizationFilter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B2C token=0x6009B2C RVA=0x2547210");
    }
}
