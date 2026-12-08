// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000D5A")]
public class TextureTreeQuadrant : Quadrant<TextureQuadrantInfo>
{
    [Token(Token = "0x2000D5B")]
    public struct TextureMaxSize
    {
        [Token(Token = "0x4004F9F")]
        [FieldOffset(Offset = "0x0")]
        public Texture2D Texture;

        [Token(Token = "0x4004FA0")]
        [FieldOffset(Offset = "0x8")]
        public float MaxSize;

        [Token(Token = "0x4004FA1")]
        [FieldOffset(Offset = "0xC")]
        public Vector3 Position;
    }

    [Token(Token = "0x4004F9E")]
    [FieldOffset(Offset = "0x50")]
    private Bounds _bounds;

    [Token(Token = "0x6005B6A")]
    [Address(RVA = "0x1F75CD0", Offset = "0x1F746D0", VA = "0x181F75CD0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B6A token=0x6005B6A RVA=0x1F75CD0");
    }

    [Token(Token = "0x6005B6B")]
    [Address(RVA = "0x1F75EB0", Offset = "0x1F748B0", VA = "0x181F75EB0")]
    public TextureTreeQuadrant(TextureTreeQuadrant parent, Rect bounds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B6B token=0x6005B6B RVA=0x1F75EB0");
    }

    [Token(Token = "0x6005B6C")]
    [Address(RVA = "0x1F75F20", Offset = "0x1F74920", VA = "0x181F75F20", Slot = "4")]
    protected override Quadrant<TextureQuadrantInfo> CreateQuadrant(Quadrant<TextureQuadrantInfo> parent, Rect bounds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B6C token=0x6005B6C RVA=0x1F75F20");
    }

    [Token(Token = "0x6005B6D")]
    [Address(RVA = "0x1F76010", Offset = "0x1F74A10", VA = "0x181F76010")]
    public (float, float) GetMaxPixelsSizeFactor(
        BoundingFrustum frustum,
        ref float maxHPixelsFactor,
        ref float maxVPixelsFactor,
        ref float closestDist
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B6D token=0x6005B6D RVA=0x1F76010");
    }

    [Token(Token = "0x6005B6E")]
    [Address(RVA = "0x1F76550", Offset = "0x1F74F50", VA = "0x181F76550")]
    public Bounds ComputeBounds()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B6E token=0x6005B6E RVA=0x1F76550");
    }

    [Token(Token = "0x6005B6F")]
    [Address(RVA = "0x1F76B30", Offset = "0x1F75530", VA = "0x181F76B30")]
    public (float, float, float) GetMaxMipFactor(BoundingFrustum frustum)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B6F token=0x6005B6F RVA=0x1F76B30");
    }
}
