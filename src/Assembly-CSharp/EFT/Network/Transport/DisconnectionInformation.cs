// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT.Network.Transport;

[Token(Token = "0x2002D20")]
public struct DisconnectionInformation
{
    [Token(Token = "0x400F3B6")]
    [FieldOffset(Offset = "0x0")]
    public string Address;

    [Token(Token = "0x400F3B7")]
    [FieldOffset(Offset = "0x8")]
    public int Port;

    [Token(Token = "0x400F3B8")]
    [FieldOffset(Offset = "0xC")]
    public SystemReasonDisconnection Reason;
}
