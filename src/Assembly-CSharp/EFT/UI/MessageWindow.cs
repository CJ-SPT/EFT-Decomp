// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InputSystem;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x2003CCB")]
public sealed class MessageWindow : BaseMessageWindow
{
    [Token(Token = "0x4013A37")]
    [FieldOffset(Offset = "0xF8")]
    private ECursorResult _shouldShowCursor;

    [Token(Token = "0x60171C6")]
    [Address(RVA = "0x176CA40", Offset = "0x176B440", VA = "0x18176CA40")]
    public DialogWindowContext Show(
        string title,
        string message,
        bool canShowCloseButton,
        float time = 0f,
        bool showCursor = false,
        bool exitActsAsAccept = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171C6 token=0x60171C6 RVA=0x176CA40");
    }

    [Token(Token = "0x60171C7")]
    [Address(RVA = "0x176CA80", Offset = "0x176B480", VA = "0x18176CA80", Slot = "12")]
    protected override void TranslateAxes(ref float[] axes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171C7 token=0x60171C7 RVA=0x176CA80");
    }

    [Token(Token = "0x60171C8")]
    [Address(RVA = "0x729B70", Offset = "0x728570", VA = "0x180729B70", Slot = "13")]
    protected override ECursorResult ShouldLockCursor()
    {
        // Reimplemented token=0x060171C8 nativeRVA=0x729B70.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._shouldShowCursor;
    }

    [Token(Token = "0x60171C9")]
    [Address(RVA = "0x14D7640", Offset = "0x14D6040", VA = "0x1814D7640")]
    public MessageWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171C9 token=0x60171C9 RVA=0x14D7640");
    }
}
