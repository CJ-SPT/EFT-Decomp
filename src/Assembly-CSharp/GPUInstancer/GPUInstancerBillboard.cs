// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace GPUInstancer;

[Serializable]
[Token(Token = "0x200131F")]
public class GPUInstancerBillboard
{
    [Token(Token = "0x40074AB")]
    [FieldOffset(Offset = "0x10")]
    public BillboardQuality billboardQuality;

    [Token(Token = "0x40074AC")]
    [FieldOffset(Offset = "0x14")]
    public int atlasResolution;

    [Token(Token = "0x40074AD")]
    [FieldOffset(Offset = "0x18")]
    public int frameCount;

    [Token(Token = "0x40074AE")]
    [FieldOffset(Offset = "0x1C")]
    public bool replaceLODCullWithBillboard;

    [Token(Token = "0x40074AF")]
    [FieldOffset(Offset = "0x1D")]
    public bool isOverridingOriginalCutoff;

    [Token(Token = "0x40074B0")]
    [FieldOffset(Offset = "0x20")]
    public float cutoffOverride;

    [Token(Token = "0x40074B1")]
    [FieldOffset(Offset = "0x24")]
    [Range(0f, 1f)]
    public float billboardBrightness;

    [Token(Token = "0x40074B2")]
    [FieldOffset(Offset = "0x28")]
    [Range(0.01f, 1f)]
    public float billboardDistance;

    [Token(Token = "0x40074B3")]
    [FieldOffset(Offset = "0x2C")]
    public float quadSize;

    [Token(Token = "0x40074B4")]
    [FieldOffset(Offset = "0x30")]
    public float yPivotOffset;

    [Token(Token = "0x40074B5")]
    [FieldOffset(Offset = "0x38")]
    public Texture2D albedoAtlasTexture;

    [Token(Token = "0x40074B6")]
    [FieldOffset(Offset = "0x40")]
    public Texture2D normalAtlasTexture;

    [Token(Token = "0x40074B7")]
    [FieldOffset(Offset = "0x48")]
    public bool customBillboardInLODGroup;

    [Token(Token = "0x40074B8")]
    [FieldOffset(Offset = "0x49")]
    public bool useCustomBillboard;

    [Token(Token = "0x40074B9")]
    [FieldOffset(Offset = "0x50")]
    public Mesh customBillboardMesh;

    [Token(Token = "0x40074BA")]
    [FieldOffset(Offset = "0x58")]
    public Material customBillboardMaterial;

    [Token(Token = "0x40074BB")]
    [FieldOffset(Offset = "0x60")]
    public bool isBillboardShadowCasting;

    [Token(Token = "0x40074BC")]
    [FieldOffset(Offset = "0x61")]
    public bool billboardFaceCamPos;

    [Token(Token = "0x6007C50")]
    [Address(RVA = "0x2297650", Offset = "0x2296050", VA = "0x182297650")]
    public GPUInstancerBillboard()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C50 token=0x6007C50 RVA=0x2297650");
    }
}
