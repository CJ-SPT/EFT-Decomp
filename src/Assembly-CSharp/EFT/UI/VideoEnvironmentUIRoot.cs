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
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Video;

namespace EFT.UI;

[Token(Token = "0x200382D")]
public sealed class VideoEnvironmentUIRoot : EnvironmentUIRoot
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200382E")]
    [CompilerGenerated]
    private struct _003CResumePlaybackAsync_003Ed__8 : IAsyncStateMachine
    {
        [Token(Token = "0x40120FC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40120FD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40120FE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public VideoEnvironmentUIRoot _003C_003E4__this;

        [Token(Token = "0x40120FF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x4012100")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<bool[]> _003C_003Eu__1;

        [Token(Token = "0x601581B")]
        [Address(RVA = "0x14F2E00", Offset = "0x14F1800", VA = "0x1814F2E00", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601581B token=0x601581B RVA=0x14F2E00");
        }

        [Token(Token = "0x601581C")]
        [Address(RVA = "0x14F33C0", Offset = "0x14F1DC0", VA = "0x1814F33C0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601581C token=0x601581C RVA=0x14F33C0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200382F")]
    [CompilerGenerated]
    private struct _003CWarmupAsync_003Ed__7 : IAsyncStateMachine
    {
        [Token(Token = "0x4012101")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4012102")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4012103")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public VideoEnvironmentUIRoot _003C_003E4__this;

        [Token(Token = "0x4012104")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x4012105")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<bool[]> _003C_003Eu__1;

        [Token(Token = "0x601581D")]
        [Address(RVA = "0x14F3420", Offset = "0x14F1E20", VA = "0x1814F3420", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601581D token=0x601581D RVA=0x14F3420");
        }

        [Token(Token = "0x601581E")]
        [Address(RVA = "0x14F38B0", Offset = "0x14F22B0", VA = "0x1814F38B0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601581E token=0x601581E RVA=0x14F38B0");
        }
    }

    [Token(Token = "0x40120F6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    [SerializeField]
    private GameObject _videoHolderGameObject;

    [Token(Token = "0x40120F7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private readonly HashSet<string> _loggedErrors;

    [Token(Token = "0x40120F8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private StreamingVideoPlayer[] _videoPlayers;

    [Token(Token = "0x40120F9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private Renderer[] _videoRenderers;

    [Token(Token = "0x40120FA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private Animator[] _synchronizedAnimators;

    [Token(Token = "0x40120FB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private CancellationTokenSource _playbackCancellation;

    [Token(Token = "0x601580D")]
    [Address(RVA = "0x14F0C60", Offset = "0x14EF660", VA = "0x1814F0C60", Slot = "5")]
    public override void Show(Action callbackOnShow)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601580D token=0x601580D RVA=0x14F0C60");
    }

    [Token(Token = "0x601580E")]
    [Address(RVA = "0x14F0E80", Offset = "0x14EF880", VA = "0x1814F0E80", Slot = "4")]
    [AsyncStateMachine(typeof(_003CWarmupAsync_003Ed__7))]
    public override Task WarmupAsync(CancellationToken cancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601580E token=0x601580E RVA=0x14F0E80");
    }

    [Token(Token = "0x601580F")]
    [Address(RVA = "0x14F1080", Offset = "0x14EFA80", VA = "0x1814F1080")]
    [AsyncStateMachine(typeof(_003CResumePlaybackAsync_003Ed__8))]
    private Task ResumePlaybackAsync(CancellationToken cancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601580F token=0x601580F RVA=0x14F1080");
    }

    [Token(Token = "0x6015810")]
    [Address(RVA = "0x14F1280", Offset = "0x14EFC80", VA = "0x1814F1280", Slot = "6")]
    public override void Hide(Action callbackOnHide)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015810 token=0x6015810 RVA=0x14F1280");
    }

    [Token(Token = "0x6015811")]
    [Address(RVA = "0x14F1360", Offset = "0x14EFD60", VA = "0x1814F1360", Slot = "7")]
    public override void Init(Camera alignmentCamera, IReadOnlyCollection<EEventType> events, bool isMain, EGameMode gameMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015811 token=0x6015811 RVA=0x14F1360");
    }

    [Token(Token = "0x6015812")]
    [Address(RVA = "0x14F1E40", Offset = "0x14F0840", VA = "0x1814F1E40")]
    private void SetVideoRenderersEnabled(bool enabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015812 token=0x6015812 RVA=0x14F1E40");
    }

    [Token(Token = "0x6015813")]
    [Address(RVA = "0x14F1F80", Offset = "0x14F0980", VA = "0x1814F1F80")]
    private void ReleaseVideos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015813 token=0x6015813 RVA=0x14F1F80");
    }

    [Token(Token = "0x6015814")]
    [Address(RVA = "0x14F21B0", Offset = "0x14F0BB0", VA = "0x1814F21B0")]
    private void PauseVideos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015814 token=0x6015814 RVA=0x14F21B0");
    }

    [Token(Token = "0x6015815")]
    [Address(RVA = "0x14F2390", Offset = "0x14F0D90", VA = "0x1814F2390")]
    private void SetAnimatorsEnabled(bool enabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015815 token=0x6015815 RVA=0x14F2390");
    }

    [Token(Token = "0x6015816")]
    [Address(RVA = "0x14F24D0", Offset = "0x14F0ED0", VA = "0x1814F24D0")]
    private void CancelPlaybackPreparation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015816 token=0x6015816 RVA=0x14F24D0");
    }

    [Token(Token = "0x6015817")]
    [Address(RVA = "0x14F25A0", Offset = "0x14F0FA0", VA = "0x1814F25A0")]
    private void SubscribeToErrors(VideoPlayer videoPlayer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015817 token=0x6015817 RVA=0x14F25A0");
    }

    [Token(Token = "0x6015818")]
    [Address(RVA = "0x14F2700", Offset = "0x14F1100", VA = "0x1814F2700")]
    private void HandleVideoError(VideoPlayer source, string message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015818 token=0x6015818 RVA=0x14F2700");
    }

    [Token(Token = "0x6015819")]
    [Address(RVA = "0x14F29E0", Offset = "0x14F13E0", VA = "0x1814F29E0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015819 token=0x6015819 RVA=0x14F29E0");
    }

    [Token(Token = "0x601581A")]
    [Address(RVA = "0x14F2D00", Offset = "0x14F1700", VA = "0x1814F2D00")]
    public VideoEnvironmentUIRoot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601581A token=0x601581A RVA=0x14F2D00");
    }
}
