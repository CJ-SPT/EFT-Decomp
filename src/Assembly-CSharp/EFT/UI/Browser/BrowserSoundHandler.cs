// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Audio.ConfiguredAudioPlayer;
using Il2CppDummyDll;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace EFT.UI.Browser;

[Token(Token = "0x2003F63")]
public sealed class BrowserSoundHandler : MonoBehaviour
{
    [Token(Token = "0x2003F64")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass28_0
    {
        [Token(Token = "0x40148BC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public BrowserSoundHandler _003C_003E4__this;

        [Token(Token = "0x40148BD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public int generation;

        [Token(Token = "0x60182DB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass28_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182DB token=0x60182DB RVA=0x6C2000");
        }

        [Token(Token = "0x60182DC")]
        [Address(RVA = "0x18C66C0", Offset = "0x18C50C0", VA = "0x1818C66C0")]
        internal bool _003CPlaySoundPreviewAsync_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182DC token=0x60182DC RVA=0x18C66C0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003F65")]
    [CompilerGenerated]
    private struct _003CPlaySoundPreviewAsync_003Ed__28 : IAsyncStateMachine
    {
        [Token(Token = "0x40148BE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40148BF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40148C0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BrowserSoundHandler _003C_003E4__this;

        [Token(Token = "0x40148C1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public int generation;

        [Token(Token = "0x40148C2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public string voiceName;

        [Token(Token = "0x40148C3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private _003C_003Ec__DisplayClass28_0 _003C_003E8__1;

        [Token(Token = "0x40148C4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public Action<string> onFinished;

        [Token(Token = "0x40148C5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public string soundId;

        [Token(Token = "0x40148C6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter<AudioClip> _003C_003Eu__1;

        [Token(Token = "0x40148C7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x60182DD")]
        [Address(RVA = "0x18C67C0", Offset = "0x18C51C0", VA = "0x1818C67C0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182DD token=0x60182DD RVA=0x18C67C0");
        }

        [Token(Token = "0x60182DE")]
        [Address(RVA = "0x18C7000", Offset = "0x18C5A00", VA = "0x1818C7000", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182DE token=0x60182DE RVA=0x18C7000");
        }
    }

    [Token(Token = "0x40148AF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [Header("Sounds")]
    [SerializeField]
    private BrowserEventSoundsDictionary _eventSounds;

    [Token(Token = "0x40148B0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [Header("Music")]
    [SerializeField]
    private AudioClipConfig[] _shopMusic;

    [Token(Token = "0x40148B1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [SerializeField]
    private bool _routeShopMusicToUI;

    [Token(Token = "0x40148B2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [Header("Ambient")]
    [SerializeField]
    private BrowserThemeAmbientsDictionary _eventAmbients;

    [Token(Token = "0x40148B3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    [SerializeField]
    private EShopSoundTheme _defaultTheme;

    [Token(Token = "0x40148B4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [Header("Theme Overrides")]
    [SerializeField]
    private ShopSoundThemesDictionary _soundThemes;

    [Token(Token = "0x40148B5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    [Header("Shop Loader")]
    [SerializeField]
    private AudioClipConfig _shopLoaderLoop;

    [Token(Token = "0x40148B6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    [Header("Purchase")]
    [SerializeField]
    private AudioClipConfig _purchaseAnimationSound;

    [Token(Token = "0x40148B7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    [SerializeField]
    private AudioClipConfig _purchaseTimerLoop;

    [Token(Token = "0x40148B8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private EShopSoundTheme _currentTheme;

    [Token(Token = "0x40148B9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private AudioSource _purchaseAnimationSource;

    [Token(Token = "0x40148BA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private readonly VoicePreviewSpeaker _voicePreviewSpeaker;

    [Token(Token = "0x40148BB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private int _soundPreviewGeneration;

    [Token(Token = "0x60182C7")]
    [Address(RVA = "0x18C3D90", Offset = "0x18C2790", VA = "0x1818C3D90")]
    public void OnSoundEvent(EBrowserSoundEventType eventType, JObject obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182C7 token=0x60182C7 RVA=0x18C3D90");
    }

    [Token(Token = "0x60182C8")]
    [Address(RVA = "0x18C3DF0", Offset = "0x18C27F0", VA = "0x1818C3DF0")]
    public void PlaySoundPreview(JObject obj, Action<string> onFinished)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182C8 token=0x60182C8 RVA=0x18C3DF0");
    }

    [Token(Token = "0x60182C9")]
    [Address(RVA = "0x18C3FF0", Offset = "0x18C29F0", VA = "0x1818C3FF0")]
    public void ResetShopAudio()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182C9 token=0x60182C9 RVA=0x18C3FF0");
    }

    [Token(Token = "0x60182CA")]
    [Address(RVA = "0x18C40C0", Offset = "0x18C2AC0", VA = "0x1818C40C0")]
    public void OnShopShow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182CA token=0x60182CA RVA=0x18C40C0");
    }

    [Token(Token = "0x60182CB")]
    [Address(RVA = "0x18C4150", Offset = "0x18C2B50", VA = "0x1818C4150")]
    public void OnClose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182CB token=0x60182CB RVA=0x18C4150");
    }

    [Token(Token = "0x60182CC")]
    [Address(RVA = "0x18C4260", Offset = "0x18C2C60", VA = "0x1818C4260")]
    private void HandleChangeSoundTheme(JObject obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182CC token=0x60182CC RVA=0x18C4260");
    }

    [Token(Token = "0x60182CD")]
    [Address(RVA = "0x18C44D0", Offset = "0x18C2ED0", VA = "0x1818C44D0")]
    private void ApplySoundTheme(EShopSoundTheme theme)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182CD token=0x60182CD RVA=0x18C44D0");
    }

    [Token(Token = "0x60182CE")]
    [Address(RVA = "0x18C4680", Offset = "0x18C3080", VA = "0x1818C4680")]
    private void TryPlayEventSound(EBrowserSoundEventType eventType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182CE token=0x60182CE RVA=0x18C4680");
    }

    [Token(Token = "0x60182CF")]
    [Address(RVA = "0x18C5400", Offset = "0x18C3E00", VA = "0x1818C5400")]
    private void TryPlayPurchaseAnimationSounds(EBrowserSoundEventType eventType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182CF token=0x60182CF RVA=0x18C5400");
    }

    [Token(Token = "0x60182D0")]
    [Address(RVA = "0x18C56E0", Offset = "0x18C40E0", VA = "0x1818C56E0")]
    private void PlayPurchaseTimerLoop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182D0 token=0x60182D0 RVA=0x18C56E0");
    }

    [Token(Token = "0x60182D1")]
    [Address(RVA = "0x18C5800", Offset = "0x18C4200", VA = "0x1818C5800")]
    private void StopPurchaseTimerLoop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182D1 token=0x60182D1 RVA=0x18C5800");
    }

    [Token(Token = "0x60182D2")]
    [Address(RVA = "0x18C5840", Offset = "0x18C4240", VA = "0x1818C5840")]
    private void PlayPurchaseAnimationSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182D2 token=0x60182D2 RVA=0x18C5840");
    }

    [Token(Token = "0x60182D3")]
    [Address(RVA = "0x18C5970", Offset = "0x18C4370", VA = "0x1818C5970")]
    private void StopPurchaseAnimationSound(bool allowFadeout = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182D3 token=0x60182D3 RVA=0x18C5970");
    }

    [Token(Token = "0x60182D4")]
    [Address(RVA = "0x18C5B10", Offset = "0x18C4510", VA = "0x1818C5B10")]
    private void ConfigurePurchaseAnimationSource(AudioSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182D4 token=0x60182D4 RVA=0x18C5B10");
    }

    [Token(Token = "0x60182D5")]
    [Address(RVA = "0x18C5BA0", Offset = "0x18C45A0", VA = "0x1818C5BA0")]
    private static bool TryResolveSoundPreview(JObject obj, out string soundId, out string voiceName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182D5 token=0x60182D5 RVA=0x18C5BA0");
    }

    [Token(Token = "0x60182D6")]
    [Address(RVA = "0x18C5F60", Offset = "0x18C4960", VA = "0x1818C5F60")]
    [AsyncStateMachine(typeof(_003CPlaySoundPreviewAsync_003Ed__28))]
    private Task PlaySoundPreviewAsync(string soundId, string voiceName, int generation, Action<string> onFinished)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182D6 token=0x60182D6 RVA=0x18C5F60");
    }

    [Token(Token = "0x60182D7")]
    [Address(RVA = "0x18C6240", Offset = "0x18C4C40", VA = "0x1818C6240")]
    private void CancelSoundPreview()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182D7 token=0x60182D7 RVA=0x18C6240");
    }

    [Token(Token = "0x60182D8")]
    [Address(RVA = "0x18C6280", Offset = "0x18C4C80", VA = "0x1818C6280")]
    private static void StopSoundPreview()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182D8 token=0x60182D8 RVA=0x18C6280");
    }

    [Token(Token = "0x60182D9")]
    [Address(RVA = "0x18C62C0", Offset = "0x18C4CC0", VA = "0x1818C62C0")]
    private void TryStartShopMusic()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182D9 token=0x60182D9 RVA=0x18C62C0");
    }

    [Token(Token = "0x60182DA")]
    [Address(RVA = "0x18C6360", Offset = "0x18C4D60", VA = "0x1818C6360")]
    public BrowserSoundHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182DA token=0x60182DA RVA=0x18C6360");
    }
}
