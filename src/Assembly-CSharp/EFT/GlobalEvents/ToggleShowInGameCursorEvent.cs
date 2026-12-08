// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.GlobalEvents;

[Token(Token = "0x20032C9")]
public class ToggleShowInGameCursorEvent : BaseEvent
{
    [Token(Token = "0x40105FD")]
    [FieldOffset(Offset = "0x18")]
    private bool _show;

    [Token(Token = "0x17003187")]
    public bool Show
    {
        [Token(Token = "0x6013410")]
        [Address(RVA = "0x8BBC40", Offset = "0x8BA640", VA = "0x1808BBC40")]
        get
        {
            // Reimplemented token=0x06013410 nativeRVA=0x8BBC40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._show;
        }
    }

    [Token(Token = "0x6013411")]
    [Address(RVA = "0x121EF40", Offset = "0x121D940", VA = "0x18121EF40")]
    public void Invoke(bool show)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013411 token=0x6013411 RVA=0x121EF40");
    }

    [Token(Token = "0x6013412")]
    [Address(RVA = "0x8BC6C0", Offset = "0x8BB0C0", VA = "0x1808BC6C0", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013412 token=0x6013412 RVA=0x8BC6C0");
    }

    [Token(Token = "0x6013413")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ToggleShowInGameCursorEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013413 token=0x6013413 RVA=0x6C2000");
    }
}
