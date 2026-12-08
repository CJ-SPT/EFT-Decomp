// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace RenderStackStructure.WaterStructure.Logic;

[Token(Token = "0x2000113")]
[Flags]
public enum EFeatureDirty
{
    [Token(Token = "0x40008AA")]
    None = 0,

    [Token(Token = "0x40008AB")]
    PropertiesChanged = 1,

    [Token(Token = "0x40008AC")]
    GraphicsSettingsChanged = 2,

    [Token(Token = "0x40008AD")]
    OpticSightChanged = 4,

    [Token(Token = "0x40008AE")]
    InitialRender = 8,

    [Token(Token = "0x40008AF")]
    DrawingResultsChanged = 0x10,
}
