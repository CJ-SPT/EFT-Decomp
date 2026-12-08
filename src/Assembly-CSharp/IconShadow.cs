// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000A9C")]
[RequireComponent(typeof(Camera))]
public class IconShadow : MonoBehaviour
{
    [Token(Token = "0x400400B")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Color _shadowColor;

    [Token(Token = "0x400400C")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Vector2 _shadowOffset;

    [Token(Token = "0x400400D")]
    [FieldOffset(Offset = "0x38")]
    private Material _shadowMaterial;

    [Token(Token = "0x400400E")]
    [FieldOffset(Offset = "0x40")]
    private Material _blitMaterial;

    [Token(Token = "0x400400F")]
    [FieldOffset(Offset = "0x48")]
    private Vector4 _textureSize;

    [Token(Token = "0x4004010")]
    [FieldOffset(Offset = "0x58")]
    private Camera _cam;

    [Token(Token = "0x4004011")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _size;

    [Token(Token = "0x4004012")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _offset;

    [Token(Token = "0x4004013")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _color;

    [Token(Token = "0x4004014")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _shadow;

    [Token(Token = "0x17000BC3")]
    private Material ShadowMaterial
    {
        [Token(Token = "0x6004AED")]
        [Address(RVA = "0x1E09940", Offset = "0x1E08340", VA = "0x181E09940")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004AED token=0x6004AED RVA=0x1E09940"); }
    }

    [Token(Token = "0x17000BC4")]
    private Material BlitMaterial
    {
        [Token(Token = "0x6004AEE")]
        [Address(RVA = "0x1E09DE0", Offset = "0x1E087E0", VA = "0x181E09DE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004AEE token=0x6004AEE RVA=0x1E09DE0"); }
    }

    [Token(Token = "0x6004AEF")]
    [Address(RVA = "0x1E0A150", Offset = "0x1E08B50", VA = "0x181E0A150")]
    public void SetTexDimension(int width, int height)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004AEF token=0x6004AEF RVA=0x1E0A150");
    }

    [Token(Token = "0x6004AF0")]
    [Address(RVA = "0x1E0A190", Offset = "0x1E08B90", VA = "0x181E0A190")]
    private void OnRenderImage(RenderTexture source, RenderTexture dest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004AF0 token=0x6004AF0 RVA=0x1E0A190");
    }

    [Token(Token = "0x6004AF1")]
    [Address(RVA = "0x1E0A660", Offset = "0x1E09060", VA = "0x181E0A660")]
    public IconShadow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004AF1 token=0x6004AF1 RVA=0x1E0A660");
    }

    [Token(Token = "0x6004AF2")]
    [Address(RVA = "0x1E0A6C0", Offset = "0x1E090C0", VA = "0x181E0A6C0")]
    static IconShadow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004AF2 token=0x6004AF2 RVA=0x1E0A6C0");
    }
}
