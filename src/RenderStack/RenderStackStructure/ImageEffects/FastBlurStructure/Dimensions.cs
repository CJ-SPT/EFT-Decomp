// NATIVE-BACKED GAME DECLARATION. Original blur dimensions and values retained.
// Evidence: evidence/renderstack-blur-chain-recovery.json; evidence/renderstack-blur-chain-native.json.

using Il2CppDummyDll;

namespace RenderStackStructure.ImageEffects.FastBlurStructure;

[Token(Token = "0x200008E")]
public enum Dimensions
{
    [Token(Token = "0x400043E")]
    _128 = 0x80,

    [Token(Token = "0x400043F")]
    _256 = 0x100,

    [Token(Token = "0x4000440")]
    _512 = 0x200,

    [Token(Token = "0x4000441")]
    _1024 = 0x400,

    [Token(Token = "0x4000442")]
    _2048 = 0x800,
}
