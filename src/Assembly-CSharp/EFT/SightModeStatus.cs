// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using BitPacking;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001B52")]
public struct SightModeStatus
{
    [Token(Token = "0x4009F0F")]
    [FieldOffset(Offset = "0x0")]
    public string Id;

    [Token(Token = "0x4009F10")]
    [FieldOffset(Offset = "0x8")]
    public int SelectedMode;

    [Token(Token = "0x4009F11")]
    [FieldOffset(Offset = "0xC")]
    public int ScopeIndexInsideSight;

    [Token(Token = "0x4009F12")]
    [FieldOffset(Offset = "0x10")]
    public int ScopeCalibrationIndex;

    [Token(Token = "0x600B292")]
    [Address(RVA = "0x833980", Offset = "0x832380", VA = "0x180833980")]
    public static void Serialize(IBitStream stream, ref SightModeStatus tacticalComboStatus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B292 token=0x600B292 RVA=0x833980");
    }
}
