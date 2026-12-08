// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace RenderStackStructure.ThermalVisionStructure;

[Token(Token = "0x2000135")]
public sealed class UnsharpParameters
{
    [Token(Token = "0x40009AE")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly float RadiusBlur__BackingField;

    [Token(Token = "0x40009AF")]
    [FieldOffset(Offset = "0x14")]
    [CompilerGenerated]
    private readonly float Bias__BackingField;

    [Token(Token = "0x170003A3")]
    public float RadiusBlur
    {
        [Token(Token = "0x6000894")]
        [Address(RVA = "0x7262B0", Offset = "0x724CB0", VA = "0x1807262B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000894 nativeRVA=0x7262B0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.RadiusBlur__BackingField;
        }
    }

    [Token(Token = "0x170003A4")]
    public float Bias
    {
        [Token(Token = "0x6000895")]
        [Address(RVA = "0xA52A40", Offset = "0xA51440", VA = "0x180A52A40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000895 nativeRVA=0xA52A40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Bias__BackingField;
        }
    }

    [Token(Token = "0x6000896")]
    [Address(RVA = "0xE44850", Offset = "0xE43250", VA = "0x180E44850")]
    public UnsharpParameters(float radiusBlur, float bias)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000896 token=0x6000896 RVA=0xE44850");
    }
}
