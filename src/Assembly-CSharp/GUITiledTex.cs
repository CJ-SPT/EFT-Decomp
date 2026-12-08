// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000EAF")]
internal class GUITiledTex
{
    [Token(Token = "0x4005AFC")]
    [FieldOffset(Offset = "0x10")]
    private Texture _texture;

    [Token(Token = "0x4005AFD")]
    [FieldOffset(Offset = "0x18")]
    private Rect _screenPos;

    [Token(Token = "0x4005AFE")]
    [FieldOffset(Offset = "0x28")]
    private Rect UvPos;

    [Token(Token = "0x4005AFF")]
    [FieldOffset(Offset = "0x38")]
    private float _scale;

    [Token(Token = "0x4005B00")]
    [FieldOffset(Offset = "0x3C")]
    public bool HorTile;

    [Token(Token = "0x4005B01")]
    [FieldOffset(Offset = "0x3D")]
    public bool VerTile;

    [Token(Token = "0x17000F6E")]
    public Texture Texture
    {
        [Token(Token = "0x60063E4")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get
        {
            // Reimplemented token=0x060063E4 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._texture;
        }
        [Token(Token = "0x60063E5")]
        [Address(RVA = "0x20702E0", Offset = "0x206ECE0", VA = "0x1820702E0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060063E5 token=0x60063E5 RVA=0x20702E0"); }
    }

    [Token(Token = "0x60063E6")]
    [Address(RVA = "0x2070460", Offset = "0x206EE60", VA = "0x182070460")]
    public GUITiledTex(Texture texture, float scale, bool horTile = false, bool verTile = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060063E6 token=0x60063E6 RVA=0x2070460");
    }

    [Token(Token = "0x60063E7")]
    [Address(RVA = "0x20705D0", Offset = "0x206EFD0", VA = "0x1820705D0")]
    private void UpdateSize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060063E7 token=0x60063E7 RVA=0x20705D0");
    }

    [Token(Token = "0x60063E8")]
    [Address(RVA = "0x2070670", Offset = "0x206F070", VA = "0x182070670")]
    private void Culc()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060063E8 token=0x60063E8 RVA=0x2070670");
    }

    [Token(Token = "0x60063E9")]
    [Address(RVA = "0x2070790", Offset = "0x206F190", VA = "0x182070790")]
    public void Draw()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060063E9 token=0x60063E9 RVA=0x2070790");
    }
}
