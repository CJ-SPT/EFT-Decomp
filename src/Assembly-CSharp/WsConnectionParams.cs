// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Threading.Tasks;
using Il2CppDummyDll;

[Token(Token = "0x200073C")]
internal struct WsConnectionParams
{
    [Token(Token = "0x4002B15")]
    [FieldOffset(Offset = "0x0")]
    public string EndpointUrl;

    [Token(Token = "0x4002B16")]
    [FieldOffset(Offset = "0x8")]
    public string TokenB64;

    [Token(Token = "0x4002B17")]
    [FieldOffset(Offset = "0x10")]
    public float KeepAliveInterval;

    [Token(Token = "0x4002B18")]
    [FieldOffset(Offset = "0x18")]
    public float[] ConfirmationTimeouts;

    [Token(Token = "0x4002B19")]
    [FieldOffset(Offset = "0x20")]
    public Action ActionOnReconnect;

    [Token(Token = "0x4002B1A")]
    [FieldOffset(Offset = "0x28")]
    public Func<Task> OnReconnectAttemptAsync;
}
