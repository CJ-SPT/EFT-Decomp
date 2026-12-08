// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003B0A")]
[CreateAssetMenu(fileName = "New PocketMapConfig", menuName = "Scriptable objects/PocketMapConfig")]
public class PocketMapConfig : ScriptableObject
{
    [Serializable]
    [Token(Token = "0x2003B0B")]
    public struct TileInfo
    {
        [Token(Token = "0x40130E7")]
        [FieldOffset(Offset = "0x0")]
        public Texture Tile;

        [Token(Token = "0x40130E8")]
        [FieldOffset(Offset = "0x8")]
        public int X;

        [Token(Token = "0x40130E9")]
        [FieldOffset(Offset = "0xC")]
        public int Y;

        [Token(Token = "0x40130EA")]
        [FieldOffset(Offset = "0x10")]
        public int Scale;
    }

    [Token(Token = "0x40130E4")]
    [FieldOffset(Offset = "0x18")]
    public int ScalePreset;

    [Token(Token = "0x40130E5")]
    [FieldOffset(Offset = "0x20")]
    public Texture[] Textures;

    [Token(Token = "0x40130E6")]
    [FieldOffset(Offset = "0x28")]
    public TileInfo[] Tiles;

    [Token(Token = "0x60167E5")]
    [Address(RVA = "0x166DB80", Offset = "0x166C580", VA = "0x18166DB80")]
    public Texture GetTexture(int x, int y, int scale)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167E5 token=0x60167E5 RVA=0x166DB80");
    }

    [Token(Token = "0x60167E6")]
    [Address(RVA = "0x166DC10", Offset = "0x166C610", VA = "0x18166DC10")]
    public void ConvertTexturesToTiles()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167E6 token=0x60167E6 RVA=0x166DC10");
    }

    [Token(Token = "0x60167E7")]
    [Address(RVA = "0x9624C0", Offset = "0x960EC0", VA = "0x1809624C0")]
    public PocketMapConfig()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167E7 token=0x60167E7 RVA=0x9624C0");
    }
}
