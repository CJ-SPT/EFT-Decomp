// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace RenderStackStructure.ThermalVisionStructure;

[Token(Token = "0x2000138")]
public sealed class MotionBlurParameters
{
    [Token(Token = "0x40009B3")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly float BlurAmount__BackingField;

    [Token(Token = "0x170003A8")]
    public float BlurAmount
    {
        [Token(Token = "0x600089C")]
        [Address(RVA = "0x7262B0", Offset = "0x724CB0", VA = "0x1807262B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600089C nativeRVA=0x7262B0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.BlurAmount__BackingField;
        }
    }

    [Token(Token = "0x600089D")]
    [Address(RVA = "0x7262C0", Offset = "0x724CC0", VA = "0x1807262C0")]
    public MotionBlurParameters(float blurAmount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600089D token=0x600089D RVA=0x7262C0");
    }
}
