// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AnimationEventSystem;
using Audio;
using Audio.AudioWeatherSystem;
using Audio.AuxiliaryAudioUtils;
using CommonAssets.Scripts.Audio;
using EFT.GlobalEvents;
using EFT.Tripwire;
using EFT.Vaulting;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A78")]
public class ObservedPlayerAudioController : MonoBehaviour
{
    [Token(Token = "0x2002A79")]
    [CompilerGenerated]
    private sealed class _003CIdle_003Ed__268 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400EA85")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400EA86")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400EA87")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ObservedPlayerAudioController _003C_003E4__this;

        [Token(Token = "0x400EA88")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public EPlayerState state;

        [Token(Token = "0x17002841")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x60109EB")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109EB token=0x60109EB RVA=0x765DD0"); }
        }

        [Token(Token = "0x17002842")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60109ED")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109ED token=0x60109ED RVA=0x765DD0"); }
        }

        [Token(Token = "0x60109E8")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CIdle_003Ed__268(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109E8 token=0x60109E8 RVA=0x6C2010");
        }

        [Token(Token = "0x60109E9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109E9 token=0x60109E9 RVA=0x6C2000");
        }

        [Token(Token = "0x60109EA")]
        [Address(RVA = "0xF73380", Offset = "0xF71D80", VA = "0x180F73380", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109EA token=0x60109EA RVA=0xF73380");
        }

        [Token(Token = "0x60109EC")]
        [Address(RVA = "0xF735D0", Offset = "0xF71FD0", VA = "0x180F735D0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109EC token=0x60109EC RVA=0xF735D0");
        }
    }

    [Token(Token = "0x2002A7A")]
    [CompilerGenerated]
    private sealed class _003COutOfRangeSpeakingCoroutine_003Ed__220 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400EA89")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400EA8A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400EA8B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public float distance;

        [Token(Token = "0x400EA8C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ObservedPlayerAudioController _003C_003E4__this;

        [Token(Token = "0x17002843")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x60109F1")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109F1 token=0x60109F1 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17002844")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60109F3")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109F3 token=0x60109F3 RVA=0x765DD0"); }
        }

        [Token(Token = "0x60109EE")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003COutOfRangeSpeakingCoroutine_003Ed__220(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109EE token=0x60109EE RVA=0x6C2010");
        }

        [Token(Token = "0x60109EF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109EF token=0x60109EF RVA=0x6C2000");
        }

        [Token(Token = "0x60109F0")]
        [Address(RVA = "0xF73610", Offset = "0xF72010", VA = "0x180F73610", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109F0 token=0x60109F0 RVA=0xF73610");
        }

        [Token(Token = "0x60109F2")]
        [Address(RVA = "0xF73A20", Offset = "0xF72420", VA = "0x180F73A20", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109F2 token=0x60109F2 RVA=0xF73A20");
        }
    }

    [Token(Token = "0x2002A7B")]
    [CompilerGenerated]
    private sealed class _003CRun_003Ed__269 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400EA8D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400EA8E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400EA8F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ObservedPlayerAudioController _003C_003E4__this;

        [Token(Token = "0x400EA90")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public EPlayerState state;

        [Token(Token = "0x17002845")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x60109F7")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109F7 token=0x60109F7 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17002846")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60109F9")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109F9 token=0x60109F9 RVA=0x765DD0"); }
        }

        [Token(Token = "0x60109F4")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CRun_003Ed__269(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109F4 token=0x60109F4 RVA=0x6C2010");
        }

        [Token(Token = "0x60109F5")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109F5 token=0x60109F5 RVA=0x6C2000");
        }

        [Token(Token = "0x60109F6")]
        [Address(RVA = "0xF73A60", Offset = "0xF72460", VA = "0x180F73A60", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109F6 token=0x60109F6 RVA=0xF73A60");
        }

        [Token(Token = "0x60109F8")]
        [Address(RVA = "0xF73DE0", Offset = "0xF727E0", VA = "0x180F73DE0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109F8 token=0x60109F8 RVA=0xF73DE0");
        }
    }

    [Token(Token = "0x2002A7C")]
    [CompilerGenerated]
    private sealed class _003CSprint_003Ed__267 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400EA91")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400EA92")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400EA93")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ObservedPlayerAudioController _003C_003E4__this;

        [Token(Token = "0x400EA94")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public EPlayerState state;

        [Token(Token = "0x17002847")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x60109FD")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109FD token=0x60109FD RVA=0x765DD0"); }
        }

        [Token(Token = "0x17002848")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60109FF")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109FF token=0x60109FF RVA=0x765DD0"); }
        }

        [Token(Token = "0x60109FA")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CSprint_003Ed__267(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109FA token=0x60109FA RVA=0x6C2010");
        }

        [Token(Token = "0x60109FB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109FB token=0x60109FB RVA=0x6C2000");
        }

        [Token(Token = "0x60109FC")]
        [Address(RVA = "0xF73E20", Offset = "0xF72820", VA = "0x180F73E20", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109FC token=0x60109FC RVA=0xF73E20");
        }

        [Token(Token = "0x60109FE")]
        [Address(RVA = "0xF74340", Offset = "0xF72D40", VA = "0x180F74340", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109FE token=0x60109FE RVA=0xF74340");
        }
    }

    [Token(Token = "0x400EA21")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private EnvironmentType Environment__BackingField;

    [Token(Token = "0x400EA22")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private BaseSoundPlayer.SoundElement PropIn__BackingField;

    [Token(Token = "0x400EA23")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private BaseSoundPlayer.SoundElement PropOut__BackingField;

    [Token(Token = "0x400EA24")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private Action<EPhraseTrigger, int> m_PhraseSituation;

    [Token(Token = "0x400EA25")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly EPhraseTrigger[] _localPhrases;

    [Token(Token = "0x400EA26")]
    private const float DEFAULT_ROLL_OFF = 60f;

    [Token(Token = "0x400EA27")]
    private const int BUFFER_ZONE = 2;

    [Token(Token = "0x400EA28")]
    private const float DEFAULT_TRAVEL_SPEED_MS = 5f;

    [Token(Token = "0x400EA29")]
    private const float MIN_ALLOWED_MOVEMENT_SPEED = 0.01f;

    [Token(Token = "0x400EA2A")]
    private const float MAX_STEP_SOUND_SPEED_FACTOR = 1f;

    [Token(Token = "0x400EA2B")]
    private const float COVERT_MOVEMENT_THRESHOLD = 0.4f;

    [Token(Token = "0x400EA2C")]
    private const float COVERT_MOVEMENT_BLEND_RANGE = 0.2f;

    [Token(Token = "0x400EA2D")]
    private const float LANDING_THRESHOLD = 0.3f;

    [Token(Token = "0x400EA2E")]
    private const float LANDING_VOLUME_MULT = 2.5f;

    [Token(Token = "0x400EA2F")]
    private const float MAX_LENGTH_TURN_SOUND = 0.6f;

    [Token(Token = "0x400EA30")]
    private const float TIME_BETWEEN_PRONE_SWEEPS = 0.5f;

    [Token(Token = "0x400EA31")]
    private const float MIN_COMMON_DAMAGE = 4f;

    [Token(Token = "0x400EA32")]
    private const float MIN_FALL_DAMAGE = 1f;

    [Token(Token = "0x400EA33")]
    private const float SURFACE_CHECK_RAYCAST_OFFSET = 0.5f;

    [Token(Token = "0x400EA34")]
    private const float FIRST_STEP_SOUND_DELAY_SECONDS = 0.05f;

    [Token(Token = "0x400EA35")]
    private const float MIN_TIME_SINCE_LAST_STEP = 0.2f;

    [Token(Token = "0x400EA36")]
    private const float MIN_TIME_SINCE_LAST_LANDING = 0.5f;

    [Token(Token = "0x400EA37")]
    private const float DEFAULT_FP_ROLLOFF = 70f;

    [Token(Token = "0x400EA38")]
    private const float MAX_STEP_RELEASE_FADE_SECONDS = 0.3f;

    [Token(Token = "0x400EA39")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private readonly Vector3 _speechLocalPosition;

    [Token(Token = "0x400EA3A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private ObservedPlayerView _observer;

    [Token(Token = "0x400EA3B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private bool _surfaceHit;

    [Token(Token = "0x400EA3C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
    private float _lastSpeedCovertCheck;

    [Token(Token = "0x400EA3D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private BaseBallistic.ESurfaceSound _currentSurface;

    [Token(Token = "0x400EA3E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x64")]
    private LayerMask _stepLayerMask;

    [Token(Token = "0x400EA3F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private BaseSpeaker _speaker;

    [Token(Token = "0x400EA40")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private float _awareness;

    [Token(Token = "0x400EA41")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x74")]
    private bool _heavyBreath;

    [Token(Token = "0x400EA42")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x75")]
    private bool _muffled;

    [Token(Token = "0x400EA43")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private BetterSource _nestedStepSoundSource;

    [Token(Token = "0x400EA44")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private BetterSource _speechSource;

    [Token(Token = "0x400EA45")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private BetterSource _searchSource;

    [Token(Token = "0x400EA46")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private readonly SpeechInterruptFader _speechFade;

    [Token(Token = "0x400EA47")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private bool _nestedStepOcclusionRegistered;

    [Token(Token = "0x400EA48")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x99")]
    private bool _distanceDirty;

    [Token(Token = "0x400EA49")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private Sounds _playerSounds;

    [Token(Token = "0x400EA4A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private AudioClip _fractureSound;

    [Token(Token = "0x400EA4B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private bool _previousFaceShield;

    [Token(Token = "0x400EA4C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB1")]
    private bool _previousNightVision;

    [Token(Token = "0x400EA4D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB2")]
    private bool _previousThermalVision;

    [Token(Token = "0x400EA4E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private AudioClip _faceshieldOnSound;

    [Token(Token = "0x400EA4F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private AudioClip _faceshieldOffSound;

    [Token(Token = "0x400EA50")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private AudioClip _nightVisionOnSound;

    [Token(Token = "0x400EA51")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    private AudioClip _nightVisionOffSound;

    [Token(Token = "0x400EA52")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    private AudioClip _thermalVisionOnSound;

    [Token(Token = "0x400EA53")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private AudioClip _thermalVisionOffSound;

    [Token(Token = "0x400EA54")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    private AudioClip _switchHeadlights;

    [Token(Token = "0x400EA55")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private Dictionary<BaseBallistic.ESurfaceSound, SurfaceSet> _soundBySurface;

    [Token(Token = "0x400EA56")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    private SurfaceSet _currentSet;

    [Token(Token = "0x400EA57")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    private SoundBank _gearSoundBank;

    [Token(Token = "0x400EA58")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    private SoundBank _gearMediumSoundBank;

    [Token(Token = "0x400EA59")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    private SoundBank _gearFastSoundBank;

    [Token(Token = "0x400EA5A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    private SoundBank _backpackDropBank;

    [Token(Token = "0x400EA5B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    private Coroutine _idleCoroutine;

    [Token(Token = "0x400EA5C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    private Coroutine _runCoroutine;

    [Token(Token = "0x400EA5D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    private Coroutine _sprintCoroutine;

    [Token(Token = "0x400EA5E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    private Coroutine _outOfRangeSpeakingCoroutine;

    [Token(Token = "0x400EA5F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    private bool _playedAtLeastOneStep;

    [Token(Token = "0x400EA60")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x144")]
    private float _nextJumpAfter;

    [Token(Token = "0x400EA61")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    private bool _exhaustionIsAudible;

    [Token(Token = "0x400EA62")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x14C")]
    private float _nextSurfaceCheckTime;

    [Token(Token = "0x400EA63")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    private float _sign;

    [Token(Token = "0x400EA64")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x154")]
    private float _lastStepTime;

    [Token(Token = "0x400EA65")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    private Dictionary<HeadDeviceStatusCommandMessage.EHeadDeviceType, bool> _lastPlayedHeadDeviceStatus;

    [Token(Token = "0x400EA66")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    private float _lastTimeTurnSound;

    [Token(Token = "0x400EA67")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x164")]
    private float _distance;

    [Token(Token = "0x400EA68")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    private bool _enqueuedForRelease;

    [Token(Token = "0x400EA69")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x170")]
    private Action _voipSourceBinding;

    [Token(Token = "0x400EA6A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x178")]
    private ETagStatus _fraction;

    [Token(Token = "0x400EA6B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x17C")]
    private float _headphonesRolloffMultiplier;

    [Token(Token = "0x400EA6C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x180")]
    private float _maxSpeed;

    [Token(Token = "0x400EA6D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x188")]
    private GenericEventTranslator _eventTranslator;

    [Token(Token = "0x400EA6E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x190")]
    private bool _isOnSoftSurface;

    [Token(Token = "0x400EA6F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x198")]
    private ObservedPlayerStepsImitator _stepsImitator;

    [Token(Token = "0x400EA70")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A0")]
    private IPlayerStepAudioController _specificStepAudioController;

    [Token(Token = "0x400EA71")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A8")]
    private BaseVaultingAudioController _vaultAudioController;

    [Token(Token = "0x400EA72")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B0")]
    private BaseVaultingAudioController _sprintVaultAudioController;

    [Token(Token = "0x400EA73")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B8")]
    private BaseVaultingAudioController _climbAudioController;

    [Token(Token = "0x400EA74")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C0")]
    private ISoundInteractionController _tripwireInteractionSoundController;

    [Token(Token = "0x400EA75")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C8")]
    private Action _unsubscribeOnDestroy;

    [Token(Token = "0x400EA76")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1D0")]
    private bool _isFirstStepSoundPlaying;

    [Token(Token = "0x400EA77")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1D1")]
    private bool _disposed;

    [Token(Token = "0x400EA78")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1D8")]
    private readonly WaitForSeconds _firstStepDelay;

    [Token(Token = "0x400EA79")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1E0")]
    private WaitForSeconds _turnSoundDelay;

    [Token(Token = "0x400EA7A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1E8")]
    private AudioSourcePrewarmer _sourcePrewarmer;

    [Token(Token = "0x400EA7B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1F0")]
    private IDropBackPackEvents _dropBackPackEvents;

    [Token(Token = "0x400EA7C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1F8")]
    private AudioSourcePriorityCalculator _priorityCalculator;

    [Token(Token = "0x400EA7D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x200")]
    private int _animatorFootstepCurveHash;

    [Token(Token = "0x400EA7E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x208")]
    private readonly Dictionary<EAudioMovementState, float> _cachedMovementRolloff;

    [Token(Token = "0x400EA7F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x210")]
    private ClientAudioSettings _clientAudioSettings;

    [Token(Token = "0x400EA80")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x218")]
    private ClientAudioSettings.PlayerAudioSettings _playerAudioSettings;

    [Token(Token = "0x400EA81")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x220")]
    private AnimationCurve _landingVolumeCurve;

    [Token(Token = "0x400EA82")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x228")]
    [CompilerGenerated]
    private IPlayerCustomAudioSettings CustomAudioSettings__BackingField;

    [Token(Token = "0x400EA83")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x230")]
    private bool _prevAimState;

    [Token(Token = "0x400EA84")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x234")]
    [CompilerGenerated]
    private float CovertMovementEfficiency__BackingField;

    [Token(Token = "0x1700281E")]
    public EnvironmentType Environment
    {
        [Token(Token = "0x6010947")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010947 nativeRVA=0x8093C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Environment__BackingField;
        }
        [Token(Token = "0x6010948")]
        [Address(RVA = "0x8093D0", Offset = "0x807DD0", VA = "0x1808093D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06010948 nativeRVA=0x8093D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Environment__BackingField = value;
        }
    }

    [Token(Token = "0x1700281F")]
    public BaseSoundPlayer.SoundElement PropIn
    {
        [Token(Token = "0x6010949")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010949 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PropIn__BackingField;
        }
        [Token(Token = "0x601094A")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601094A token=0x601094A RVA=0x7246B0"); }
    }

    [Token(Token = "0x17002820")]
    public BaseSoundPlayer.SoundElement PropOut
    {
        [Token(Token = "0x601094B")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601094B nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PropOut__BackingField;
        }
        [Token(Token = "0x601094C")]
        [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601094C token=0x601094C RVA=0x7D5EE0"); }
    }

    [Token(Token = "0x17002821")]
    public IPlayerCustomAudioSettings CustomAudioSettings
    {
        [Token(Token = "0x601094F")]
        [Address(RVA = "0x80A0E0", Offset = "0x808AE0", VA = "0x18080A0E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601094F nativeRVA=0x80A0E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CustomAudioSettings__BackingField;
        }
        [Token(Token = "0x6010950")]
        [Address(RVA = "0x80A0F0", Offset = "0x808AF0", VA = "0x18080A0F0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010950 token=0x6010950 RVA=0x80A0F0"); }
    }

    [Token(Token = "0x17002822")]
    private float MaxFallTimeByState
    {
        [Token(Token = "0x6010951")]
        [Address(RVA = "0xF657F0", Offset = "0xF641F0", VA = "0x180F657F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010951 token=0x6010951 RVA=0xF657F0"); }
    }

    [Token(Token = "0x17002823")]
    private float SinceLastStep
    {
        [Token(Token = "0x6010952")]
        [Address(RVA = "0xF65820", Offset = "0xF64220", VA = "0x180F65820")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010952 token=0x6010952 RVA=0xF65820"); }
    }

    [Token(Token = "0x17002824")]
    private float ProtagonistHearing
    {
        [Token(Token = "0x6010953")]
        [Address(RVA = "0xF65880", Offset = "0xF64280", VA = "0x180F65880")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010953 token=0x6010953 RVA=0xF65880"); }
    }

    [Token(Token = "0x17002825")]
    private bool FootStepSimulation
    {
        [Token(Token = "0x6010954")]
        [Address(RVA = "0xF65920", Offset = "0xF64320", VA = "0x180F65920")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010954 token=0x6010954 RVA=0xF65920"); }
    }

    [Token(Token = "0x17002826")]
    private float FootStepSign
    {
        [Token(Token = "0x6010955")]
        [Address(RVA = "0xF65950", Offset = "0xF64350", VA = "0x180F65950")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010955 token=0x6010955 RVA=0xF65950"); }
    }

    [Token(Token = "0x17002827")]
    private float AnimatorFootstepSign
    {
        [Token(Token = "0x6010956")]
        [Address(RVA = "0xF659A0", Offset = "0xF643A0", VA = "0x180F659A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010956 token=0x6010956 RVA=0xF659A0"); }
    }

    [Token(Token = "0x17002828")]
    private EPointOfView PointOfView
    {
        [Token(Token = "0x6010958")]
        [Address(RVA = "0xF65CF0", Offset = "0xF646F0", VA = "0x180F65CF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010958 token=0x6010958 RVA=0xF65CF0"); }
    }

    [Token(Token = "0x17002829")]
    private float Distance
    {
        [Token(Token = "0x6010959")]
        [Address(RVA = "0xF65D20", Offset = "0xF64720", VA = "0x180F65D20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010959 token=0x6010959 RVA=0xF65D20"); }
    }

    [Token(Token = "0x1700282A")]
    private ObservedPlayerStateContext StateContext
    {
        [Token(Token = "0x601095A")]
        [Address(RVA = "0xF65E20", Offset = "0xF64820", VA = "0x180F65E20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601095A token=0x601095A RVA=0xF65E20"); }
    }

    [Token(Token = "0x1700282B")]
    private BetterSource SpeechSource
    {
        [Token(Token = "0x601095B")]
        [Address(RVA = "0xF65E60", Offset = "0xF64860", VA = "0x180F65E60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601095B token=0x601095B RVA=0xF65E60"); }
    }

    [Token(Token = "0x1700282C")]
    private BetterSource VoipAudioSource
    {
        [Token(Token = "0x601095C")]
        [Address(RVA = "0xF65F50", Offset = "0xF64950", VA = "0x180F65F50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601095C token=0x601095C RVA=0xF65F50"); }
    }

    [Token(Token = "0x1700282D")]
    private ObservedPlayerInfoContainer PlayerInfo
    {
        [Token(Token = "0x601095D")]
        [Address(RVA = "0xF65F90", Offset = "0xF64990", VA = "0x180F65F90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601095D token=0x601095D RVA=0xF65F90"); }
    }

    [Token(Token = "0x1700282E")]
    public float DefaultRolloff
    {
        [Token(Token = "0x601095E")]
        [Address(RVA = "0xF65FC0", Offset = "0xF649C0", VA = "0x180F65FC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601095E token=0x601095E RVA=0xF65FC0"); }
    }

    [Token(Token = "0x1700282F")]
    private bool IsHeavyBreathing
    {
        [Token(Token = "0x601095F")]
        [Address(RVA = "0xF66010", Offset = "0xF64A10", VA = "0x180F66010")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601095F token=0x601095F RVA=0xF66010"); }
    }

    [Token(Token = "0x17002830")]
    private float Overweight
    {
        [Token(Token = "0x6010960")]
        [Address(RVA = "0xF66050", Offset = "0xF64A50", VA = "0x180F66050")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010960 token=0x6010960 RVA=0xF66050"); }
    }

    [Token(Token = "0x17002831")]
    private float WalkOverweight
    {
        [Token(Token = "0x6010961")]
        [Address(RVA = "0xF66090", Offset = "0xF64A90", VA = "0x180F66090")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010961 token=0x6010961 RVA=0xF66090"); }
    }

    [Token(Token = "0x17002832")]
    private float SoundRadiusByOverweight
    {
        [Token(Token = "0x6010962")]
        [Address(RVA = "0xF660D0", Offset = "0xF64AD0", VA = "0x180F660D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010962 token=0x6010962 RVA=0xF660D0"); }
    }

    [Token(Token = "0x17002833")]
    private bool BreathIsAudible
    {
        [Token(Token = "0x6010963")]
        [Address(RVA = "0xF66110", Offset = "0xF64B10", VA = "0x180F66110")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010963 token=0x6010963 RVA=0xF66110"); }
    }

    [Token(Token = "0x17002834")]
    private float MinStepSoundBlendValue
    {
        [Token(Token = "0x6010964")]
        [Address(RVA = "0xF66150", Offset = "0xF64B50", VA = "0x180F66150")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010964 token=0x6010964 RVA=0xF66150"); }
    }

    [Token(Token = "0x17002835")]
    public float BotSoundMovementOverallVolumeMult
    {
        [Token(Token = "0x6010965")]
        [Address(RVA = "0xF66190", Offset = "0xF64B90", VA = "0x180F66190")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010965 token=0x6010965 RVA=0xF66190"); }
    }

    [Token(Token = "0x17002836")]
    public float CovertMovementSpeed
    {
        [Token(Token = "0x6010966")]
        [Address(RVA = "0xF661D0", Offset = "0xF64BD0", VA = "0x180F661D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010966 token=0x6010966 RVA=0xF661D0"); }
    }

    [Token(Token = "0x17002837")]
    public float CovertMovementHardSurfaceReduction
    {
        [Token(Token = "0x6010967")]
        [Address(RVA = "0xF66210", Offset = "0xF64C10", VA = "0x180F66210")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010967 token=0x6010967 RVA=0xF66210"); }
    }

    [Token(Token = "0x17002838")]
    public float CovertMovementSoftSurfaceReduction
    {
        [Token(Token = "0x6010968")]
        [Address(RVA = "0xF66250", Offset = "0xF64C50", VA = "0x180F66250")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010968 token=0x6010968 RVA=0xF66250"); }
    }

    [Token(Token = "0x17002839")]
    public float CovertMovementEquipment
    {
        [Token(Token = "0x6010969")]
        [Address(RVA = "0xF66290", Offset = "0xF64C90", VA = "0x180F66290")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010969 token=0x6010969 RVA=0xF66290"); }
    }

    [Token(Token = "0x1700283A")]
    public float CovertEquipmentNoise
    {
        [Token(Token = "0x601096A")]
        [Address(RVA = "0xF662D0", Offset = "0xF64CD0", VA = "0x180F662D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601096A token=0x601096A RVA=0xF662D0"); }
    }

    [Token(Token = "0x1700283B")]
    public float AimingVolumeReduction
    {
        [Token(Token = "0x601096B")]
        [Address(RVA = "0xF66320", Offset = "0xF64D20", VA = "0x180F66320")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601096B token=0x601096B RVA=0xF66320"); }
    }

    [Token(Token = "0x1700283C")]
    public float PerkBushNoiseMultiplier
    {
        [Token(Token = "0x601096C")]
        [Address(RVA = "0xF66360", Offset = "0xF64D60", VA = "0x180F66360")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601096C token=0x601096C RVA=0xF66360"); }
    }

    [Token(Token = "0x1700283D")]
    public float CovertMovementEfficiency
    {
        [Token(Token = "0x601096D")]
        [Address(RVA = "0xF663A0", Offset = "0xF64DA0", VA = "0x180F663A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601096D nativeRVA=0xF663A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CovertMovementEfficiency__BackingField;
        }
        [Token(Token = "0x601096E")]
        [Address(RVA = "0xF663B0", Offset = "0xF64DB0", VA = "0x180F663B0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0601096E nativeRVA=0xF663B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CovertMovementEfficiency__BackingField = value;
        }
    }

    [Token(Token = "0x1700283E")]
    private EPlayerState CurrentMovementState
    {
        [Token(Token = "0x601096F")]
        [Address(RVA = "0xF663C0", Offset = "0xF64DC0", VA = "0x180F663C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601096F token=0x601096F RVA=0xF663C0"); }
    }

    [Token(Token = "0x1700283F")]
    private EPlayerState PrevMovementState
    {
        [Token(Token = "0x6010970")]
        [Address(RVA = "0xF66430", Offset = "0xF64E30", VA = "0x180F66430")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010970 token=0x6010970 RVA=0xF66430"); }
    }

    [Token(Token = "0x17002840")]
    private float StepMovementSpeed
    {
        [Token(Token = "0x60109C3")]
        [Address(RVA = "0xF6FDA0", Offset = "0xF6E7A0", VA = "0x180F6FDA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109C3 token=0x60109C3 RVA=0xF6FDA0"); }
    }

    [Token(Token = "0x14000335")]
    public event Action<EPhraseTrigger, int> PhraseSituation
    {
        [Token(Token = "0x601094D")]
        [Address(RVA = "0xF655D0", Offset = "0xF63FD0", VA = "0x180F655D0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601094D token=0x601094D RVA=0xF655D0"); }
        [Token(Token = "0x601094E")]
        [Address(RVA = "0xF656E0", Offset = "0xF640E0", VA = "0x180F656E0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601094E token=0x601094E RVA=0xF656E0"); }
    }

    [Token(Token = "0x6010957")]
    [Address(RVA = "0xF65A20", Offset = "0xF64420", VA = "0x180F65A20")]
    public void ApplySpectating(bool spectate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010957 token=0x6010957 RVA=0xF65A20");
    }

    [Token(Token = "0x6010971")]
    [Address(RVA = "0xF664A0", Offset = "0xF64EA0", VA = "0x180F664A0")]
    public void Initialize(ObservedPlayerView observedPlayer, ObservedPlayerSpawnMessage spawnMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010971 token=0x6010971 RVA=0xF664A0");
    }

    [Token(Token = "0x6010972")]
    [Address(RVA = "0xF682A0", Offset = "0xF66CA0", VA = "0x180F682A0")]
    public void SetCustomSettings(WildSpawnType wildSpawnType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010972 token=0x6010972 RVA=0xF682A0");
    }

    [Token(Token = "0x6010973")]
    [Address(RVA = "0xF68500", Offset = "0xF66F00", VA = "0x180F68500")]
    private void InitGlobalsPlayerAudioSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010973 token=0x6010973 RVA=0xF68500");
    }

    [Token(Token = "0x6010974")]
    [Address(RVA = "0xF68640", Offset = "0xF67040", VA = "0x180F68640")]
    private void HandleSeasonController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010974 token=0x6010974 RVA=0xF68640");
    }

    [Token(Token = "0x6010975")]
    [Address(RVA = "0xF68760", Offset = "0xF67160", VA = "0x180F68760")]
    private void OnSeasonControllerInit(ISeasonsController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010975 token=0x6010975 RVA=0xF68760");
    }

    [Token(Token = "0x6010976")]
    [Address(RVA = "0xF689C0", Offset = "0xF673C0", VA = "0x180F689C0")]
    private void InitSeasonStepLayerController(ESeasonStatus seasonStatus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010976 token=0x6010976 RVA=0xF689C0");
    }

    [Token(Token = "0x6010977")]
    [Address(RVA = "0xF68B30", Offset = "0xF67530", VA = "0x180F68B30")]
    public void InitVaultingAudioControllers(ObservedPlayerView observedPlayer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010977 token=0x6010977 RVA=0xF68B30");
    }

    [Token(Token = "0x6010978")]
    [Address(RVA = "0xF68FA0", Offset = "0xF679A0", VA = "0x180F68FA0")]
    private bool IsAiUseSimpleSkeleton()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010978 token=0x6010978 RVA=0xF68FA0");
    }

    [Token(Token = "0x6010979")]
    [Address(RVA = "0xF68FD0", Offset = "0xF679D0", VA = "0x180F68FD0")]
    private void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010979 token=0x6010979 RVA=0xF68FD0");
    }

    [Token(Token = "0x601097A")]
    [Address(RVA = "0xF68FE0", Offset = "0xF679E0", VA = "0x180F68FE0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601097A token=0x601097A RVA=0xF68FE0");
    }

    [Token(Token = "0x601097B")]
    [Address(RVA = "0xF68FF0", Offset = "0xF679F0", VA = "0x180F68FF0")]
    public void ApplyMovementModel(ObservedPlayerMovementModel nextModel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601097B token=0x601097B RVA=0xF68FF0");
    }

    [Token(Token = "0x601097C")]
    [Address(RVA = "0xF69050", Offset = "0xF67A50", VA = "0x180F69050")]
    public void Execute(ICommandMessage command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601097C token=0x601097C RVA=0xF69050");
    }

    [Token(Token = "0x601097D")]
    [Address(RVA = "0xF69790", Offset = "0xF68190", VA = "0x180F69790")]
    private void ApplyShotCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601097D token=0x601097D RVA=0xF69790");
    }

    [Token(Token = "0x601097E")]
    [Address(RVA = "0xF697E0", Offset = "0xF681E0", VA = "0x180F697E0")]
    private void ApplyEffectOnPlayerCommand(EffectOnPlayerStatusCommandMessage effectOnPlayerStatusCommandMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601097E token=0x601097E RVA=0xF697E0");
    }

    [Token(Token = "0x601097F")]
    [Address(RVA = "0xF69810", Offset = "0xF68210", VA = "0x180F69810")]
    private void ApplyHeadDeviceStatusCommand(HeadDeviceStatusCommandMessage headDeviceStatusCommandMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601097F token=0x601097F RVA=0xF69810");
    }

    [Token(Token = "0x6010980")]
    [Address(RVA = "0xF699D0", Offset = "0xF683D0", VA = "0x180F699D0")]
    private void ApplyTakeDamageCommand(SoundDamageInfoCommandMessage takeDamageCommandMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010980 token=0x6010980 RVA=0xF699D0");
    }

    [Token(Token = "0x6010981")]
    [Address(RVA = "0xF69AB0", Offset = "0xF684B0", VA = "0x180F69AB0")]
    public void ApplyDeath(CreateCorpsePacket deathPacket)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010981 token=0x6010981 RVA=0xF69AB0");
    }

    [Token(Token = "0x6010982")]
    [Address(RVA = "0xF69B50", Offset = "0xF68550", VA = "0x180F69B50")]
    private void ApplyVoiceMuffledCommand(SetVoiceMuffledStatusMessage voiceMuffledStatusMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010982 token=0x6010982 RVA=0xF69B50");
    }

    [Token(Token = "0x6010983")]
    [Address(RVA = "0xF69BC0", Offset = "0xF685C0", VA = "0x180F69BC0")]
    private void UpdateSpeechMixerGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010983 token=0x6010983 RVA=0xF69BC0");
    }

    [Token(Token = "0x6010984")]
    [Address(RVA = "0xF69E60", Offset = "0xF68860", VA = "0x180F69E60")]
    private void ApplyAimingCommand(AimingCommandMessage aimingCommandMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010984 token=0x6010984 RVA=0xF69E60");
    }

    [Token(Token = "0x6010985")]
    [Address(RVA = "0xF69ED0", Offset = "0xF688D0", VA = "0x180F69ED0")]
    private void ApplyUnderRoofStatus(SetUnderRoofStatusMessage underRoofStatusMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010985 token=0x6010985 RVA=0xF69ED0");
    }

    [Token(Token = "0x6010986")]
    [Address(RVA = "0xF69F70", Offset = "0xF68970", VA = "0x180F69F70")]
    private void ApplyTripwireSoundInteraction(TripwireSoundInteractionCommandMessage tripwireSoundMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010986 token=0x6010986 RVA=0xF69F70");
    }

    [Token(Token = "0x6010987")]
    [Address(RVA = "0xF6A030", Offset = "0xF68A30", VA = "0x180F6A030")]
    private void TryPlayStopRecorderSound(UseRecorderCommandMessage recorderCommand)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010987 token=0x6010987 RVA=0xF6A030");
    }

    [Token(Token = "0x6010988")]
    [Address(RVA = "0xF6A0B0", Offset = "0xF68AB0", VA = "0x180F6A0B0")]
    public void PlayFaceShieldSound(bool isOn)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010988 token=0x6010988 RVA=0xF6A0B0");
    }

    [Token(Token = "0x6010989")]
    [Address(RVA = "0xF6A150", Offset = "0xF68B50", VA = "0x180F6A150")]
    public void PlayNightVisionSound(bool isOn)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010989 token=0x6010989 RVA=0xF6A150");
    }

    [Token(Token = "0x601098A")]
    [Address(RVA = "0xF6A1F0", Offset = "0xF68BF0", VA = "0x180F6A1F0")]
    public void PlaySwitchHeadlightsSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601098A token=0x601098A RVA=0xF6A1F0");
    }

    [Token(Token = "0x601098B")]
    [Address(RVA = "0xF6A260", Offset = "0xF68C60", VA = "0x180F6A260")]
    public void PlayThermalVisionSound(bool isOn)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601098B token=0x601098B RVA=0xF6A260");
    }

    [Token(Token = "0x601098C")]
    [Address(RVA = "0xF6A300", Offset = "0xF68D00", VA = "0x180F6A300")]
    public void PlayFractureSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601098C token=0x601098C RVA=0xF6A300");
    }

    [Token(Token = "0x601098D")]
    [Address(RVA = "0xF6A4F0", Offset = "0xF68EF0", VA = "0x180F6A4F0")]
    private void PlayToggleSound(bool isOn, AudioClip toggleOn, AudioClip toggleOff)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601098D token=0x601098D RVA=0xF6A4F0");
    }

    [Token(Token = "0x601098E")]
    [Address(RVA = "0xF6A590", Offset = "0xF68F90", VA = "0x180F6A590")]
    private void PlayAtPoint(Vector3 pos, AudioClip clip, int rolloff, float volume = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601098E token=0x601098E RVA=0xF6A590");
    }

    [Token(Token = "0x601098F")]
    [Address(RVA = "0xF6AA00", Offset = "0xF69400", VA = "0x180F6AA00")]
    private Vector3 CalculatePosWithSpeechOffset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601098F token=0x601098F RVA=0xF6AA00");
    }

    [Token(Token = "0x6010990")]
    [Address(RVA = "0xF6AB40", Offset = "0xF69540", VA = "0x180F6AB40")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010990 token=0x6010990 RVA=0xF6AB40");
    }

    [Token(Token = "0x6010991")]
    [Address(RVA = "0xF6ACF0", Offset = "0xF696F0", VA = "0x180F6ACF0")]
    public void PlayPhraseFromCommand(PhraseCommandMessage phraseCommandMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010991 token=0x6010991 RVA=0xF6ACF0");
    }

    [Token(Token = "0x6010992")]
    [Address(RVA = "0xF6AD20", Offset = "0xF69720", VA = "0x180F6AD20")]
    private void PlaySoundBank(string soundBank)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010992 token=0x6010992 RVA=0xF6AD20");
    }

    [Token(Token = "0x6010993")]
    [Address(RVA = "0xF6B030", Offset = "0xF69A30", VA = "0x180F6B030")]
    private float CalculateMovementVolumeDefaultMultiplier(EAudioMovementState movementState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010993 token=0x6010993 RVA=0xF6B030");
    }

    [Token(Token = "0x6010994")]
    [Address(RVA = "0xF6B0B0", Offset = "0xF69AB0", VA = "0x180F6B0B0")]
    private void UpdateSourcePriority(BetterSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010994 token=0x6010994 RVA=0xF6B0B0");
    }

    [Token(Token = "0x6010995")]
    [Address(RVA = "0xF6B120", Offset = "0xF69B20", VA = "0x180F6B120")]
    public void OnPlayerGetDamage(float damage, EDamageType damageType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010995 token=0x6010995 RVA=0xF6B120");
    }

    [Token(Token = "0x6010996")]
    [Address(RVA = "0xF6B320", Offset = "0xF69D20", VA = "0x180F6B320")]
    public void OnPlayerDeath(EBodyPart lastDamagedBodyPart, EDamageType lastDamageType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010996 token=0x6010996 RVA=0xF6B320");
    }

    [Token(Token = "0x6010997")]
    [Address(RVA = "0xF6B6A0", Offset = "0xF6A0A0", VA = "0x180F6B6A0")]
    private void OnPhraseTold(EPhraseTrigger @event, TaggedClip clip, TagBank bank, BaseSpeaker speaker)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010997 token=0x6010997 RVA=0xF6B6A0");
    }

    [Token(Token = "0x6010998")]
    [Address(RVA = "0xF6B850", Offset = "0xF6A250", VA = "0x180F6B850")]
    private void UpdateCovertEfficiency(float speed, bool force = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010998 token=0x6010998 RVA=0xF6B850");
    }

    [Token(Token = "0x6010999")]
    [Address(RVA = "0xF6B960", Offset = "0xF6A360", VA = "0x180F6B960")]
    private void StateChangedHandler(EPlayerState previousState, EPlayerState nextState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010999 token=0x6010999 RVA=0xF6B960");
    }

    [Token(Token = "0x601099A")]
    [Address(RVA = "0xF6BEC0", Offset = "0xF6A8C0", VA = "0x180F6BEC0")]
    private float GetCurrentSurfaceReduction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601099A token=0x601099A RVA=0xF6BEC0");
    }

    [Token(Token = "0x601099B")]
    [Address(RVA = "0xF6BF20", Offset = "0xF6A920", VA = "0x180F6BF20")]
    private float CalculateCovertVolumeMultiplier()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601099B token=0x601099B RVA=0xF6BF20");
    }

    [Token(Token = "0x601099C")]
    [Address(RVA = "0xF6BF90", Offset = "0xF6A990", VA = "0x180F6BF90")]
    private float GetMaxCovertVolumeMultiplier()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601099C token=0x601099C RVA=0xF6BF90");
    }

    [Token(Token = "0x601099D")]
    [Address(RVA = "0xF6C000", Offset = "0xF6AA00", VA = "0x180F6C000")]
    [IteratorStateMachine(typeof(_003COutOfRangeSpeakingCoroutine_003Ed__220))]
    private IEnumerator OutOfRangeSpeakingCoroutine(float distance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601099D token=0x601099D RVA=0xF6C000");
    }

    [Token(Token = "0x601099E")]
    [Address(RVA = "0xF6C0C0", Offset = "0xF6AAC0", VA = "0x180F6C0C0")]
    private void StopOutOfRangeSpeakingCoroutine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601099E token=0x601099E RVA=0xF6C0C0");
    }

    [Token(Token = "0x601099F")]
    [Address(RVA = "0xF6C140", Offset = "0xF6AB40", VA = "0x180F6C140")]
    public void ToggleMuteSpeechSource(bool muteSpeech)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601099F token=0x601099F RVA=0xF6C140");
    }

    [Token(Token = "0x60109A0")]
    [Address(RVA = "0xF6C180", Offset = "0xF6AB80", VA = "0x180F6C180")]
    private void PlaySpeechFromTime(TaggedClip clip, float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109A0 token=0x60109A0 RVA=0xF6C180");
    }

    [Token(Token = "0x60109A1")]
    [Address(RVA = "0xF6C3E0", Offset = "0xF6ADE0", VA = "0x180F6C3E0")]
    private void PlayPhraseClip(TaggedClip clip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109A1 token=0x60109A1 RVA=0xF6C3E0");
    }

    [Token(Token = "0x60109A2")]
    [Address(RVA = "0xF6C590", Offset = "0xF6AF90", VA = "0x180F6C590")]
    private bool OutOfProtagonistsRange(float spreadRange, bool buffer = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109A2 token=0x60109A2 RVA=0xF6C590");
    }

    [Token(Token = "0x60109A3")]
    [Address(RVA = "0xF6C5D0", Offset = "0xF6AFD0", VA = "0x180F6C5D0")]
    private float DistanceFromProtagonistHearingEdge(float spreadRange, bool buffer = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109A3 token=0x60109A3 RVA=0xF6C5D0");
    }

    [Token(Token = "0x60109A4")]
    [Address(RVA = "0xF6C600", Offset = "0xF6B000", VA = "0x180F6C600")]
    private void UpdateVoipParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109A4 token=0x60109A4 RVA=0xF6C600");
    }

    [Token(Token = "0x60109A5")]
    [Address(RVA = "0xF6C770", Offset = "0xF6B170", VA = "0x180F6C770")]
    private bool CheckSurface(float range)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109A5 token=0x60109A5 RVA=0xF6C770");
    }

    [Token(Token = "0x60109A6")]
    [Address(RVA = "0xF6C910", Offset = "0xF6B310", VA = "0x180F6C910")]
    private void UpdateExhaustionAudibility(bool isHeavyBreathing, bool breathIsAudible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109A6 token=0x60109A6 RVA=0xF6C910");
    }

    [Token(Token = "0x60109A7")]
    [Address(RVA = "0xF6C930", Offset = "0xF6B330", VA = "0x180F6C930")]
    private void UpdateBreathStatus(bool isHeavyBreathing, bool force = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109A7 token=0x60109A7 RVA=0xF6C930");
    }

    [Token(Token = "0x60109A8")]
    [Address(RVA = "0xF6CA80", Offset = "0xF6B480", VA = "0x180F6CA80")]
    private void UpdateStepImitator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109A8 token=0x60109A8 RVA=0xF6CA80");
    }

    [Token(Token = "0x60109A9")]
    [Address(RVA = "0xF6CAD0", Offset = "0xF6B4D0", VA = "0x180F6CAD0")]
    private void OnSpeakerRelease(bool force)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109A9 token=0x60109A9 RVA=0xF6CAD0");
    }

    [Token(Token = "0x60109AA")]
    [Address(RVA = "0xF6CBA0", Offset = "0xF6B5A0", VA = "0x180F6CBA0")]
    private void ReleaseSpeechSource()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109AA token=0x60109AA RVA=0xF6CBA0");
    }

    [Token(Token = "0x60109AB")]
    [Address(RVA = "0xF6CD00", Offset = "0xF6B700", VA = "0x180F6CD00")]
    private void OnSpeechInterrupted(BaseSpeaker speaker, bool hasReplacement)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109AB token=0x60109AB RVA=0xF6CD00");
    }

    [Token(Token = "0x60109AC")]
    [Address(RVA = "0xF6CE90", Offset = "0xF6B890", VA = "0x180F6CE90")]
    private void CreateNestedSource()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109AC token=0x60109AC RVA=0xF6CE90");
    }

    [Token(Token = "0x60109AD")]
    [Address(RVA = "0xF6D330", Offset = "0xF6BD30", VA = "0x180F6D330")]
    private void ApplyMovementListenPointOfView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109AD token=0x60109AD RVA=0xF6D330");
    }

    [Token(Token = "0x60109AE")]
    [Address(RVA = "0xF6D610", Offset = "0xF6C010", VA = "0x180F6D610")]
    private void StartSearchSourcePlayback(AudioClip clip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109AE token=0x60109AE RVA=0xF6D610");
    }

    [Token(Token = "0x60109AF")]
    [Address(RVA = "0xF6DA10", Offset = "0xF6C410", VA = "0x180F6DA10")]
    private void RefreshSearchSourcePointOfView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109AF token=0x60109AF RVA=0xF6DA10");
    }

    [Token(Token = "0x60109B0")]
    [Address(RVA = "0xF6DB20", Offset = "0xF6C520", VA = "0x180F6DB20")]
    private void EnsureStepOcclusionRegistered()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109B0 token=0x60109B0 RVA=0xF6DB20");
    }

    [Token(Token = "0x60109B1")]
    [Address(RVA = "0xF6DD90", Offset = "0xF6C790", VA = "0x180F6DD90")]
    private void CreateSpeechSource(bool onDeadPlayer = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109B1 token=0x60109B1 RVA=0xF6DD90");
    }

    [Token(Token = "0x60109B2")]
    [Address(RVA = "0xF6E0C0", Offset = "0xF6CAC0", VA = "0x180F6E0C0")]
    private void CreateTripWireInteractionController(IPlayer observedPlayer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109B2 token=0x60109B2 RVA=0xF6E0C0");
    }

    [Token(Token = "0x60109B3")]
    [Address(RVA = "0xF6E180", Offset = "0xF6CB80", VA = "0x180F6E180")]
    private void PlayPrewarmSound(BetterSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109B3 token=0x60109B3 RVA=0xF6E180");
    }

    [Token(Token = "0x60109B4")]
    [Address(RVA = "0xF6E1B0", Offset = "0xF6CBB0", VA = "0x180F6E1B0")]
    private void PlaySearchSound(StartSearchContentMessage contentMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109B4 token=0x60109B4 RVA=0xF6E1B0");
    }

    [Token(Token = "0x60109B5")]
    [Address(RVA = "0xF6E820", Offset = "0xF6D220", VA = "0x180F6E820")]
    public void ReleaseSearchSource()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109B5 token=0x60109B5 RVA=0xF6E820");
    }

    [Token(Token = "0x60109B6")]
    [Address(RVA = "0xF6E990", Offset = "0xF6D390", VA = "0x180F6E990")]
    private void UpdateStepSourceRolloff(EAudioMovementState movementState = EAudioMovementState.None, bool includeSpeedMult = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109B6 token=0x60109B6 RVA=0xF6E990");
    }

    [Token(Token = "0x60109B7")]
    [Address(RVA = "0xF6EAA0", Offset = "0xF6D4A0", VA = "0x180F6EAA0")]
    private float CalculateMovementRolloff(EAudioMovementState movementState = EAudioMovementState.None, bool includeSpeedMult = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109B7 token=0x60109B7 RVA=0xF6EAA0");
    }

    [Token(Token = "0x60109B8")]
    [Address(RVA = "0xF6EC60", Offset = "0xF6D660", VA = "0x180F6EC60")]
    private float GetCachedRolloff(EAudioMovementState movementState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109B8 token=0x60109B8 RVA=0xF6EC60");
    }

    [Token(Token = "0x60109B9")]
    [Address(RVA = "0xF6ED30", Offset = "0xF6D730", VA = "0x180F6ED30")]
    private void GroundedStateHandler(float fallHeight, float jumpHeight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109B9 token=0x60109B9 RVA=0xF6ED30");
    }

    [Token(Token = "0x60109BA")]
    [Address(RVA = "0xF6EF00", Offset = "0xF6D900", VA = "0x180F6EF00")]
    private bool CanPlayLandingSound(float landingHeight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109BA token=0x60109BA RVA=0xF6EF00");
    }

    [Token(Token = "0x60109BB")]
    [Address(RVA = "0xF6EFA0", Offset = "0xF6D9A0", VA = "0x180F6EFA0")]
    private bool IsPrevStateClimb()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109BB token=0x60109BB RVA=0xF6EFA0");
    }

    [Token(Token = "0x60109BC")]
    [Address(RVA = "0xF6EFC0", Offset = "0xF6D9C0", VA = "0x180F6EFC0")]
    private void PlayLandingSound(SoundBank bank, float balance, float volume = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109BC token=0x60109BC RVA=0xF6EFC0");
    }

    [Token(Token = "0x60109BD")]
    [Address(RVA = "0xF6F1D0", Offset = "0xF6DBD0", VA = "0x180F6F1D0")]
    private void ReleaseNestedSource(bool forced = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109BD token=0x60109BD RVA=0xF6F1D0");
    }

    [Token(Token = "0x60109BE")]
    [Address(RVA = "0xF6F4F0", Offset = "0xF6DEF0", VA = "0x180F6F4F0")]
    public void DefaultPlay(SoundBank bank, float volume = 1f, EAudioMovementState movementState = EAudioMovementState.None)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109BE token=0x60109BE RVA=0xF6F4F0");
    }

    [Token(Token = "0x60109BF")]
    [Address(RVA = "0xF6F710", Offset = "0xF6E110", VA = "0x180F6F710")]
    private bool IsBankNull(SoundBank bank, EAudioMovementState movementState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109BF token=0x60109BF RVA=0xF6F710");
    }

    [Token(Token = "0x60109C0")]
    [Address(RVA = "0xF6F7E0", Offset = "0xF6E1E0", VA = "0x180F6F7E0")]
    private void PlayStepSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109C0 token=0x60109C0 RVA=0xF6F7E0");
    }

    [Token(Token = "0x60109C1")]
    [Address(RVA = "0xF6FC30", Offset = "0xF6E630", VA = "0x180F6FC30")]
    private float CalculateStepSoundVolumeSpeedFactor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109C1 token=0x60109C1 RVA=0xF6FC30");
    }

    [Token(Token = "0x60109C2")]
    [Address(RVA = "0xF6FCE0", Offset = "0xF6E6E0", VA = "0x180F6FCE0")]
    private float CalculateStepSoundSpeedRolloffMult()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109C2 token=0x60109C2 RVA=0xF6FCE0");
    }

    [Token(Token = "0x60109C4")]
    [Address(RVA = "0xF6FE60", Offset = "0xF6E860", VA = "0x180F6FE60")]
    private static bool IsZombieMoveState(EPlayerState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109C4 token=0x60109C4 RVA=0xF6FE60");
    }

    [Token(Token = "0x60109C5")]
    [Address(RVA = "0xF6FE80", Offset = "0xF6E880", VA = "0x180F6FE80")]
    private float CalculateSpeedMult()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109C5 token=0x60109C5 RVA=0xF6FE80");
    }

    [Token(Token = "0x60109C6")]
    [Address(RVA = "0xF6FEE0", Offset = "0xF6E8E0", VA = "0x180F6FEE0")]
    private void PlayGearSound(float volume = 1f, bool fast = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109C6 token=0x60109C6 RVA=0xF6FEE0");
    }

    [Token(Token = "0x60109C7")]
    [Address(RVA = "0xF6FF00", Offset = "0xF6E900", VA = "0x180F6FF00")]
    private void PlaySprintGearSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109C7 token=0x60109C7 RVA=0xF6FF00");
    }

    [Token(Token = "0x60109C8")]
    [Address(RVA = "0xF700A0", Offset = "0xF6EAA0", VA = "0x180F700A0")]
    private void PlaySingleGearSound(SoundBank bank, float volume = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109C8 token=0x60109C8 RVA=0xF700A0");
    }

    [Token(Token = "0x60109C9")]
    [Address(RVA = "0xF70710", Offset = "0xF6F110", VA = "0x180F70710")]
    private void PlayTurnSound(float speed = 55f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109C9 token=0x60109C9 RVA=0xF70710");
    }

    [Token(Token = "0x60109CA")]
    [Address(RVA = "0xF70940", Offset = "0xF6F340", VA = "0x180F70940")]
    private float GetAverageRotationSpeed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109CA token=0x60109CA RVA=0xF70940");
    }

    [Token(Token = "0x60109CB")]
    [Address(RVA = "0xF709D0", Offset = "0xF6F3D0", VA = "0x180F709D0")]
    [IteratorStateMachine(typeof(_003CSprint_003Ed__267))]
    private IEnumerator Sprint(EPlayerState state = EPlayerState.Sprint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109CB token=0x60109CB RVA=0xF709D0");
    }

    [Token(Token = "0x60109CC")]
    [Address(RVA = "0xF70A80", Offset = "0xF6F480", VA = "0x180F70A80")]
    [IteratorStateMachine(typeof(_003CIdle_003Ed__268))]
    private IEnumerator Idle(EPlayerState state = EPlayerState.Idle)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109CC token=0x60109CC RVA=0xF70A80");
    }

    [Token(Token = "0x60109CD")]
    [Address(RVA = "0xF70B30", Offset = "0xF6F530", VA = "0x180F70B30")]
    [IteratorStateMachine(typeof(_003CRun_003Ed__269))]
    private IEnumerator Run(EPlayerState state = EPlayerState.Run)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109CD token=0x60109CD RVA=0xF70B30");
    }

    [Token(Token = "0x60109CE")]
    [Address(RVA = "0xF70BE0", Offset = "0xF6F5E0", VA = "0x180F70BE0")]
    private void UpdateSpectatorVisorStepFrequency(float timeSinceLastStep, bool isSprint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109CE token=0x60109CE RVA=0xF70BE0");
    }

    [Token(Token = "0x60109CF")]
    [Address(RVA = "0xF70D90", Offset = "0xF6F790", VA = "0x180F70D90")]
    private void Say(
        EPhraseTrigger phraseTrigger,
        [Optional] [DefaultParameterValue(false)] bool demand,
        [Optional] [DefaultParameterValue(0f)] float delay,
        [Optional] [MetadataOffset(Offset = "0x10F388")] ETagStatus mask,
        bool aggressive = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109CF token=0x60109CF RVA=0xF70D90");
    }

    [Token(Token = "0x60109D0")]
    [Address(RVA = "0xF70FF0", Offset = "0xF6F9F0", VA = "0x180F70FF0")]
    public void IncreaseAwareness(float aware = 5f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109D0 token=0x60109D0 RVA=0xF70FF0");
    }

    [Token(Token = "0x60109D1")]
    [Address(RVA = "0xF71070", Offset = "0xF6FA70", VA = "0x180F71070")]
    private (bool, BaseBallistic.ESurfaceSound) CalculateMovementSurface()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109D1 token=0x60109D1 RVA=0xF71070");
    }

    [Token(Token = "0x60109D2")]
    [Address(RVA = "0xF71450", Offset = "0xF6FE50", VA = "0x180F71450")]
    private void UpdateSurfaceData(bool hit, BaseBallistic.ESurfaceSound surfaceSound)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109D2 token=0x60109D2 RVA=0xF71450");
    }

    [Token(Token = "0x60109D3")]
    [Address(RVA = "0xF71590", Offset = "0xF6FF90", VA = "0x180F71590")]
    private void SetEnvironment(int playerRaidId, EnvironmentType environmentType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109D3 token=0x60109D3 RVA=0xF71590");
    }

    [Token(Token = "0x60109D4")]
    [Address(RVA = "0xF715C0", Offset = "0xF6FFC0", VA = "0x180F715C0")]
    public float CalculateAimingVolume()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109D4 token=0x60109D4 RVA=0xF715C0");
    }

    [Token(Token = "0x60109D5")]
    [Address(RVA = "0xF71640", Offset = "0xF70040", VA = "0x180F71640")]
    private float CalculateBaseAimingVolume()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109D5 token=0x60109D5 RVA=0xF71640");
    }

    [Token(Token = "0x60109D6")]
    [Address(RVA = "0xF71710", Offset = "0xF70110", VA = "0x180F71710")]
    private void OnProtagonistHearingChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109D6 token=0x60109D6 RVA=0xF71710");
    }

    [Token(Token = "0x60109D7")]
    [Address(RVA = "0xF71720", Offset = "0xF70120", VA = "0x180F71720")]
    private void OnRolloffChanged(HeadphonesUpdateEvent headphonesUpdateEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109D7 token=0x60109D7 RVA=0xF71720");
    }

    [Token(Token = "0x60109D8")]
    [Address(RVA = "0xF71760", Offset = "0xF70160", VA = "0x180F71760")]
    private void InitializeHeadDevicesDefaultStatuses()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109D8 token=0x60109D8 RVA=0xF71760");
    }

    [Token(Token = "0x60109D9")]
    [Address(RVA = "0xF719F0", Offset = "0xF703F0", VA = "0x180F719F0")]
    private void SubscribeBackpackDropEvents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109D9 token=0x60109D9 RVA=0xF719F0");
    }

    [Token(Token = "0x60109DA")]
    [Address(RVA = "0xF71B80", Offset = "0xF70580", VA = "0x180F71B80")]
    private void BackpackDropEventHandler(IAnimatorEventParameter animatorEventParameter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109DA token=0x60109DA RVA=0xF71B80");
    }

    [Token(Token = "0x60109DB")]
    [Address(RVA = "0xF71BD0", Offset = "0xF705D0", VA = "0x180F71BD0")]
    private void EnterMountedStateHandler(float timeToMount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109DB token=0x60109DB RVA=0xF71BD0");
    }

    [Token(Token = "0x60109DC")]
    [Address(RVA = "0xF71BD0", Offset = "0xF705D0", VA = "0x180F71BD0")]
    private void ExitMountedStateHandler(float timeToUnmount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109DC token=0x60109DC RVA=0xF71BD0");
    }

    [Token(Token = "0x60109DD")]
    [Address(RVA = "0xF71C20", Offset = "0xF70620", VA = "0x180F71C20")]
    private void SetRolloff(BetterSource source, float rolloff)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109DD token=0x60109DD RVA=0xF71C20");
    }

    [Token(Token = "0x60109DE")]
    [Address(RVA = "0xF71CA0", Offset = "0xF706A0", VA = "0x180F71CA0")]
    private float CalculateRolloff(float defaultRolloff)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109DE token=0x60109DE RVA=0xF71CA0");
    }

    [Token(Token = "0x60109DF")]
    [Address(RVA = "0xF71D00", Offset = "0xF70700", VA = "0x180F71D00")]
    private void UnsubscribeAudio()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109DF token=0x60109DF RVA=0xF71D00");
    }

    [Token(Token = "0x60109E0")]
    [Address(RVA = "0xF72940", Offset = "0xF71340", VA = "0x180F72940")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109E0 token=0x60109E0 RVA=0xF72940");
    }

    [Token(Token = "0x60109E1")]
    [Address(RVA = "0xF72AF0", Offset = "0xF714F0", VA = "0x180F72AF0")]
    private void ReleaseSpeaker()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109E1 token=0x60109E1 RVA=0xF72AF0");
    }

    [Token(Token = "0x60109E2")]
    [Address(RVA = "0xF72C00", Offset = "0xF71600", VA = "0x180F72C00")]
    private void StopSoundCoroutines()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109E2 token=0x60109E2 RVA=0xF72C00");
    }

    [Token(Token = "0x60109E3")]
    [Address(RVA = "0xF72C60", Offset = "0xF71660", VA = "0x180F72C60")]
    private void ReleaseSources(bool forced = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109E3 token=0x60109E3 RVA=0xF72C60");
    }

    [Token(Token = "0x60109E4")]
    [Address(RVA = "0xF72CA0", Offset = "0xF716A0", VA = "0x180F72CA0")]
    private void DisposeSoundControllers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109E4 token=0x60109E4 RVA=0xF72CA0");
    }

    [Token(Token = "0x60109E5")]
    [Address(RVA = "0xF72D70", Offset = "0xF71770", VA = "0x180F72D70")]
    private void StopCoroutineIfNotNull(ref Coroutine coroutine)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109E5 token=0x60109E5 RVA=0xF72D70");
    }

    [Token(Token = "0x60109E6")]
    [Address(RVA = "0xF72DE0", Offset = "0xF717E0", VA = "0x180F72DE0")]
    public ObservedPlayerAudioController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109E6 token=0x60109E6 RVA=0xF72DE0");
    }

    [Token(Token = "0x60109E7")]
    [Address(RVA = "0xF732A0", Offset = "0xF71CA0", VA = "0x180F732A0")]
    static ObservedPlayerAudioController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060109E7 token=0x60109E7 RVA=0xF732A0");
    }
}
