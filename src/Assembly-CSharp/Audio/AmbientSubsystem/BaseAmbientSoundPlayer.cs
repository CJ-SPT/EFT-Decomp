// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Audio.AmbientSubsystem.Utils;
using EFT.GlobalEvents.AudioEvents;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Audio;

namespace Audio.AmbientSubsystem;

[Token(Token = "0x200123B")]
[RequireComponent(typeof(AudioSource))]
public abstract class BaseAmbientSoundPlayer : MonoBehaviour, ISoundPlayer, IAudioEngineResetListener
{
    [Token(Token = "0x4006F53")]
    [FieldOffset(Offset = "0x20")]
    [Space]
    [SerializeField]
    [Range(0f, 1f)]
    private float _volume;

    [Token(Token = "0x4006F54")]
    [FieldOffset(Offset = "0x24")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _deltaVolume;

    [Token(Token = "0x4006F55")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Vector2 _randomPitchRange;

    [Token(Token = "0x4006F56")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private float _fadeInDurationSec;

    [Token(Token = "0x4006F57")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    private float _fadeOutDurationSec;

    [Token(Token = "0x4006F58")]
    [FieldOffset(Offset = "0x38")]
    [Space]
    [SerializeField]
    private AudioMixerGroup _mixerGroup;

    [Token(Token = "0x4006F59")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private bool ForceSetMixerGroup;

    [Token(Token = "0x4006F5A")]
    [FieldOffset(Offset = "0x41")]
    [Space]
    [SerializeField]
    private bool _playOnAwake;

    [Token(Token = "0x4006F5B")]
    [FieldOffset(Offset = "0x44")]
    [Header("Spatial Settings")]
    [Space]
    [SerializeField]
    [Range(0f, 1f)]
    private float _spread;

    [Token(Token = "0x4006F5C")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _spatialBlend;

    [Token(Token = "0x4006F5D")]
    [FieldOffset(Offset = "0x4C")]
    [SerializeField]
    private float _minDistance;

    [Token(Token = "0x4006F5E")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private float _maxDistance;

    [Token(Token = "0x4006F5F")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private AnimationCurve _rolloffCurve;

    [Token(Token = "0x4006F60")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private Vector2 _startPlayingDelay;

    [Token(Token = "0x4006F61")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    private AnimationCurve _spreadCurve;

    [Token(Token = "0x4006F62")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private bool _useCustomSpreadCurve;

    [Token(Token = "0x4006F63")]
    [FieldOffset(Offset = "0x71")]
    private bool _initialized;

    [Token(Token = "0x4006F64")]
    [FieldOffset(Offset = "0x78")]
    private AudioSource _source;

    [Token(Token = "0x4006F65")]
    [FieldOffset(Offset = "0x80")]
    private Transform _cachedTransform;

    [Token(Token = "0x4006F66")]
    [FieldOffset(Offset = "0x88")]
    private float _startDelayTimer;

    [Token(Token = "0x4006F67")]
    [FieldOffset(Offset = "0x8C")]
    private bool _sourceEnabled;

    [Token(Token = "0x4006F68")]
    [FieldOffset(Offset = "0x90")]
    private float _lastAppliedVolume;

    [Token(Token = "0x4006F69")]
    [FieldOffset(Offset = "0x98")]
    private AmbientVolumeMixer _fader;

    [Token(Token = "0x4006F6A")]
    [FieldOffset(Offset = "0xA0")]
    [CompilerGenerated]
    private Action m_Stopped;

    [Token(Token = "0x4006F6B")]
    [FieldOffset(Offset = "0xA8")]
    [CompilerGenerated]
    private Action m_Played;

    [Token(Token = "0x4006F6C")]
    [FieldOffset(Offset = "0xB0")]
    [CompilerGenerated]
    private Action m_StartPlay;

    [Token(Token = "0x4006F6D")]
    [FieldOffset(Offset = "0xB8")]
    private Action _unsubOnSystemInit;

    [Token(Token = "0x4006F6E")]
    [FieldOffset(Offset = "0xC0")]
    [CompilerGenerated]
    private EAudioPlayerState State__BackingField;

    [Token(Token = "0x4006F6F")]
    [FieldOffset(Offset = "0xC4")]
    [CompilerGenerated]
    private bool IsAudible__BackingField;

    [Token(Token = "0x4006F70")]
    [FieldOffset(Offset = "0xC8")]
    [CompilerGenerated]
    private float CurrentMaxDistance__BackingField;

    [Token(Token = "0x4006F71")]
    [FieldOffset(Offset = "0xD0")]
    [CompilerGenerated]
    private double VirtualStartTime__BackingField;

    [Token(Token = "0x4006F72")]
    [FieldOffset(Offset = "0xD8")]
    [CompilerGenerated]
    private bool IsStartDelayPassed__BackingField;

    [Token(Token = "0x4006F73")]
    [FieldOffset(Offset = "0xDC")]
    [CompilerGenerated]
    private int Priority__BackingField;

    [Token(Token = "0x4006F74")]
    [FieldOffset(Offset = "0xE0")]
    [CompilerGenerated]
    private bool RequiresVirtualSchedule__BackingField;

    [Token(Token = "0x4006F75")]
    [FieldOffset(Offset = "0xE8")]
    [CompilerGenerated]
    private AudioClip EmptyClip__BackingField;

    [Token(Token = "0x1700121C")]
    public EAudioPlayerState State
    {
        [Token(Token = "0x600775E")]
        [Address(RVA = "0x7299B0", Offset = "0x7283B0", VA = "0x1807299B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600775E nativeRVA=0x7299B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.State__BackingField;
        }
        [Token(Token = "0x600775F")]
        [Address(RVA = "0x7299C0", Offset = "0x7283C0", VA = "0x1807299C0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600775F nativeRVA=0x7299C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.State__BackingField = value;
        }
    }

    [Token(Token = "0x1700121D")]
    public bool IsAudible
    {
        [Token(Token = "0x6007760")]
        [Address(RVA = "0x2083AE0", Offset = "0x20824E0", VA = "0x182083AE0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06007760 nativeRVA=0x2083AE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsAudible__BackingField;
        }
        [Token(Token = "0x6007761")]
        [Address(RVA = "0x2084810", Offset = "0x2083210", VA = "0x182084810")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06007761 nativeRVA=0x2084810.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsAudible__BackingField = value;
        }
    }

    [Token(Token = "0x1700121E")]
    public bool IsPlaying
    {
        [Token(Token = "0x6007762")]
        [Address(RVA = "0x2239FB0", Offset = "0x22389B0", VA = "0x182239FB0", Slot = "12")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007762 token=0x6007762 RVA=0x2239FB0"); }
    }

    [Token(Token = "0x1700121F")]
    public float CurrentMaxDistance
    {
        [Token(Token = "0x6007763")]
        [Address(RVA = "0x12DDB50", Offset = "0x12DC550", VA = "0x1812DDB50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06007763 nativeRVA=0x12DDB50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurrentMaxDistance__BackingField;
        }
        [Token(Token = "0x6007764")]
        [Address(RVA = "0x1B9A4B0", Offset = "0x1B98EB0", VA = "0x181B9A4B0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06007764 nativeRVA=0x1B9A4B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CurrentMaxDistance__BackingField = value;
        }
    }

    [Token(Token = "0x17001220")]
    protected double VirtualStartTime
    {
        [Token(Token = "0x6007765")]
        [Address(RVA = "0x2239FC0", Offset = "0x22389C0", VA = "0x182239FC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06007765 nativeRVA=0x2239FC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.VirtualStartTime__BackingField;
        }
        [Token(Token = "0x6007766")]
        [Address(RVA = "0x2239FD0", Offset = "0x22389D0", VA = "0x182239FD0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06007766 nativeRVA=0x2239FD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.VirtualStartTime__BackingField = value;
        }
    }

    [Token(Token = "0x17001221")]
    protected bool IsStartDelayPassed
    {
        [Token(Token = "0x6007767")]
        [Address(RVA = "0x7D7860", Offset = "0x7D6260", VA = "0x1807D7860")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06007767 nativeRVA=0x7D7860.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsStartDelayPassed__BackingField;
        }
        [Token(Token = "0x6007768")]
        [Address(RVA = "0xAF52B0", Offset = "0xAF3CB0", VA = "0x180AF52B0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06007768 nativeRVA=0xAF52B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsStartDelayPassed__BackingField = value;
        }
    }

    [Token(Token = "0x17001222")]
    public Vector3 Position
    {
        [Token(Token = "0x6007769")]
        [Address(RVA = "0x2239FE0", Offset = "0x22389E0", VA = "0x182239FE0", Slot = "10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007769 token=0x6007769 RVA=0x2239FE0"); }
        [Token(Token = "0x600776A")]
        [Address(RVA = "0x223A0C0", Offset = "0x2238AC0", VA = "0x18223A0C0", Slot = "11")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600776A token=0x600776A RVA=0x223A0C0"); }
    }

    [Token(Token = "0x17001223")]
    public int Priority
    {
        [Token(Token = "0x600776B")]
        [Address(RVA = "0x729A90", Offset = "0x728490", VA = "0x180729A90")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600776B nativeRVA=0x729A90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Priority__BackingField;
        }
        [Token(Token = "0x600776C")]
        [Address(RVA = "0x729AA0", Offset = "0x7284A0", VA = "0x180729AA0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600776C nativeRVA=0x729AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Priority__BackingField = value;
        }
    }

    [Token(Token = "0x17001224")]
    public bool RequiresVirtualSchedule
    {
        [Token(Token = "0x600776D")]
        [Address(RVA = "0xA991A0", Offset = "0xA97BA0", VA = "0x180A991A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600776D nativeRVA=0xA991A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.RequiresVirtualSchedule__BackingField;
        }
        [Token(Token = "0x600776E")]
        [Address(RVA = "0xA991B0", Offset = "0xA97BB0", VA = "0x180A991B0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600776E nativeRVA=0xA991B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.RequiresVirtualSchedule__BackingField = value;
        }
    }

    [Token(Token = "0x17001225")]
    protected AudioSource Source
    {
        [Token(Token = "0x600776F")]
        [Address(RVA = "0x223A180", Offset = "0x2238B80", VA = "0x18223A180")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600776F token=0x600776F RVA=0x223A180"); }
    }

    [Token(Token = "0x17001226")]
    protected AudioClip EmptyClip
    {
        [Token(Token = "0x6007770")]
        [Address(RVA = "0x722EC0", Offset = "0x7218C0", VA = "0x180722EC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06007770 nativeRVA=0x722EC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EmptyClip__BackingField;
        }
        [Token(Token = "0x6007771")]
        [Address(RVA = "0x722ED0", Offset = "0x7218D0", VA = "0x180722ED0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007771 token=0x6007771 RVA=0x722ED0"); }
    }

    [Token(Token = "0x17001227")]
    protected virtual float BaseVolume
    {
        [Token(Token = "0x6007772")]
        [Address(RVA = "0x223A2C0", Offset = "0x2238CC0", VA = "0x18223A2C0", Slot = "19")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007772 token=0x6007772 RVA=0x223A2C0"); }
    }

    [Token(Token = "0x17001228")]
    protected virtual float BasePitch
    {
        [Token(Token = "0x6007773")]
        [Address(RVA = "0x1E47E10", Offset = "0x1E46810", VA = "0x181E47E10", Slot = "20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007773 token=0x6007773 RVA=0x1E47E10"); }
    }

    [Token(Token = "0x17001229")]
    public float EffectiveVolume
    {
        [Token(Token = "0x6007774")]
        [Address(RVA = "0x223A370", Offset = "0x2238D70", VA = "0x18223A370")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007774 token=0x6007774 RVA=0x223A370"); }
    }

    [Token(Token = "0x1700122A")]
    private bool IsEffectivelySilent
    {
        [Token(Token = "0x6007775")]
        [Address(RVA = "0x223A390", Offset = "0x2238D90", VA = "0x18223A390")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007775 token=0x6007775 RVA=0x223A390"); }
    }

    [Token(Token = "0x1700122B")]
    private bool NeedCullingRegistration
    {
        [Token(Token = "0x6007776")]
        [Address(RVA = "0x223A3F0", Offset = "0x2238DF0", VA = "0x18223A3F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007776 token=0x6007776 RVA=0x223A3F0"); }
    }

    [Token(Token = "0x1400013A")]
    public event Action Stopped
    {
        [Token(Token = "0x6007758")]
        [Address(RVA = "0x22399B0", Offset = "0x22383B0", VA = "0x1822399B0", Slot = "4")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007758 token=0x6007758 RVA=0x22399B0"); }
        [Token(Token = "0x6007759")]
        [Address(RVA = "0x2239AB0", Offset = "0x22384B0", VA = "0x182239AB0", Slot = "5")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007759 token=0x6007759 RVA=0x2239AB0"); }
    }

    [Token(Token = "0x1400013B")]
    public event Action Played
    {
        [Token(Token = "0x600775A")]
        [Address(RVA = "0x2239BB0", Offset = "0x22385B0", VA = "0x182239BB0", Slot = "6")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600775A token=0x600775A RVA=0x2239BB0"); }
        [Token(Token = "0x600775B")]
        [Address(RVA = "0x2239CB0", Offset = "0x22386B0", VA = "0x182239CB0", Slot = "7")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600775B token=0x600775B RVA=0x2239CB0"); }
    }

    [Token(Token = "0x1400013C")]
    public event Action StartPlay
    {
        [Token(Token = "0x600775C")]
        [Address(RVA = "0x2239DB0", Offset = "0x22387B0", VA = "0x182239DB0", Slot = "8")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600775C token=0x600775C RVA=0x2239DB0"); }
        [Token(Token = "0x600775D")]
        [Address(RVA = "0x2239EB0", Offset = "0x22388B0", VA = "0x182239EB0", Slot = "9")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600775D token=0x600775D RVA=0x2239EB0"); }
    }

    [Token(Token = "0x6007777")]
    protected abstract AudioClip GetClip();

    [Token(Token = "0x6007778")]
    [Address(RVA = "0x223A440", Offset = "0x2238E40", VA = "0x18223A440")]
    public void SetMixerGroup(AudioMixerGroup group)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007778 token=0x6007778 RVA=0x223A440");
    }

    [Token(Token = "0x6007779")]
    [Address(RVA = "0xD8BA90", Offset = "0xD8A490", VA = "0x180D8BA90")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007779 token=0x6007779 RVA=0xD8BA90");
    }

    [Token(Token = "0x600777A")]
    [Address(RVA = "0x223A630", Offset = "0x2239030", VA = "0x18223A630")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600777A token=0x600777A RVA=0x223A630");
    }

    [Token(Token = "0x600777B")]
    [Address(RVA = "0x223A7B0", Offset = "0x22391B0", VA = "0x18223A7B0")]
    private void OnSystemInitialized(AmbientAudioSystemInitializedEvent evt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600777B token=0x600777B RVA=0x223A7B0");
    }

    [Token(Token = "0x600777C")]
    [Address(RVA = "0x223A900", Offset = "0x2239300", VA = "0x18223A900", Slot = "22")]
    protected virtual void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600777C token=0x600777C RVA=0x223A900");
    }

    [Token(Token = "0x600777D")]
    [Address(RVA = "0x223AD20", Offset = "0x2239720", VA = "0x18223AD20")]
    public void SetAudible(bool audible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600777D token=0x600777D RVA=0x223AD20");
    }

    [Token(Token = "0x600777E")]
    [Address(RVA = "0x223AFB0", Offset = "0x22399B0", VA = "0x18223AFB0", Slot = "18")]
    public void OnAudioEngineReset(double dspOffset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600777E token=0x600777E RVA=0x223AFB0");
    }

    [Token(Token = "0x600777F")]
    [Address(RVA = "0x223B000", Offset = "0x2239A00", VA = "0x18223B000")]
    private void SyncSourceState(bool forceRestore = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600777F token=0x600777F RVA=0x223B000");
    }

    [Token(Token = "0x6007780")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "23")]
    protected virtual void RestorePlayback()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007780 token=0x6007780 RVA=0x6C2000");
    }

    [Token(Token = "0x6007781")]
    [Address(RVA = "0x223B130", Offset = "0x2239B30", VA = "0x18223B130", Slot = "17")]
    public void SetMute(bool muted, bool useFading = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007781 token=0x6007781 RVA=0x223B130");
    }

    [Token(Token = "0x6007782")]
    [Address(RVA = "0x223B260", Offset = "0x2239C60", VA = "0x18223B260", Slot = "24")]
    public virtual void Play()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007782 token=0x6007782 RVA=0x223B260");
    }

    [Token(Token = "0x6007783")]
    [Address(RVA = "0x223B5F0", Offset = "0x2239FF0", VA = "0x18223B5F0", Slot = "14")]
    public void Stop(bool immediate = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007783 token=0x6007783 RVA=0x223B5F0");
    }

    [Token(Token = "0x6007784")]
    [Address(RVA = "0x223B670", Offset = "0x223A070", VA = "0x18223B670", Slot = "25")]
    protected virtual void OnStop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007784 token=0x6007784 RVA=0x223B670");
    }

    [Token(Token = "0x6007785")]
    [Address(RVA = "0x223B8E0", Offset = "0x223A2E0", VA = "0x18223B8E0")]
    public void ManualTick(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007785 token=0x6007785 RVA=0x223B8E0");
    }

    [Token(Token = "0x6007786")]
    [Address(RVA = "0x223B960", Offset = "0x223A360", VA = "0x18223B960")]
    protected void TryPassStartPlayingDelay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007786 token=0x6007786 RVA=0x223B960");
    }

    [Token(Token = "0x6007787")]
    [Address(RVA = "0x223BA10", Offset = "0x223A410", VA = "0x18223BA10", Slot = "26")]
    protected virtual void UpdateTimers(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007787 token=0x6007787 RVA=0x223BA10");
    }

    [Token(Token = "0x6007788")]
    [Address(RVA = "0x223BB60", Offset = "0x223A560", VA = "0x18223BB60", Slot = "27")]
    protected virtual void UpdateParameters(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007788 token=0x6007788 RVA=0x223BB60");
    }

    [Token(Token = "0x6007789")]
    [Address(RVA = "0x223BBE0", Offset = "0x223A5E0", VA = "0x18223BBE0", Slot = "28")]
    public virtual void UpdateVirtualTimers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007789 token=0x6007789 RVA=0x223BBE0");
    }

    [Token(Token = "0x600778A")]
    [Address(RVA = "0x223BBF0", Offset = "0x223A5F0", VA = "0x18223BBF0")]
    protected void ApplyVolume(float volume)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600778A token=0x600778A RVA=0x223BBF0");
    }

    [Token(Token = "0x600778B")]
    [Address(RVA = "0x877A40", Offset = "0x876440", VA = "0x180877A40")]
    protected void InvokePlayedEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600778B token=0x600778B RVA=0x877A40");
    }

    [Token(Token = "0x600778C")]
    [Address(RVA = "0x223BC40", Offset = "0x223A640", VA = "0x18223BC40", Slot = "29")]
    protected virtual bool CanPlay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600778C token=0x600778C RVA=0x223BC40");
    }

    [Token(Token = "0x600778D")]
    [Address(RVA = "0x223BCA0", Offset = "0x223A6A0", VA = "0x18223BCA0", Slot = "15")]
    public void FadeIn(float fadeInSec)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600778D token=0x600778D RVA=0x223BCA0");
    }

    [Token(Token = "0x600778E")]
    [Address(RVA = "0x223BDA0", Offset = "0x223A7A0", VA = "0x18223BDA0", Slot = "16")]
    public void FadeOut(float fadeOutSec)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600778E token=0x600778E RVA=0x223BDA0");
    }

    [Token(Token = "0x600778F")]
    [Address(RVA = "0x223BEA0", Offset = "0x223A8A0", VA = "0x18223BEA0", Slot = "30")]
    public virtual void UpdateSpread(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600778F token=0x600778F RVA=0x223BEA0");
    }

    [Token(Token = "0x6007790")]
    [Address(RVA = "0x223BF60", Offset = "0x223A960", VA = "0x18223BF60", Slot = "31")]
    protected virtual void SetSpread(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007790 token=0x6007790 RVA=0x223BF60");
    }

    [Token(Token = "0x6007791")]
    [Address(RVA = "0x223BFC0", Offset = "0x223A9C0", VA = "0x18223BFC0", Slot = "32")]
    public virtual void UpdateSpatialBlend(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007791 token=0x6007791 RVA=0x223BFC0");
    }

    [Token(Token = "0x6007792")]
    [Address(RVA = "0x223C010", Offset = "0x223AA10", VA = "0x18223C010")]
    public void ScaleMaxDistance(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007792 token=0x6007792 RVA=0x223C010");
    }

    [Token(Token = "0x6007793")]
    [Address(RVA = "0x223C080", Offset = "0x223AA80", VA = "0x18223C080")]
    protected void UpdateFadeOutTime(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007793 token=0x6007793 RVA=0x223C080");
    }

    [Token(Token = "0x6007794")]
    [Address(RVA = "0x223C090", Offset = "0x223AA90", VA = "0x18223C090")]
    private void RegisterInTickManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007794 token=0x6007794 RVA=0x223C090");
    }

    [Token(Token = "0x6007795")]
    [Address(RVA = "0x223C1F0", Offset = "0x223ABF0", VA = "0x18223C1F0")]
    private void RemoveFromTickManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007795 token=0x6007795 RVA=0x223C1F0");
    }

    [Token(Token = "0x6007796")]
    [Address(RVA = "0x223C2A0", Offset = "0x223ACA0", VA = "0x18223C2A0")]
    private void RegisterInAudioCulling()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007796 token=0x6007796 RVA=0x223C2A0");
    }

    [Token(Token = "0x6007797")]
    [Address(RVA = "0x223C360", Offset = "0x223AD60", VA = "0x18223C360")]
    private void RemoveFromAudioCulling()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007797 token=0x6007797 RVA=0x223C360");
    }

    [Token(Token = "0x6007798")]
    [Address(RVA = "0x223C410", Offset = "0x223AE10", VA = "0x18223C410", Slot = "33")]
    protected virtual void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007798 token=0x6007798 RVA=0x223C410");
    }

    [Token(Token = "0x6007799")]
    [Address(RVA = "0x223C4B0", Offset = "0x223AEB0", VA = "0x18223C4B0")]
    protected BaseAmbientSoundPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007799 token=0x6007799 RVA=0x223C4B0");
    }
}
