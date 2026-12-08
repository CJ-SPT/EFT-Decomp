// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.FrostbiteStructure;

[Token(Token = "0x2000083")]
[CreateAssetMenu(menuName = "RenderStack/Image Effects/Frostbite")]
public class FrostbiteProfile : ImageEffectProfile<FrostbiteEffect>
{
    [Token(Token = "0x4000409")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Shader _shader;

    [Token(Token = "0x400040A")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Color _baseColor;

    [Token(Token = "0x400040B")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private Texture2D _baseColorMap;

    [Token(Token = "0x400040C")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private Texture2D _normalMap;

    [Token(Token = "0x400040D")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private Vector2 _tiling;

    [Token(Token = "0x400040E")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _speed;

    [Token(Token = "0x400040F")]
    [FieldOffset(Offset = "0x5C")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _opacity;

    [Token(Token = "0x4000410")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _distortion;

    [Token(Token = "0x4000411")]
    [FieldOffset(Offset = "0x64")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _radius;

    [Token(Token = "0x4000412")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    private Vector2 _shapeRadius;

    [Token(Token = "0x4000413")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    [Range(0f, 5f)]
    private float _falloff;

    [Token(Token = "0x17000172")]
    public Shader Shader
    {
        [Token(Token = "0x6000368")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000368 token=0x6000368 RVA=0x7246A0"); }
    }

    [Token(Token = "0x17000173")]
    public Color BaseColor
    {
        [Token(Token = "0x6000369")]
        [Address(RVA = "0xCD24C0", Offset = "0xCD0EC0", VA = "0x180CD24C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000369 token=0x6000369 RVA=0xCD24C0"); }
    }

    [Token(Token = "0x17000174")]
    public Texture2D BaseColorMap
    {
        [Token(Token = "0x600036A")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600036A token=0x600036A RVA=0x7397A0"); }
    }

    [Token(Token = "0x17000175")]
    public Texture2D NormalMap
    {
        [Token(Token = "0x600036B")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600036B token=0x600036B RVA=0x718780"); }
    }

    [Token(Token = "0x17000176")]
    public Vector2 Tiling
    {
        [Token(Token = "0x600036C")]
        [Address(RVA = "0xEE3F90", Offset = "0xEE2990", VA = "0x180EE3F90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600036C token=0x600036C RVA=0xEE3F90"); }
    }

    [Token(Token = "0x17000177")]
    public float Speed
    {
        [Token(Token = "0x600036D")]
        [Address(RVA = "0x927B40", Offset = "0x926540", VA = "0x180927B40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600036D token=0x600036D RVA=0x927B40"); }
    }

    [Token(Token = "0x17000178")]
    public float Opacity
    {
        [Token(Token = "0x600036E")]
        [Address(RVA = "0xBE6B20", Offset = "0xBE5520", VA = "0x180BE6B20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600036E token=0x600036E RVA=0xBE6B20"); }
    }

    [Token(Token = "0x17000179")]
    public float Distortion
    {
        [Token(Token = "0x600036F")]
        [Address(RVA = "0xBE6AA0", Offset = "0xBE54A0", VA = "0x180BE6AA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600036F token=0x600036F RVA=0xBE6AA0"); }
    }

    [Token(Token = "0x1700017A")]
    public float Radius
    {
        [Token(Token = "0x6000370")]
        [Address(RVA = "0x78D420", Offset = "0x78BE20", VA = "0x18078D420")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000370 token=0x6000370 RVA=0x78D420"); }
    }

    [Token(Token = "0x1700017B")]
    public Vector2 ShapeRadius
    {
        [Token(Token = "0x6000371")]
        [Address(RVA = "0xF03D50", Offset = "0xF02750", VA = "0x180F03D50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000371 token=0x6000371 RVA=0xF03D50"); }
    }

    [Token(Token = "0x1700017C")]
    public float Falloff
    {
        [Token(Token = "0x6000372")]
        [Address(RVA = "0xA6F990", Offset = "0xA6E390", VA = "0x180A6F990")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000372 token=0x6000372 RVA=0xA6F990"); }
    }

    [Token(Token = "0x6000373")]
    [Address(RVA = "0x4A202C0", Offset = "0x4A1ECC0", VA = "0x184A202C0", Slot = "6")]
    protected override FrostbiteEffect CreateInternal(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000373 token=0x6000373 RVA=0x4A202C0");
    }

    [Token(Token = "0x6000374")]
    [Address(RVA = "0x4A20440", Offset = "0x4A1EE40", VA = "0x184A20440")]
    public FrostbiteProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000374 token=0x6000374 RVA=0x4A20440");
    }
}
