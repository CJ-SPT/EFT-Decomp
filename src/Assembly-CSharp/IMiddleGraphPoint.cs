// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x2000292")]
public interface IMiddleGraphPoint : IMiddleGraphPointIncome, IAICorePointLink
{
    [Token(Token = "0x170003E0")]
    int CorePointId
    {
        [Token(Token = "0x6000EF8")]
        get;
    }

    [Token(Token = "0x170003E1")]
    IReadOnlyList<MiddleGraphWay> OutgoingWays
    {
        [Token(Token = "0x6000EF9")]
        get;
    }
}
