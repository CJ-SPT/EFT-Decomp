// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Threading.Tasks;
using Il2CppDummyDll;

namespace EFT.UI.Screens;

[Token(Token = "0x2003DCA")]
public interface IScreenManager
{
    [Token(Token = "0x17003B65")]
    Enum CurrentScreenType
    {
        [Token(Token = "0x6017797")]
        get;
    }

    [Token(Token = "0x6017798")]
    Task<bool> CloseAllScreens(bool forced);

    [Token(Token = "0x6017799")]
    void CloseAllScreensForced();
}
