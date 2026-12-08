// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Audio.ConfiguredAudioPlayer;
using DG.Tweening;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace EFT.UI;

[Token(Token = "0x200376A")]
public sealed class PreloaderVideoPanel : PreloaderPanelBase
{
    [Token(Token = "0x200376B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass15_0
    {
        [Token(Token = "0x4011C93")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TaskCompletionSource<bool> tcs;

        [Token(Token = "0x60153C7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass15_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153C7 token=0x60153C7 RVA=0x6C2000");
        }

        [Token(Token = "0x60153C8")]
        [Address(RVA = "0x149B190", Offset = "0x1499B90", VA = "0x18149B190")]
        internal void _003CSoftShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153C8 token=0x60153C8 RVA=0x149B190");
        }
    }

    [Token(Token = "0x200376C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass17_0
    {
        [Token(Token = "0x4011C94")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TaskCompletionSource<bool> tcs;

        [Token(Token = "0x60153C9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass17_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153C9 token=0x60153C9 RVA=0x6C2000");
        }

        [Token(Token = "0x60153CA")]
        [Address(RVA = "0x149B200", Offset = "0x1499C00", VA = "0x18149B200")]
        internal void _003CSoftHide_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153CA token=0x60153CA RVA=0x149B200");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200376D")]
    [CompilerGenerated]
    private struct _003CSoftHide_003Ed__17 : IAsyncStateMachine
    {
        [Token(Token = "0x4011C95")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4011C96")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4011C97")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public PreloaderVideoPanel _003C_003E4__this;

        [Token(Token = "0x4011C98")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x60153CB")]
        [Address(RVA = "0x149B270", Offset = "0x1499C70", VA = "0x18149B270", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153CB token=0x60153CB RVA=0x149B270");
        }

        [Token(Token = "0x60153CC")]
        [Address(RVA = "0x149BA40", Offset = "0x149A440", VA = "0x18149BA40", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153CC token=0x60153CC RVA=0x149BA40");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200376E")]
    [CompilerGenerated]
    private struct _003CSoftShow_003Ed__15 : IAsyncStateMachine
    {
        [Token(Token = "0x4011C99")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4011C9A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4011C9B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public PreloaderVideoPanel _003C_003E4__this;

        [Token(Token = "0x4011C9C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x60153CD")]
        [Address(RVA = "0x149BAA0", Offset = "0x149A4A0", VA = "0x18149BAA0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153CD token=0x60153CD RVA=0x149BAA0");
        }

        [Token(Token = "0x60153CE")]
        [Address(RVA = "0x149C450", Offset = "0x149AE50", VA = "0x18149C450", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153CE token=0x60153CE RVA=0x149C450");
        }
    }

    [Token(Token = "0x4011C88")]
    private const float FADE_DURATION = 0.5f;

    [Token(Token = "0x4011C89")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private StreamingVideoPlayer _streamingVideoPlayer;

    [Token(Token = "0x4011C8A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private CanvasGroup _canvasGroup;

    [Token(Token = "0x4011C8B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private RawImage _sourceImage;

    [Token(Token = "0x4011C8C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private AudioClipConfig _audioConfig;

    [Token(Token = "0x4011C8D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private bool _playOnEnable;

    [Token(Token = "0x4011C8E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x91")]
    [SerializeField]
    private bool _loop;

    [Token(Token = "0x4011C8F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x92")]
    [SerializeField]
    private bool _useMovement;

    [Token(Token = "0x4011C90")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x94")]
    [SerializeField]
    private Vector2 _movementOffset;

    [Token(Token = "0x4011C91")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x9C")]
    private Vector2 _startPosition;

    [Token(Token = "0x4011C92")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private Sequence _softSequence;

    [Token(Token = "0x17003779")]
    private VideoPlayer VideoPlayer
    {
        [Token(Token = "0x60153BA")]
        [Address(RVA = "0x14997D0", Offset = "0x14981D0", VA = "0x1814997D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153BA token=0x60153BA RVA=0x14997D0"); }
    }

    [Token(Token = "0x60153BB")]
    [Address(RVA = "0x14998C0", Offset = "0x14982C0", VA = "0x1814998C0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153BB token=0x60153BB RVA=0x14998C0");
    }

    [Token(Token = "0x60153BC")]
    [Address(RVA = "0x1499F90", Offset = "0x1498990", VA = "0x181499F90", Slot = "19")]
    public override void Show(bool soft)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153BC token=0x60153BC RVA=0x1499F90");
    }

    [Token(Token = "0x60153BD")]
    [Address(RVA = "0x149A4D0", Offset = "0x1498ED0", VA = "0x18149A4D0")]
    [AsyncStateMachine(typeof(_003CSoftShow_003Ed__15))]
    private Task SoftShow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153BD token=0x60153BD RVA=0x149A4D0");
    }

    [Token(Token = "0x60153BE")]
    [Address(RVA = "0x149A680", Offset = "0x1499080", VA = "0x18149A680", Slot = "20")]
    public override void Hide(bool soft)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153BE token=0x60153BE RVA=0x149A680");
    }

    [Token(Token = "0x60153BF")]
    [Address(RVA = "0x149A930", Offset = "0x1499330", VA = "0x18149A930")]
    [AsyncStateMachine(typeof(_003CSoftHide_003Ed__17))]
    private Task SoftHide()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153BF token=0x60153BF RVA=0x149A930");
    }

    [Token(Token = "0x60153C0")]
    [Address(RVA = "0x149AAE0", Offset = "0x14994E0", VA = "0x18149AAE0")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153C0 token=0x60153C0 RVA=0x149AAE0");
    }

    [Token(Token = "0x60153C1")]
    [Address(RVA = "0x149AB00", Offset = "0x1499500", VA = "0x18149AB00")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153C1 token=0x60153C1 RVA=0x149AB00");
    }

    [Token(Token = "0x60153C2")]
    [Address(RVA = "0x149AB10", Offset = "0x1499510", VA = "0x18149AB10")]
    public void Play()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153C2 token=0x60153C2 RVA=0x149AB10");
    }

    [Token(Token = "0x60153C3")]
    [Address(RVA = "0x149ACD0", Offset = "0x14996D0", VA = "0x18149ACD0")]
    public void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153C3 token=0x60153C3 RVA=0x149ACD0");
    }

    [Token(Token = "0x60153C4")]
    [Address(RVA = "0x149ADD0", Offset = "0x14997D0", VA = "0x18149ADD0")]
    public void Pause()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153C4 token=0x60153C4 RVA=0x149ADD0");
    }

    [Token(Token = "0x60153C5")]
    [Address(RVA = "0x149AED0", Offset = "0x14998D0", VA = "0x18149AED0", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153C5 token=0x60153C5 RVA=0x149AED0");
    }

    [Token(Token = "0x60153C6")]
    [Address(RVA = "0x149B170", Offset = "0x1499B70", VA = "0x18149B170")]
    public PreloaderVideoPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153C6 token=0x60153C6 RVA=0x149B170");
    }
}
