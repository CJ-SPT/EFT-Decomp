// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace Comfort.Net;

[Token(Token = "0x200000D")]
public interface IValidator
{
    [Token(Token = "0x17000014")]
    ConnectionValidatorStatus Status
    {
        [Token(Token = "0x6000049")]
        get;
    }

    [Token(Token = "0x600004A")]
    void Approve(ConnectionAcceptor acceptor);

    [Token(Token = "0x600004B")]
    void Reject(ErrorCode code);

    [Token(Token = "0x600004C")]
    void Ban();
}
