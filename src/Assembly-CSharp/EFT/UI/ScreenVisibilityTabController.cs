// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x2003B44")]
public sealed class ScreenVisibilityTabController<TContent> : ITabController
    where TContent : IShowable
{
    [Token(Token = "0x40131D4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly TContent _screen;

    [Token(Token = "0x40131D5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly Action<TContent> _showAction;

    [Token(Token = "0x40131D6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly Action<TContent> _hideAction;

    [Token(Token = "0x60168B3")]
    public ScreenVisibilityTabController(TContent screen, Action<TContent> showAction, [Optional] Action<TContent> hideAction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060168B3 token=0x60168B3 RVA=unavailable");
    }

    [Token(Token = "0x60168B4")]
    public void Show()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060168B4 token=0x60168B4 RVA=unavailable");
    }

    [Token(Token = "0x60168B5")]
    public Task<bool> TryHide()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060168B5 token=0x60168B5 RVA=unavailable");
    }
}
