// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace GPUInstancer;

[Serializable]
[Token(Token = "0x200132E")]
public class GPUInstancerDetailPrototype : GPUInstancerPrototype
{
    [Token(Token = "0x4007599")]
    [FieldOffset(Offset = "0x88")]
    public int prototypeIndex;

    [Token(Token = "0x400759A")]
    [FieldOffset(Offset = "0x8C")]
    public DetailRenderMode detailRenderMode;

    [Token(Token = "0x400759B")]
    [FieldOffset(Offset = "0x90")]
    public bool usePrototypeMesh;

    [Token(Token = "0x400759C")]
    [FieldOffset(Offset = "0x98")]
    public Texture2D prototypeTexture;

    [Token(Token = "0x400759D")]
    [FieldOffset(Offset = "0xA0")]
    public Texture2D bumpMap;

    [Token(Token = "0x400759E")]
    [FieldOffset(Offset = "0xA8")]
    public bool useCustomMaterialForTextureDetail;

    [Token(Token = "0x400759F")]
    [FieldOffset(Offset = "0xB0")]
    public Material textureDetailCustomMaterial;

    [Token(Token = "0x40075A0")]
    [FieldOffset(Offset = "0xB8")]
    public int detailResolution;

    [Token(Token = "0x40075A1")]
    [FieldOffset(Offset = "0xBC")]
    [Range(0f, 1f)]
    public float detailDensity;

    [Token(Token = "0x40075A2")]
    [FieldOffset(Offset = "0xC0")]
    [Range(0f, 1f)]
    public float detailGrowDirection;

    [Token(Token = "0x40075A3")]
    [FieldOffset(Offset = "0xC4")]
    public bool useCrossQuads;

    [Token(Token = "0x40075A4")]
    [FieldOffset(Offset = "0xC8")]
    [Range(1f, 4f)]
    public int quadCount;

    [Token(Token = "0x40075A5")]
    [FieldOffset(Offset = "0xCC")]
    public bool isBillboard;

    [Token(Token = "0x40075A6")]
    [FieldOffset(Offset = "0xD0")]
    [Range(0.5f, 1f)]
    public float billboardDistance;

    [Token(Token = "0x40075A7")]
    [FieldOffset(Offset = "0xD4")]
    public bool billboardDistanceDebug;

    [Token(Token = "0x40075A8")]
    [FieldOffset(Offset = "0xD8")]
    public Color billboardDistanceDebugColor;

    [Token(Token = "0x40075A9")]
    [FieldOffset(Offset = "0xE8")]
    public bool billboardFaceCamPos;

    [Token(Token = "0x40075AA")]
    [FieldOffset(Offset = "0xEC")]
    public Color detailHealthyColor;

    [Token(Token = "0x40075AB")]
    [FieldOffset(Offset = "0xFC")]
    public Color detailDryColor;

    [Token(Token = "0x40075AC")]
    [FieldOffset(Offset = "0x10C")]
    public float noiseSpread;

    [Token(Token = "0x40075AD")]
    [FieldOffset(Offset = "0x110")]
    [Range(0f, 1f)]
    public float ambientOcclusion;

    [Token(Token = "0x40075AE")]
    [FieldOffset(Offset = "0x114")]
    [Range(0f, 1f)]
    public float gradientPower;

    [Token(Token = "0x40075AF")]
    [FieldOffset(Offset = "0x118")]
    public Color windWaveTintColor;

    [Token(Token = "0x40075B0")]
    [FieldOffset(Offset = "0x128")]
    [Range(0f, 1f)]
    public float windIdleSway;

    [Token(Token = "0x40075B1")]
    [FieldOffset(Offset = "0x12C")]
    public bool windWavesOn;

    [Token(Token = "0x40075B2")]
    [FieldOffset(Offset = "0x130")]
    [Range(0f, 1f)]
    public float windWaveTint;

    [Token(Token = "0x40075B3")]
    [FieldOffset(Offset = "0x134")]
    [Range(0f, 1f)]
    public float windWaveSway;

    [Token(Token = "0x40075B4")]
    [FieldOffset(Offset = "0x138")]
    public Vector4 detailScale;

    [Token(Token = "0x40075B5")]
    [FieldOffset(Offset = "0x148")]
    public int[] cachedDensityMapForInstance;

    [Token(Token = "0x40075B6")]
    [FieldOffset(Offset = "0x150")]
    public float densityFadeFactor;

    [Token(Token = "0x40075B7")]
    [FieldOffset(Offset = "0x154")]
    public int densityMapIndex;

    [Token(Token = "0x40075B8")]
    [FieldOffset(Offset = "0x158")]
    public Vector4 densityChanelMask;

    [Token(Token = "0x40075B9")]
    [FieldOffset(Offset = "0x168")]
    public Vector2 densityMinMax;

    [Token(Token = "0x40075BA")]
    [FieldOffset(Offset = "0x170")]
    public bool useDensityMask;

    [Token(Token = "0x40075BB")]
    [FieldOffset(Offset = "0x171")]
    public bool useCustomHealthyDryNoiseTexture;

    [Token(Token = "0x40075BC")]
    [FieldOffset(Offset = "0x178")]
    public Texture2D healthyDryNoiseTexture;

    [Token(Token = "0x40075BD")]
    [FieldOffset(Offset = "0x180")]
    public List<Vector4> alphaChannelMask;

    [Token(Token = "0x40075BE")]
    [FieldOffset(Offset = "0x188")]
    public bool useAlphaMask;

    [Token(Token = "0x40075BF")]
    [FieldOffset(Offset = "0x189")]
    public bool useVertexFit;

    [Token(Token = "0x40075C0")]
    [FieldOffset(Offset = "0x18A")]
    public bool useTerrainNormal;

    [Token(Token = "0x40075C1")]
    [FieldOffset(Offset = "0x18C")]
    [Range(0f, 5f)]
    public float gradientNormalHeight;

    [Token(Token = "0x6007C78")]
    [Address(RVA = "0x229DD60", Offset = "0x229C760", VA = "0x18229DD60", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C78 token=0x6007C78 RVA=0x229DD60");
    }

    [Token(Token = "0x6007C79")]
    [Address(RVA = "0x229DF50", Offset = "0x229C950", VA = "0x18229DF50")]
    public Texture2DArray CreateTextureArray(Texture2D[] textureList)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C79 token=0x6007C79 RVA=0x229DF50");
    }

    [Token(Token = "0x6007C7A")]
    [Address(RVA = "0x229E0E0", Offset = "0x229CAE0", VA = "0x18229E0E0")]
    public float[] CreateAlphaMaskArray()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C7A token=0x6007C7A RVA=0x229E0E0");
    }

    [Token(Token = "0x6007C7B")]
    [Address(RVA = "0x229E880", Offset = "0x229D280", VA = "0x18229E880")]
    public GPUInstancerDetailPrototype()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C7B token=0x6007C7B RVA=0x229E880");
    }
}
