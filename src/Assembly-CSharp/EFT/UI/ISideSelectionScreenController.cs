// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.UI.Screens;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x200379A")]
public interface ISideSelectionScreenController
{
    [Token(Token = "0x170037AA")]
    Profile BearProfile
    {
        [Token(Token = "0x6015537")]
        get;
    }

    [Token(Token = "0x170037AB")]
    Profile UsecProfile
    {
        [Token(Token = "0x6015538")]
        get;
    }

    [Token(Token = "0x170037AC")]
    CreateProfileOperation.PreliminaryProfileData ProfileData
    {
        [Token(Token = "0x6015539")]
        get;
    }

    [Token(Token = "0x170037AD")]
    IClientSession Session
    {
        [Token(Token = "0x601553A")]
        get;
    }

    [Token(Token = "0x170037AE")]
    bool CanCancel
    {
        [Token(Token = "0x601553B")]
        get;
    }

    [Token(Token = "0x170037AF")]
    string ReservedNickname
    {
        [Token(Token = "0x601553C")]
        get;
    }

    [Token(Token = "0x14000433")]
    event Action Closed;

    [Token(Token = "0x14000434")]
    event Action OnBackRequested;

    [Token(Token = "0x14000435")]
    event Action<string> OnNickNameSubmitted;

    [Token(Token = "0x14000436")]
    event Action<ENicknameError> OnNicknameError;

    [Token(Token = "0x14000437")]
    event Action OnShowNextScreen;

    [Token(Token = "0x601553D")]
    void ShowNextScreen();

    [Token(Token = "0x601553E")]
    void ShowScreen(EScreenState state);

    [Token(Token = "0x601553F")]
    void BackRequested();

    [Token(Token = "0x6015540")]
    void SubmitNickname(string reservedNickname);

    [Token(Token = "0x6015541")]
    void ShowNicknameError(ENicknameError error);
}
