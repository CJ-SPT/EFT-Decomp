// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace GPUInstancer;

[Token(Token = "0x2001344")]
public class GPUInstancerTerrainSettings : ScriptableObject
{
    [Token(Token = "0x4007644")]
    [FieldOffset(Offset = "0x18")]
    public bool isOptic;

    [Token(Token = "0x4007645")]
    [FieldOffset(Offset = "0x20")]
    public string terrainDataGUID;

    [Token(Token = "0x4007646")]
    [FieldOffset(Offset = "0x28")]
    public float maxDetailDistance;

    [Token(Token = "0x4007647")]
    [FieldOffset(Offset = "0x2C")]
    public float maxDetailDistanceLegacy;

    [Token(Token = "0x4007648")]
    [FieldOffset(Offset = "0x30")]
    [Range(0f, 2500f)]
    public float maxTreeDistance;

    [Token(Token = "0x4007649")]
    [FieldOffset(Offset = "0x38")]
    public Texture2D healthyDryNoiseTexture;

    [Token(Token = "0x400764A")]
    [FieldOffset(Offset = "0x40")]
    public Texture2D windWaveNormalTexture;

    [Token(Token = "0x400764B")]
    [FieldOffset(Offset = "0x48")]
    public bool autoSPCellSize;

    [Token(Token = "0x400764C")]
    [FieldOffset(Offset = "0x4C")]
    [Range(25f, 500f)]
    public int preferedSPCellSize;

    [Token(Token = "0x400764D")]
    [FieldOffset(Offset = "0x50")]
    [Range(0f, 1f)]
    public float detailDensity;

    [Token(Token = "0x400764E")]
    [FieldOffset(Offset = "0x54")]
    [Range(1f, 10f)]
    public int resizeDensityCount;

    [Token(Token = "0x400764F")]
    [FieldOffset(Offset = "0x58")]
    public string warningText;

    [Token(Token = "0x4007650")]
    [FieldOffset(Offset = "0x60")]
    public Color wavingGrassTint;

    [Token(Token = "0x4007651")]
    [FieldOffset(Offset = "0x70")]
    public float frustumOffset;

    [Token(Token = "0x4007652")]
    [FieldOffset(Offset = "0x78")]
    public Texture2DArray densityMapArray;

    [Token(Token = "0x6007CC3")]
    [Address(RVA = "0x22A5FD0", Offset = "0x22A49D0", VA = "0x1822A5FD0")]
    public Texture2D GetHealthyDryNoiseTexture(GPUInstancerDetailPrototype detailPrototype)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007CC3 token=0x6007CC3 RVA=0x22A5FD0");
    }

    [Token(Token = "0x6007CC4")]
    [Address(RVA = "0x22A60F0", Offset = "0x22A4AF0", VA = "0x1822A60F0")]
    public GPUInstancerTerrainSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007CC4 token=0x6007CC4 RVA=0x22A60F0");
    }
}
