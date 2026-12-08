// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace Comfort.Net.Monitoring;

[Token(Token = "0x2000028")]
public interface INetClientMonitor
{
    [Token(Token = "0x1700001C")]
    ConnectionPerformance ConnectionPerformance
    {
        [Token(Token = "0x60000A3")]
        get;
    }

    [Token(Token = "0x1700001D")]
    NetClientPerformance Performance
    {
        [Token(Token = "0x60000A4")]
        get;
    }

    [Token(Token = "0x1700001E")]
    NetLog NetLog
    {
        [Token(Token = "0x60000A5")]
        get;
    }
}
