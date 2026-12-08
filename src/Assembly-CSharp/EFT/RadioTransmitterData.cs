// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x20018F6")]
public struct RadioTransmitterData
{
    [Token(Token = "0x40093F9")]
    [FieldOffset(Offset = "0x0")]
    public string PlayerProfileIDForSend;

    [Token(Token = "0x40093FA")]
    [FieldOffset(Offset = "0x8")]
    public int PlayerID;

    [Token(Token = "0x40093FB")]
    [FieldOffset(Offset = "0xC")]
    public bool IsEncoded;

    [Token(Token = "0x40093FC")]
    [FieldOffset(Offset = "0x10")]
    public RadioTransmitterStatus Status;

    [Token(Token = "0x40093FD")]
    [FieldOffset(Offset = "0x14")]
    public bool IsAgressor;
}
