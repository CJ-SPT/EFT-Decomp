// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;
using Vuplex.WebView;

namespace EFT.UI.Browser;

[Token(Token = "0x2003F79")]
internal sealed class ShopWebViewExternalLinkHandler
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003F7A")]
    [CompilerGenerated]
    private struct _003CRevertNavigationAsync_003Ed__10 : IAsyncStateMachine
    {
        [Token(Token = "0x4014948")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4014949")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x401494A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ShopWebViewExternalLinkHandler _003C_003E4__this;

        [Token(Token = "0x401494B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x601834F")]
        [Address(RVA = "0x18D1830", Offset = "0x18D0230", VA = "0x1818D1830", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601834F token=0x601834F RVA=0x18D1830");
        }

        [Token(Token = "0x6018350")]
        [Address(RVA = "0x18D1D00", Offset = "0x18D0700", VA = "0x1818D1D00", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018350 token=0x6018350 RVA=0x18D1D00");
        }
    }

    [Token(Token = "0x4014943")]
    private const string XSOLLA_PAYMENT_MARKER = "secure.xsolla.com";

    [Token(Token = "0x4014944")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private WebViewWrapper _webView;

    [Token(Token = "0x4014945")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private IWithPopups _webViewWithPopups;

    [Token(Token = "0x4014946")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private string _shopHost;

    [Token(Token = "0x4014947")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private bool _revertingNavigation;

    [Token(Token = "0x6018343")]
    [Address(RVA = "0x18CFC90", Offset = "0x18CE690", VA = "0x1818CFC90")]
    public void Attach(WebViewWrapper webView, string shopUrl)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018343 token=0x6018343 RVA=0x18CFC90");
    }

    [Token(Token = "0x6018344")]
    [Address(RVA = "0x18D0070", Offset = "0x18CEA70", VA = "0x1818D0070")]
    public void Detach()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018344 token=0x6018344 RVA=0x18D0070");
    }

    [Token(Token = "0x6018345")]
    [Address(RVA = "0x18D0330", Offset = "0x18CED30", VA = "0x1818D0330")]
    private void OnPopupRequested(object sender, PopupRequestedEventArgs e)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018345 token=0x6018345 RVA=0x18D0330");
    }

    [Token(Token = "0x6018346")]
    [Address(RVA = "0x18D0520", Offset = "0x18CEF20", VA = "0x1818D0520")]
    private void OnUrlChanged(object sender, UrlChangedEventArgs e)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018346 token=0x6018346 RVA=0x18D0520");
    }

    [Token(Token = "0x6018347")]
    [Address(RVA = "0x18D07A0", Offset = "0x18CF1A0", VA = "0x1818D07A0")]
    private static void OpenExternally(string url)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018347 token=0x6018347 RVA=0x18D07A0");
    }

    [Token(Token = "0x6018348")]
    [Address(RVA = "0x18D0960", Offset = "0x18CF360", VA = "0x1818D0960")]
    [AsyncStateMachine(typeof(_003CRevertNavigationAsync_003Ed__10))]
    private Task RevertNavigationAsync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018348 token=0x6018348 RVA=0x18D0960");
    }

    [Token(Token = "0x6018349")]
    [Address(RVA = "0x18D0B10", Offset = "0x18CF510", VA = "0x1818D0B10")]
    private bool ShouldStayInWebView(string url)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018349 token=0x6018349 RVA=0x18D0B10");
    }

    [Token(Token = "0x601834A")]
    [Address(RVA = "0x18D0FA0", Offset = "0x18CF9A0", VA = "0x1818D0FA0")]
    private static bool IsAppDeepLink(string url)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601834A token=0x601834A RVA=0x18D0FA0");
    }

    [Token(Token = "0x601834B")]
    [Address(RVA = "0x18D1030", Offset = "0x18CFA30", VA = "0x1818D1030")]
    private static bool IsAppScheme(string scheme)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601834B token=0x601834B RVA=0x18D1030");
    }

    [Token(Token = "0x601834C")]
    [Address(RVA = "0x18D1530", Offset = "0x18CFF30", VA = "0x1818D1530")]
    private static bool IsXsollaPaymentSuccessUrl(string url)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601834C token=0x601834C RVA=0x18D1530");
    }

    [Token(Token = "0x601834D")]
    [Address(RVA = "0x18D1770", Offset = "0x18D0170", VA = "0x1818D1770")]
    private string TryGetHost(string url)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601834D token=0x601834D RVA=0x18D1770");
    }

    [Token(Token = "0x601834E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ShopWebViewExternalLinkHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601834E token=0x601834E RVA=0x6C2000");
    }
}
