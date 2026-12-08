// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace RenderStackStructure.ThermalVisionStructure;

[Serializable]
[Token(Token = "0x200013F")]
public class ValuesCoefs
{
    [Token(Token = "0x40009D0")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly float MainTexColorCoef__BackingField;

    [Token(Token = "0x40009D1")]
    [FieldOffset(Offset = "0x14")]
    [CompilerGenerated]
    private readonly float MinimumTemperatureValue__BackingField;

    [Token(Token = "0x40009D2")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private readonly float RampShift__BackingField;

    [Token(Token = "0x170003BB")]
    public float MainTexColorCoef
    {
        [Token(Token = "0x60008B5")]
        [Address(RVA = "0x7262B0", Offset = "0x724CB0", VA = "0x1807262B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060008B5 nativeRVA=0x7262B0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.MainTexColorCoef__BackingField;
        }
    }

    [Token(Token = "0x170003BC")]
    public float MinimumTemperatureValue
    {
        [Token(Token = "0x60008B6")]
        [Address(RVA = "0xA52A40", Offset = "0xA51440", VA = "0x180A52A40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060008B6 nativeRVA=0xA52A40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.MinimumTemperatureValue__BackingField;
        }
    }

    [Token(Token = "0x170003BD")]
    public float RampShift
    {
        [Token(Token = "0x60008B7")]
        [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060008B7 nativeRVA=0x8B9A90.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.RampShift__BackingField;
        }
    }

    [Token(Token = "0x60008B8")]
    [Address(RVA = "0xCD4070", Offset = "0xCD2A70", VA = "0x180CD4070")]
    public ValuesCoefs(float mainTexColorCoef, float minimumTemperatureValue, float rampShift)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008B8 token=0x60008B8 RVA=0xCD4070");
    }
}
