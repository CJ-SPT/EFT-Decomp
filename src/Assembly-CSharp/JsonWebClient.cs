// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Net;
using Il2CppDummyDll;

[Token(Token = "0x20009D7")]
public class JsonWebClient : WebClient
{
    [Token(Token = "0x40038F4")]
    [FieldOffset(Offset = "0x98")]
    public int Timeout;

    [Token(Token = "0x40038F5")]
    [FieldOffset(Offset = "0x9C")]
    public bool ZipTraffic;

    [Token(Token = "0x600468F")]
    [Address(RVA = "0x1DBE1F0", Offset = "0x1DBCBF0", VA = "0x181DBE1F0")]
    public JsonWebClient()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600468F token=0x600468F RVA=0x1DBE1F0");
    }

    [Token(Token = "0x6004690")]
    [Address(RVA = "0x1DBE340", Offset = "0x1DBCD40", VA = "0x181DBE340", Slot = "14")]
    protected override WebRequest GetWebRequest(Uri address)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004690 token=0x6004690 RVA=0x1DBE340");
    }

    [Token(Token = "0x6004691")]
    [Address(RVA = "0x1DBE390", Offset = "0x1DBCD90", VA = "0x181DBE390")]
    public string UploadString(string address, string data, string method = "POST")
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004691 token=0x6004691 RVA=0x1DBE390");
    }

    [Token(Token = "0x6004692")]
    [Address(RVA = "0x1DBE520", Offset = "0x1DBCF20", VA = "0x181DBE520")]
    public new string DownloadString(string address)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004692 token=0x6004692 RVA=0x1DBE520");
    }

    [Token(Token = "0x6004693")]
    public T ParseDataFromJson<T>(string json)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004693 token=0x6004693 RVA=unavailable");
    }

    [Token(Token = "0x6004694")]
    [Address(RVA = "0x1DBE670", Offset = "0x1DBD070", VA = "0x181DBE670")]
    public int ParseErrorCodeFromJson(string json)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004694 token=0x6004694 RVA=0x1DBE670");
    }
}
