// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Video;

namespace EFT.UI;

[Token(Token = "0x2003827")]
[RequireComponent(typeof(VideoPlayer))]
public sealed class StreamingVideoPlayer : MonoBehaviour
{
    [Token(Token = "0x2003828")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass25_0
    {
        [Token(Token = "0x40120E2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TaskCompletionSource<bool> completed;

        [Token(Token = "0x40120E3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public long firstFrame;

        [Token(Token = "0x60157FB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass25_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157FB token=0x60157FB RVA=0x6C2000");
        }

        [Token(Token = "0x60157FC")]
        [Address(RVA = "0x14EDBF0", Offset = "0x14EC5F0", VA = "0x1814EDBF0")]
        internal void _003CWarmupAsync_003Eg__OnPrepared_007C0(VideoPlayer source)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157FC token=0x60157FC RVA=0x14EDBF0");
        }

        [Token(Token = "0x60157FD")]
        [Address(RVA = "0x14EDC50", Offset = "0x14EC650", VA = "0x1814EDC50")]
        internal void _003CWarmupAsync_003Eg__OnError_007C1(VideoPlayer source, string message)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157FD token=0x60157FD RVA=0x14EDC50");
        }

        [Token(Token = "0x60157FE")]
        [Address(RVA = "0x14EDCB0", Offset = "0x14EC6B0", VA = "0x1814EDCB0")]
        internal void _003CWarmupAsync_003Eg__OnFrameReady_007C2(VideoPlayer source, long frame)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157FE token=0x60157FE RVA=0x14EDCB0");
        }
    }

    [Token(Token = "0x2003829")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass26_0
    {
        [Token(Token = "0x40120E4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TaskCompletionSource<bool> completed;

        [Token(Token = "0x60157FF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass26_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157FF token=0x60157FF RVA=0x6C2000");
        }

        [Token(Token = "0x6015800")]
        [Address(RVA = "0x14EDDC0", Offset = "0x14EC7C0", VA = "0x1814EDDC0")]
        internal void _003CPrepareForPlaybackAsync_003Eg__OnPrepared_007C0(VideoPlayer source)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015800 token=0x6015800 RVA=0x14EDDC0");
        }

        [Token(Token = "0x6015801")]
        [Address(RVA = "0x14EDE20", Offset = "0x14EC820", VA = "0x1814EDE20")]
        internal void _003CPrepareForPlaybackAsync_003Eg__OnError_007C1(VideoPlayer source, string message)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015801 token=0x6015801 RVA=0x14EDE20");
        }

        [Token(Token = "0x6015802")]
        [Address(RVA = "0x14EDE80", Offset = "0x14EC880", VA = "0x1814EDE80")]
        internal void _003CPrepareForPlaybackAsync_003Eg__OnSeekCompleted_007C2(VideoPlayer source)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015802 token=0x6015802 RVA=0x14EDE80");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200382A")]
    [CompilerGenerated]
    private struct _003CPrepareForPlaybackAsync_003Ed__26 : IAsyncStateMachine
    {
        [Token(Token = "0x40120E5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40120E6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x40120E7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public StreamingVideoPlayer _003C_003E4__this;

        [Token(Token = "0x40120E8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x40120E9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private _003C_003Ec__DisplayClass26_0 _003C_003E8__1;

        [Token(Token = "0x40120EA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private VideoPlayer _003CvideoPlayer_003E5__2;

        [Token(Token = "0x40120EB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x40120EC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__2;

        [Token(Token = "0x6015803")]
        [Address(RVA = "0x14EDEE0", Offset = "0x14EC8E0", VA = "0x1814EDEE0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015803 token=0x6015803 RVA=0x14EDEE0");
        }

        [Token(Token = "0x6015804")]
        [Address(RVA = "0x14EF0D0", Offset = "0x14EDAD0", VA = "0x1814EF0D0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015804 token=0x6015804 RVA=0x14EF0D0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200382B")]
    [CompilerGenerated]
    private struct _003CWarmupAsync_003Ed__25 : IAsyncStateMachine
    {
        [Token(Token = "0x40120ED")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40120EE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x40120EF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public StreamingVideoPlayer _003C_003E4__this;

        [Token(Token = "0x40120F0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x40120F1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private _003C_003Ec__DisplayClass25_0 _003C_003E8__1;

        [Token(Token = "0x40120F2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private VideoPlayer _003CvideoPlayer_003E5__2;

        [Token(Token = "0x40120F3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private bool _003CwarmedUp_003E5__3;

        [Token(Token = "0x40120F4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x41")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x6015805")]
        [Address(RVA = "0x14EF140", Offset = "0x14EDB40", VA = "0x1814EF140", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015805 token=0x6015805 RVA=0x14EF140");
        }

        [Token(Token = "0x6015806")]
        [Address(RVA = "0x14F0350", Offset = "0x14EED50", VA = "0x1814F0350", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015806 token=0x6015806 RVA=0x14F0350");
        }
    }

    [Token(Token = "0x40120D9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [SerializeField]
    private VideoPlayer _videoPlayer;

    [Token(Token = "0x40120DA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [Tooltip("Relative path in StreamingAssets (e.g. Folder_name/Video_name.mp4)")]
    [SerializeField]
    private string _streamingAssetsPath;

    [Token(Token = "0x40120DB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [SerializeField]
    private bool _loop;

    [Token(Token = "0x40120DC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private Renderer _outputRenderer;

    [Token(Token = "0x40120DD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private string _outputTexturePropertyName;

    [Token(Token = "0x40120DE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private int _outputTextureProperty;

    [Token(Token = "0x40120DF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private RenderTexture _outputTexture;

    [Token(Token = "0x40120E0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private MaterialPropertyBlock _propertyBlock;

    [Token(Token = "0x40120E1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private long _resumeFrame;

    [Token(Token = "0x170037F8")]
    public VideoPlayer VideoPlayer
    {
        [Token(Token = "0x60157E0")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x060157E0 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._videoPlayer;
        }
    }

    [Token(Token = "0x170037F9")]
    public string Path
    {
        [Token(Token = "0x60157E1")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x060157E1 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._streamingAssetsPath;
        }
    }

    [Token(Token = "0x170037FA")]
    public bool HasValidPath
    {
        [Token(Token = "0x60157E2")]
        [Address(RVA = "0x14EB3F0", Offset = "0x14E9DF0", VA = "0x1814EB3F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157E2 token=0x60157E2 RVA=0x14EB3F0"); }
    }

    [Token(Token = "0x170037FB")]
    public bool IsPlaying
    {
        [Token(Token = "0x60157E3")]
        [Address(RVA = "0x14EB480", Offset = "0x14E9E80", VA = "0x1814EB480")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157E3 token=0x60157E3 RVA=0x14EB480"); }
    }

    [Token(Token = "0x170037FC")]
    public Renderer OutputRenderer
    {
        [Token(Token = "0x60157E4")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x060157E4 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._outputRenderer;
        }
    }

    [Token(Token = "0x60157E5")]
    [Address(RVA = "0x14EB570", Offset = "0x14E9F70", VA = "0x1814EB570")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157E5 token=0x60157E5 RVA=0x14EB570");
    }

    [Token(Token = "0x60157E6")]
    [Address(RVA = "0x14EB590", Offset = "0x14E9F90", VA = "0x1814EB590")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157E6 token=0x60157E6 RVA=0x14EB590");
    }

    [Token(Token = "0x60157E7")]
    [Address(RVA = "0x14EB9B0", Offset = "0x14EA3B0", VA = "0x1814EB9B0")]
    private void EnsureVideoPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157E7 token=0x60157E7 RVA=0x14EB9B0");
    }

    [Token(Token = "0x60157E8")]
    [Address(RVA = "0x14EBAF0", Offset = "0x14EA4F0", VA = "0x1814EBAF0")]
    private void Configure()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157E8 token=0x60157E8 RVA=0x14EBAF0");
    }

    [Token(Token = "0x60157E9")]
    [Address(RVA = "0x14EBC10", Offset = "0x14EA610", VA = "0x1814EBC10")]
    private void ApplyStreamingAssetsPath()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157E9 token=0x60157E9 RVA=0x14EBC10");
    }

    [Token(Token = "0x60157EA")]
    [Address(RVA = "0x14EBE70", Offset = "0x14EA870", VA = "0x1814EBE70")]
    public void InitializePersistentOutput()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157EA token=0x60157EA RVA=0x14EBE70");
    }

    [Token(Token = "0x60157EB")]
    [Address(RVA = "0x14EC1D0", Offset = "0x14EABD0", VA = "0x1814EC1D0")]
    [AsyncStateMachine(typeof(_003CWarmupAsync_003Ed__25))]
    public Task<bool> WarmupAsync(CancellationToken cancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157EB token=0x60157EB RVA=0x14EC1D0");
    }

    [Token(Token = "0x60157EC")]
    [Address(RVA = "0x14EC3C0", Offset = "0x14EADC0", VA = "0x1814EC3C0")]
    [AsyncStateMachine(typeof(_003CPrepareForPlaybackAsync_003Ed__26))]
    public Task<bool> PrepareForPlaybackAsync(CancellationToken cancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157EC token=0x60157EC RVA=0x14EC3C0");
    }

    [Token(Token = "0x60157ED")]
    [Address(RVA = "0x14EC5C0", Offset = "0x14EAFC0", VA = "0x1814EC5C0")]
    public bool StartPreparedPlayback()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157ED token=0x60157ED RVA=0x14EC5C0");
    }

    [Token(Token = "0x60157EE")]
    [Address(RVA = "0x14EC6E0", Offset = "0x14EB0E0", VA = "0x1814EC6E0")]
    public void ReleasePlaybackResources()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157EE token=0x60157EE RVA=0x14EC6E0");
    }

    [Token(Token = "0x60157EF")]
    [Address(RVA = "0x14EC8B0", Offset = "0x14EB2B0", VA = "0x1814EC8B0")]
    private bool EnsureOutputTexture()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157EF token=0x60157EF RVA=0x14EC8B0");
    }

    [Token(Token = "0x60157F0")]
    [Address(RVA = "0x14ECB40", Offset = "0x14EB540", VA = "0x1814ECB40")]
    private void ApplyOutputTexture()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157F0 token=0x60157F0 RVA=0x14ECB40");
    }

    [Token(Token = "0x60157F1")]
    [Address(RVA = "0x14ECD00", Offset = "0x14EB700", VA = "0x1814ECD00")]
    private void DiscardOutputTexture()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157F1 token=0x60157F1 RVA=0x14ECD00");
    }

    [Token(Token = "0x60157F2")]
    [Address(RVA = "0x14ECFC0", Offset = "0x14EB9C0", VA = "0x1814ECFC0")]
    public void Prepare()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157F2 token=0x60157F2 RVA=0x14ECFC0");
    }

    [Token(Token = "0x60157F3")]
    [Address(RVA = "0x14ED0D0", Offset = "0x14EBAD0", VA = "0x1814ED0D0")]
    public void Play()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157F3 token=0x60157F3 RVA=0x14ED0D0");
    }

    [Token(Token = "0x60157F4")]
    [Address(RVA = "0x14ED300", Offset = "0x14EBD00", VA = "0x1814ED300")]
    public void Pause()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157F4 token=0x60157F4 RVA=0x14ED300");
    }

    [Token(Token = "0x60157F5")]
    [Address(RVA = "0x14ED480", Offset = "0x14EBE80", VA = "0x1814ED480")]
    public void Freeze()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157F5 token=0x60157F5 RVA=0x14ED480");
    }

    [Token(Token = "0x60157F6")]
    [Address(RVA = "0x14ED6C0", Offset = "0x14EC0C0", VA = "0x1814ED6C0")]
    public void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157F6 token=0x60157F6 RVA=0x14ED6C0");
    }

    [Token(Token = "0x60157F7")]
    [Address(RVA = "0x14ED880", Offset = "0x14EC280", VA = "0x1814ED880")]
    public void Restart()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157F7 token=0x60157F7 RVA=0x14ED880");
    }

    [Token(Token = "0x60157F8")]
    [Address(RVA = "0x14ED980", Offset = "0x14EC380", VA = "0x1814ED980")]
    private void OnPreparedForPlay(VideoPlayer source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157F8 token=0x60157F8 RVA=0x14ED980");
    }

    [Token(Token = "0x60157F9")]
    [Address(RVA = "0x14EDA90", Offset = "0x14EC490", VA = "0x1814EDA90")]
    private void OnPreparedForFreeze(VideoPlayer source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157F9 token=0x60157F9 RVA=0x14EDA90");
    }

    [Token(Token = "0x60157FA")]
    [Address(RVA = "0x14EDBA0", Offset = "0x14EC5A0", VA = "0x1814EDBA0")]
    public StreamingVideoPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157FA token=0x60157FA RVA=0x14EDBA0");
    }
}
