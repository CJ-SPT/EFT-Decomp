// REIMPLEMENTED GAME SOURCE. Native-backed color grading; prior reviewed leaves retained.
// Evidence: evidence/renderstack-color-grading-recovery.json; evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace RenderStackStructure.ImageEffects.ColorCorrectionStructure;

[Token(Token = "0x20000B5")]
public enum ECorrectionMode
{
    [Token(Token = "0x400059C")]
    None,

    [Token(Token = "0x400059D")]
    Curves,

    [Token(Token = "0x400059E")]
    Lut2D,
}
