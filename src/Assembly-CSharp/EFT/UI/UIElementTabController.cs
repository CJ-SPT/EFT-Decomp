// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Threading.Tasks;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x2003B42")]
public abstract class UIElementTabController<TContent> : ITabController
    where TContent : IUIElement
{
    [Token(Token = "0x40131D2")]
    [FieldOffset(Offset = "0x0")]
    protected readonly TContent Content;

    [Token(Token = "0x60168AD")]
    protected UIElementTabController(TContent content)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060168AD token=0x60168AD RVA=unavailable");
    }

    [Token(Token = "0x60168AE")]
    public abstract void Show();

    [Token(Token = "0x60168AF")]
    public virtual Task<bool> TryHide()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060168AF token=0x60168AF RVA=unavailable");
    }
}
