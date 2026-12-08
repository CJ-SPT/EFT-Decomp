// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using EFT.Communications;
using EFT.InputSystem;
using EFT.UI.Screens;
using Il2CppDummyDll;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using Vuplex.WebView;

namespace EFT.UI.Browser;

[Token(Token = "0x2003F68")]
public sealed class BrowserWindow : UIScreen, IPointerClickHandler, IEventSystemHandler
{
    [Token(Token = "0x2003F69")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass32_0
    {
        [Token(Token = "0x40148E5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public bool started;

        [Token(Token = "0x40148E6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x11")]
        public bool loadSucceeded;

        [Token(Token = "0x40148E7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x12")]
        public bool loadFailed;

        [Token(Token = "0x40148E8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public TaskCompletionSource<bool> loadTcs;

        [Token(Token = "0x601830D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass32_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601830D token=0x601830D RVA=0x6C2000");
        }

        [Token(Token = "0x601830E")]
        [Address(RVA = "0x18CB210", Offset = "0x18C9C10", VA = "0x1818CB210")]
        internal void _003CInitializeAndNavigateAsync_003Eb__0(object s, ProgressChangedEventArgs e)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601830E token=0x601830E RVA=0x18CB210");
        }

        [Token(Token = "0x601830F")]
        [Address(RVA = "0x18CB2B0", Offset = "0x18C9CB0", VA = "0x1818CB2B0")]
        internal void _003CInitializeAndNavigateAsync_003Eb__1(object s, LoadFailedEventArgs e)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601830F token=0x601830F RVA=0x18CB2B0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003F6A")]
    [CompilerGenerated]
    private struct _003CInitializeAndNavigateAsync_003Ed__32 : IAsyncStateMachine
    {
        [Token(Token = "0x40148E9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40148EA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40148EB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public string rawUrl;

        [Token(Token = "0x40148EC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public BrowserWindow _003C_003E4__this;

        [Token(Token = "0x40148ED")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public CancellationToken ct;

        [Token(Token = "0x40148EE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private _003C_003Ec__DisplayClass32_0 _003C_003E8__1;

        [Token(Token = "0x40148EF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private string _003Curl_003E5__2;

        [Token(Token = "0x40148F0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private EventHandler<ProgressChangedEventArgs> _003CprogressHandler_003E5__3;

        [Token(Token = "0x40148F1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private EventHandler<LoadFailedEventArgs> _003CloadFailedHandler_003E5__4;

        [Token(Token = "0x40148F2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x40148F3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private TaskAwaiter<Task> _003C_003Eu__2;

        [Token(Token = "0x6018310")]
        [Address(RVA = "0x18CB320", Offset = "0x18C9D20", VA = "0x1818CB320", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018310 token=0x6018310 RVA=0x18CB320");
        }

        [Token(Token = "0x6018311")]
        [Address(RVA = "0x18CC960", Offset = "0x18CB360", VA = "0x1818CC960", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018311 token=0x6018311 RVA=0x18CC960");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003F6B")]
    [CompilerGenerated]
    private struct _003CRefreshNavigationButtonsAsync_003Ed__37 : IAsyncStateMachine
    {
        [Token(Token = "0x40148F4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40148F5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40148F6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BrowserWindow _003C_003E4__this;

        [Token(Token = "0x40148F7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private bool _003CcanGoBack_003E5__2;

        [Token(Token = "0x40148F8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x6018312")]
        [Address(RVA = "0x18CC9C0", Offset = "0x18CB3C0", VA = "0x1818CC9C0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018312 token=0x6018312 RVA=0x18CC9C0");
        }

        [Token(Token = "0x6018313")]
        [Address(RVA = "0x18CD040", Offset = "0x18CBA40", VA = "0x1818CD040", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018313 token=0x6018313 RVA=0x18CD040");
        }
    }

    [Token(Token = "0x40148D8")]
    private const string HomeUrl = "about:blank";

    [Token(Token = "0x40148D9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private BrowserUI _ui;

    [Token(Token = "0x40148DA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private WebViewWrapper _webView;

    [Token(Token = "0x40148DB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private BrowserSoundHandler _soundHandler;

    [Token(Token = "0x40148DC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private IBrowserLogic _logic;

    [Token(Token = "0x40148DD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private readonly BrowserEventDispatcher<EBrowserEventType> _logicDispatcher;

    [Token(Token = "0x40148DE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private readonly BrowserEventDispatcher<EBrowserSoundEventType> _soundDispatcher;

    [Token(Token = "0x40148DF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private CancellationTokenSource _cts;

    [Token(Token = "0x40148E0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [CompilerGenerated]
    private string InitialUrl__BackingField;

    [Token(Token = "0x40148E1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [CompilerGenerated]
    private bool NavigationEnabled__BackingField;

    [Token(Token = "0x40148E2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [CompilerGenerated]
    private IEftSession Session__BackingField;

    [Token(Token = "0x40148E3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [CompilerGenerated]
    private EBrowserType BrowserType__BackingField;

    [Token(Token = "0x40148E4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    private Action _unsubscribeNotificationReceived;

    [Token(Token = "0x17003C99")]
    public string InitialUrl
    {
        [Token(Token = "0x60182E8")]
        [Address(RVA = "0x722D10", Offset = "0x721710", VA = "0x180722D10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060182E8 nativeRVA=0x722D10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.InitialUrl__BackingField;
        }
        [Token(Token = "0x60182E9")]
        [Address(RVA = "0x722D20", Offset = "0x721720", VA = "0x180722D20")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182E9 token=0x60182E9 RVA=0x722D20"); }
    }

    [Token(Token = "0x17003C9A")]
    public bool NavigationEnabled
    {
        [Token(Token = "0x60182EA")]
        [Address(RVA = "0x7D23B0", Offset = "0x7D0DB0", VA = "0x1807D23B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060182EA nativeRVA=0x7D23B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.NavigationEnabled__BackingField;
        }
        [Token(Token = "0x60182EB")]
        [Address(RVA = "0x7D23C0", Offset = "0x7D0DC0", VA = "0x1807D23C0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060182EB nativeRVA=0x7D23C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.NavigationEnabled__BackingField = value;
        }
    }

    [Token(Token = "0x17003C9B")]
    public IEftSession Session
    {
        [Token(Token = "0x60182EC")]
        [Address(RVA = "0x722DE0", Offset = "0x7217E0", VA = "0x180722DE0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060182EC nativeRVA=0x722DE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Session__BackingField;
        }
        [Token(Token = "0x60182ED")]
        [Address(RVA = "0x722DF0", Offset = "0x7217F0", VA = "0x180722DF0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182ED token=0x60182ED RVA=0x722DF0"); }
    }

    [Token(Token = "0x17003C9C")]
    public EBrowserType BrowserType
    {
        [Token(Token = "0x60182EE")]
        [Address(RVA = "0x729AB0", Offset = "0x7284B0", VA = "0x180729AB0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060182EE nativeRVA=0x729AB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BrowserType__BackingField;
        }
        [Token(Token = "0x60182EF")]
        [Address(RVA = "0x729AC0", Offset = "0x7284C0", VA = "0x180729AC0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060182EF nativeRVA=0x729AC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.BrowserType__BackingField = value;
        }
    }

    [Token(Token = "0x60182F0")]
    [Address(RVA = "0x18C7990", Offset = "0x18C6390", VA = "0x1818C7990")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182F0 token=0x60182F0 RVA=0x18C7990");
    }

    [Token(Token = "0x60182F1")]
    [Address(RVA = "0x18C7AD0", Offset = "0x18C64D0", VA = "0x1818C7AD0")]
    public void Show(
        [Optional] string initialUrl,
        [Optional] [DefaultParameterValue(false)] bool navigationEnabled,
        [Optional] IEftSession session,
        EBrowserType browserType = EBrowserType.Default
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182F1 token=0x60182F1 RVA=0x18C7AD0");
    }

    [Token(Token = "0x60182F2")]
    [Address(RVA = "0x18C89D0", Offset = "0x18C73D0", VA = "0x1818C89D0")]
    private void OnUrlChanged(object sender, UrlChangedEventArgs e)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182F2 token=0x60182F2 RVA=0x18C89D0");
    }

    [Token(Token = "0x60182F3")]
    [Address(RVA = "0x18C8A10", Offset = "0x18C7410", VA = "0x1818C8A10")]
    private void OnMessageReceived(object sender, EventArgs<string> e)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182F3 token=0x60182F3 RVA=0x18C8A10");
    }

    [Token(Token = "0x60182F4")]
    [Address(RVA = "0x18C8B70", Offset = "0x18C7570", VA = "0x1818C8B70")]
    private void OnLoadFailed(object sender, LoadFailedEventArgs e)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182F4 token=0x60182F4 RVA=0x18C8B70");
    }

    [Token(Token = "0x60182F5")]
    [Address(RVA = "0x18C8C70", Offset = "0x18C7670", VA = "0x1818C8C70")]
    private void OnTerminated(object sender, TerminatedEventArgs e)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182F5 token=0x60182F5 RVA=0x18C8C70");
    }

    [Token(Token = "0x60182F6")]
    [Address(RVA = "0x18C8D70", Offset = "0x18C7770", VA = "0x1818C8D70")]
    private void OnSoundEventReceived(EBrowserSoundEventType type, JObject obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182F6 token=0x60182F6 RVA=0x18C8D70");
    }

    [Token(Token = "0x60182F7")]
    [Address(RVA = "0x18C8E70", Offset = "0x18C7870", VA = "0x1818C8E70")]
    [AsyncStateMachine(typeof(_003CInitializeAndNavigateAsync_003Ed__32))]
    private Task InitializeAndNavigateAsync(string rawUrl, CancellationToken ct)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182F7 token=0x60182F7 RVA=0x18C8E70");
    }

    [Token(Token = "0x60182F8")]
    [Address(RVA = "0x18C9100", Offset = "0x18C7B00", VA = "0x1818C9100")]
    public void SetPlaceholderVisible(bool visible, bool soft = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182F8 token=0x60182F8 RVA=0x18C9100");
    }

    [Token(Token = "0x60182F9")]
    [Address(RVA = "0x18C9150", Offset = "0x18C7B50", VA = "0x1818C9150")]
    public void NavigateToUrl(string rawUrl)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182F9 token=0x60182F9 RVA=0x18C9150");
    }

    [Token(Token = "0x60182FA")]
    [Address(RVA = "0x18C9370", Offset = "0x18C7D70", VA = "0x1818C9370")]
    private void OnAddressSubmitted(string address)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182FA token=0x60182FA RVA=0x18C9370");
    }

    [Token(Token = "0x60182FB")]
    [Address(RVA = "0x18C9500", Offset = "0x18C7F00", VA = "0x1818C9500")]
    private void UpdateNavigationUI()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182FB token=0x60182FB RVA=0x18C9500");
    }

    [Token(Token = "0x60182FC")]
    [Address(RVA = "0x18C9740", Offset = "0x18C8140", VA = "0x1818C9740")]
    [AsyncStateMachine(typeof(_003CRefreshNavigationButtonsAsync_003Ed__37))]
    private Task RefreshNavigationButtonsAsync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182FC token=0x60182FC RVA=0x18C9740");
    }

    [Token(Token = "0x60182FD")]
    [Address(RVA = "0x18C98F0", Offset = "0x18C82F0", VA = "0x1818C98F0")]
    private void HandleLogicEvent(EBrowserEventType type, JObject obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182FD token=0x60182FD RVA=0x18C98F0");
    }

    [Token(Token = "0x60182FE")]
    [Address(RVA = "0x18C99D0", Offset = "0x18C83D0", VA = "0x1818C99D0")]
    private static IBrowserLogic CreateLogic(EBrowserType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182FE token=0x60182FE RVA=0x18C99D0");
    }

    [Token(Token = "0x60182FF")]
    [Address(RVA = "0x18C9AB0", Offset = "0x18C84B0", VA = "0x1818C9AB0")]
    public void PostMessage(string data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182FF token=0x60182FF RVA=0x18C9AB0");
    }

    [Token(Token = "0x6018300")]
    [Address(RVA = "0x18C9B40", Offset = "0x18C8540", VA = "0x1818C9B40")]
    private void PostSoundPreviewFinished(string soundId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018300 token=0x6018300 RVA=0x18C9B40");
    }

    [Token(Token = "0x6018301")]
    [Address(RVA = "0x18C9DE0", Offset = "0x18C87E0", VA = "0x1818C9DE0", Slot = "25")]
    public void OnPointerClick(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018301 token=0x6018301 RVA=0x18C9DE0");
    }

    [Token(Token = "0x6018302")]
    [Address(RVA = "0x18C9EA0", Offset = "0x18C88A0", VA = "0x1818C9EA0")]
    private void FocusWebView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018302 token=0x6018302 RVA=0x18C9EA0");
    }

    [Token(Token = "0x6018303")]
    [Address(RVA = "0x18C9F10", Offset = "0x18C8910", VA = "0x1818C9F10")]
    private void EnsureNotificationSubscription()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018303 token=0x6018303 RVA=0x18C9F10");
    }

    [Token(Token = "0x6018304")]
    [Address(RVA = "0x18CA0E0", Offset = "0x18C8AE0", VA = "0x1818CA0E0")]
    private void UnsubscribeNotifications()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018304 token=0x6018304 RVA=0x18CA0E0");
    }

    [Token(Token = "0x6018305")]
    [Address(RVA = "0x18CA170", Offset = "0x18C8B70", VA = "0x1818CA170")]
    private void NotificationReceivedHandler(Notification notification)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018305 token=0x6018305 RVA=0x18CA170");
    }

    [Token(Token = "0x6018306")]
    [Address(RVA = "0x18CA1F0", Offset = "0x18C8BF0", VA = "0x1818CA1F0", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018306 token=0x6018306 RVA=0x18CA1F0");
    }

    [Token(Token = "0x6018307")]
    [Address(RVA = "0x18CA2F0", Offset = "0x18C8CF0", VA = "0x1818CA2F0", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018307 token=0x6018307 RVA=0x18CA2F0");
    }

    [Token(Token = "0x6018308")]
    [Address(RVA = "0x18CAE40", Offset = "0x18C9840", VA = "0x1818CAE40")]
    public BrowserWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018308 token=0x6018308 RVA=0x18CAE40");
    }

    [Token(Token = "0x6018309")]
    [Address(RVA = "0x18CAF80", Offset = "0x18C9980", VA = "0x1818CAF80")]
    [CompilerGenerated]
    private void _003CShow_003Eb__26_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018309 token=0x6018309 RVA=0x18CAF80");
    }

    [Token(Token = "0x601830A")]
    [Address(RVA = "0x18CAFB0", Offset = "0x18C99B0", VA = "0x1818CAFB0")]
    [CompilerGenerated]
    private void _003CShow_003Eb__26_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601830A token=0x601830A RVA=0x18CAFB0");
    }

    [Token(Token = "0x601830B")]
    [Address(RVA = "0x18CB050", Offset = "0x18C9A50", VA = "0x1818CB050")]
    [CompilerGenerated]
    private void _003CShow_003Eb__26_2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601830B token=0x601830B RVA=0x18CB050");
    }

    [Token(Token = "0x601830C")]
    [Address(RVA = "0x18CB0F0", Offset = "0x18C9AF0", VA = "0x1818CB0F0")]
    [CompilerGenerated]
    private void _003CEnsureNotificationSubscription_003Eb__44_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601830C token=0x601830C RVA=0x18CB0F0");
    }
}
