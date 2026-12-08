// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Collections.Generic;
using System.Threading.Tasks;
using Il2CppDummyDll;

[Token(Token = "0x2000732")]
internal interface ISender
{
    [Token(Token = "0x60034C6")]
    Task<ResponseData> WaitResponse(
        string url,
        byte[] data,
        Dictionary<string, string> headers,
        int timeoutSeconds,
        string method = "POST",
        bool headersOnly = false
    );
}
