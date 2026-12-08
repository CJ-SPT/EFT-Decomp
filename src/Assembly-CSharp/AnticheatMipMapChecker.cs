// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000D2D")]
public class AnticheatMipMapChecker : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x2000D2E")]
    private class TextureChecker
    {
        [Token(Token = "0x4004DD6")]
        [FieldOffset(Offset = "0x10")]
        [SerializeField]
        public Texture2D CheckTexture;

        [Token(Token = "0x4004DD7")]
        [FieldOffset(Offset = "0x18")]
        [SerializeField]
        public float CheckValue;

        [Token(Token = "0x6005A1A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public TextureChecker()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A1A token=0x6005A1A RVA=0x6C2000");
        }
    }

    [Token(Token = "0x4004DCC")]
    [FieldOffset(Offset = "0x0")]
    public static AnticheatMipMapChecker Instance;

    [Token(Token = "0x4004DCD")]
    [FieldOffset(Offset = "0x20")]
    [HideInInspector]
    public bool IsMipMapCorrect;

    [Token(Token = "0x4004DCE")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Shader _mipMapChecker;

    [Token(Token = "0x4004DCF")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private TextureChecker textureChecker;

    [Token(Token = "0x4004DD0")]
    [FieldOffset(Offset = "0x38")]
    private Material _checkerMaterial;

    [Token(Token = "0x4004DD1")]
    [FieldOffset(Offset = "0x40")]
    private RenderTexture _checkerRenderTexture;

    [Token(Token = "0x4004DD2")]
    [FieldOffset(Offset = "0x48")]
    private Texture2D _checkerTexture2D;

    [Token(Token = "0x4004DD3")]
    [FieldOffset(Offset = "0x50")]
    private Material _material;

    [Token(Token = "0x4004DD4")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _mainTex;

    [Token(Token = "0x4004DD5")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _mapChecker;

    [Token(Token = "0x6005A11")]
    [Address(RVA = "0x1F4F4B0", Offset = "0x1F4DEB0", VA = "0x181F4F4B0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A11 token=0x6005A11 RVA=0x1F4F4B0");
    }

    [Token(Token = "0x6005A12")]
    [Address(RVA = "0x1F4F560", Offset = "0x1F4DF60", VA = "0x181F4F560")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A12 token=0x6005A12 RVA=0x1F4F560");
    }

    [Token(Token = "0x6005A13")]
    [Address(RVA = "0x1F4F700", Offset = "0x1F4E100", VA = "0x181F4F700")]
    private void CreateTexture()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A13 token=0x6005A13 RVA=0x1F4F700");
    }

    [Token(Token = "0x6005A14")]
    [Address(RVA = "0x1F4FDE0", Offset = "0x1F4E7E0", VA = "0x181F4FDE0")]
    private bool CheckMipMapCorrectness()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A14 token=0x6005A14 RVA=0x1F4FDE0");
    }

    [Token(Token = "0x6005A15")]
    [Address(RVA = "0x1F4FEB0", Offset = "0x1F4E8B0", VA = "0x181F4FEB0")]
    private void SetMipMapCheckerShaderValue(bool isMipMapCorrect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A15 token=0x6005A15 RVA=0x1F4FEB0");
    }

    [Token(Token = "0x6005A16")]
    [Address(RVA = "0x1F4FF60", Offset = "0x1F4E960", VA = "0x181F4FF60")]
    private Material GetCheckerMaterial()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A16 token=0x6005A16 RVA=0x1F4FF60");
    }

    [Token(Token = "0x6005A17")]
    [Address(RVA = "0x1F500D0", Offset = "0x1F4EAD0", VA = "0x181F500D0")]
    private void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A17 token=0x6005A17 RVA=0x1F500D0");
    }

    [Token(Token = "0x6005A18")]
    [Address(RVA = "0xC5CA40", Offset = "0xC5B440", VA = "0x180C5CA40")]
    public AnticheatMipMapChecker()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A18 token=0x6005A18 RVA=0xC5CA40");
    }

    [Token(Token = "0x6005A19")]
    [Address(RVA = "0x1F502C0", Offset = "0x1F4ECC0", VA = "0x181F502C0")]
    static AnticheatMipMapChecker()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A19 token=0x6005A19 RVA=0x1F502C0");
    }
}
