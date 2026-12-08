// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonAssets.Scripts.Game.GameTriggers.Handlers;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Audio;

namespace CommonAssets.Scripts.Audio;

[Token(Token = "0x2001609")]
public class SyncLoopSoundPlayer : HandlerStateBase
{
    [Token(Token = "0x200160A")]
    [CompilerGenerated]
    private sealed class _003CPlayCoroutine_003Ed__17 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4008466")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4008467")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4008468")]
        [FieldOffset(Offset = "0x20")]
        public SyncLoopSoundPlayer _003C_003E4__this;

        [Token(Token = "0x170014A6")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6008DEB")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DEB token=0x6008DEB RVA=0x765DD0"); }
        }

        [Token(Token = "0x170014A7")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6008DED")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DED token=0x6008DED RVA=0x765DD0"); }
        }

        [Token(Token = "0x6008DE8")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CPlayCoroutine_003Ed__17(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DE8 token=0x6008DE8 RVA=0x6C2010");
        }

        [Token(Token = "0x6008DE9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DE9 token=0x6008DE9 RVA=0x6C2000");
        }

        [Token(Token = "0x6008DEA")]
        [Address(RVA = "0x2479FA0", Offset = "0x24789A0", VA = "0x182479FA0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DEA token=0x6008DEA RVA=0x2479FA0");
        }

        [Token(Token = "0x6008DEC")]
        [Address(RVA = "0x247A0C0", Offset = "0x2478AC0", VA = "0x18247A0C0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DEC token=0x6008DEC RVA=0x247A0C0");
        }
    }

    [Token(Token = "0x400845A")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private AudioSource[] _sources;

    [Token(Token = "0x400845B")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private AudioClip _clip;

    [Token(Token = "0x400845C")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private AudioMixerGroup _outputMixerGroup;

    [Token(Token = "0x400845D")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private bool _useSoundDelayCalculation;

    [Token(Token = "0x400845E")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    private float _scheduleAheadTime;

    [Token(Token = "0x400845F")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private int _maxCatchUpPerFrame;

    [Token(Token = "0x4008460")]
    [FieldOffset(Offset = "0x44")]
    [SerializeField]
    private bool _playOnAwake;

    [Token(Token = "0x4008461")]
    [FieldOffset(Offset = "0x45")]
    private bool _isPlaying;

    [Token(Token = "0x4008462")]
    [FieldOffset(Offset = "0x48")]
    private double _clipLength;

    [Token(Token = "0x4008463")]
    [FieldOffset(Offset = "0x50")]
    private Coroutine _playCoroutine;

    [Token(Token = "0x4008464")]
    [FieldOffset(Offset = "0x58")]
    private double[] _nextGridTimes;

    [Token(Token = "0x4008465")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private new Action<bool> m_StateChanged;

    [Token(Token = "0x14000168")]
    public override event Action<bool> StateChanged
    {
        [Token(Token = "0x6008DE4")]
        [Address(RVA = "0x2479C20", Offset = "0x2478620", VA = "0x182479C20", Slot = "4")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DE4 token=0x6008DE4 RVA=0x2479C20"); }
        [Token(Token = "0x6008DE5")]
        [Address(RVA = "0x2479D30", Offset = "0x2478730", VA = "0x182479D30", Slot = "5")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DE5 token=0x6008DE5 RVA=0x2479D30"); }
    }

    [Token(Token = "0x6008DD4")]
    [Address(RVA = "0x2478AF0", Offset = "0x24774F0", VA = "0x182478AF0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DD4 token=0x6008DD4 RVA=0x2478AF0");
    }

    [Token(Token = "0x6008DD5")]
    [Address(RVA = "0x2478B20", Offset = "0x2477520", VA = "0x182478B20")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DD5 token=0x6008DD5 RVA=0x2478B20");
    }

    [Token(Token = "0x6008DD6")]
    [Address(RVA = "0x2478B40", Offset = "0x2477540", VA = "0x182478B40")]
    private void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DD6 token=0x6008DD6 RVA=0x2478B40");
    }

    [Token(Token = "0x6008DD7")]
    [Address(RVA = "0x2478DF0", Offset = "0x24777F0", VA = "0x182478DF0")]
    private void CollectSources()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DD7 token=0x6008DD7 RVA=0x2478DF0");
    }

    [Token(Token = "0x6008DD8")]
    [Address(RVA = "0x2478E80", Offset = "0x2477880", VA = "0x182478E80")]
    private void CollectSourcesIfNeeded()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DD8 token=0x6008DD8 RVA=0x2478E80");
    }

    [Token(Token = "0x6008DD9")]
    [Address(RVA = "0x2478F20", Offset = "0x2477920", VA = "0x182478F20")]
    public void Play()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DD9 token=0x6008DD9 RVA=0x2478F20");
    }

    [Token(Token = "0x6008DDA")]
    [Address(RVA = "0x24793A0", Offset = "0x2477DA0", VA = "0x1824793A0")]
    [IteratorStateMachine(typeof(_003CPlayCoroutine_003Ed__17))]
    private IEnumerator PlayCoroutine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DDA token=0x6008DDA RVA=0x24793A0");
    }

    [Token(Token = "0x6008DDB")]
    [Address(RVA = "0x2479440", Offset = "0x2477E40", VA = "0x182479440")]
    private void OnPlay(AudioSource source, double scheduledStartDspTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DDB token=0x6008DDB RVA=0x2479440");
    }

    [Token(Token = "0x6008DDC")]
    [Address(RVA = "0x24794A0", Offset = "0x2477EA0", VA = "0x1824794A0")]
    public void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DDC token=0x6008DDC RVA=0x24794A0");
    }

    [Token(Token = "0x6008DDD")]
    [Address(RVA = "0x24794A0", Offset = "0x2477EA0", VA = "0x1824794A0")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DDD token=0x6008DDD RVA=0x24794A0");
    }

    [Token(Token = "0x6008DDE")]
    [Address(RVA = "0x24794A0", Offset = "0x2477EA0", VA = "0x1824794A0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DDE token=0x6008DDE RVA=0x24794A0");
    }

    [Token(Token = "0x6008DDF")]
    [Address(RVA = "0x24794E0", Offset = "0x2477EE0", VA = "0x1824794E0")]
    private void InitializeSource(AudioSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DDF token=0x6008DDF RVA=0x24794E0");
    }

    [Token(Token = "0x6008DE0")]
    [Address(RVA = "0x24795F0", Offset = "0x2477FF0", VA = "0x1824795F0")]
    private bool IsSourceUsable(AudioSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DE0 token=0x6008DE0 RVA=0x24795F0");
    }

    [Token(Token = "0x6008DE1")]
    [Address(RVA = "0x24796F0", Offset = "0x24780F0", VA = "0x1824796F0")]
    private double GetAdditionalDelay(AudioSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DE1 token=0x6008DE1 RVA=0x24796F0");
    }

    [Token(Token = "0x6008DE2")]
    [Address(RVA = "0x24798B0", Offset = "0x24782B0", VA = "0x1824798B0")]
    private double CalculateCommonGridTime(double dspTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DE2 token=0x6008DE2 RVA=0x24798B0");
    }

    [Token(Token = "0x6008DE3")]
    [Address(RVA = "0x2479980", Offset = "0x2478380", VA = "0x182479980")]
    private void ScheduleForSource(int index, AudioSource source, double dspTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DE3 token=0x6008DE3 RVA=0x2479980");
    }

    [Token(Token = "0x6008DE6")]
    [Address(RVA = "0x2479E40", Offset = "0x2478840", VA = "0x182479E40", Slot = "6")]
    public override void ApplyState(bool state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DE6 token=0x6008DE6 RVA=0x2479E40");
    }

    [Token(Token = "0x6008DE7")]
    [Address(RVA = "0x2479E90", Offset = "0x2478890", VA = "0x182479E90")]
    public SyncLoopSoundPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DE7 token=0x6008DE7 RVA=0x2479E90");
    }
}
