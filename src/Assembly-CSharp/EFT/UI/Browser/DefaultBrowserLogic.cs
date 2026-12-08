// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json.Linq;

namespace EFT.UI.Browser;

[Token(Token = "0x2003F6C")]
public class DefaultBrowserLogic : IBrowserLogic
{
    [Token(Token = "0x17003C9D")]
    public bool DeferNavigation
    {
        [Token(Token = "0x6018314")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "4")]
        get
        {
            // Reimplemented token=0x06018314 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17003C9E")]
    public bool CanBeClosedManually
    {
        [Token(Token = "0x6018315")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "5")]
        get
        {
            // Reimplemented token=0x06018315 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x6018316")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    public void Initialize(BrowserWindow window)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018316 token=0x6018316 RVA=0x6C2000");
    }

    [Token(Token = "0x6018317")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    public void OnShow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018317 token=0x6018317 RVA=0x6C2000");
    }

    [Token(Token = "0x6018318")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    public void OnClose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018318 token=0x6018318 RVA=0x6C2000");
    }

    [Token(Token = "0x6018319")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "9")]
    public void OnWebViewReady(WebViewWrapper webView)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018319 token=0x6018319 RVA=0x6C2000");
    }

    [Token(Token = "0x601831A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "10")]
    public void OnPageLoadFinished(bool succeeded)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601831A token=0x601831A RVA=0x6C2000");
    }

    [Token(Token = "0x601831B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "11")]
    public void HandleMessage(JObject obj, EBrowserEventType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601831B token=0x601831B RVA=0x6C2000");
    }

    [Token(Token = "0x601831C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public DefaultBrowserLogic()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601831C token=0x601831C RVA=0x6C2000");
    }
}
