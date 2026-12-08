// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT.Interactive;

[Token(Token = "0x2003511")]
public interface IExfiltrationRequirement
{
    [Token(Token = "0x6014542")]
    bool Met(Player player, ExfiltrationPoint point);

    [Token(Token = "0x6014543")]
    void Enter(Player player, ExfiltrationPoint point);

    [Token(Token = "0x6014544")]
    void Exit(Player player, ExfiltrationPoint point);

    [Token(Token = "0x6014545")]
    void Start(ExfiltrationPoint point);

    [Token(Token = "0x6014546")]
    void OnDestroy();
}
