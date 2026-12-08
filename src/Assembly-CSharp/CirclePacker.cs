// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000D3C")]
public class CirclePacker : MonoBehaviour
{
    [Token(Token = "0x2000D3D")]
    public class Circle
    {
        [Token(Token = "0x4004EA3")]
        [FieldOffset(Offset = "0x10")]
        public Vector2 Pos;

        [Token(Token = "0x4004EA4")]
        [FieldOffset(Offset = "0x18")]
        public float Radius;

        [Token(Token = "0x4004EA5")]
        [FieldOffset(Offset = "0x1C")]
        public float Alpha;

        [Token(Token = "0x6005A7C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Circle()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A7C token=0x6005A7C RVA=0x6C2000");
        }
    }

    [Token(Token = "0x4004E93")]
    [FieldOffset(Offset = "0x20")]
    public bool Generate;

    [Token(Token = "0x4004E94")]
    [FieldOffset(Offset = "0x24")]
    public int Seed;

    [Token(Token = "0x4004E95")]
    [FieldOffset(Offset = "0x28")]
    public int Count;

    [Token(Token = "0x4004E96")]
    [FieldOffset(Offset = "0x2C")]
    [MinMaxVec2(0f, 1f, -1f)]
    public Vector2 Radius;

    [Token(Token = "0x4004E97")]
    [FieldOffset(Offset = "0x34")]
    [Range(0.8f, 1.2f)]
    public float TuneSize;

    [Token(Token = "0x4004E98")]
    [FieldOffset(Offset = "0x38")]
    [Range(1f, 255f)]
    public int Iterations;

    [Token(Token = "0x4004E99")]
    [FieldOffset(Offset = "0x3C")]
    [Range(0f, 1f)]
    public float AlphaRandomness;

    [Token(Token = "0x4004E9A")]
    [FieldOffset(Offset = "0x40")]
    public int TextureSize;

    [Token(Token = "0x4004E9B")]
    [FieldOffset(Offset = "0x44")]
    public bool FadeMips;

    [Token(Token = "0x4004E9C")]
    [FieldOffset(Offset = "0x48")]
    [MinMaxVec2(0f, 1f, -1f)]
    public Vector2 FadeMinMax;

    [Token(Token = "0x4004E9D")]
    [FieldOffset(Offset = "0x50")]
    public Material Material;

    [Token(Token = "0x4004E9E")]
    [FieldOffset(Offset = "0x58")]
    public Material ViewMaterial;

    [Token(Token = "0x4004E9F")]
    [FieldOffset(Offset = "0x60")]
    public bool ExportTexture;

    [Token(Token = "0x4004EA0")]
    [FieldOffset(Offset = "0x68")]
    private RenderTexture _outputTexture;

    [Token(Token = "0x4004EA1")]
    [FieldOffset(Offset = "0x70")]
    private Circle[] _circles;

    [Token(Token = "0x4004EA2")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _size;

    [Token(Token = "0x6005A70")]
    [Address(RVA = "0x1F59CE0", Offset = "0x1F586E0", VA = "0x181F59CE0")]
    private void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A70 token=0x6005A70 RVA=0x1F59CE0");
    }

    [Token(Token = "0x6005A71")]
    [Address(RVA = "0x1F5A630", Offset = "0x1F59030", VA = "0x181F5A630")]
    private static void Iterate(Circle[] circles, int iterationCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A71 token=0x6005A71 RVA=0x1F5A630");
    }

    [Token(Token = "0x6005A72")]
    [Address(RVA = "0x1F5A940", Offset = "0x1F59340", VA = "0x181F5A940")]
    private static Vector2 FixPosition(Vector2 v)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A72 token=0x6005A72 RVA=0x1F5A940");
    }

    [Token(Token = "0x6005A73")]
    [Address(RVA = "0x1F5A9C0", Offset = "0x1F593C0", VA = "0x181F5A9C0")]
    private static Vector2 FixDirection(Vector2 v)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A73 token=0x6005A73 RVA=0x1F5A9C0");
    }

    [Token(Token = "0x6005A74")]
    [Address(RVA = "0x1F5AA50", Offset = "0x1F59450", VA = "0x181F5AA50")]
    private static void CalcAlpha(Circle[] circles, float randomness)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A74 token=0x6005A74 RVA=0x1F5AA50");
    }

    [Token(Token = "0x6005A75")]
    [Address(RVA = "0x1F5ACC0", Offset = "0x1F596C0", VA = "0x181F5ACC0")]
    private static void Render(Circle[] circles, Material material, int pass, float tuneSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A75 token=0x6005A75 RVA=0x1F5ACC0");
    }

    [Token(Token = "0x6005A76")]
    [Address(RVA = "0x1F5AFD0", Offset = "0x1F599D0", VA = "0x181F5AFD0")]
    private static void DrawQuad(Vector2 center, float size)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A76 token=0x6005A76 RVA=0x1F5AFD0");
    }

    [Token(Token = "0x6005A77")]
    [Address(RVA = "0x1F5B130", Offset = "0x1F59B30", VA = "0x181F5B130")]
    private static Texture2D ToTex(RenderTexture renderTexture, bool mipMaps)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A77 token=0x6005A77 RVA=0x1F5B130");
    }

    [Token(Token = "0x6005A78")]
    [Address(RVA = "0x1F5B340", Offset = "0x1F59D40", VA = "0x181F5B340")]
    private static void FadeMipMaps(Texture2D texture, float a, float b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A78 token=0x6005A78 RVA=0x1F5B340");
    }

    [Token(Token = "0x6005A79")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private static void Export(Texture2D texture, bool asAsset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A79 token=0x6005A79 RVA=0x6C2000");
    }

    [Token(Token = "0x6005A7A")]
    [Address(RVA = "0x1F5B490", Offset = "0x1F59E90", VA = "0x181F5B490")]
    public CirclePacker()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A7A token=0x6005A7A RVA=0x1F5B490");
    }

    [Token(Token = "0x6005A7B")]
    [Address(RVA = "0x1F5B4F0", Offset = "0x1F59EF0", VA = "0x181F5B4F0")]
    static CirclePacker()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A7B token=0x6005A7B RVA=0x1F5B4F0");
    }
}
