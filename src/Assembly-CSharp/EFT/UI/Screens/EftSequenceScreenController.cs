// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.UI.Screens;

[Token(Token = "0x2003DAF")]
public abstract class EftSequenceScreenController<TController, TScreen> : EftScreenManager.EftScreenController<TController, TScreen>
    where TController : EftSequenceScreenController<TController, TScreen>
    where TScreen : BaseScreen<TController, TScreen, EEftScreenType>
{
    [Token(Token = "0x4013ED0")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action m_OnShowNextScreen;

    [Token(Token = "0x140004B1")]
    public event Action OnShowNextScreen
    {
        [Token(Token = "0x60176EC")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176EC token=0x60176EC RVA=unavailable"); }
        [Token(Token = "0x60176ED")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176ED token=0x60176ED RVA=unavailable"); }
    }

    [Token(Token = "0x60176EE")]
    public void ShowNextScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176EE token=0x60176EE RVA=unavailable");
    }

    [Token(Token = "0x60176EF")]
    protected EftSequenceScreenController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176EF token=0x60176EF RVA=unavailable");
    }
}
