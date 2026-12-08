// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.HbaoStructure;

[Serializable]
[Token(Token = "0x2000262")]
public struct AOSettings
{
    [Token(Token = "0x4001023")]
    [FieldOffset(Offset = "0x0")]
    [Tooltip(
        "For low-tessellated geometry, occlusion variations tend to appear at creases and ridges, which betray the underlying tessellation. To remove these artifacts, we use an angle bias parameter which restricts the hemisphere."
    )]
    [Range(0f, 0.5f)]
    public float bias;

    [Token(Token = "0x4001024")]
    [FieldOffset(Offset = "0x4")]
    [Tooltip("This value allows to scale up the ambient occlusion values.")]
    [Range(0f, 10f)]
    public float intensity;

    [Token(Token = "0x4001025")]
    [FieldOffset(Offset = "0x8")]
    [Tooltip("Enable/disable MultiBounce approximation.")]
    public bool useMultiBounce;

    [Token(Token = "0x4001026")]
    [FieldOffset(Offset = "0xC")]
    [Tooltip("MultiBounce approximation influence.")]
    [Range(0f, 1f)]
    public float multiBounceInfluence;

    [Token(Token = "0x4001027")]
    [FieldOffset(Offset = "0x10")]
    [Tooltip("The amount of AO offscreen samples are contributing.")]
    [Range(0f, 1f)]
    public float offscreenSamplesContribution;

    [Token(Token = "0x4001028")]
    [FieldOffset(Offset = "0x14")]
    [Tooltip("The max distance to display AO.")]
    [Space(10f)]
    public float maxDistance;

    [Token(Token = "0x4001029")]
    [FieldOffset(Offset = "0x18")]
    [Tooltip("The distance before max distance at which AO start to decrease.")]
    public float distanceFalloff;

    [Token(Token = "0x400102A")]
    [FieldOffset(Offset = "0x1C")]
    [Tooltip("The type of per pixel normals to use.")]
    [Space(10f)]
    public PerPixelNormals perPixelNormals;

    [Token(Token = "0x400102B")]
    [FieldOffset(Offset = "0x20")]
    [Tooltip("This setting allow you to set the base color if the AO, the alpha channel value is unused.")]
    [Space(10f)]
    public Color baseColor;

    [Token(Token = "0x17000686")]
    public static AOSettings defaultSettings
    {
        [Token(Token = "0x6001076")]
        [Address(RVA = "0x4B56D10", Offset = "0x4B55710", VA = "0x184B56D10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001076 token=0x6001076 RVA=0x4B56D10"); }
    }
}
