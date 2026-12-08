// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Video;

namespace EFT.Hideout;

[Token(Token = "0x20024CB")]
[RequireComponent(typeof(VideoPlayer))]
public sealed class VideoAmbiance : InteractiveAmbianceObject<VideoAmbiance.VideoPlaybackSettings>
{
    [Token(Token = "0x20024CC")]
    private sealed class CurrentVideoClip
    {
        [Token(Token = "0x400CFB1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public VideoClip VideoClip;

        [Token(Token = "0x400CFB2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public float CurrentTime;

        [Token(Token = "0x600E784")]
        [Address(RVA = "0xCE3BB0", Offset = "0xCE25B0", VA = "0x180CE3BB0")]
        public CurrentVideoClip(VideoClip clip)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E784 token=0x600E784 RVA=0xCE3BB0");
        }
    }

    [Serializable]
    [Token(Token = "0x20024CD")]
    public sealed class VideoPlaybackSettings
    {
        [Token(Token = "0x400CFB3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public List<VideoClip> VideoClips;

        [Token(Token = "0x400CFB4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public bool PlayerEnabled;

        [Token(Token = "0x600E785")]
        [Address(RVA = "0xCE3C20", Offset = "0xCE2620", VA = "0x180CE3C20")]
        public VideoClip GetRandomClip(VideoClip lastClip)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E785 token=0x600E785 RVA=0xCE3C20");
        }

        [Token(Token = "0x600E786")]
        [Address(RVA = "0xCE3E40", Offset = "0xCE2840", VA = "0x180CE3E40")]
        public VideoPlaybackSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E786 token=0x600E786 RVA=0xCE3E40");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20024CE")]
    [CompilerGenerated]
    private struct _003CPerformInteraction_003Ed__10 : IAsyncStateMachine
    {
        [Token(Token = "0x400CFB5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400CFB6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x400CFB7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public VideoAmbiance _003C_003E4__this;

        [Token(Token = "0x400CFB8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ELightStatus status;

        [Token(Token = "0x400CFB9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x600E787")]
        [Address(RVA = "0xCE3F00", Offset = "0xCE2900", VA = "0x180CE3F00", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E787 token=0x600E787 RVA=0xCE3F00");
        }

        [Token(Token = "0x600E788")]
        [Address(RVA = "0xCE42A0", Offset = "0xCE2CA0", VA = "0x180CE42A0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E788 token=0x600E788 RVA=0xCE42A0");
        }
    }

    [Token(Token = "0x400CFAE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private VideoPlayer _videoPlayer;

    [Token(Token = "0x400CFAF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private Stopwatch _stopwatch;

    [Token(Token = "0x400CFB0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private Dictionary<ELightStatus, CurrentVideoClip> _currentClips;

    [Token(Token = "0x600E77B")]
    [Address(RVA = "0xCE2D30", Offset = "0xCE1730", VA = "0x180CE2D30")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E77B token=0x600E77B RVA=0xCE2D30");
    }

    [Token(Token = "0x600E77C")]
    [Address(RVA = "0xCE2E50", Offset = "0xCE1850", VA = "0x180CE2E50", Slot = "17")]
    protected override void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E77C token=0x600E77C RVA=0xCE2E50");
    }

    [Token(Token = "0x600E77D")]
    [Address(RVA = "0xCE2F60", Offset = "0xCE1960", VA = "0x180CE2F60", Slot = "18")]
    protected override void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E77D token=0x600E77D RVA=0xCE2F60");
    }

    [Token(Token = "0x600E77E")]
    [Address(RVA = "0xCE3070", Offset = "0xCE1A70", VA = "0x180CE3070")]
    private void Play(VideoClip lastClip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E77E token=0x600E77E RVA=0xCE3070");
    }

    [Token(Token = "0x600E77F")]
    [Address(RVA = "0xCE36B0", Offset = "0xCE20B0", VA = "0x180CE36B0")]
    private void NextClip(VideoPlayer source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E77F token=0x600E77F RVA=0xCE36B0");
    }

    [Token(Token = "0x600E780")]
    [Address(RVA = "0xCE37A0", Offset = "0xCE21A0", VA = "0x180CE37A0", Slot = "14")]
    [AsyncStateMachine(typeof(_003CPerformInteraction_003Ed__10))]
    public override Task<bool> PerformInteraction(ELightStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E780 token=0x600E780 RVA=0xCE37A0");
    }

    [Token(Token = "0x600E781")]
    [Address(RVA = "0xCE3930", Offset = "0xCE2330", VA = "0x180CE3930")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E781 token=0x600E781 RVA=0xCE3930");
    }

    [Token(Token = "0x600E782")]
    [Address(RVA = "0xCE39D0", Offset = "0xCE23D0", VA = "0x180CE39D0")]
    public VideoAmbiance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E782 token=0x600E782 RVA=0xCE39D0");
    }

    [Token(Token = "0x600E783")]
    [Address(RVA = "0xCE3B60", Offset = "0xCE2560", VA = "0x180CE3B60")]
    [CompilerGenerated]
    [DebuggerHidden]
    private Task<bool> _003C_003En__0(ELightStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E783 token=0x600E783 RVA=0xCE3B60");
    }
}
