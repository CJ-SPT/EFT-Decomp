// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace RenderStackStructure.ThermalVisionStructure;

[Token(Token = "0x2000136")]
public sealed class PixelationParameters
{
    [Token(Token = "0x40009B0")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly float Alpha__BackingField;

    [Token(Token = "0x170003A5")]
    public float Alpha
    {
        [Token(Token = "0x6000897")]
        [Address(RVA = "0x7262B0", Offset = "0x724CB0", VA = "0x1807262B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000897 nativeRVA=0x7262B0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Alpha__BackingField;
        }
    }

    [Token(Token = "0x6000898")]
    [Address(RVA = "0x7262C0", Offset = "0x724CC0", VA = "0x1807262C0")]
    public PixelationParameters(float alpha)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000898 token=0x6000898 RVA=0x7262C0");
    }
}
