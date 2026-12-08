// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using Il2CppDummyDll;
using Newtonsoft.Json.Linq;

namespace EFT.UI.Browser;

[Token(Token = "0x2003F75")]
public sealed class ShopBrowserLogic : IBrowserLogic
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003F76")]
    [CompilerGenerated]
    private struct _003CHidePlaceholderWithDelay_003Ed__22 : IAsyncStateMachine
    {
        [Token(Token = "0x4014936")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4014937")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4014938")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ShopBrowserLogic _003C_003E4__this;

        [Token(Token = "0x4014939")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x601833D")]
        [Address(RVA = "0x18CEFC0", Offset = "0x18CD9C0", VA = "0x1818CEFC0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601833D token=0x601833D RVA=0x18CEFC0");
        }

        [Token(Token = "0x601833E")]
        [Address(RVA = "0x18CF3A0", Offset = "0x18CDDA0", VA = "0x1818CF3A0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601833E token=0x601833E RVA=0x18CF3A0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003F77")]
    [CompilerGenerated]
    private struct _003CSendSignTransactionRequestToBackend_003Ed__25 : IAsyncStateMachine
    {
        [Token(Token = "0x401493A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401493B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x401493C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ShopBrowserLogic _003C_003E4__this;

        [Token(Token = "0x401493D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public string transactionId;

        [Token(Token = "0x401493E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x601833F")]
        [Address(RVA = "0x18CF400", Offset = "0x18CDE00", VA = "0x1818CF400", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601833F token=0x601833F RVA=0x18CF400");
        }

        [Token(Token = "0x6018340")]
        [Address(RVA = "0x18CF7B0", Offset = "0x18CE1B0", VA = "0x1818CF7B0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018340 token=0x6018340 RVA=0x18CF7B0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003F78")]
    [CompilerGenerated]
    private struct _003CWaitForShopReadyWithTimeout_003Ed__20 : IAsyncStateMachine
    {
        [Token(Token = "0x401493F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4014940")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4014941")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ShopBrowserLogic _003C_003E4__this;

        [Token(Token = "0x4014942")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6018341")]
        [Address(RVA = "0x18CF810", Offset = "0x18CE210", VA = "0x1818CF810", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018341 token=0x6018341 RVA=0x18CF810");
        }

        [Token(Token = "0x6018342")]
        [Address(RVA = "0x18CFC30", Offset = "0x18CE630", VA = "0x1818CFC30", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018342 token=0x6018342 RVA=0x18CFC30");
        }
    }

    [Token(Token = "0x401492D")]
    private const float MIN_SHOW_DURATION = 3.5f;

    [Token(Token = "0x401492E")]
    private const float SHOP_READY_TIMEOUT_SECONDS = 15f;

    [Token(Token = "0x401492F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private BrowserWindow _window;

    [Token(Token = "0x4014930")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private float _showTime;

    [Token(Token = "0x4014931")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
    private bool _hideEventReceived;

    [Token(Token = "0x4014932")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1D")]
    private bool _shopContentReady;

    [Token(Token = "0x4014933")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1E")]
    private bool _allowManualClose;

    [Token(Token = "0x4014934")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private CancellationTokenSource _cts;

    [Token(Token = "0x4014935")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private readonly ShopWebViewExternalLinkHandler _externalLinkHandler;

    [Token(Token = "0x17003CA1")]
    public bool DeferNavigation
    {
        [Token(Token = "0x6018329")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "4")]
        get
        {
            // Reimplemented token=0x06018329 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x17003CA2")]
    public bool CanBeClosedManually
    {
        [Token(Token = "0x601832A")]
        [Address(RVA = "0x18CD230", Offset = "0x18CBC30", VA = "0x1818CD230", Slot = "5")]
        get
        {
            // Reimplemented token=0x0601832A nativeRVA=0x18CD230.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._allowManualClose;
        }
    }

    [Token(Token = "0x601832B")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780", Slot = "6")]
    public void Initialize(BrowserWindow window)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601832B token=0x601832B RVA=0x700780");
    }

    [Token(Token = "0x601832C")]
    [Address(RVA = "0x18CD240", Offset = "0x18CBC40", VA = "0x1818CD240", Slot = "9")]
    public void OnWebViewReady(WebViewWrapper webView)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601832C token=0x601832C RVA=0x18CD240");
    }

    [Token(Token = "0x601832D")]
    [Address(RVA = "0x18CD270", Offset = "0x18CBC70", VA = "0x1818CD270", Slot = "7")]
    public void OnShow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601832D token=0x601832D RVA=0x18CD270");
    }

    [Token(Token = "0x601832E")]
    [Address(RVA = "0x18CD3C0", Offset = "0x18CBDC0", VA = "0x1818CD3C0", Slot = "10")]
    public void OnPageLoadFinished(bool succeeded)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601832E token=0x601832E RVA=0x18CD3C0");
    }

    [Token(Token = "0x601832F")]
    [Address(RVA = "0x18CD720", Offset = "0x18CC120", VA = "0x1818CD720", Slot = "8")]
    public void OnClose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601832F token=0x601832F RVA=0x18CD720");
    }

    [Token(Token = "0x6018330")]
    [Address(RVA = "0x18CD830", Offset = "0x18CC230", VA = "0x1818CD830", Slot = "11")]
    public void HandleMessage(JObject obj, EBrowserEventType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018330 token=0x6018330 RVA=0x18CD830");
    }

    [Token(Token = "0x6018331")]
    [Address(RVA = "0x18CDD10", Offset = "0x18CC710", VA = "0x1818CDD10")]
    private void HandleShopReloadAuth(JObject obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018331 token=0x6018331 RVA=0x18CDD10");
    }

    [Token(Token = "0x6018332")]
    [Address(RVA = "0x18CE030", Offset = "0x18CCA30", VA = "0x1818CE030")]
    [AsyncStateMachine(typeof(_003CWaitForShopReadyWithTimeout_003Ed__20))]
    private Task WaitForShopReadyWithTimeout()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018332 token=0x6018332 RVA=0x18CE030");
    }

    [Token(Token = "0x6018333")]
    [Address(RVA = "0x18CE1E0", Offset = "0x18CCBE0", VA = "0x1818CE1E0")]
    private void EnableManualClose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018333 token=0x6018333 RVA=0x18CE1E0");
    }

    [Token(Token = "0x6018334")]
    [Address(RVA = "0x18CE230", Offset = "0x18CCC30", VA = "0x1818CE230")]
    [AsyncStateMachine(typeof(_003CHidePlaceholderWithDelay_003Ed__22))]
    private Task HidePlaceholderWithDelay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018334 token=0x6018334 RVA=0x18CE230");
    }

    [Token(Token = "0x6018335")]
    [Address(RVA = "0x18CE3E0", Offset = "0x18CCDE0", VA = "0x1818CE3E0")]
    private void HandlePurchaseByWidget(JObject obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018335 token=0x6018335 RVA=0x18CE3E0");
    }

    [Token(Token = "0x6018336")]
    [Address(RVA = "0x18CE560", Offset = "0x18CCF60", VA = "0x1818CE560")]
    private void HandleNeedTransactionSign(JObject obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018336 token=0x6018336 RVA=0x18CE560");
    }

    [Token(Token = "0x6018337")]
    [Address(RVA = "0x18CE770", Offset = "0x18CD170", VA = "0x1818CE770")]
    [AsyncStateMachine(typeof(_003CSendSignTransactionRequestToBackend_003Ed__25))]
    private Task SendSignTransactionRequestToBackend(string transactionId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018337 token=0x6018337 RVA=0x18CE770");
    }

    [Token(Token = "0x6018338")]
    [Address(RVA = "0x18CE970", Offset = "0x18CD370", VA = "0x1818CE970")]
    private void PostPurchaseCommandToWeb(EBrowserEventType browserEventType, string targetId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018338 token=0x6018338 RVA=0x18CE970");
    }

    [Token(Token = "0x6018339")]
    [Address(RVA = "0x18CEC20", Offset = "0x18CD620", VA = "0x1818CEC20")]
    private static void TryPurchaseViaSteamOverlay(JObject obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018339 token=0x6018339 RVA=0x18CEC20");
    }

    [Token(Token = "0x601833A")]
    [Address(RVA = "0x17B8240", Offset = "0x17B6C40", VA = "0x1817B8240")]
    private void HandleCloseShop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601833A token=0x601833A RVA=0x17B8240");
    }

    [Token(Token = "0x601833B")]
    [Address(RVA = "0x18CEEA0", Offset = "0x18CD8A0", VA = "0x1818CEEA0")]
    private static void HandleShopNotification(JObject obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601833B token=0x601833B RVA=0x18CEEA0");
    }

    [Token(Token = "0x601833C")]
    [Address(RVA = "0x18CEF30", Offset = "0x18CD930", VA = "0x1818CEF30")]
    public ShopBrowserLogic()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601833C token=0x601833C RVA=0x18CEF30");
    }
}
