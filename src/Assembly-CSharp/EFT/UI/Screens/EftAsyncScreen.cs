// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Threading.Tasks;
using Il2CppDummyDll;

namespace EFT.UI.Screens;

[Token(Token = "0x2003DB1")]
public abstract class EftAsyncScreen<TController, TScreen> : EftScreen<TController, TScreen>
    where TController : EftAsyncScreenController<TController, TScreen>
    where TScreen : EftAsyncScreen<TController, TScreen>
{
    [Token(Token = "0x60176F2")]
    public override void Show(TController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176F2 token=0x60176F2 RVA=unavailable");
    }

    [Token(Token = "0x60176F3")]
    public abstract Task ShowAsync(TController controller);

    [Token(Token = "0x60176F4")]
    protected EftAsyncScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176F4 token=0x60176F4 RVA=unavailable");
    }
}
