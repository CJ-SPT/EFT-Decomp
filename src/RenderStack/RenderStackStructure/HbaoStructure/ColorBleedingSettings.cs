// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.HbaoStructure;

[Serializable]
[Token(Token = "0x2000265")]
public struct ColorBleedingSettings
{
    [Token(Token = "0x4001033")]
    [FieldOffset(Offset = "0x0")]
    [Tooltip("This value allows to control the saturation of the color bleeding.")]
    [Space(10f)]
    [Range(0f, 4f)]
    public float saturation;

    [Token(Token = "0x4001034")]
    [FieldOffset(Offset = "0x4")]
    [Tooltip("This value allows to scale the contribution of the color bleeding samples.")]
    [Range(0f, 32f)]
    public float albedoMultiplier;

    [Token(Token = "0x4001035")]
    [FieldOffset(Offset = "0x8")]
    [Tooltip("Use masking on emissive pixels")]
    [Range(0f, 1f)]
    public float brightnessMask;

    [Token(Token = "0x4001036")]
    [FieldOffset(Offset = "0xC")]
    [Tooltip("Brightness level where masking starts/ends")]
    [MinMaxSlider(0f, 8f)]
    public Vector2 brightnessMaskRange;

    [Token(Token = "0x17000688")]
    public static ColorBleedingSettings defaultSettings
    {
        [Token(Token = "0x6001078")]
        [Address(RVA = "0x4B56D60", Offset = "0x4B55760", VA = "0x184B56D60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001078 token=0x6001078 RVA=0x4B56D60"); }
    }
}
