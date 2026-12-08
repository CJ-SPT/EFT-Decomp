// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT;
using EFT.AnimationSequencePlayer;
using EFT.UI;
using EFT.UI.Screens;
using Il2CppDummyDll;
using UnityEngine;

namespace UI.Subtitles;

[Token(Token = "0x2000FCB")]
public sealed class SubtitlesAuthorityController : UIElement
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000FCC")]
    [CompilerGenerated]
    private struct _003CStartSubtitlesAsync_003Ed__12 : IAsyncStateMachine
    {
        [Token(Token = "0x400629C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400629D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400629E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ESubtitlesSource source;

        [Token(Token = "0x400629F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public SubtitlesAuthorityController _003C_003E4__this;

        [Token(Token = "0x40062A0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public IEnumerable<SubtitleParams> subtitlesData;

        [Token(Token = "0x40062A1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public Func<double> passedTime;

        [Token(Token = "0x40062A2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6006A9D")]
        [Address(RVA = "0x213B450", Offset = "0x2139E50", VA = "0x18213B450", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A9D token=0x6006A9D RVA=0x213B450");
        }

        [Token(Token = "0x6006A9E")]
        [Address(RVA = "0x213B710", Offset = "0x213A110", VA = "0x18213B710", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A9E token=0x6006A9E RVA=0x213B710");
        }
    }

    [Token(Token = "0x4006297")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private CanvasGroup _subtitlesRoot;

    [Token(Token = "0x4006298")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private SubtitlesView _subtitlesView;

    [Token(Token = "0x4006299")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private bool _isVisible;

    [Token(Token = "0x400629A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [CompilerGenerated]
    private Action m_OnAuthorityOverruled;

    [Token(Token = "0x400629B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private ESubtitlesSource CurrentAuthority__BackingField;

    [Token(Token = "0x1700105A")]
    public ESubtitlesSource CurrentAuthority
    {
        [Token(Token = "0x6006A92")]
        [Address(RVA = "0x85C030", Offset = "0x85AA30", VA = "0x18085C030")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006A92 nativeRVA=0x85C030.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurrentAuthority__BackingField;
        }
        [Token(Token = "0x6006A93")]
        [Address(RVA = "0x85C040", Offset = "0x85AA40", VA = "0x18085C040")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06006A93 nativeRVA=0x85C040.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CurrentAuthority__BackingField = value;
        }
    }

    [Token(Token = "0x14000127")]
    public event Action OnAuthorityOverruled
    {
        [Token(Token = "0x6006A90")]
        [Address(RVA = "0x213ACB0", Offset = "0x21396B0", VA = "0x18213ACB0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A90 token=0x6006A90 RVA=0x213ACB0"); }
        [Token(Token = "0x6006A91")]
        [Address(RVA = "0x213ADB0", Offset = "0x21397B0", VA = "0x18213ADB0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A91 token=0x6006A91 RVA=0x213ADB0"); }
    }

    [Token(Token = "0x6006A94")]
    [Address(RVA = "0x213AEB0", Offset = "0x21398B0", VA = "0x18213AEB0")]
    public void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A94 token=0x6006A94 RVA=0x213AEB0");
    }

    [Token(Token = "0x6006A95")]
    [Address(RVA = "0x213AFA0", Offset = "0x21399A0", VA = "0x18213AFA0")]
    public void StartSubtitles(ESubtitlesSource source, IEnumerable<SubtitleParams> subtitlesData, [Optional] Func<double> passedTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A95 token=0x6006A95 RVA=0x213AFA0");
    }

    [Token(Token = "0x6006A96")]
    [Address(RVA = "0x213B090", Offset = "0x2139A90", VA = "0x18213B090")]
    [AsyncStateMachine(typeof(_003CStartSubtitlesAsync_003Ed__12))]
    public Task StartSubtitlesAsync(ESubtitlesSource source, IEnumerable<SubtitleParams> subtitlesData, [Optional] Func<double> passedTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A96 token=0x6006A96 RVA=0x213B090");
    }

    [Token(Token = "0x6006A97")]
    [Address(RVA = "0x213B310", Offset = "0x2139D10", VA = "0x18213B310")]
    public void StopSubtitles(ESubtitlesSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A97 token=0x6006A97 RVA=0x213B310");
    }

    [Token(Token = "0x6006A98")]
    [Address(RVA = "0x213B360", Offset = "0x2139D60", VA = "0x18213B360")]
    private void SetVisible(bool visible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A98 token=0x6006A98 RVA=0x213B360");
    }

    [Token(Token = "0x6006A99")]
    [Address(RVA = "0x213B3A0", Offset = "0x2139DA0", VA = "0x18213B3A0")]
    private bool IsVisibleOnScreen(EEftScreenType screenType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A99 token=0x6006A99 RVA=0x213B3A0");
    }

    [Token(Token = "0x6006A9A")]
    [Address(RVA = "0x213B3D0", Offset = "0x2139DD0", VA = "0x18213B3D0")]
    private void ScreenChangeHandler(EEftScreenType screen)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A9A token=0x6006A9A RVA=0x213B3D0");
    }

    [Token(Token = "0x6006A9B")]
    [Address(RVA = "0x213B3E0", Offset = "0x2139DE0", VA = "0x18213B3E0")]
    private void ValidateVisibility(EEftScreenType currentScreen)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A9B token=0x6006A9B RVA=0x213B3E0");
    }

    [Token(Token = "0x6006A9C")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public SubtitlesAuthorityController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A9C token=0x6006A9C RVA=0xBD6320");
    }
}
