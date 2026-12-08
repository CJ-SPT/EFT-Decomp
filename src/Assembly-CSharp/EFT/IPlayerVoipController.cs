// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.Binding;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2002132")]
public interface IPlayerVoipController
{
    [Token(Token = "0x17001ED0")]
    BindableState<EVoipControllerStatus> Status
    {
        [Token(Token = "0x600D6E1")]
        get;
    }

    [Token(Token = "0x17001ED1")]
    BindableState<bool> HasInteraction
    {
        [Token(Token = "0x600D6E2")]
        get;
    }

    [Token(Token = "0x17001ED2")]
    BindableState<bool> TalkDetected
    {
        [Token(Token = "0x600D6E3")]
        get;
    }

    [Token(Token = "0x17001ED3")]
    TimeSpan TimeToNextStatus
    {
        [Token(Token = "0x600D6E4")]
        get;
    }

    [Token(Token = "0x14000275")]
    event Action AbuseNotification;

    [Token(Token = "0x600D6E5")]
    EVoipControllerStatus ToggleTalk();

    [Token(Token = "0x600D6E6")]
    EVoipControllerStatus StopTalk();

    [Token(Token = "0x600D6E7")]
    void ReportAbuse();

    [Token(Token = "0x600D6E8")]
    void ForceMuteVoIP(bool enable);
}
