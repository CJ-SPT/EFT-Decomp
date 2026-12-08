// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x2000E4B")]
public class PixelationController
{
    [Token(Token = "0x2000E4C")]
    public enum PixelationMode
    {
        [Token(Token = "0x40057A6")]
        Point = 0,

        [Token(Token = "0x40057A7")]
        CRT = 1,

        [Token(Token = "0x40057A8")]
        None = 10,
    }

    [Token(Token = "0x400579D")]
    [FieldOffset(Offset = "0x10")]
    private Camera _camera;

    [Token(Token = "0x400579E")]
    [FieldOffset(Offset = "0x18")]
    private ThermalVision _thermalVision;

    [Token(Token = "0x400579F")]
    [FieldOffset(Offset = "0x20")]
    private Material _material;

    [Token(Token = "0x40057A0")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _pixelBlockCount;

    [Token(Token = "0x40057A1")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _pixelBlockSize;

    [Token(Token = "0x40057A2")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _pixelationMask;

    [Token(Token = "0x40057A3")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _alpha;

    [Token(Token = "0x40057A4")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _pixelationTempRT;

    [Token(Token = "0x6006126")]
    [Address(RVA = "0xE91C30", Offset = "0xE90630", VA = "0x180E91C30")]
    public PixelationController(ThermalVision thermalVision, Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006126 token=0x6006126 RVA=0xE91C30");
    }

    [Token(Token = "0x6006127")]
    [Address(RVA = "0x202C2A0", Offset = "0x202ACA0", VA = "0x18202C2A0")]
    public void UpdateTexture(CommandBuffer commandBuffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006127 token=0x6006127 RVA=0x202C2A0");
    }

    [Token(Token = "0x6006128")]
    [Address(RVA = "0x202C600", Offset = "0x202B000", VA = "0x18202C600")]
    private Material GetMaterial()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006128 token=0x6006128 RVA=0x202C600");
    }

    [Token(Token = "0x6006129")]
    [Address(RVA = "0x202C790", Offset = "0x202B190", VA = "0x18202C790")]
    private void SetMaterialProperties()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006129 token=0x6006129 RVA=0x202C790");
    }

    [Token(Token = "0x600612A")]
    [Address(RVA = "0x202CA10", Offset = "0x202B410", VA = "0x18202CA10")]
    static PixelationController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600612A token=0x600612A RVA=0x202CA10");
    }
}
