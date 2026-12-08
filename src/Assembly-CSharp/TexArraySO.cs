// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Sirenix.OdinInspector;
using UnityEngine;

[Token(Token = "0x2000E3E")]
[CreateAssetMenu(fileName = "TextureArray", menuName = "Scriptable objects/TextureArray")]
[PreferBinarySerialization]
public class TexArraySO : ScriptableObject
{
    [Token(Token = "0x40056E4")]
    [FieldOffset(Offset = "0x18")]
    [Delayed]
    [SerializeField]
    private int _width;

    [Token(Token = "0x40056E5")]
    [FieldOffset(Offset = "0x1C")]
    [Delayed]
    [SerializeField]
    private int _height;

    [Token(Token = "0x40056E6")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private TextureFormat _format;

    [Token(Token = "0x40056E7")]
    [FieldOffset(Offset = "0x24")]
    [SerializeField]
    private bool _mips;

    [Token(Token = "0x40056E8")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Texture2D[] _textures;

    [Token(Token = "0x40056E9")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    [HideInInspector]
    private Texture2DArray _textureArray;

    [Token(Token = "0x40056EA")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    [HideInInspector]
    private bool _hadMips;

    [Token(Token = "0x60060DC")]
    [Address(RVA = "0x2022420", Offset = "0x2020E20", VA = "0x182022420")]
    private static void FillWith(Texture2DArray textureArray, Texture2D[] textures)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060DC token=0x60060DC RVA=0x2022420");
    }

    [Token(Token = "0x60060DD")]
    [Address(RVA = "0x20225F0", Offset = "0x2020FF0", VA = "0x1820225F0")]
    private static Color32[] GetColorsFromUnreadableTexture(Texture2D texture, int width, int height)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060DD token=0x60060DD RVA=0x20225F0");
    }

    [Token(Token = "0x60060DE")]
    [Address(RVA = "0x2022A60", Offset = "0x2021460", VA = "0x182022A60")]
    private bool ValidateTextures(Texture2D[] textures, ref string errorMessage, ref InfoMessageType? messageType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060DE token=0x60060DE RVA=0x2022A60");
    }

    [Token(Token = "0x60060DF")]
    [Address(RVA = "0x2022C90", Offset = "0x2021690", VA = "0x182022C90")]
    private bool ValidateTexturesWarnings(Texture2D[] textures, ref string errorMessage, ref InfoMessageType? messageType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060DF token=0x60060DF RVA=0x2022C90");
    }

    [Token(Token = "0x60060E0")]
    [Address(RVA = "0x2022E20", Offset = "0x2021820", VA = "0x182022E20")]
    public TexArraySO()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060E0 token=0x60060E0 RVA=0x2022E20");
    }
}
