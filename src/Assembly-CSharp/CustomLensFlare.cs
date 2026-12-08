// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x2000E42")]
public class CustomLensFlare
{
    [Serializable]
    [Token(Token = "0x2000E43")]
    public class Element
    {
        [Token(Token = "0x400571D")]
        [FieldOffset(Offset = "0x10")]
        public float Position;

        [Token(Token = "0x400571E")]
        [FieldOffset(Offset = "0x14")]
        public float Size;

        [Token(Token = "0x400571F")]
        [FieldOffset(Offset = "0x18")]
        public float Rotation;

        [Token(Token = "0x4005720")]
        [FieldOffset(Offset = "0x1C")]
        public Color Color;

        [Token(Token = "0x4005721")]
        [FieldOffset(Offset = "0x2C")]
        public int X;

        [Token(Token = "0x4005722")]
        [FieldOffset(Offset = "0x30")]
        public int Y;

        [Token(Token = "0x4005723")]
        [FieldOffset(Offset = "0x34")]
        public int Width;

        [Token(Token = "0x4005724")]
        [FieldOffset(Offset = "0x38")]
        public int Heigth;

        [Token(Token = "0x4005725")]
        [FieldOffset(Offset = "0x40")]
        private Vector3[] _texCoords;

        [Token(Token = "0x4005726")]
        [FieldOffset(Offset = "0x48")]
        private Vector2 _halfSize;

        [Token(Token = "0x4005727")]
        [FieldOffset(Offset = "0x50")]
        private float _screenAspect;

        [Token(Token = "0x60060F7")]
        [Address(RVA = "0x2026010", Offset = "0x2024A10", VA = "0x182026010")]
        public void Calc(Vector2 texScale, float screenAspect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060F7 token=0x60060F7 RVA=0x2026010");
        }

        [Token(Token = "0x60060F8")]
        [Address(RVA = "0x20261F0", Offset = "0x2024BF0", VA = "0x1820261F0")]
        public void Draw(Vector2 pos, float distance, float alpha)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060F8 token=0x60060F8 RVA=0x20261F0");
        }

        [Token(Token = "0x60060F9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Element()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060F9 token=0x60060F9 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x4005719")]
    [FieldOffset(Offset = "0x10")]
    public Material FlareMaterial;

    [Token(Token = "0x400571A")]
    [FieldOffset(Offset = "0x18")]
    public int GridSize;

    [Token(Token = "0x400571B")]
    [FieldOffset(Offset = "0x20")]
    public Element[] Elements;

    [Token(Token = "0x400571C")]
    [FieldOffset(Offset = "0x28")]
    private Vector2 _center;

    [Token(Token = "0x60060F4")]
    [Address(RVA = "0x2025770", Offset = "0x2024170", VA = "0x182025770")]
    public void Initialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060F4 token=0x60060F4 RVA=0x2025770");
    }

    [Token(Token = "0x60060F5")]
    [Address(RVA = "0x2025C10", Offset = "0x2024610", VA = "0x182025C10")]
    public void Draw(Vector2 positionOnScreen)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060F5 token=0x60060F5 RVA=0x2025C10");
    }

    [Token(Token = "0x60060F6")]
    [Address(RVA = "0x2026000", Offset = "0x2024A00", VA = "0x182026000")]
    public CustomLensFlare()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060F6 token=0x60060F6 RVA=0x2026000");
    }
}
