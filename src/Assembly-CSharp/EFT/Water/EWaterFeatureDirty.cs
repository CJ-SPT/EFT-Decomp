// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.Water;

[Token(Token = "0x200222C")]
[Flags]
public enum EWaterFeatureDirty
{
    [Token(Token = "0x400C4A2")]
    None = 0,

    [Token(Token = "0x400C4A3")]
    PropertiesChanged = 1,

    [Token(Token = "0x400C4A4")]
    GraphicsSettingsChanged = 2,

    [Token(Token = "0x400C4A5")]
    OpticSightChanged = 4,

    [Token(Token = "0x400C4A6")]
    InitialRender = 8,

    [Token(Token = "0x400C4A7")]
    DrawingResultsChanged = 0x10,
}
