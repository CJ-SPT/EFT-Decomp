// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.UI.Screens;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x2003CAB")]
public interface IValidateDeviceIdScreenController
{
    [Token(Token = "0x1400049F")]
    event Action<string> OnValidateDeviceId;

    [Token(Token = "0x60170F5")]
    void ValidateDeviceId(string deviceId);

    [Token(Token = "0x60170F6")]
    void ShowScreen(EScreenState queued);

    [Token(Token = "0x60170F9")]
    void CloseScreen();

    [Token(Token = "0x60170FA")]
    void ErrorShow(string resultError);
}
