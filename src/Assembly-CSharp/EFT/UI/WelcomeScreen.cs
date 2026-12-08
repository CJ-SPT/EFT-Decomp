// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using EFT.InputSystem;
using EFT.UI.Screens;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x20037C2")]
public class WelcomeScreen<TController, TScreenType> : BaseScreen<TController, WelcomeScreen<TController, TScreenType>, TScreenType>
    where TController : ScreenManager<TScreenType>.ScreenController<TController, WelcomeScreen<TController, TScreenType>>,
        IWelcomeScreenController
    where TScreenType : struct, Enum
{
    [Token(Token = "0x20037C3")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x4011F10")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Func<string, string> _003C0_003E__GetLocaleLabel;
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20037C4")]
    [CompilerGenerated]
    private struct _003CLoadAndApplyLocale_003Ed__17 : IAsyncStateMachine
    {
        [Token(Token = "0x4011F11")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4011F12")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4011F13")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public WelcomeScreen<TController, TScreenType> _003C_003E4__this;

        [Token(Token = "0x4011F14")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public string locale;

        [Token(Token = "0x4011F15")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter<string> _003C_003Eu__1;

        [Token(Token = "0x6015638")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015638 token=0x6015638 RVA=unavailable");
        }

        [Token(Token = "0x6015639")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015639 token=0x6015639 RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20037C5")]
    [CompilerGenerated]
    private struct _003CLoadWithFallback_003Ed__18 : IAsyncStateMachine
    {
        [Token(Token = "0x4011F16")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4011F17")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder<string> _003C_003Et__builder;

        [Token(Token = "0x4011F18")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public WelcomeScreen<TController, TScreenType> _003C_003E4__this;

        [Token(Token = "0x4011F19")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public string locale;

        [Token(Token = "0x4011F1A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private string _003CfallbackLocale_003E5__2;

        [Token(Token = "0x4011F1B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x601563A")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601563A token=0x601563A RVA=unavailable");
        }

        [Token(Token = "0x601563B")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601563B token=0x601563B RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20037C6")]
    [CompilerGenerated]
    private struct _003CNextButtonClickHandler_003Ed__16 : IAsyncStateMachine
    {
        [Token(Token = "0x4011F1C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4011F1D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4011F1E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public WelcomeScreen<TController, TScreenType> _003C_003E4__this;

        [Token(Token = "0x4011F1F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x601563C")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601563C token=0x601563C RVA=unavailable");
        }

        [Token(Token = "0x601563D")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601563D token=0x601563D RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20037C7")]
    [CompilerGenerated]
    private struct _003CTryLoadLocale_003Ed__19 : IAsyncStateMachine
    {
        [Token(Token = "0x4011F20")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4011F21")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x4011F22")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public WelcomeScreen<TController, TScreenType> _003C_003E4__this;

        [Token(Token = "0x4011F23")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public string locale;

        [Token(Token = "0x4011F24")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x601563E")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601563E token=0x601563E RVA=unavailable");
        }

        [Token(Token = "0x601563F")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601563F token=0x601563F RVA=unavailable");
        }
    }

    [Token(Token = "0x4011F02")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [SerializeField]
    private DefaultUIButton _acceptButton;

    [Token(Token = "0x4011F03")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [SerializeField]
    private GameObject _loadingCaption;

    [Token(Token = "0x4011F04")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [SerializeField]
    private GameObject _loader;

    [Token(Token = "0x4011F05")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [SerializeField]
    private GameObject _descriptionText;

    [Token(Token = "0x4011F06")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [SerializeField]
    private DropDownBox _languageDropdown;

    [Token(Token = "0x4011F07")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly string[] DefaultLocales;

    [Token(Token = "0x4011F08")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly List<string> _locales;

    [Token(Token = "0x4011F09")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly Dictionary<string, Task> _localeLoads;

    [Token(Token = "0x4011F0A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private Dictionary<string, LocalizationButtonCap> _localizationList;

    [Token(Token = "0x4011F0B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private IClientSession _session;

    [Token(Token = "0x4011F0C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private CancellationTokenSource _cancellationTokenSource;

    [Token(Token = "0x4011F0D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private string _selectedLocale;

    [Token(Token = "0x4011F0E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private string _requestedLocale;

    [Token(Token = "0x4011F0F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private bool _languageDropdownInitialized;

    [Token(Token = "0x6015622")]
    public override void Show(TController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015622 token=0x6015622 RVA=unavailable");
    }

    [Token(Token = "0x6015623")]
    private void Show(ILocalizationLoader localizationLoader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015623 token=0x6015623 RVA=unavailable");
    }

    [Token(Token = "0x6015624")]
    [AsyncStateMachine(typeof(WelcomeScreen<,>._003CNextButtonClickHandler_003Ed__16))]
    private void NextButtonClickHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015624 token=0x6015624 RVA=unavailable");
    }

    [Token(Token = "0x6015625")]
    [AsyncStateMachine(typeof(WelcomeScreen<,>._003CLoadAndApplyLocale_003Ed__17))]
    private Task LoadAndApplyLocale(string locale)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015625 token=0x6015625 RVA=unavailable");
    }

    [Token(Token = "0x6015626")]
    [AsyncStateMachine(typeof(WelcomeScreen<,>._003CLoadWithFallback_003Ed__18))]
    private Task<string> LoadWithFallback(string locale)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015626 token=0x6015626 RVA=unavailable");
    }

    [Token(Token = "0x6015627")]
    [AsyncStateMachine(typeof(WelcomeScreen<,>._003CTryLoadLocale_003Ed__19))]
    private Task<bool> TryLoadLocale(string locale)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015627 token=0x6015627 RVA=unavailable");
    }

    [Token(Token = "0x6015628")]
    private Task LoadLocaleOnce(string locale)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015628 token=0x6015628 RVA=unavailable");
    }

    [Token(Token = "0x6015629")]
    private Task LoadLocale(ILocalizationLoader localizationLoader, string locale)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015629 token=0x6015629 RVA=unavailable");
    }

    [Token(Token = "0x601562A")]
    private void SetButtonsAvailability(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601562A token=0x601562A RVA=unavailable");
    }

    [Token(Token = "0x601562B")]
    private void SetLocaleLoadingStatus(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601562B token=0x601562B RVA=unavailable");
    }

    [Token(Token = "0x601562C")]
    private void OnLanguageSelected(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601562C token=0x601562C RVA=unavailable");
    }

    [Token(Token = "0x601562D")]
    private void UpdateDropdownSelection(string locale)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601562D token=0x601562D RVA=unavailable");
    }

    [Token(Token = "0x601562E")]
    private void RefreshLanguageDropdown()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601562E token=0x601562E RVA=unavailable");
    }

    [Token(Token = "0x601562F")]
    private string GetSystemLocale()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601562F token=0x601562F RVA=unavailable");
    }

    [Token(Token = "0x6015630")]
    private string GetFallbackLocale()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015630 token=0x6015630 RVA=unavailable");
    }

    [Token(Token = "0x6015631")]
    private static IEnumerable<string> GetSupportedLocales()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015631 token=0x6015631 RVA=unavailable");
    }

    [Token(Token = "0x6015632")]
    private static string GetLocaleLabel(string locale)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015632 token=0x6015632 RVA=unavailable");
    }

    [Token(Token = "0x6015633")]
    private void UpdateWelcomeLocalization(string locale)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015633 token=0x6015633 RVA=unavailable");
    }

    [Token(Token = "0x6015634")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015634 token=0x6015634 RVA=unavailable");
    }

    [Token(Token = "0x6015635")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015635 token=0x6015635 RVA=unavailable");
    }

    [Token(Token = "0x6015636")]
    public WelcomeScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015636 token=0x6015636 RVA=unavailable");
    }

    [Token(Token = "0x6015637")]
    static WelcomeScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015637 token=0x6015637 RVA=unavailable");
    }
}
