// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Dialogs;
using Il2CppDummyDll;

namespace EFT.UI.Screens;

[Token(Token = "0x2003DAE")]
public abstract class EftDialogScreenController<TController, TScreen> : EftScreenManager.EftScreenController<TController, TScreen>
    where TController : EftDialogScreenController<TController, TScreen>
    where TScreen : EftScreen<TController, TScreen>
{
    [Token(Token = "0x4013ECF")]
    [FieldOffset(Offset = "0x0")]
    public readonly ClientDialogController DialogController;

    [Token(Token = "0x60176EB")]
    protected EftDialogScreenController(ClientDialogController dialogController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176EB token=0x60176EB RVA=unavailable");
    }
}
