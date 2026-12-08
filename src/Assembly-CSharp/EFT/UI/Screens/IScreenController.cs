// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Threading.Tasks;
using Il2CppDummyDll;

namespace EFT.UI.Screens;

[Token(Token = "0x2003DBF")]
public interface IScreenController<T>
    where T : struct, Enum
{
    [Token(Token = "0x17003B4C")]
    bool Closed
    {
        [Token(Token = "0x6017728")]
        get;
    }

    [Token(Token = "0x17003B4D")]
    T ScreenType
    {
        [Token(Token = "0x6017729")]
        get;
    }

    [Token(Token = "0x601772A")]
    Task<bool> TryCloseScreen();
}
