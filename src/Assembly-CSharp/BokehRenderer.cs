// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x2000A81")]
internal class BokehRenderer
{
    [Token(Token = "0x4003F04")]
    [FieldOffset(Offset = "0x10")]
    private Texture2D m_CurrentTexture;

    [Token(Token = "0x4003F05")]
    [FieldOffset(Offset = "0x18")]
    private Material m_FlareMaterial;

    [Token(Token = "0x4003F06")]
    [FieldOffset(Offset = "0x20")]
    private int m_CurrentWidth;

    [Token(Token = "0x4003F07")]
    [FieldOffset(Offset = "0x24")]
    private int m_CurrentHeight;

    [Token(Token = "0x4003F08")]
    [FieldOffset(Offset = "0x28")]
    private float m_CurrentRelativeScaleX;

    [Token(Token = "0x4003F09")]
    [FieldOffset(Offset = "0x2C")]
    private float m_CurrentRelativeScaleY;

    [Token(Token = "0x4003F0A")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _mainTex;

    [Token(Token = "0x4003F0B")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _flareProj;

    [Token(Token = "0x4003F0C")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _brightTexture;

    [Token(Token = "0x4003F0D")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _intensity;

    [Token(Token = "0x6004A9D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public BokehRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A9D token=0x6004A9D RVA=0x6C2000");
    }

    [Token(Token = "0x6004A9E")]
    [Address(RVA = "0x1DF94D0", Offset = "0x1DF7ED0", VA = "0x181DF94D0")]
    public void RebuildMeshIfNeeded(int width, int height, float spriteRelativeScaleX, float spriteRelativeScaleY, ref Mesh[] meshes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A9E token=0x6004A9E RVA=0x1DF94D0");
    }

    [Token(Token = "0x6004A9F")]
    [Address(RVA = "0x1DF9740", Offset = "0x1DF8140", VA = "0x181DF9740")]
    public void BuildMeshes(int width, int height, float spriteRelativeScaleX, float spriteRelativeScaleY, ref Mesh[] meshes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A9F token=0x6004A9F RVA=0x1DF9740");
    }

    [Token(Token = "0x6004AA0")]
    [Address(RVA = "0x1DF9C00", Offset = "0x1DF8600", VA = "0x181DF9C00")]
    public void Clear(ref Mesh[] meshes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004AA0 token=0x6004AA0 RVA=0x1DF9C00");
    }

    [Token(Token = "0x6004AA1")]
    [Address(RVA = "0x1DF9DA0", Offset = "0x1DF87A0", VA = "0x181DF9DA0")]
    public void SetTexture(Texture2D texture)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004AA1 token=0x6004AA1 RVA=0x1DF9DA0");
    }

    [Token(Token = "0x6004AA2")]
    [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
    public void SetMaterial(Material flareMaterial)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004AA2 token=0x6004AA2 RVA=0x759C30");
    }

    [Token(Token = "0x6004AA3")]
    [Address(RVA = "0x1DF9E80", Offset = "0x1DF8880", VA = "0x181DF9E80")]
    public void RenderFlare(
        CommandBuffer _cmdBuf,
        RenderTexture brightPixels,
        RenderTexture destination,
        float intensity,
        ref Mesh[] meshes
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004AA3 token=0x6004AA3 RVA=0x1DF9E80");
    }

    [Token(Token = "0x6004AA4")]
    [Address(RVA = "0x1DFA5A0", Offset = "0x1DF8FA0", VA = "0x181DFA5A0")]
    public void SetupSprite(
        int idx,
        int x,
        int y,
        Vector3[] vertices,
        int[] triangles,
        Vector2[] uv0,
        Vector2[] uv1,
        Vector3[] normals,
        Color[] colors,
        Vector2 targetPixelUV,
        float halfWidth,
        float halfHeight
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004AA4 token=0x6004AA4 RVA=0x1DFA5A0");
    }

    [Token(Token = "0x6004AA5")]
    [Address(RVA = "0x1DFABE0", Offset = "0x1DF95E0", VA = "0x181DFABE0")]
    static BokehRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004AA5 token=0x6004AA5 RVA=0x1DFABE0");
    }
}
