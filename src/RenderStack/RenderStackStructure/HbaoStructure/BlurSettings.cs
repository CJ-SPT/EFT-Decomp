// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.HbaoStructure;

[Serializable]
[Token(Token = "0x2000264")]
public struct BlurSettings
{
    [Token(Token = "0x4001032")]
    [FieldOffset(Offset = "0x0")]
    [Tooltip(
        "This parameter controls the depth-dependent weight of the bilateral filter, to avoid bleeding across edges. A zero sharpness is a pure Gaussian blur. Increasing the blur sharpness removes bleeding by using lower weights for samples with large depth delta from the current pixel."
    )]
    [Space(10f)]
    [Range(0f, 16f)]
    public float sharpness;

    [Token(Token = "0x17000687")]
    public static BlurSettings defaultSettings
    {
        [Token(Token = "0x6001077")]
        [Address(RVA = "0x4B56D50", Offset = "0x4B55750", VA = "0x184B56D50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001077 token=0x6001077 RVA=0x4B56D50"); }
    }
}
