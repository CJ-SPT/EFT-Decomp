// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.UI.Screens;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x20037B7")]
public interface ISetNicknameScreenController
{
    [Token(Token = "0x170037CC")]
    string ReservedNickname
    {
        [Token(Token = "0x60155EF")]
        get;
    }

    [Token(Token = "0x14000441")]
    event Action<string> OnNickNameSubmitted;

    [Token(Token = "0x14000442")]
    event Action<ENicknameError> OnNicknameError;

    [Token(Token = "0x60155F0")]
    void SubmitNickname(string reservedNickname);

    [Token(Token = "0x60155F1")]
    void ShowNicknameError(ENicknameError error);

    [Token(Token = "0x60155F2")]
    void ShowScreen(EScreenState state);
}
