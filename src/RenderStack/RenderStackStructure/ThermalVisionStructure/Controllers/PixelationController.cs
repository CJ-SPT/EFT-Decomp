// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.ThermalVisionStructure.Controllers;

[Token(Token = "0x2000144")]
public class PixelationController
{
    [Token(Token = "0x2000145")]
    public enum PixelationMode
    {
        [Token(Token = "0x4000A0C")]
        Point = 0,

        [Token(Token = "0x4000A0D")]
        CRT = 1,

        [Token(Token = "0x4000A0E")]
        None = 10,
    }

    [Token(Token = "0x4000A03")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _pixelBlockCount;

    [Token(Token = "0x4000A04")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _pixelBlockSize;

    [Token(Token = "0x4000A05")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _pixelationMask;

    [Token(Token = "0x4000A06")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _alpha;

    [Token(Token = "0x4000A07")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _pixelationTempRT;

    [Token(Token = "0x4000A08")]
    [FieldOffset(Offset = "0x10")]
    private readonly PixelationUtilities _pixelationUtilities;

    [Token(Token = "0x4000A09")]
    [FieldOffset(Offset = "0x18")]
    private readonly Camera _camera;

    [Token(Token = "0x4000A0A")]
    [FieldOffset(Offset = "0x20")]
    private readonly Material _material;

    [Token(Token = "0x60008C8")]
    [Address(RVA = "0x4AE3DA0", Offset = "0x4AE27A0", VA = "0x184AE3DA0")]
    public PixelationController(PixelationUtilities pixelationUtilities, Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008C8 token=0x60008C8 RVA=0x4AE3DA0");
    }

    [Token(Token = "0x60008C9")]
    [Address(RVA = "0x4AE3F40", Offset = "0x4AE2940", VA = "0x184AE3F40")]
    public void UpdateTexture(CommandBuffer commandBuffer, float blockCount, PixelationParameters parameters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008C9 token=0x60008C9 RVA=0x4AE3F40");
    }

    [Token(Token = "0x60008CA")]
    [Address(RVA = "0x4AE4200", Offset = "0x4AE2C00", VA = "0x184AE4200")]
    private void SetMaterialProperties(float blockCount, float alpha)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008CA token=0x60008CA RVA=0x4AE4200");
    }

    [Token(Token = "0x60008CB")]
    [Address(RVA = "0x4AE4450", Offset = "0x4AE2E50", VA = "0x184AE4450")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008CB token=0x60008CB RVA=0x4AE4450");
    }

    [Token(Token = "0x60008CC")]
    [Address(RVA = "0x4AE44B0", Offset = "0x4AE2EB0", VA = "0x184AE44B0")]
    static PixelationController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008CC token=0x60008CC RVA=0x4AE44B0");
    }
}
