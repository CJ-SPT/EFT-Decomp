// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using CommonAssets.Scripts.Game.GameTriggers.Handlers;
using EFT.GlobalEvents.AudioEvents;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.GameTriggers;

[Token(Token = "0x2003351")]
[Obfuscation(Exclude = true)]
public class HandlerPlaySoundSequenced : HandlerPlaybackStateBase, ITriggerEntity
{
    [Token(Token = "0x2003352")]
    private enum EPlaybackState
    {
        [Token(Token = "0x40107D3")]
        Idle,

        [Token(Token = "0x40107D4")]
        Playing,

        [Token(Token = "0x40107D5")]
        Stopped,
    }

    [Token(Token = "0x2003353")]
    private readonly struct ClipTiming
    {
        [Token(Token = "0x40107D6")]
        [FieldOffset(Offset = "0x0")]
        public readonly bool hasStartClip;

        [Token(Token = "0x40107D7")]
        [FieldOffset(Offset = "0x1")]
        public readonly bool hasLoopClip;

        [Token(Token = "0x40107D8")]
        [FieldOffset(Offset = "0x4")]
        public readonly float startLenSeconds;

        [Token(Token = "0x40107D9")]
        [FieldOffset(Offset = "0x8")]
        public readonly float loopLenSeconds;

        [Token(Token = "0x601373F")]
        [Address(RVA = "0x123D320", Offset = "0x123BD20", VA = "0x18123D320")]
        public ClipTiming(bool hasStartClip, bool hasLoopClip, float startLenSeconds, float loopLenSeconds)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601373F token=0x601373F RVA=0x123D320");
        }
    }

    [Token(Token = "0x2003354")]
    private readonly struct PlaybackSchedule
    {
        [Token(Token = "0x40107DA")]
        [FieldOffset(Offset = "0x0")]
        public readonly bool playStart;

        [Token(Token = "0x40107DB")]
        [FieldOffset(Offset = "0x4")]
        public readonly float startClipOffsetSeconds;

        [Token(Token = "0x40107DC")]
        [FieldOffset(Offset = "0x8")]
        public readonly bool playLoop;

        [Token(Token = "0x40107DD")]
        [FieldOffset(Offset = "0xC")]
        public readonly float loopDelayAfterLookahead;

        [Token(Token = "0x40107DE")]
        [FieldOffset(Offset = "0x10")]
        public readonly float loopClipOffsetSeconds;

        [Token(Token = "0x1700325B")]
        public static PlaybackSchedule Silence
        {
            [Token(Token = "0x6013741")]
            [Address(RVA = "0xC92E70", Offset = "0xC91870", VA = "0x180C92E70")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013741 token=0x6013741 RVA=0xC92E70"); }
        }

        [Token(Token = "0x6013740")]
        [Address(RVA = "0x123D340", Offset = "0x123BD40", VA = "0x18123D340")]
        public PlaybackSchedule(
            bool playStart,
            float startClipOffsetSeconds,
            bool playLoop,
            float loopDelayAfterLookahead,
            float loopClipOffsetSeconds
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013740 token=0x6013740 RVA=0x123D340");
        }
    }

    [Token(Token = "0x2003355")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass40_0
    {
        [Token(Token = "0x40107DF")]
        [FieldOffset(Offset = "0x10")]
        public AudioHandle handleCopy;

        [Token(Token = "0x6013742")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass40_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013742 token=0x6013742 RVA=0x6C2000");
        }

        [Token(Token = "0x6013743")]
        [Address(RVA = "0x123D370", Offset = "0x123BD70", VA = "0x18123D370")]
        internal void _003CFadeOutAndRelease_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013743 token=0x6013743 RVA=0x123D370");
        }
    }

    [Token(Token = "0x2003356")]
    [CompilerGenerated]
    private sealed class _003Cget_InputTriggerIds_003Ed__45
        : IEnumerable<string>,
            IEnumerable,
            IEnumerator<string>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x40107E0")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40107E1")]
        [FieldOffset(Offset = "0x18")]
        private string _003C_003E2__current;

        [Token(Token = "0x40107E2")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x40107E3")]
        [FieldOffset(Offset = "0x28")]
        public HandlerPlaySoundSequenced _003C_003E4__this;

        [Token(Token = "0x1700325C")]
        private string System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EString_003E_002ECurrent
        {
            [Token(Token = "0x6013747")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013747 token=0x6013747 RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700325D")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6013749")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013749 token=0x6013749 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6013744")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003Cget_InputTriggerIds_003Ed__45(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013744 token=0x6013744 RVA=0x76B320");
        }

        [Token(Token = "0x6013745")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013745 token=0x6013745 RVA=0x6C2000");
        }

        [Token(Token = "0x6013746")]
        [Address(RVA = "0x1230C20", Offset = "0x122F620", VA = "0x181230C20", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013746 token=0x6013746 RVA=0x1230C20");
        }

        [Token(Token = "0x6013748")]
        [Address(RVA = "0x123D3E0", Offset = "0x123BDE0", VA = "0x18123D3E0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013748 token=0x6013748 RVA=0x123D3E0");
        }

        [Token(Token = "0x601374A")]
        [Address(RVA = "0x123D420", Offset = "0x123BE20", VA = "0x18123D420", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<string> System_002ECollections_002EGeneric_002EIEnumerable_003CSystem_002EString_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601374A token=0x601374A RVA=0x123D420");
        }

        [Token(Token = "0x601374B")]
        [Address(RVA = "0x123D420", Offset = "0x123BE20", VA = "0x18123D420", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601374B token=0x601374B RVA=0x123D420");
        }
    }

    [Token(Token = "0x2003357")]
    [CompilerGenerated]
    private sealed class _003Cget_OutputTriggerIds_003Ed__48
        : IEnumerable<string>,
            IEnumerable,
            IEnumerator<string>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x40107E4")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40107E5")]
        [FieldOffset(Offset = "0x18")]
        private string _003C_003E2__current;

        [Token(Token = "0x40107E6")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x1700325E")]
        private string System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EString_003E_002ECurrent
        {
            [Token(Token = "0x601374F")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601374F token=0x601374F RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700325F")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6013751")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013751 token=0x6013751 RVA=0x765DD0"); }
        }

        [Token(Token = "0x601374C")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003Cget_OutputTriggerIds_003Ed__48(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601374C token=0x601374C RVA=0x76B320");
        }

        [Token(Token = "0x601374D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601374D token=0x601374D RVA=0x6C2000");
        }

        [Token(Token = "0x601374E")]
        [Address(RVA = "0x117AC60", Offset = "0x1179660", VA = "0x18117AC60", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601374E token=0x601374E RVA=0x117AC60");
        }

        [Token(Token = "0x6013750")]
        [Address(RVA = "0x123D4F0", Offset = "0x123BEF0", VA = "0x18123D4F0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013750 token=0x6013750 RVA=0x123D4F0");
        }

        [Token(Token = "0x6013752")]
        [Address(RVA = "0x123D530", Offset = "0x123BF30", VA = "0x18123D530", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<string> System_002ECollections_002EGeneric_002EIEnumerable_003CSystem_002EString_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013752 token=0x6013752 RVA=0x123D530");
        }

        [Token(Token = "0x6013753")]
        [Address(RVA = "0x123D530", Offset = "0x123BF30", VA = "0x18123D530", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013753 token=0x6013753 RVA=0x123D530");
        }
    }

    [Token(Token = "0x40107BF")]
    private const float MIN_TIMELINE_PHASE_SECONDS = 1E-05f;

    [Token(Token = "0x40107C0")]
    [FieldOffset(Offset = "0x20")]
    [Header("Network playback: add PlaybackStateSync to this object and assign this handler in its list.")]
    [SerializeField]
    private string _playTriggerId;

    [Token(Token = "0x40107C1")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private string _stopTriggerId;

    [Token(Token = "0x40107C2")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private bool _playOnSoundSystemInit;

    [Token(Token = "0x40107C3")]
    [FieldOffset(Offset = "0x31")]
    [SerializeField]
    private bool _playOnce;

    [Token(Token = "0x40107C4")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    private float _startFade;

    [Token(Token = "0x40107C5")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private float _endFade;

    [Token(Token = "0x40107C6")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private HandlerPlaySoundAdvanced.PlaySoundConfig _startSound;

    [Token(Token = "0x40107C7")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private HandlerPlaySoundAdvanced.PlaySoundConfig _loopSound;

    [Token(Token = "0x40107C8")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private HandlerPlaySoundAdvanced.PlaySoundConfig _endSound;

    [Token(Token = "0x40107C9")]
    [FieldOffset(Offset = "0x118")]
    [SerializeField]
    private Transform _overrideSoundPosition;

    [Token(Token = "0x40107CA")]
    [FieldOffset(Offset = "0x120")]
    [SerializeField]
    private bool _trackTransform;

    [Token(Token = "0x40107CB")]
    [FieldOffset(Offset = "0x128")]
    [SerializeField]
    private AnimationCurve _rolloffCurve;

    [Token(Token = "0x40107CC")]
    [FieldOffset(Offset = "0x130")]
    [SerializeField]
    private AnimationCurve _spatialBlendCurve;

    [Token(Token = "0x40107CD")]
    [FieldOffset(Offset = "0x138")]
    private AudioHandle _startHandle;

    [Token(Token = "0x40107CE")]
    [FieldOffset(Offset = "0x148")]
    private AudioHandle _loopHandle;

    [Token(Token = "0x40107CF")]
    [FieldOffset(Offset = "0x158")]
    private EPlaybackState _state;

    [Token(Token = "0x40107D0")]
    [FieldOffset(Offset = "0x160")]
    private Action _unsubOnDestroy;

    [Token(Token = "0x40107D1")]
    [FieldOffset(Offset = "0x168")]
    [CompilerGenerated]
    private new Action<bool> m_StateChanged;

    [Token(Token = "0x17003256")]
    protected override bool IsPlaybackActive
    {
        [Token(Token = "0x6013722")]
        [Address(RVA = "0x123A390", Offset = "0x1238D90", VA = "0x18123A390", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013722 token=0x6013722 RVA=0x123A390"); }
    }

    [Token(Token = "0x17003257")]
    public IEnumerable<string> InputTriggerIds
    {
        [Token(Token = "0x6013737")]
        [Address(RVA = "0x123D1C0", Offset = "0x123BBC0", VA = "0x18123D1C0", Slot = "10")]
        [IteratorStateMachine(typeof(_003Cget_InputTriggerIds_003Ed__45))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013737 token=0x6013737 RVA=0x123D1C0"); }
    }

    [Token(Token = "0x17003258")]
    public IEnumerable<string> OutputTriggerIds
    {
        [Token(Token = "0x6013739")]
        [Address(RVA = "0x123D270", Offset = "0x123BC70", VA = "0x18123D270", Slot = "11")]
        [IteratorStateMachine(typeof(_003Cget_OutputTriggerIds_003Ed__48))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013739 token=0x6013739 RVA=0x123D270"); }
    }

    [Token(Token = "0x17003259")]
    public GameObject GameObject
    {
        [Token(Token = "0x601373A")]
        [Address(RVA = "0x1229920", Offset = "0x1228320", VA = "0x181229920", Slot = "14")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601373A token=0x601373A RVA=0x1229920"); }
    }

    [Token(Token = "0x1700325A")]
    public bool IsClientAuthority
    {
        [Token(Token = "0x601373B")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "13")]
        get
        {
            // Reimplemented token=0x0601373B nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x140003DC")]
    public override event Action<bool> StateChanged
    {
        [Token(Token = "0x6013723")]
        [Address(RVA = "0x123A3A0", Offset = "0x1238DA0", VA = "0x18123A3A0", Slot = "4")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013723 token=0x6013723 RVA=0x123A3A0"); }
        [Token(Token = "0x6013724")]
        [Address(RVA = "0x123A4C0", Offset = "0x1238EC0", VA = "0x18123A4C0", Slot = "5")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013724 token=0x6013724 RVA=0x123A4C0"); }
    }

    [Token(Token = "0x6013725")]
    [Address(RVA = "0x123A5E0", Offset = "0x1238FE0", VA = "0x18123A5E0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013725 token=0x6013725 RVA=0x123A5E0");
    }

    [Token(Token = "0x6013726")]
    [Address(RVA = "0x123A770", Offset = "0x1239170", VA = "0x18123A770")]
    private void OnAudioSystemInit(AmbientAudioSystemInitializedEvent initializedEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013726 token=0x6013726 RVA=0x123A770");
    }

    [Token(Token = "0x6013727")]
    [Address(RVA = "0x123A7C0", Offset = "0x12391C0", VA = "0x18123A7C0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013727 token=0x6013727 RVA=0x123A7C0");
    }

    [Token(Token = "0x6013728")]
    [Address(RVA = "0x123A770", Offset = "0x1239170", VA = "0x18123A770")]
    private void PlaySound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013728 token=0x6013728 RVA=0x123A770");
    }

    [Token(Token = "0x6013729")]
    [Address(RVA = "0x123A8D0", Offset = "0x12392D0", VA = "0x18123A8D0")]
    private bool TryPlaySound(bool usePlaybackTimeline, double playbackElapsedSeconds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013729 token=0x6013729 RVA=0x123A8D0");
    }

    [Token(Token = "0x601372A")]
    [Address(RVA = "0x123BA20", Offset = "0x123A420", VA = "0x18123BA20")]
    private ClipTiming BuildClipTiming()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601372A token=0x601372A RVA=0x123BA20");
    }

    [Token(Token = "0x601372B")]
    [Address(RVA = "0x123BC40", Offset = "0x123A640", VA = "0x18123BC40")]
    private static PlaybackSchedule ScheduleLoopPhase(in ClipTiming clips, double loopTimelineSeconds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601372B token=0x601372B RVA=0x123BC40");
    }

    [Token(Token = "0x601372C")]
    [Address(RVA = "0x123BCA0", Offset = "0x123A6A0", VA = "0x18123BCA0")]
    private PlaybackSchedule BuildPlaybackSchedule(bool usePlaybackTimeline, double playbackElapsedSeconds, in ClipTiming clips)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601372C token=0x601372C RVA=0x123BCA0");
    }

    [Token(Token = "0x601372D")]
    [Address(RVA = "0x123BE90", Offset = "0x123A890", VA = "0x18123BE90", Slot = "8")]
    protected override void StopPlayback()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601372D token=0x601372D RVA=0x123BE90");
    }

    [Token(Token = "0x601372E")]
    [Address(RVA = "0x123BEA0", Offset = "0x123A8A0", VA = "0x18123BEA0", Slot = "9")]
    protected override void ApplyPlaybackElapsed(double elapsedSeconds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601372E token=0x601372E RVA=0x123BEA0");
    }

    [Token(Token = "0x601372F")]
    [Address(RVA = "0x123BEB0", Offset = "0x123A8B0", VA = "0x18123BEB0")]
    private SpatialAudioBuilder BuildPlay(
        BetterAudio betterAudio,
        HandlerPlaySoundAdvanced.PlaySoundConfig soundConfig,
        Vector3 position,
        GameObject occlusionObject
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601372F token=0x601372F RVA=0x123BEB0");
    }

    [Token(Token = "0x6013730")]
    [Address(RVA = "0x123C300", Offset = "0x123AD00", VA = "0x18123C300")]
    private static void ApplyCustomCurve(AudioHandle handle, AudioSourceCurveType curveType, AnimationCurve curve)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013730 token=0x6013730 RVA=0x123C300");
    }

    [Token(Token = "0x6013731")]
    [Address(RVA = "0x123C3D0", Offset = "0x123ADD0", VA = "0x18123C3D0")]
    private void GetSoundPlacement(out Vector3 position, out GameObject trackedObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013731 token=0x6013731 RVA=0x123C3D0");
    }

    [Token(Token = "0x6013732")]
    [Address(RVA = "0x8707C0", Offset = "0x86F1C0", VA = "0x1808707C0")]
    private static float SafePitch(float pitch)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013732 token=0x6013732 RVA=0x8707C0");
    }

    [Token(Token = "0x6013733")]
    [Address(RVA = "0x123C710", Offset = "0x123B110", VA = "0x18123C710")]
    private static void FadeOutAndRelease(ref AudioHandle handle, float fade)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013733 token=0x6013733 RVA=0x123C710");
    }

    [Token(Token = "0x6013734")]
    [Address(RVA = "0x123C910", Offset = "0x123B310", VA = "0x18123C910")]
    private void StopSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013734 token=0x6013734 RVA=0x123C910");
    }

    [Token(Token = "0x6013735")]
    [Address(RVA = "0x123D100", Offset = "0x123BB00", VA = "0x18123D100")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013735 token=0x6013735 RVA=0x123D100");
    }

    [Token(Token = "0x6013736")]
    [Address(RVA = "0x123D160", Offset = "0x123BB60", VA = "0x18123D160", Slot = "6")]
    public override void ApplyState(bool state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013736 token=0x6013736 RVA=0x123D160");
    }

    [Token(Token = "0x6013738")]
    [Address(RVA = "0x1230210", Offset = "0x122EC10", VA = "0x181230210", Slot = "12")]
    public bool TryRenameId(string oldId, string newId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013738 token=0x6013738 RVA=0x1230210");
    }

    [Token(Token = "0x601373C")]
    [Address(RVA = "0x123D2C0", Offset = "0x123BCC0", VA = "0x18123D2C0")]
    public HandlerPlaySoundSequenced()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601373C token=0x601373C RVA=0x123D2C0");
    }

    [Token(Token = "0x601373D")]
    [Address(RVA = "0x123A770", Offset = "0x1239170", VA = "0x18123A770")]
    [CompilerGenerated]
    private void _003CStart_003Eb__28_0(TriggerEvent _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601373D token=0x601373D RVA=0x123A770");
    }

    [Token(Token = "0x601373E")]
    [Address(RVA = "0x123BE90", Offset = "0x123A890", VA = "0x18123BE90")]
    [CompilerGenerated]
    private void _003CStart_003Eb__28_1(TriggerEvent _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601373E token=0x601373E RVA=0x123BE90");
    }
}
