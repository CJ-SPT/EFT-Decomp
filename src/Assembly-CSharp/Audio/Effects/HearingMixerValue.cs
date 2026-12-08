// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.Effects;

[Serializable]
[Token(Token = "0x2001128")]
public sealed class HearingMixerValue
{
    [Token(Token = "0x4006928")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    private EHearingMixerParameter _parameter;

    [Token(Token = "0x4006929")]
    [FieldOffset(Offset = "0x14")]
    [SerializeField]
    private float _value;

    [Token(Token = "0x17001115")]
    public EHearingMixerParameter Parameter
    {
        [Token(Token = "0x60070FA")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
        get
        {
            // Reimplemented token=0x060070FA nativeRVA=0x804E20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._parameter;
        }
    }

    [Token(Token = "0x17001116")]
    public float Value
    {
        [Token(Token = "0x60070FB")]
        [Address(RVA = "0xA52A40", Offset = "0xA51440", VA = "0x180A52A40")]
        get
        {
            // Reimplemented token=0x060070FB nativeRVA=0xA52A40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._value;
        }
    }

    [Token(Token = "0x60070FC")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public HearingMixerValue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070FC token=0x60070FC RVA=0x6C2000");
    }
}
