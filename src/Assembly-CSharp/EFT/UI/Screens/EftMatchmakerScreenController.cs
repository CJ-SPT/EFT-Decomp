// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.UI.Matchmaker;
using Il2CppDummyDll;

namespace EFT.UI.Screens;

[Token(Token = "0x2003DAD")]
public abstract class EftMatchmakerScreenController<TController, TScreen> : EftSequenceScreenController<TController, TScreen>
    where TController : EftMatchmakerScreenController<TController, TScreen>
    where TScreen : EftScreen<TController, TScreen>
{
    [Token(Token = "0x4013ECB")]
    [FieldOffset(Offset = "0x0")]
    private static readonly EEftScreenType[] MATCHMAKER_SCREENS;

    [Token(Token = "0x4013ECC")]
    [FieldOffset(Offset = "0x0")]
    public readonly MatchmakerPlayersController MatchmakerPlayersController;

    [Token(Token = "0x4013ECD")]
    [FieldOffset(Offset = "0x0")]
    public readonly EGameMode gameMode;

    [Token(Token = "0x4013ECE")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action m_OnShowReadyScreen;

    [Token(Token = "0x17003B3C")]
    protected override EStateSwitcher TaskBarButtonsAvailability
    {
        [Token(Token = "0x60176E3")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176E3 token=0x60176E3 RVA=unavailable"); }
    }

    [Token(Token = "0x140004B0")]
    public event Action OnShowReadyScreen
    {
        [Token(Token = "0x60176E4")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176E4 token=0x60176E4 RVA=unavailable"); }
        [Token(Token = "0x60176E5")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176E5 token=0x60176E5 RVA=unavailable"); }
    }

    [Token(Token = "0x60176E6")]
    protected EftMatchmakerScreenController(MatchmakerPlayersController matchmakerPlayersController, EGameMode gameMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176E6 token=0x60176E6 RVA=unavailable");
    }

    [Token(Token = "0x60176E7")]
    protected override void CloseAction(bool moveForward)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176E7 token=0x60176E7 RVA=unavailable");
    }

    [Token(Token = "0x60176E8")]
    internal void ShowReadyScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176E8 token=0x60176E8 RVA=unavailable");
    }

    [Token(Token = "0x60176E9")]
    private void ExitFromMatchmaker()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176E9 token=0x60176E9 RVA=unavailable");
    }

    [Token(Token = "0x60176EA")]
    static EftMatchmakerScreenController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176EA token=0x60176EA RVA=unavailable");
    }
}
