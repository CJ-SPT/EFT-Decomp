// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

[Token(Token = "0x200096D")]
public interface ISeasonsController : IDisposable
{
    [Token(Token = "0x17000AEE")]
    ESeason Season
    {
        [Token(Token = "0x6004442")]
        get;
    }

    [Token(Token = "0x17000AEF")]
    ESeasonStatus Status
    {
        [Token(Token = "0x6004443")]
        get;
    }

    [Token(Token = "0x140000C9")]
    event Action<ESeasonStatus> StatusChangedEvent;
}
