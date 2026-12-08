// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x2000733")]
public class ResponseData : IDisposable
{
    [Token(Token = "0x4002AF2")]
    [FieldOffset(Offset = "0x10")]
    public int responseCode;

    [Token(Token = "0x4002AF3")]
    [FieldOffset(Offset = "0x18")]
    public Dictionary<string, string> responseHeaders;

    [Token(Token = "0x4002AF4")]
    [FieldOffset(Offset = "0x20")]
    public byte[] responseData;

    [Token(Token = "0x4002AF5")]
    [FieldOffset(Offset = "0x28")]
    public int responseDataLength;

    [Token(Token = "0x4002AF6")]
    [FieldOffset(Offset = "0x30")]
    public string errorText;

    [Token(Token = "0x60034C7")]
    [Address(RVA = "0x1C25D40", Offset = "0x1C24740", VA = "0x181C25D40")]
    public ResponseData(
        int code,
        string error,
        Dictionary<string, string> headers,
        byte[] data,
        int dataLength,
        bool takeDataOwnership = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034C7 token=0x60034C7 RVA=0x1C25D40");
    }

    [Token(Token = "0x60034C8")]
    [Address(RVA = "0x1C25F40", Offset = "0x1C24940", VA = "0x181C25F40")]
    public ResponseData(string error, int code = 0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034C8 token=0x60034C8 RVA=0x1C25F40");
    }

    [Token(Token = "0x60034C9")]
    [Address(RVA = "0x1C26040", Offset = "0x1C24A40", VA = "0x181C26040", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060034C9 token=0x60034C9 RVA=0x1C26040");
    }
}
