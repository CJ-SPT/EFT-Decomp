// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.BinarySerialization;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Serializable]
[Token(Token = "0x2002D96")]
[GenerateBinarySerialization]
public class MapMarker
{
    [Token(Token = "0x400F524")]
    [FieldOffset(Offset = "0x10")]
    public MapMarkerType Type;

    [Token(Token = "0x400F525")]
    [FieldOffset(Offset = "0x14")]
    public int X;

    [Token(Token = "0x400F526")]
    [FieldOffset(Offset = "0x18")]
    public int Y;

    [Token(Token = "0x400F527")]
    [FieldOffset(Offset = "0x20")]
    public string Note;

    [NonSerialized]
    [Token(Token = "0x400F528")]
    public const int CHARACTER_LIMIT = 75;

    [Token(Token = "0x6011997")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public MapMarker()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011997 token=0x6011997 RVA=0x6C2000");
    }

    [Token(Token = "0x6011998")]
    [Address(RVA = "0x10711A0", Offset = "0x106FBA0", VA = "0x1810711A0")]
    public MapMarker(MapMarkerType type, int x, int y, string note)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011998 token=0x6011998 RVA=0x10711A0");
    }

    [Token(Token = "0x6011999")]
    [Address(RVA = "0x1071210", Offset = "0x106FC10", VA = "0x181071210")]
    public void CopyFieldsFrom(MapMarker marker)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011999 token=0x6011999 RVA=0x1071210");
    }
}
