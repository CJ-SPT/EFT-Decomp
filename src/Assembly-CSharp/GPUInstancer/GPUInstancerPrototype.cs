// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace GPUInstancer;

[Serializable]
[Token(Token = "0x200131E")]
public abstract class GPUInstancerPrototype : ScriptableObject
{
    [Token(Token = "0x400748F")]
    [FieldOffset(Offset = "0x18")]
    public GameObject prefabObject;

    [Token(Token = "0x4007490")]
    [FieldOffset(Offset = "0x20")]
    public bool isShadowCasting;

    [Token(Token = "0x4007491")]
    [FieldOffset(Offset = "0x21")]
    public bool useCustomShadowDistance;

    [Token(Token = "0x4007492")]
    [FieldOffset(Offset = "0x24")]
    public float shadowDistance;

    [Token(Token = "0x4007493")]
    [FieldOffset(Offset = "0x28")]
    public float[] shadowLODMap;

    [Token(Token = "0x4007494")]
    [FieldOffset(Offset = "0x30")]
    public bool useOriginalShaderForShadow;

    [Token(Token = "0x4007495")]
    [FieldOffset(Offset = "0x31")]
    public bool cullShadows;

    [Token(Token = "0x4007496")]
    [FieldOffset(Offset = "0x34")]
    public float minDistance;

    [Token(Token = "0x4007497")]
    [FieldOffset(Offset = "0x38")]
    public float maxDistance;

    [Token(Token = "0x4007498")]
    [FieldOffset(Offset = "0x3C")]
    public float minDistanceOptic;

    [Token(Token = "0x4007499")]
    [FieldOffset(Offset = "0x40")]
    public float maxDistanceOptic;

    [Token(Token = "0x400749A")]
    [FieldOffset(Offset = "0x44")]
    public bool isFrustumCulling;

    [Token(Token = "0x400749B")]
    [FieldOffset(Offset = "0x45")]
    public bool isOcclusionCulling;

    [Token(Token = "0x400749C")]
    [FieldOffset(Offset = "0x48")]
    public float minCullingDistance;

    [Token(Token = "0x400749D")]
    [FieldOffset(Offset = "0x4C")]
    public float occlusionOffset;

    [Token(Token = "0x400749E")]
    [FieldOffset(Offset = "0x50")]
    public int occlusionAccuracy;

    [Token(Token = "0x400749F")]
    [FieldOffset(Offset = "0x54")]
    public Vector3 boundsOffset;

    [Token(Token = "0x40074A0")]
    [FieldOffset(Offset = "0x60")]
    public bool isLODCrossFade;

    [Token(Token = "0x40074A1")]
    [FieldOffset(Offset = "0x61")]
    public bool isLODCrossFadeAnimate;

    [Token(Token = "0x40074A2")]
    [FieldOffset(Offset = "0x64")]
    [Range(0.01f, 1f)]
    public float lodFadeTransitionWidth;

    [Token(Token = "0x40074A3")]
    [FieldOffset(Offset = "0x68")]
    public float lodBiasAdjustment;

    [Token(Token = "0x40074A4")]
    [FieldOffset(Offset = "0x70")]
    public GPUInstancerBillboard billboard;

    [Token(Token = "0x40074A5")]
    [FieldOffset(Offset = "0x78")]
    public bool isBillboardDisabled;

    [Token(Token = "0x40074A6")]
    [FieldOffset(Offset = "0x79")]
    public bool useGeneratedBillboard;

    [Token(Token = "0x40074A7")]
    [FieldOffset(Offset = "0x7A")]
    public bool checkedForBillboardExtensions;

    [Token(Token = "0x40074A8")]
    [FieldOffset(Offset = "0x7B")]
    public bool autoUpdateTransformData;

    [Token(Token = "0x40074A9")]
    [FieldOffset(Offset = "0x7C")]
    public GPUInstancerTreeType treeType;

    [Token(Token = "0x40074AA")]
    [FieldOffset(Offset = "0x80")]
    public string warningText;

    [Token(Token = "0x6007C4E")]
    [Address(RVA = "0x2297430", Offset = "0x2295E30", VA = "0x182297430", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C4E token=0x6007C4E RVA=0x2297430");
    }

    [Token(Token = "0x6007C4F")]
    [Address(RVA = "0x2297560", Offset = "0x2295F60", VA = "0x182297560")]
    protected GPUInstancerPrototype()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C4F token=0x6007C4F RVA=0x2297560");
    }
}
