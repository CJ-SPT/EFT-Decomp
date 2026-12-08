// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000E3B")]
public class ColorDetailInstancing : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x2000E3C")]
    public struct MaterialLink
    {
        [Token(Token = "0x40056DD")]
        [FieldOffset(Offset = "0x0")]
        public MeshRenderer MeshRenderer;

        [Token(Token = "0x40056DE")]
        [FieldOffset(Offset = "0x8")]
        public int MaterialIndex;

        [Token(Token = "0x60060DB")]
        [Address(RVA = "0xCA7900", Offset = "0xCA6300", VA = "0x180CA7900")]
        public MaterialLink(MeshRenderer meshRenderer, int materialIndex)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060DB token=0x60060DB RVA=0xCA7900");
        }
    }

    [Serializable]
    [Token(Token = "0x2000E3D")]
    public struct MaterialControlls
    {
        [Token(Token = "0x40056DF")]
        [FieldOffset(Offset = "0x0")]
        public Material material;

        [Token(Token = "0x40056E0")]
        [FieldOffset(Offset = "0x8")]
        public Color Color;

        [Token(Token = "0x40056E1")]
        [FieldOffset(Offset = "0x18")]
        public int DetailTexIndex;

        [Token(Token = "0x40056E2")]
        [FieldOffset(Offset = "0x1C")]
        public float DetailScale;

        [Token(Token = "0x40056E3")]
        [FieldOffset(Offset = "0x20")]
        [HideInInspector]
        public MaterialLink[] Links;
    }

    [Token(Token = "0x40056D7")]
    [FieldOffset(Offset = "0x0")]
    private static Shader _shader;

    [Token(Token = "0x40056D8")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _colorID;

    [Token(Token = "0x40056D9")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _detailValuesID;

    [Token(Token = "0x40056DA")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _detailArrayID;

    [Token(Token = "0x40056DB")]
    [FieldOffset(Offset = "0x18")]
    private static MaterialPropertyBlock _properties;

    [Token(Token = "0x40056DC")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private MaterialControlls[] _materials;

    [Token(Token = "0x60060D7")]
    [Address(RVA = "0x2021F40", Offset = "0x2020940", VA = "0x182021F40")]
    private static void SetupMaterials(MaterialControlls[] controlls)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060D7 token=0x60060D7 RVA=0x2021F40");
    }

    [Token(Token = "0x60060D8")]
    [Address(RVA = "0x2022300", Offset = "0x2020D00", VA = "0x182022300")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060D8 token=0x60060D8 RVA=0x2022300");
    }

    [Token(Token = "0x60060D9")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public ColorDetailInstancing()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060D9 token=0x60060D9 RVA=0x6C3700");
    }

    [Token(Token = "0x60060DA")]
    [Address(RVA = "0x2022360", Offset = "0x2020D60", VA = "0x182022360")]
    static ColorDetailInstancing()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060DA token=0x60060DA RVA=0x2022360");
    }
}
