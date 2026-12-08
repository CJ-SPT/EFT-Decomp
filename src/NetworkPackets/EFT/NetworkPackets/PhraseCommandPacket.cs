// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT.NetworkPackets;

[Token(Token = "0x200001E")]
public struct PhraseCommandPacket
{
    [Token(Token = "0x400009A")]
    [FieldOffset(Offset = "0x0")]
    public bool HasPhrase;

    [Token(Token = "0x400009B")]
    [FieldOffset(Offset = "0x4")]
    public int PhraseId;

    [Token(Token = "0x400009C")]
    [FieldOffset(Offset = "0x8")]
    public EPhraseTrigger PhraseCommand;
}
