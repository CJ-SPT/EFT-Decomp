// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x200184F")]
public sealed class LocalGameThirdPersonCustomizationFilter : BaseCustomizationFilter
{
    [Token(Token = "0x400913C")]
    [FieldOffset(Offset = "0x0")]
    public static readonly LocalGameThirdPersonCustomizationFilter Default;

    [Token(Token = "0x400913D")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly HashSet<EBodyModelPart> AllowedParts__BackingField;

    [Token(Token = "0x170017C8")]
    protected override HashSet<EBodyModelPart> AllowedParts
    {
        [Token(Token = "0x6009B30")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "5")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009B30 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AllowedParts__BackingField;
        }
    }

    [Token(Token = "0x6009B31")]
    [Address(RVA = "0x2547640", Offset = "0x2546040", VA = "0x182547640")]
    public LocalGameThirdPersonCustomizationFilter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B31 token=0x6009B31 RVA=0x2547640");
    }

    [Token(Token = "0x6009B32")]
    [Address(RVA = "0x2547790", Offset = "0x2546190", VA = "0x182547790")]
    static LocalGameThirdPersonCustomizationFilter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B32 token=0x6009B32 RVA=0x2547790");
    }
}
