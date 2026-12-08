// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Hideout;

[Token(Token = "0x20024AA")]
[RequireComponent(typeof(AudioArray))]
public sealed class AudioAmbiance : InteractiveAmbianceObject<IAudioPlaybackSettings>
{
    [Serializable]
    [Token(Token = "0x20024AB")]
    public sealed class MuteSettings : IAudioPlaybackSettings
    {
        [Token(Token = "0x600E700")]
        [Address(RVA = "0xCDD060", Offset = "0xCDBA60", VA = "0x180CDD060", Slot = "4")]
        public void Play(AudioArray audioArray, ELightStatus status, bool firstStart)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E700 token=0x600E700 RVA=0xCDD060");
        }

        [Token(Token = "0x600E701")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        public void Pause(AudioArray audioArray)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E701 token=0x600E701 RVA=0x6C2000");
        }

        [Token(Token = "0x600E702")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public MuteSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E702 token=0x600E702 RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x20024AC")]
    public sealed class SimpleAudioSettings : IAudioPlaybackSettings
    {
        [Token(Token = "0x400CF4C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        [SerializeField]
        private AudioClip _audioClip;

        [Token(Token = "0x400CF4D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        [SerializeField]
        private bool _loop;

        [Token(Token = "0x600E703")]
        [Address(RVA = "0xCDD090", Offset = "0xCDBA90", VA = "0x180CDD090", Slot = "4")]
        public void Play(AudioArray audioArray, ELightStatus status, bool firstStart)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E703 token=0x600E703 RVA=0xCDD090");
        }

        [Token(Token = "0x600E704")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        public void Pause(AudioArray audioArray)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E704 token=0x600E704 RVA=0x6C2000");
        }

        [Token(Token = "0x600E705")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public SimpleAudioSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E705 token=0x600E705 RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x20024AD")]
    public sealed class PlaybackSettings : IAudioPlaybackSettings
    {
        [Token(Token = "0x400CF4E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        [SerializeField]
        private AudioSequence _audioSequence;

        [Token(Token = "0x17002161")]
        public AudioSequence AudioSequence
        {
            [Token(Token = "0x600E706")]
            [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
            get
            {
                // Reimplemented token=0x0600E706 nativeRVA=0x747140.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._audioSequence;
            }
        }

        [Token(Token = "0x600E707")]
        [Address(RVA = "0xCDD0F0", Offset = "0xCDBAF0", VA = "0x180CDD0F0", Slot = "4")]
        public void Play(AudioArray audioArray, ELightStatus status, bool firstStart)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E707 token=0x600E707 RVA=0xCDD0F0");
        }

        [Token(Token = "0x600E708")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        public void Pause(AudioArray audioArray)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E708 token=0x600E708 RVA=0x6C2000");
        }

        [Token(Token = "0x600E709")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public PlaybackSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E709 token=0x600E709 RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x20024AE")]
    public sealed class ContinuingPlaybackSettings : IAudioPlaybackSettings
    {
        [Token(Token = "0x20024AF")]
        [CompilerGenerated]
        private sealed class _003C_003Ec__DisplayClass5_0
        {
            [Token(Token = "0x400CF53")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public ContinuingPlaybackSettings _003C_003E4__this;

            [Token(Token = "0x400CF54")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public AudioArray audioArray;

            [Token(Token = "0x400CF55")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public ELightStatus status;

            [Token(Token = "0x600E70D")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec__DisplayClass5_0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E70D token=0x600E70D RVA=0x6C2000");
            }

            [Token(Token = "0x600E70E")]
            [Address(RVA = "0xCDD7A0", Offset = "0xCDC1A0", VA = "0x180CDD7A0")]
            internal void _003CPlay_003Eg__NextTrack_007C0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E70E token=0x600E70E RVA=0xCDD7A0");
            }
        }

        [Token(Token = "0x400CF4F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public List<AudioClip> TrackList;

        [Token(Token = "0x400CF50")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private float _currentTime;

        [Token(Token = "0x400CF51")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private Stopwatch _stopwatch;

        [Token(Token = "0x400CF52")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private AudioClip _currentClip;

        [Token(Token = "0x600E70A")]
        [Address(RVA = "0xCDD180", Offset = "0xCDBB80", VA = "0x180CDD180", Slot = "5")]
        public void Pause(AudioArray audioArray)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E70A token=0x600E70A RVA=0xCDD180");
        }

        [Token(Token = "0x600E70B")]
        [Address(RVA = "0xCDD280", Offset = "0xCDBC80", VA = "0x180CDD280", Slot = "4")]
        public void Play(AudioArray audioArray, ELightStatus status, bool firstStart)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E70B token=0x600E70B RVA=0xCDD280");
        }

        [Token(Token = "0x600E70C")]
        [Address(RVA = "0xCDD650", Offset = "0xCDC050", VA = "0x180CDD650")]
        public ContinuingPlaybackSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E70C token=0x600E70C RVA=0xCDD650");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20024B0")]
    [CompilerGenerated]
    private struct _003CPerformInteraction_003Ed__7 : IAsyncStateMachine
    {
        [Token(Token = "0x400CF56")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400CF57")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x400CF58")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public AudioAmbiance _003C_003E4__this;

        [Token(Token = "0x400CF59")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ELightStatus status;

        [Token(Token = "0x400CF5A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x600E70F")]
        [Address(RVA = "0xCDD9E0", Offset = "0xCDC3E0", VA = "0x180CDD9E0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E70F token=0x600E70F RVA=0xCDD9E0");
        }

        [Token(Token = "0x600E710")]
        [Address(RVA = "0xCDDFB0", Offset = "0xCDC9B0", VA = "0x180CDDFB0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E710 token=0x600E710 RVA=0xCDDFB0");
        }
    }

    [Token(Token = "0x400CF4B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private AudioArray _audioArray;

    [Token(Token = "0x600E6FA")]
    [Address(RVA = "0xCDCB40", Offset = "0xCDB540", VA = "0x180CDCB40")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E6FA token=0x600E6FA RVA=0xCDCB40");
    }

    [Token(Token = "0x600E6FB")]
    [Address(RVA = "0xCDCC10", Offset = "0xCDB610", VA = "0x180CDCC10", Slot = "17")]
    protected override void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E6FB token=0x600E6FB RVA=0xCDCC10");
    }

    [Token(Token = "0x600E6FC")]
    [Address(RVA = "0xCDCD20", Offset = "0xCDB720", VA = "0x180CDCD20", Slot = "14")]
    [AsyncStateMachine(typeof(_003CPerformInteraction_003Ed__7))]
    public override Task<bool> PerformInteraction(ELightStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E6FC token=0x600E6FC RVA=0xCDCD20");
    }

    [Token(Token = "0x600E6FD")]
    [Address(RVA = "0xCDCEB0", Offset = "0xCDB8B0", VA = "0x180CDCEB0")]
    internal void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E6FD token=0x600E6FD RVA=0xCDCEB0");
    }

    [Token(Token = "0x600E6FE")]
    [Address(RVA = "0xCDCFB0", Offset = "0xCDB9B0", VA = "0x180CDCFB0")]
    public AudioAmbiance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E6FE token=0x600E6FE RVA=0xCDCFB0");
    }

    [Token(Token = "0x600E6FF")]
    [Address(RVA = "0xCDD010", Offset = "0xCDBA10", VA = "0x180CDD010")]
    [CompilerGenerated]
    [DebuggerHidden]
    private Task<bool> _003C_003En__0(ELightStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E6FF token=0x600E6FF RVA=0xCDD010");
    }
}
