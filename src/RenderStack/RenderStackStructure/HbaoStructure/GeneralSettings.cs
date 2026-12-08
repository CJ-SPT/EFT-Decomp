// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.HbaoStructure;

[Serializable]
[Token(Token = "0x2000268")]
public struct GeneralSettings
{
    [Token(Token = "0x4001042")]
    [FieldOffset(Offset = "0x0")]
    [Tooltip("The deinterleaving factor.")]
    public Deinterleaving deinterleaving;

    [Token(Token = "0x4001043")]
    [FieldOffset(Offset = "0x4")]
    [Tooltip("The resolution at which the AO is calculated.")]
    public Resolution resolution;

    [Token(Token = "0x4001044")]
    [FieldOffset(Offset = "0x8")]
    [Tooltip("The type of noise to use.")]
    [Space(10f)]
    public NoiseType noiseType;

    [Token(Token = "0x4001045")]
    [FieldOffset(Offset = "0xC")]
    [Tooltip("The way the AO is displayed on screen.")]
    [Space(10f)]
    public DisplayMode displayMode;

    [Token(Token = "0x17000689")]
    public static GeneralSettings defaultSettings
    {
        [Token(Token = "0x6001079")]
        [Address(RVA = "0x4B56D90", Offset = "0x4B55790", VA = "0x184B56D90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001079 token=0x6001079 RVA=0x4B56D90"); }
    }
}
