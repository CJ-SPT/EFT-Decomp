// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.UI.Screens;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x2003975")]
public interface ILoginScreenController
{
    [Token(Token = "0x170038FC")]
    string Login
    {
        [Token(Token = "0x6015F93")]
        get;
    }

    [Token(Token = "0x170038FD")]
    string Password
    {
        [Token(Token = "0x6015F94")]
        get;
    }

    [Token(Token = "0x170038FE")]
    bool SavePassword
    {
        [Token(Token = "0x6015F95")]
        get;
    }

    [Token(Token = "0x170038FF")]
    QueueScreen QueueScreen
    {
        [Token(Token = "0x6015F96")]
        get;
    }

    [Token(Token = "0x14000467")]
    event Action OnRestore;

    [Token(Token = "0x14000468")]
    event Action<string, string, bool, Action<string, double>> OnLogin;

    [Token(Token = "0x6015F97")]
    void LogIn(string login, string password, bool savePassword, Action<string, double> onError);

    [Token(Token = "0x6015F98")]
    void ShowScreen(EScreenState state);

    [Token(Token = "0x6015F99")]
    void SetNextButtonStatus(bool active);
}
