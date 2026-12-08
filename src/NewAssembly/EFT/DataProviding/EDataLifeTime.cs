// Original NewAssembly declaration; native contract: evidence/data-provider-native.json.

using Il2CppDummyDll;

namespace EFT.DataProviding;

[Token(Token = "0x2000006")]
public enum EDataLifeTime
{
    [Token(Token = "0x400000C")]
    ApplicationLifecycle = 0,

    [Token(Token = "0x400000D")]
    Raid = 1,
}
