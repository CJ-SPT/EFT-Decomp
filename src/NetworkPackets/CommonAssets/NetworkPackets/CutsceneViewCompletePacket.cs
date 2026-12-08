// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace CommonAssets.NetworkPackets;

[Token(Token = "0x2000004")]
public struct CutsceneViewCompletePacket
{
    [Token(Token = "0x4000002")]
    [FieldOffset(Offset = "0x0")]
    public string CutsceneID;

    [Token(Token = "0x4000003")]
    [FieldOffset(Offset = "0x8")]
    public int CutsceneProcessId;

    [Token(Token = "0x4000004")]
    [FieldOffset(Offset = "0xC")]
    public int PlayerID;
}
