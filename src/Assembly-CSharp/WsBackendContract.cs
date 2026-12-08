// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using WebSocketSharp;

[Token(Token = "0x200073B")]
public static class WsBackendContract
{
    [Token(Token = "0x60034E0")]
    [Address(RVA = "0x1C286B0", Offset = "0x1C270B0", VA = "0x181C286B0")]
    public static byte[] GetRequestWireData(WsRequestJson wsRequestJson)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034E0 token=0x60034E0 RVA=0x1C286B0");
    }

    [Token(Token = "0x60034E1")]
    [Address(RVA = "0x1C287C0", Offset = "0x1C271C0", VA = "0x181C287C0")]
    public static byte[] GetConfirmationWireData(string wsMessageId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034E1 token=0x60034E1 RVA=0x1C287C0");
    }

    [Token(Token = "0x60034E2")]
    [Address(RVA = "0x1C288C0", Offset = "0x1C272C0", VA = "0x181C288C0")]
    public static bool TryParseMessage(
        MessageEventArgs e,
        out WsWireMessageType messageType,
        out string trackingId,
        out string payloadType,
        out string payload
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034E2 token=0x60034E2 RVA=0x1C288C0");
    }

    [Token(Token = "0x60034E3")]
    [Address(RVA = "0x1C28A90", Offset = "0x1C27490", VA = "0x181C28A90")]
    public static bool TryParseMessage(
        byte[] rawData,
        out WsWireMessageType messageType,
        out string trackingId,
        out string payloadType,
        out string payload
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034E3 token=0x60034E3 RVA=0x1C28A90");
    }

    [Token(Token = "0x60034E4")]
    [Address(RVA = "0x1C29080", Offset = "0x1C27A80", VA = "0x181C29080")]
    private static bool TryParseMessageFailed(
        out WsWireMessageType messageType,
        out string trackingId,
        out string payloadType,
        out string payload
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034E4 token=0x60034E4 RVA=0x1C29080");
    }
}
