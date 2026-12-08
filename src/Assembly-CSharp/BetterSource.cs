// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Audio;
using Audio.AudioCulling;
using Audio.AuxiliaryAudioUtils;
using Audio.Effects;
using Audio.ReverbSubsystem;
using Audio.SpatialSystem;
using CommonAssets.Scripts.Audio;
using EFT;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Audio;

[Token(Token = "0x2000AF0")]
public abstract class BetterSource : MonoBehaviour, TimeQueue.ITimeQueueItem, ISpatialized, IReverberated, IAudioEngineResetListener
{
    [Token(Token = "0x2000AF1")]
    public enum EPlayBackState
    {
        [Token(Token = "0x4004218")]
        Playing,

        [Token(Token = "0x4004219")]
        Stopped,

        [Token(Token = "0x400421A")]
        Scheduled,
    }

    [Token(Token = "0x40041EA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [SerializeField]
    private EPlayBackState _playbackState;

    [Token(Token = "0x40041EB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    protected double ScheduledPlayTime;

    [Token(Token = "0x40041EC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    protected AudioSource Source1;

    [Token(Token = "0x40041ED")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private Transform _transform;

    [Token(Token = "0x40041EE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    protected bool IncludedInOcclusionProcess;

    [Token(Token = "0x40041EF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    protected BaseSpatialAudioSource Spatializer;

    [Token(Token = "0x40041F0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private readonly List<IAudioFilterRequestProvider> _filterRequestProviders;

    [Token(Token = "0x40041F1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    protected float _preEffectsVolume;

    [Token(Token = "0x40041F2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
    protected bool Initialized;

    [Token(Token = "0x40041F3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private readonly ITransformTracker _transformTracker;

    [Token(Token = "0x40041F4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private IAudioEQFilter[] _audioFilters;

    [Token(Token = "0x40041F5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private List<IManualUpdated> _updatedComps;

    [Token(Token = "0x40041F6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private bool _needUpdate;

    [Token(Token = "0x40041F7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private IHRTFCalculator _hrtfCalculator;

    [Token(Token = "0x40041F8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private bool _isInvalidTransformLogged;

    [Token(Token = "0x40041F9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private readonly AudioFader _audioFader;

    [Token(Token = "0x40041FA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private bool _isFading;

    [Token(Token = "0x40041FB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x99")]
    protected bool _stopScheduled;

    [Token(Token = "0x40041FC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x9C")]
    private float _scheduledFadeTime;

    [Token(Token = "0x40041FD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private Action _fadeOnDone;

    [Token(Token = "0x40041FE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private float? _releaseFadeSeconds;

    [Token(Token = "0x40041FF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private double _scheduledFadeStartDsp;

    [Token(Token = "0x4004200")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private double _scheduledFadeEndDsp;

    [Token(Token = "0x4004201")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    protected double _playStartTime;

    [Token(Token = "0x4004202")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    protected double _currentPlayBackDuration;

    [Token(Token = "0x4004203")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    protected bool _isOneShot;

    [Token(Token = "0x4004204")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [CompilerGenerated]
    private double EndPlaybackTime__BackingField;

    [Token(Token = "0x4004205")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [CompilerGenerated]
    private bool ForceStereo__BackingField;

    [Token(Token = "0x4004206")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [CompilerGenerated]
    private PooledBetterSourceHandle PoolHandle__BackingField;

    [Token(Token = "0x4004207")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    [CompilerGenerated]
    private IBetterSourceUpdater Updater__BackingField;

    [Token(Token = "0x4004208")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    [CompilerGenerated]
    private IBetterSourceCulling Culling__BackingField;

    [Token(Token = "0x4004209")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    [CompilerGenerated]
    private AudioGroupPreset Preset__BackingField;

    [Token(Token = "0x400420A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    [CompilerGenerated]
    private float OcclusionVolumeFactor__BackingField;

    [Token(Token = "0x400420B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10C")]
    [CompilerGenerated]
    private float OcclusionRolloffScale__BackingField;

    [Token(Token = "0x400420C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    [CompilerGenerated]
    private bool IsActive__BackingField;

    [Token(Token = "0x400420D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x114")]
    [CompilerGenerated]
    private float FadeFactor__BackingField;

    [Token(Token = "0x400420E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    [CompilerGenerated]
    private bool IsCulled__BackingField;

    [Token(Token = "0x400420F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x119")]
    [CompilerGenerated]
    private bool UserEnableEQ__BackingField;

    [Token(Token = "0x4004210")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x11A")]
    [CompilerGenerated]
    private bool UserEnableManualComps__BackingField;

    [Token(Token = "0x4004211")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x11C")]
    private EAudioCullingMode _cullingMode;

    [Token(Token = "0x4004212")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    [CompilerGenerated]
    private float MaxDistance__BackingField;

    [Token(Token = "0x4004213")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x124")]
    [CompilerGenerated]
    private bool UpdateVolume__BackingField;

    [Token(Token = "0x4004214")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    [CompilerGenerated]
    private Action<BetterSource, EPlayBackState> m_StateChanged;

    [Token(Token = "0x4004215")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    [CompilerGenerated]
    private Action<BetterSource> m_ReleaseRequested;

    [Token(Token = "0x4004216")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    [CompilerGenerated]
    private float BaseVolume__BackingField;

    [Token(Token = "0x17000BF1")]
    public double EndPlaybackTime
    {
        [Token(Token = "0x6004CE5")]
        [Address(RVA = "0x1E33A20", Offset = "0x1E32420", VA = "0x181E33A20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06004CE5 nativeRVA=0x1E33A20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EndPlaybackTime__BackingField;
        }
        [Token(Token = "0x6004CE6")]
        [Address(RVA = "0x1E33A30", Offset = "0x1E32430", VA = "0x181E33A30")]
        [CompilerGenerated]
        protected set
        {
            // Reimplemented token=0x06004CE6 nativeRVA=0x1E33A30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.EndPlaybackTime__BackingField = value;
        }
    }

    [Token(Token = "0x17000BF2")]
    public bool ForceStereo
    {
        [Token(Token = "0x6004CE7")]
        [Address(RVA = "0xA991A0", Offset = "0xA97BA0", VA = "0x180A991A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06004CE7 nativeRVA=0xA991A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ForceStereo__BackingField;
        }
        [Token(Token = "0x6004CE8")]
        [Address(RVA = "0xA991B0", Offset = "0xA97BB0", VA = "0x180A991B0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06004CE8 nativeRVA=0xA991B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ForceStereo__BackingField = value;
        }
    }

    [Token(Token = "0x17000BF3")]
    public EPlayBackState PlayBackState
    {
        [Token(Token = "0x6004CE9")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
        get
        {
            // Reimplemented token=0x06004CE9 nativeRVA=0x8093C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._playbackState;
        }
        [Token(Token = "0x6004CEA")]
        [Address(RVA = "0x1E33A40", Offset = "0x1E32440", VA = "0x181E33A40")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CEA token=0x6004CEA RVA=0x1E33A40"); }
    }

    [Token(Token = "0x17000BF4")]
    public PooledBetterSourceHandle PoolHandle
    {
        [Token(Token = "0x6004CEB")]
        [Address(RVA = "0x722EC0", Offset = "0x7218C0", VA = "0x180722EC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06004CEB nativeRVA=0x722EC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PoolHandle__BackingField;
        }
        [Token(Token = "0x6004CEC")]
        [Address(RVA = "0x722ED0", Offset = "0x7218D0", VA = "0x180722ED0")]
        [CompilerGenerated]
        internal set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CEC token=0x6004CEC RVA=0x722ED0"); }
    }

    [Token(Token = "0x17000BF5")]
    public IBetterSourceUpdater Updater
    {
        [Token(Token = "0x6004CED")]
        [Address(RVA = "0x722F30", Offset = "0x721930", VA = "0x180722F30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06004CED nativeRVA=0x722F30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Updater__BackingField;
        }
        [Token(Token = "0x6004CEE")]
        [Address(RVA = "0x722F40", Offset = "0x721940", VA = "0x180722F40")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CEE token=0x6004CEE RVA=0x722F40"); }
    }

    [Token(Token = "0x17000BF6")]
    public IBetterSourceCulling Culling
    {
        [Token(Token = "0x6004CEF")]
        [Address(RVA = "0x722FA0", Offset = "0x7219A0", VA = "0x180722FA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06004CEF nativeRVA=0x722FA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Culling__BackingField;
        }
        [Token(Token = "0x6004CF0")]
        [Address(RVA = "0x722FB0", Offset = "0x7219B0", VA = "0x180722FB0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CF0 token=0x6004CF0 RVA=0x722FB0"); }
    }

    [Token(Token = "0x17000BF7")]
    public AudioGroupPreset Preset
    {
        [Token(Token = "0x6004CF1")]
        [Address(RVA = "0x723010", Offset = "0x721A10", VA = "0x180723010")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06004CF1 nativeRVA=0x723010.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Preset__BackingField;
        }
        [Token(Token = "0x6004CF2")]
        [Address(RVA = "0x723020", Offset = "0x721A20", VA = "0x180723020")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CF2 token=0x6004CF2 RVA=0x723020"); }
    }

    [Token(Token = "0x17000BF8")]
    public float OcclusionVolumeFactor
    {
        [Token(Token = "0x6004CF3")]
        [Address(RVA = "0x702D90", Offset = "0x701790", VA = "0x180702D90")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06004CF3 nativeRVA=0x702D90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.OcclusionVolumeFactor__BackingField;
        }
        [Token(Token = "0x6004CF4")]
        [Address(RVA = "0x16FEA20", Offset = "0x16FD420", VA = "0x1816FEA20")]
        [CompilerGenerated]
        protected set
        {
            // Reimplemented token=0x06004CF4 nativeRVA=0x16FEA20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.OcclusionVolumeFactor__BackingField = value;
        }
    }

    [Token(Token = "0x17000BF9")]
    public AudioGroupOcclusionSettings SpatialSettings
    {
        [Token(Token = "0x6004CF5")]
        [Address(RVA = "0x1E33A70", Offset = "0x1E32470", VA = "0x181E33A70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CF5 token=0x6004CF5 RVA=0x1E33A70"); }
    }

    [Token(Token = "0x17000BFA")]
    protected float OcclusionRolloffScale
    {
        [Token(Token = "0x6004CF6")]
        [Address(RVA = "0x13AA180", Offset = "0x13A8B80", VA = "0x1813AA180")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06004CF6 nativeRVA=0x13AA180.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.OcclusionRolloffScale__BackingField;
        }
        [Token(Token = "0x6004CF7")]
        [Address(RVA = "0x16FEA30", Offset = "0x16FD430", VA = "0x1816FEA30")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06004CF7 nativeRVA=0x16FEA30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.OcclusionRolloffScale__BackingField = value;
        }
    }

    [Token(Token = "0x17000BFB")]
    public bool IsActive
    {
        [Token(Token = "0x6004CF8")]
        [Address(RVA = "0x1B88730", Offset = "0x1B87130", VA = "0x181B88730")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06004CF8 nativeRVA=0x1B88730.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsActive__BackingField;
        }
        [Token(Token = "0x6004CF9")]
        [Address(RVA = "0x1B88740", Offset = "0x1B87140", VA = "0x181B88740")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06004CF9 nativeRVA=0x1B88740.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsActive__BackingField = value;
        }
    }

    [Token(Token = "0x17000BFC")]
    public float FadeFactor
    {
        [Token(Token = "0x6004CFA")]
        [Address(RVA = "0x1E33A90", Offset = "0x1E32490", VA = "0x181E33A90")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06004CFA nativeRVA=0x1E33A90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.FadeFactor__BackingField;
        }
        [Token(Token = "0x6004CFB")]
        [Address(RVA = "0x1E33AA0", Offset = "0x1E324A0", VA = "0x181E33AA0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06004CFB nativeRVA=0x1E33AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.FadeFactor__BackingField = value;
        }
    }

    [Token(Token = "0x17000BFD")]
    public bool IsCulled
    {
        [Token(Token = "0x6004CFC")]
        [Address(RVA = "0x1500D80", Offset = "0x14FF780", VA = "0x181500D80")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06004CFC nativeRVA=0x1500D80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsCulled__BackingField;
        }
        [Token(Token = "0x6004CFD")]
        [Address(RVA = "0x1434510", Offset = "0x1432F10", VA = "0x181434510")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06004CFD nativeRVA=0x1434510.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsCulled__BackingField = value;
        }
    }

    [Token(Token = "0x17000BFE")]
    public bool UserEnableEQ
    {
        [Token(Token = "0x6004CFE")]
        [Address(RVA = "0x1E33AB0", Offset = "0x1E324B0", VA = "0x181E33AB0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06004CFE nativeRVA=0x1E33AB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.UserEnableEQ__BackingField;
        }
        [Token(Token = "0x6004CFF")]
        [Address(RVA = "0x1E33AC0", Offset = "0x1E324C0", VA = "0x181E33AC0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06004CFF nativeRVA=0x1E33AC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.UserEnableEQ__BackingField = value;
        }
    }

    [Token(Token = "0x17000BFF")]
    public bool UserEnableManualComps
    {
        [Token(Token = "0x6004D00")]
        [Address(RVA = "0x1E33AD0", Offset = "0x1E324D0", VA = "0x181E33AD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06004D00 nativeRVA=0x1E33AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.UserEnableManualComps__BackingField;
        }
        [Token(Token = "0x6004D01")]
        [Address(RVA = "0x1E33AE0", Offset = "0x1E324E0", VA = "0x181E33AE0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06004D01 nativeRVA=0x1E33AE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.UserEnableManualComps__BackingField = value;
        }
    }

    [Token(Token = "0x17000C00")]
    public EAudioCullingMode CullingMode
    {
        [Token(Token = "0x6004D02")]
        [Address(RVA = "0x729C90", Offset = "0x728690", VA = "0x180729C90")]
        get
        {
            // Reimplemented token=0x06004D02 nativeRVA=0x729C90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._cullingMode;
        }
        [Token(Token = "0x6004D03")]
        [Address(RVA = "0x1E33AF0", Offset = "0x1E324F0", VA = "0x181E33AF0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D03 token=0x6004D03 RVA=0x1E33AF0"); }
    }

    [Token(Token = "0x17000C01")]
    public Vector3 Position
    {
        [Token(Token = "0x6004D04")]
        [Address(RVA = "0x1E33C80", Offset = "0x1E32680", VA = "0x181E33C80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D04 token=0x6004D04 RVA=0x1E33C80"); }
        [Token(Token = "0x6004D05")]
        [Address(RVA = "0x1E33D50", Offset = "0x1E32750", VA = "0x181E33D50")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D05 token=0x6004D05 RVA=0x1E33D50"); }
    }

    [Token(Token = "0x17000C02")]
    public Vector3 LocalPosition
    {
        [Token(Token = "0x6004D06")]
        [Address(RVA = "0x1E33E00", Offset = "0x1E32800", VA = "0x181E33E00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D06 token=0x6004D06 RVA=0x1E33E00"); }
        [Token(Token = "0x6004D07")]
        [Address(RVA = "0x1E33ED0", Offset = "0x1E328D0", VA = "0x181E33ED0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D07 token=0x6004D07 RVA=0x1E33ED0"); }
    }

    [Token(Token = "0x17000C03")]
    public float MaxDistance
    {
        [Token(Token = "0x6004D08")]
        [Address(RVA = "0x1B88790", Offset = "0x1B87190", VA = "0x181B88790")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06004D08 nativeRVA=0x1B88790.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaxDistance__BackingField;
        }
        [Token(Token = "0x6004D09")]
        [Address(RVA = "0x1B887A0", Offset = "0x1B871A0", VA = "0x181B887A0")]
        [CompilerGenerated]
        protected set
        {
            // Reimplemented token=0x06004D09 nativeRVA=0x1B887A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MaxDistance__BackingField = value;
        }
    }

    [Token(Token = "0x17000C04")]
    public bool UpdateVolume
    {
        [Token(Token = "0x6004D0A")]
        [Address(RVA = "0x1E33F80", Offset = "0x1E32980", VA = "0x181E33F80")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06004D0A nativeRVA=0x1E33F80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.UpdateVolume__BackingField;
        }
        [Token(Token = "0x6004D0B")]
        [Address(RVA = "0x1E33F90", Offset = "0x1E32990", VA = "0x181E33F90")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06004D0B nativeRVA=0x1E33F90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.UpdateVolume__BackingField = value;
        }
    }

    [Token(Token = "0x17000C05")]
    public bool NeedUpdate
    {
        [Token(Token = "0x6004D0C")]
        [Address(RVA = "0xA8CCC0", Offset = "0xA8B6C0", VA = "0x180A8CCC0")]
        get
        {
            // Reimplemented token=0x06004D0C nativeRVA=0xA8CCC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._needUpdate;
        }
    }

    [Token(Token = "0x17000C06")]
    public virtual bool EnableSpatialization
    {
        [Token(Token = "0x6004D11")]
        [Address(RVA = "0x1E34420", Offset = "0x1E32E20", VA = "0x181E34420", Slot = "17")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D11 token=0x6004D11 RVA=0x1E34420"); }
        [Token(Token = "0x6004D12")]
        [Address(RVA = "0x1E34450", Offset = "0x1E32E50", VA = "0x181E34450", Slot = "18")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D12 token=0x6004D12 RVA=0x1E34450"); }
    }

    [Token(Token = "0x17000C07")]
    public virtual float HrtfIntensity
    {
        [Token(Token = "0x6004D13")]
        [Address(RVA = "0x1E34480", Offset = "0x1E32E80", VA = "0x181E34480", Slot = "19")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D13 token=0x6004D13 RVA=0x1E34480"); }
        [Token(Token = "0x6004D14")]
        [Address(RVA = "0x1E344B0", Offset = "0x1E32EB0", VA = "0x181E344B0", Slot = "20")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D14 token=0x6004D14 RVA=0x1E344B0"); }
    }

    [Token(Token = "0x17000C08")]
    public virtual float DirectivityIntensity
    {
        [Token(Token = "0x6004D15")]
        [Address(RVA = "0x1E344E0", Offset = "0x1E32EE0", VA = "0x181E344E0", Slot = "21")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D15 token=0x6004D15 RVA=0x1E344E0"); }
        [Token(Token = "0x6004D16")]
        [Address(RVA = "0x1E34510", Offset = "0x1E32F10", VA = "0x181E34510", Slot = "22")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D16 token=0x6004D16 RVA=0x1E34510"); }
    }

    [Token(Token = "0x17000C09")]
    protected bool CanPlay
    {
        [Token(Token = "0x6004D17")]
        [Address(RVA = "0x1E34540", Offset = "0x1E32F40", VA = "0x181E34540")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D17 token=0x6004D17 RVA=0x1E34540"); }
    }

    [Token(Token = "0x17000C0A")]
    public float BaseVolume
    {
        [Token(Token = "0x6004D18")]
        [Address(RVA = "0x1E345C0", Offset = "0x1E32FC0", VA = "0x181E345C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06004D18 nativeRVA=0x1E345C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BaseVolume__BackingField;
        }
        [Token(Token = "0x6004D19")]
        [Address(RVA = "0x1E345D0", Offset = "0x1E32FD0", VA = "0x181E345D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06004D19 nativeRVA=0x1E345D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.BaseVolume__BackingField = value;
        }
    }

    [Token(Token = "0x17000C0B")]
    public virtual bool EnableReverb
    {
        [Token(Token = "0x6004D1A")]
        [Address(RVA = "0x1E345E0", Offset = "0x1E32FE0", VA = "0x181E345E0", Slot = "23")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D1A token=0x6004D1A RVA=0x1E345E0"); }
        [Token(Token = "0x6004D1B")]
        [Address(RVA = "0x1E34610", Offset = "0x1E33010", VA = "0x181E34610", Slot = "24")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D1B token=0x6004D1B RVA=0x1E34610"); }
    }

    [Token(Token = "0x17000C0C")]
    public bool EnableDirectSound
    {
        [Token(Token = "0x6004D1C")]
        [Address(RVA = "0x1E34640", Offset = "0x1E33040", VA = "0x181E34640", Slot = "12")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D1C token=0x6004D1C RVA=0x1E34640"); }
        [Token(Token = "0x6004D1D")]
        [Address(RVA = "0x1E34670", Offset = "0x1E33070", VA = "0x181E34670")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D1D token=0x6004D1D RVA=0x1E34670"); }
    }

    [Token(Token = "0x17000C0D")]
    public virtual float ReverbSendDB
    {
        [Token(Token = "0x6004D1E")]
        [Address(RVA = "0x1E346A0", Offset = "0x1E330A0", VA = "0x181E346A0", Slot = "25")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D1E token=0x6004D1E RVA=0x1E346A0"); }
        [Token(Token = "0x6004D1F")]
        [Address(RVA = "0x1E346D0", Offset = "0x1E330D0", VA = "0x181E346D0", Slot = "26")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D1F token=0x6004D1F RVA=0x1E346D0"); }
    }

    [Token(Token = "0x17000C0E")]
    public virtual float EarlyReflectionsSendDB
    {
        [Token(Token = "0x6004D20")]
        [Address(RVA = "0x1E34700", Offset = "0x1E33100", VA = "0x181E34700", Slot = "27")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D20 token=0x6004D20 RVA=0x1E34700"); }
        [Token(Token = "0x6004D21")]
        [Address(RVA = "0x1E34730", Offset = "0x1E33130", VA = "0x181E34730", Slot = "28")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D21 token=0x6004D21 RVA=0x1E34730"); }
    }

    [Token(Token = "0x17000C0F")]
    public virtual float ReverbReach
    {
        [Token(Token = "0x6004D22")]
        [Address(RVA = "0x1E34760", Offset = "0x1E33160", VA = "0x181E34760", Slot = "29")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D22 token=0x6004D22 RVA=0x1E34760"); }
        [Token(Token = "0x6004D23")]
        [Address(RVA = "0x1E34790", Offset = "0x1E33190", VA = "0x181E34790", Slot = "30")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D23 token=0x6004D23 RVA=0x1E34790"); }
    }

    [Token(Token = "0x17000C10")]
    public AudioMixerGroup MixerGroup
    {
        [Token(Token = "0x6004D24")]
        [Address(RVA = "0x1E347C0", Offset = "0x1E331C0", VA = "0x181E347C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D24 token=0x6004D24 RVA=0x1E347C0"); }
    }

    [Token(Token = "0x17000C11")]
    public int Priority
    {
        [Token(Token = "0x6004D25")]
        [Address(RVA = "0x1E347E0", Offset = "0x1E331E0", VA = "0x181E347E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D25 token=0x6004D25 RVA=0x1E347E0"); }
    }

    [Token(Token = "0x17000C12")]
    public abstract bool Loop
    {
        [Token(Token = "0x6004D44")]
        get;
        [Token(Token = "0x6004D43")]
        set;
    }

    [Token(Token = "0x140000DF")]
    public event Action<BetterSource, EPlayBackState> StateChanged
    {
        [Token(Token = "0x6004D0D")]
        [Address(RVA = "0x1E33FA0", Offset = "0x1E329A0", VA = "0x181E33FA0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D0D token=0x6004D0D RVA=0x1E33FA0"); }
        [Token(Token = "0x6004D0E")]
        [Address(RVA = "0x1E340C0", Offset = "0x1E32AC0", VA = "0x181E340C0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D0E token=0x6004D0E RVA=0x1E340C0"); }
    }

    [Token(Token = "0x140000E0")]
    public event Action<BetterSource> ReleaseRequested
    {
        [Token(Token = "0x6004D0F")]
        [Address(RVA = "0x1E341E0", Offset = "0x1E32BE0", VA = "0x181E341E0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D0F token=0x6004D0F RVA=0x1E341E0"); }
        [Token(Token = "0x6004D10")]
        [Address(RVA = "0x1E34300", Offset = "0x1E32D00", VA = "0x181E34300")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D10 token=0x6004D10 RVA=0x1E34300"); }
    }

    [Token(Token = "0x6004D26")]
    [Address(RVA = "0x1E34880", Offset = "0x1E33280", VA = "0x181E34880", Slot = "31")]
    public virtual void ApplyAcousticSettings(AudioGroupPreset.AcousticSettings settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D26 token=0x6004D26 RVA=0x1E34880");
    }

    [Token(Token = "0x6004D27")]
    [Address(RVA = "0x1E348B0", Offset = "0x1E332B0", VA = "0x181E348B0", Slot = "32")]
    public virtual void ApplySpatializerSettings(AudioGroupPreset.SpatializerSettings settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D27 token=0x6004D27 RVA=0x1E348B0");
    }

    [Token(Token = "0x6004D28")]
    public abstract AudioClip GetClip(int id);

    [Token(Token = "0x6004D29")]
    public abstract float GetVolume(int id);

    [Token(Token = "0x6004D2A")]
    public abstract void SetClip(int id, AudioClip clip);

    [Token(Token = "0x6004D2B")]
    [Address(RVA = "0x1E348E0", Offset = "0x1E332E0", VA = "0x181E348E0", Slot = "36")]
    public virtual void SetCustomCurve(AudioSourceCurveType type, AnimationCurve curve)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D2B token=0x6004D2B RVA=0x1E348E0");
    }

    [Token(Token = "0x6004D2C")]
    [Address(RVA = "0x1E349F0", Offset = "0x1E333F0", VA = "0x181E349F0", Slot = "37")]
    public virtual void UpdateParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D2C token=0x6004D2C RVA=0x1E349F0");
    }

    [Token(Token = "0x6004D2D")]
    [Address(RVA = "0x1E34A20", Offset = "0x1E33420", VA = "0x181E34A20", Slot = "38")]
    protected virtual void ResetFilters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D2D token=0x6004D2D RVA=0x1E34A20");
    }

    [Token(Token = "0x6004D2E")]
    [Address(RVA = "0x1E34D20", Offset = "0x1E33720", VA = "0x181E34D20")]
    public void EnabledEQ(bool targetState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D2E token=0x6004D2E RVA=0x1E34D20");
    }

    [Token(Token = "0x6004D2F")]
    [Address(RVA = "0x1E34D50", Offset = "0x1E33750", VA = "0x181E34D50")]
    public void EnabledManualUpdateComponents(bool targetState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D2F token=0x6004D2F RVA=0x1E34D50");
    }

    [Token(Token = "0x6004D30")]
    protected abstract void SetSourceActive(bool active);

    [Token(Token = "0x6004D31")]
    [Address(RVA = "0x1E34D80", Offset = "0x1E33780", VA = "0x181E34D80", Slot = "40")]
    public virtual void SetLowPassFilterParameters(float cutoffFreq = 1600f, float targetQ = 1f, bool applyImmediately = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D31 token=0x6004D31 RVA=0x1E34D80");
    }

    [Token(Token = "0x6004D32")]
    [Address(RVA = "0x1E34FB0", Offset = "0x1E339B0", VA = "0x181E34FB0", Slot = "41")]
    public virtual void SetHighPassFilterParameters(float cutoffFreq = 100f, float targetQ = 1f, bool applyImmediately = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D32 token=0x6004D32 RVA=0x1E34FB0");
    }

    [Token(Token = "0x6004D33")]
    [Address(RVA = "0x1E351E0", Offset = "0x1E33BE0", VA = "0x181E351E0", Slot = "42")]
    public virtual void EnableStereo(bool stereo = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D33 token=0x6004D33 RVA=0x1E351E0");
    }

    [Token(Token = "0x6004D34")]
    public abstract void SetSpatialBlend(float spatialBlend = 1f);

    [Token(Token = "0x6004D35")]
    public abstract void SetDopplerLevel(float dopplerLevel = 0f);

    [Token(Token = "0x6004D36")]
    public abstract void Mute(bool muted);

    [Token(Token = "0x6004D37")]
    [Address(RVA = "0x756840", Offset = "0x755240", VA = "0x180756840")]
    public void IncludeInOcclusionProcess(bool included)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D37 token=0x6004D37 RVA=0x756840");
    }

    [Token(Token = "0x6004D38")]
    [Address(RVA = "0x1E35260", Offset = "0x1E33C60", VA = "0x181E35260", Slot = "46")]
    public virtual void SetOcclusionVolumeFactor(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D38 token=0x6004D38 RVA=0x1E35260");
    }

    [Token(Token = "0x6004D39")]
    [Address(RVA = "0x1E35290", Offset = "0x1E33C90", VA = "0x181E35290")]
    public void SetOcclusionRolloffScale(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D39 token=0x6004D39 RVA=0x1E35290");
    }

    [Token(Token = "0x6004D3A")]
    [Address(RVA = "0x1E352E0", Offset = "0x1E33CE0", VA = "0x181E352E0")]
    public void ResetOcclusion()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D3A token=0x6004D3A RVA=0x1E352E0");
    }

    [Token(Token = "0x6004D3B")]
    [Address(RVA = "0x1E35330", Offset = "0x1E33D30", VA = "0x181E35330", Slot = "47")]
    public virtual void Release()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D3B token=0x6004D3B RVA=0x1E35330");
    }

    [Token(Token = "0x6004D3C")]
    [Address(RVA = "0x1E353B0", Offset = "0x1E33DB0", VA = "0x181E353B0")]
    public void Release(float stopFadeSeconds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D3C token=0x6004D3C RVA=0x1E353B0");
    }

    [Token(Token = "0x6004D3D")]
    [Address(RVA = "0x1E35480", Offset = "0x1E33E80", VA = "0x181E35480")]
    public float GetReleaseFadeSeconds(float defaultFadeSeconds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D3D token=0x6004D3D RVA=0x1E35480");
    }

    [Token(Token = "0x6004D3E")]
    [Address(RVA = "0x1E354E0", Offset = "0x1E33EE0", VA = "0x181E354E0")]
    public void ResetSpatializerAndDisableAcoustics()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D3E token=0x6004D3E RVA=0x1E354E0");
    }

    [Token(Token = "0x6004D3F")]
    [Address(RVA = "0x1E35550", Offset = "0x1E33F50", VA = "0x181E35550")]
    public void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D3F token=0x6004D3F RVA=0x1E35550");
    }

    [Token(Token = "0x6004D40")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "48")]
    protected virtual void OnAwake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D40 token=0x6004D40 RVA=0x6C2000");
    }

    [Token(Token = "0x6004D41")]
    [Address(RVA = "0x1E35600", Offset = "0x1E34000", VA = "0x181E35600")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D41 token=0x6004D41 RVA=0x1E35600");
    }

    [Token(Token = "0x6004D42")]
    public abstract void SetScheduledEndTime(double time);

    [Token(Token = "0x6004D45")]
    public abstract void SetPitch(float p);

    [Token(Token = "0x6004D46")]
    public abstract void SetPitch(int clipIndex, float p);

    [Token(Token = "0x6004D47")]
    public abstract void SetPanStereo(float pan = 0f);

    [Token(Token = "0x6004D48")]
    public abstract void SetTime(float time);

    [Token(Token = "0x6004D49")]
    public abstract void SetSpread(float spread);

    [Token(Token = "0x6004D4A")]
    [Address(RVA = "0x1E356C0", Offset = "0x1E340C0", VA = "0x181E356C0")]
    public void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D4A token=0x6004D4A RVA=0x1E356C0");
    }

    [Token(Token = "0x6004D4B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "57")]
    protected virtual void OnInit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D4B token=0x6004D4B RVA=0x6C2000");
    }

    [Token(Token = "0x6004D4C")]
    [Address(RVA = "0x1E35FE0", Offset = "0x1E349E0", VA = "0x181E35FE0")]
    public void ApplySpatialRequest(in FilterBandRequest request, bool applyImmediately = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D4C token=0x6004D4C RVA=0x1E35FE0");
    }

    [Token(Token = "0x6004D4D")]
    [Address(RVA = "0x1E362B0", Offset = "0x1E34CB0", VA = "0x181E362B0")]
    public void ClearSpatialRequest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D4D token=0x6004D4D RVA=0x1E362B0");
    }

    [Token(Token = "0x6004D4E")]
    [Address(RVA = "0x1E364A0", Offset = "0x1E34EA0", VA = "0x181E364A0")]
    public void ApplyOcclusionRequest(in FilterBandRequest request, bool applyImmediately = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D4E token=0x6004D4E RVA=0x1E364A0");
    }

    [Token(Token = "0x6004D4F")]
    [Address(RVA = "0x1E36780", Offset = "0x1E35180", VA = "0x181E36780")]
    public void ClearOcclusionRequest(bool applyImmediately = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D4F token=0x6004D4F RVA=0x1E36780");
    }

    [Token(Token = "0x6004D50")]
    [Address(RVA = "0x1E36A90", Offset = "0x1E35490", VA = "0x181E36A90", Slot = "58")]
    public virtual void SetActive(bool active, bool forceApplyToAllComponents = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D50 token=0x6004D50 RVA=0x1E36A90");
    }

    [Token(Token = "0x6004D51")]
    [Address(RVA = "0x1E36AD0", Offset = "0x1E354D0", VA = "0x181E36AD0", Slot = "59")]
    internal virtual void CompleteActivation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D51 token=0x6004D51 RVA=0x1E36AD0");
    }

    [Token(Token = "0x6004D52")]
    [Address(RVA = "0x1E36D00", Offset = "0x1E35700", VA = "0x181E36D00", Slot = "60")]
    internal virtual void CompleteDeactivation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D52 token=0x6004D52 RVA=0x1E36D00");
    }

    [Token(Token = "0x6004D53")]
    [Address(RVA = "0x1E36E70", Offset = "0x1E35870", VA = "0x181E36E70", Slot = "61")]
    public virtual void SetCulledState(bool isCulled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D53 token=0x6004D53 RVA=0x1E36E70");
    }

    [Token(Token = "0x6004D54")]
    [Address(RVA = "0x1E37020", Offset = "0x1E35A20", VA = "0x181E37020", Slot = "16")]
    public void OnAudioEngineReset(double dspOffset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D54 token=0x6004D54 RVA=0x1E37020");
    }

    [Token(Token = "0x6004D55")]
    [Address(RVA = "0x1E37080", Offset = "0x1E35A80", VA = "0x181E37080")]
    public void ShiftDspTimestamps(double dspOffset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D55 token=0x6004D55 RVA=0x1E37080");
    }

    [Token(Token = "0x6004D56")]
    [Address(RVA = "0x1E37100", Offset = "0x1E35B00", VA = "0x181E37100")]
    protected void SyncSource(AudioSource source, double startTime, int pitchIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D56 token=0x6004D56 RVA=0x1E37100");
    }

    [Token(Token = "0x6004D57")]
    [Address(RVA = "0x1E37470", Offset = "0x1E35E70", VA = "0x181E37470")]
    public void EnabledUpdate(bool targetState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D57 token=0x6004D57 RVA=0x1E37470");
    }

    [Token(Token = "0x6004D58")]
    [Address(RVA = "0x1E37590", Offset = "0x1E35F90", VA = "0x181E37590")]
    private void RegisterInUpdateSystem(EAudioCullingMode mode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D58 token=0x6004D58 RVA=0x1E37590");
    }

    [Token(Token = "0x6004D59")]
    [Address(RVA = "0x1E37620", Offset = "0x1E36020", VA = "0x181E37620")]
    public void ResetCulling()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D59 token=0x6004D59 RVA=0x1E37620");
    }

    [Token(Token = "0x6004D5A")]
    [Address(RVA = "0x1E376F0", Offset = "0x1E360F0", VA = "0x181E376F0")]
    public void Play(AudioClip clip1, AudioClip clip2, float balance, float volume = 1f, bool forceStereo = false, bool oneShot = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D5A token=0x6004D5A RVA=0x1E376F0");
    }

    [Token(Token = "0x6004D5B")]
    [Address(RVA = "0x1E37A10", Offset = "0x1E36410", VA = "0x181E37A10", Slot = "62")]
    public virtual void PlayScheduled(double time, AudioClip clip1, AudioClip clip2, float balance, bool spatialize = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D5B token=0x6004D5B RVA=0x1E37A10");
    }

    [Token(Token = "0x6004D5C")]
    [Address(RVA = "0x1E37BE0", Offset = "0x1E365E0", VA = "0x181E37BE0")]
    public void ResetScheduledFadeAndEnd()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D5C token=0x6004D5C RVA=0x1E37BE0");
    }

    [Token(Token = "0x6004D5D")]
    [Address(RVA = "0x1E37C20", Offset = "0x1E36620", VA = "0x181E37C20", Slot = "63")]
    protected virtual double CalculatePlaybackDuration(AudioClip clip1, float pitch1, AudioClip clip2, float pitch2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D5D token=0x6004D5D RVA=0x1E37C20");
    }

    [Token(Token = "0x6004D5E")]
    public abstract void Balance(float p);

    [Token(Token = "0x6004D5F")]
    public abstract void SetRolloff(float distance);

    [Token(Token = "0x6004D60")]
    public abstract void SetMixerGroup(AudioMixerGroup mixerGroup);

    [Token(Token = "0x6004D61")]
    protected abstract void PreparePlayback(AudioClip clip1, AudioClip clip2, float balance, float volume);

    [Token(Token = "0x6004D62")]
    protected abstract void PrepareClips(AudioClip clip1, AudioClip clip2);

    [Token(Token = "0x6004D63")]
    protected abstract void PrepareScheduledPlayback(AudioClip clip1, AudioClip clip2, float balance);

    [Token(Token = "0x6004D64")]
    protected abstract void StartPlayback(AudioClip clip1, AudioClip clip2, float balance, float volume);

    [Token(Token = "0x6004D65")]
    protected abstract void StartScheduledPlayback(double time, AudioClip clip1, AudioClip clip2);

    [Token(Token = "0x6004D66")]
    protected abstract void StopPlayback();

    [Token(Token = "0x6004D67")]
    protected abstract void SyncPlayback();

    [Token(Token = "0x6004D68")]
    [Address(RVA = "0x1E37E30", Offset = "0x1E36830", VA = "0x181E37E30", Slot = "74")]
    protected virtual void ApplyEQ(bool state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D68 token=0x6004D68 RVA=0x1E37E30");
    }

    [Token(Token = "0x6004D69")]
    [Address(RVA = "0x1E37F60", Offset = "0x1E36960", VA = "0x181E37F60", Slot = "75")]
    protected virtual void ApplyUpdatableComps(bool state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D69 token=0x6004D69 RVA=0x1E37F60");
    }

    [Token(Token = "0x6004D6A")]
    [Address(RVA = "0x1E38170", Offset = "0x1E36B70", VA = "0x181E38170", Slot = "76")]
    public virtual void Clear(float spatial = 1f, float pitch = 1f, float panStereo = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D6A token=0x6004D6A RVA=0x1E38170");
    }

    [Token(Token = "0x6004D6B")]
    [Address(RVA = "0x1E383A0", Offset = "0x1E36DA0", VA = "0x181E383A0")]
    public void ResetVolume()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D6B token=0x6004D6B RVA=0x1E383A0");
    }

    [Token(Token = "0x6004D6C")]
    protected abstract void ClearClips();

    [Token(Token = "0x6004D6D")]
    [Address(RVA = "0x1E383F0", Offset = "0x1E36DF0", VA = "0x181E383F0")]
    public bool VolumeFadeOut(
        float time,
        [Optional] Action onDone,
        [Optional] [MetadataOffset(Offset = "0x106237")] EAudioFadeType fadeType
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D6D token=0x6004D6D RVA=0x1E383F0");
    }

    [Token(Token = "0x6004D6E")]
    [Address(RVA = "0x1E38560", Offset = "0x1E36F60", VA = "0x181E38560")]
    public bool VolumeFadeIn(float time, [Optional] Action onDone, [Optional] [MetadataOffset(Offset = "0x106238")] EAudioFadeType fadeType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D6E token=0x6004D6E RVA=0x1E38560");
    }

    [Token(Token = "0x6004D6F")]
    public abstract void UpdateSourceVolume(float speed = 1f);

    [Token(Token = "0x6004D70")]
    protected abstract float CalculateFinalVolume(int id);

    [Token(Token = "0x6004D71")]
    [Address(RVA = "0x1E38740", Offset = "0x1E37140", VA = "0x181E38740", Slot = "80")]
    public virtual void EnabledHighPassFilter(bool enabledFilter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D71 token=0x6004D71 RVA=0x1E38740");
    }

    [Token(Token = "0x6004D72")]
    [Address(RVA = "0x1E38870", Offset = "0x1E37270", VA = "0x181E38870", Slot = "81")]
    public virtual void EnabledLowPassFilter(bool enabledFilter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D72 token=0x6004D72 RVA=0x1E38870");
    }

    [Token(Token = "0x6004D73")]
    [Address(RVA = "0x1E389A0", Offset = "0x1E373A0", VA = "0x181E389A0", Slot = "82")]
    public virtual void SetBaseVolume(float volume)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D73 token=0x6004D73 RVA=0x1E389A0");
    }

    [Token(Token = "0x6004D74")]
    [Address(RVA = "0x1E389D0", Offset = "0x1E373D0", VA = "0x181E389D0", Slot = "83")]
    public virtual void SetPriority(int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D74 token=0x6004D74 RVA=0x1E389D0");
    }

    [Token(Token = "0x6004D75")]
    [Address(RVA = "0x723020", Offset = "0x721A20", VA = "0x180723020")]
    public void SetPreset(AudioGroupPreset preset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D75 token=0x6004D75 RVA=0x723020");
    }

    [Token(Token = "0x6004D76")]
    [Address(RVA = "0x1E389F0", Offset = "0x1E373F0", VA = "0x181E389F0", Slot = "84")]
    public virtual void UpdateSpatialParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D76 token=0x6004D76 RVA=0x1E389F0");
    }

    [Token(Token = "0x6004D77")]
    [Address(RVA = "0x1E38A30", Offset = "0x1E37430", VA = "0x181E38A30")]
    public void SetParent(Transform parent, bool worldPositionStay = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D77 token=0x6004D77 RVA=0x1E38A30");
    }

    [Token(Token = "0x6004D78")]
    [Address(RVA = "0x1E38AC0", Offset = "0x1E374C0", VA = "0x181E38AC0")]
    public void StartTrackingPosition(Transform tracker, [Optional] Vector3 positionOffset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D78 token=0x6004D78 RVA=0x1E38AC0");
    }

    [Token(Token = "0x6004D79")]
    [Address(RVA = "0x1E38BC0", Offset = "0x1E375C0", VA = "0x181E38BC0")]
    public void StopTrackingPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D79 token=0x6004D79 RVA=0x1E38BC0");
    }

    [Token(Token = "0x6004D7A")]
    [Address(RVA = "0x1E38C10", Offset = "0x1E37610", VA = "0x181E38C10")]
    public void Stop(float fadeSec = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D7A token=0x6004D7A RVA=0x1E38C10");
    }

    [Token(Token = "0x6004D7B")]
    [Address(RVA = "0x1E38D60", Offset = "0x1E37760", VA = "0x181E38D60", Slot = "85")]
    protected virtual void OnStop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D7B token=0x6004D7B RVA=0x1E38D60");
    }

    [Token(Token = "0x6004D7C")]
    [Address(RVA = "0x1E38E20", Offset = "0x1E37820", VA = "0x181E38E20", Slot = "86")]
    protected virtual void RefreshSpatialization(bool enabledSpat)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D7C token=0x6004D7C RVA=0x1E38E20");
    }

    [Token(Token = "0x6004D7D")]
    [Address(RVA = "0x1E38E40", Offset = "0x1E37840", VA = "0x181E38E40")]
    [Conditional("UNITY_EDITOR")]
    protected void CheckIfClipLoaded(AudioClip clip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D7D token=0x6004D7D RVA=0x1E38E40");
    }

    [Token(Token = "0x6004D7E")]
    [Address(RVA = "0x1E39070", Offset = "0x1E37A70", VA = "0x181E39070", Slot = "87")]
    public virtual float GetPitch(int clipIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D7E token=0x6004D7E RVA=0x1E39070");
    }

    [Token(Token = "0x6004D7F")]
    [Address(RVA = "0x1E390A0", Offset = "0x1E37AA0", VA = "0x181E390A0", Slot = "88")]
    public virtual void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D7F token=0x6004D7F RVA=0x1E390A0");
    }

    [Token(Token = "0x6004D80")]
    [Address(RVA = "0x1E39380", Offset = "0x1E37D80", VA = "0x181E39380")]
    public void ScheduleFadeAndEnd(double fadeStartDspTime, float fadeDurationSec)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D80 token=0x6004D80 RVA=0x1E39380");
    }

    [Token(Token = "0x6004D81")]
    protected abstract void TrySetDefaultScheduledEndTime(double startTime, AudioClip clip1, AudioClip clip2, float pitch1, float pitch2);

    [Token(Token = "0x6004D82")]
    [Address(RVA = "0x1E39550", Offset = "0x1E37F50", VA = "0x181E39550")]
    protected double CalculateConcreteSourceEndPlaybackTime(double startTime, AudioClip clip, float pitch)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D82 token=0x6004D82 RVA=0x1E39550");
    }

    [Token(Token = "0x6004D83")]
    [Address(RVA = "0x1E39680", Offset = "0x1E38080", VA = "0x181E39680")]
    protected void RecalculatePlaybackTimesFromPitch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D83 token=0x6004D83 RVA=0x1E39680");
    }

    [Token(Token = "0x6004D84")]
    [Address(RVA = "0x1E39900", Offset = "0x1E38300", VA = "0x181E39900")]
    private void TryStartScheduledFade()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D84 token=0x6004D84 RVA=0x1E39900");
    }

    [Token(Token = "0x6004D85")]
    [Address(RVA = "0x1E39A50", Offset = "0x1E38450", VA = "0x181E39A50")]
    private void UpdateTrackedPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D85 token=0x6004D85 RVA=0x1E39A50");
    }

    [Token(Token = "0x6004D86")]
    [Address(RVA = "0x1E39B00", Offset = "0x1E38500", VA = "0x181E39B00")]
    private void CheckPlaybackState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D86 token=0x6004D86 RVA=0x1E39B00");
    }

    [Token(Token = "0x6004D87")]
    [Address(RVA = "0x1E39D40", Offset = "0x1E38740", VA = "0x181E39D40", Slot = "90")]
    protected virtual bool CheckBinauralAllowed(bool immediate = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D87 token=0x6004D87 RVA=0x1E39D40");
    }

    [Token(Token = "0x6004D88")]
    [Address(RVA = "0x1E39FC0", Offset = "0x1E389C0", VA = "0x181E39FC0")]
    private bool IsTransformValidForAudio(bool checkScale = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D88 token=0x6004D88 RVA=0x1E39FC0");
    }

    [Token(Token = "0x6004D89")]
    [Address(RVA = "0x1E3A210", Offset = "0x1E38C10", VA = "0x181E3A210")]
    private void LogInvalidTransform(string reason)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D89 token=0x6004D89 RVA=0x1E3A210");
    }

    [Token(Token = "0x6004D8A")]
    [Address(RVA = "0x1E3A620", Offset = "0x1E39020", VA = "0x181E3A620")]
    public void ManualFadeUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D8A token=0x6004D8A RVA=0x1E3A620");
    }

    [Token(Token = "0x6004D8B")]
    [Address(RVA = "0x1E3A700", Offset = "0x1E39100", VA = "0x181E3A700")]
    private void StopFade()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D8B token=0x6004D8B RVA=0x1E3A700");
    }

    [Token(Token = "0x6004D8C")]
    [Address(RVA = "0x1E3A860", Offset = "0x1E39260", VA = "0x181E3A860")]
    public void CancelFade(bool reset = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D8C token=0x6004D8C RVA=0x1E3A860");
    }

    [Token(Token = "0x6004D8D")]
    [Address(RVA = "0x1E3A9A0", Offset = "0x1E393A0", VA = "0x181E3A9A0", Slot = "91")]
    protected virtual double GetActualStartTime()
    {
        // Reimplemented token=0x06004D8D nativeRVA=0x1E3A9A0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._playStartTime;
    }

    [Token(Token = "0x6004D8E")]
    [Address(RVA = "0x1E3A9B0", Offset = "0x1E393B0", VA = "0x181E3A9B0")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D8E token=0x6004D8E RVA=0x1E3A9B0");
    }

    [Token(Token = "0x6004D8F")]
    [Address(RVA = "0x1E3AA40", Offset = "0x1E39440", VA = "0x181E3AA40")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D8F token=0x6004D8F RVA=0x1E3AA40");
    }

    [Token(Token = "0x6004D90")]
    [Address(RVA = "0x1E3AAB0", Offset = "0x1E394B0", VA = "0x181E3AAB0")]
    protected BetterSource()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D90 token=0x6004D90 RVA=0x1E3AAB0");
    }
}
