// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.UI.Screens;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x20037C1")]
public interface IWelcomeScreenController
{
    [Token(Token = "0x170037CF")]
    ILocalizationLoader LocalizationLoader
    {
        [Token(Token = "0x601561F")]
        get;
    }

    [Token(Token = "0x14000443")]
    event Action OnShowNextScreen;

    [Token(Token = "0x6015620")]
    void ShowNextScreen();

    [Token(Token = "0x6015621")]
    void ShowScreen(EScreenState state);
}
