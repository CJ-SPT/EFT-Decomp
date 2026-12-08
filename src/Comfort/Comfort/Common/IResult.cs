// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace Comfort.Common;

[Token(Token = "0x2000017")]
public interface IResult
{
    [Token(Token = "0x1700000A")]
    string Error
    {
        [Token(Token = "0x6000071")]
        get;
    }

    [Token(Token = "0x1700000B")]
    int ErrorCode
    {
        [Token(Token = "0x6000072")]
        get;
    }

    [Token(Token = "0x1700000C")]
    bool Failed
    {
        [Token(Token = "0x6000073")]
        get;
    }

    [Token(Token = "0x1700000D")]
    bool Succeed
    {
        [Token(Token = "0x6000074")]
        get;
    }
}
