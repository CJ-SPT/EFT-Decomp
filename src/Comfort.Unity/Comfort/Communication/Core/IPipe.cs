// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.IO;
using Comfort.Net;
using Il2CppDummyDll;

namespace Comfort.Communication.Core;

[Token(Token = "0x20000B4")]
public interface IPipe
{
    [Token(Token = "0x17000055")]
    ICommunicationErrorHandler ErrorHandler
    {
        [Token(Token = "0x6000377")]
        get;
    }

    [Token(Token = "0x17000056")]
    bool Closed
    {
        [Token(Token = "0x6000379")]
        get;
    }

    [Token(Token = "0x6000375")]
    BinaryWriter CreateWriter(bool unreliable);

    [Token(Token = "0x6000376")]
    CommunicationId Add(WrappedObject wrappedObject);

    [Token(Token = "0x6000378")]
    void Close(ErrorCode errorCode);
}
