// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Audio.AmbientSubsystem.AmbientSplineEmitter;
using Audio.AmbientSubsystem.Data;
using Audio.AmbientSubsystem.GameEvents;
using CommonAssets.Scripts.GlobalEventsSystem;
using EFT;
using EFT.GlobalEvents.AudioEvents;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AmbientSubsystem;

[Token(Token = "0x2001235")]
public class AmbientAudioSystem : MonoBehaviourSingleton<AmbientAudioSystem>, IDisposable
{
    [Token(Token = "0x4006F31")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private SeasonAmbientSoundDataSO _ambientData;

    [Token(Token = "0x4006F32")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private MixerEffectsDataSO EffectsData;

    [Token(Token = "0x4006F33")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private int _frameCountUpdateInterval;

    [Token(Token = "0x4006F34")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    private bool _useSimpleUnderRoofCheck;

    [Token(Token = "0x4006F35")]
    [FieldOffset(Offset = "0x38")]
    private AudioGameEventsController _eventsController;

    [Token(Token = "0x4006F36")]
    [FieldOffset(Offset = "0x40")]
    private ISoundBlender[] _soundBlenders;

    [Token(Token = "0x4006F37")]
    [FieldOffset(Offset = "0x48")]
    private AmbientSoundPlayerGroup[] _soundPlayerGroups;

    [Token(Token = "0x4006F38")]
    [FieldOffset(Offset = "0x50")]
    private AmbientSplineEmitterController[] _splineEmitterControllers;

    [Token(Token = "0x4006F39")]
    [FieldOffset(Offset = "0x58")]
    private ISeasonDependent[] _seasonDependentComponents;

    [Token(Token = "0x4006F3A")]
    [FieldOffset(Offset = "0x60")]
    private IPrecipitationDependent[] _precipitationDependentComponents;

    [Token(Token = "0x4006F3B")]
    [FieldOffset(Offset = "0x68")]
    private IWindDependent[] _windDependentComponents;

    [Token(Token = "0x4006F3C")]
    [FieldOffset(Offset = "0x70")]
    private RoomToneController _roomToneController;

    [Token(Token = "0x4006F3D")]
    [FieldOffset(Offset = "0x78")]
    private int _currentFrame;

    [Token(Token = "0x4006F3E")]
    [FieldOffset(Offset = "0x7C")]
    private bool _disposed;

    [Token(Token = "0x4006F3F")]
    [FieldOffset(Offset = "0x80")]
    private AmbientSoundPlayerCulling _ambientPlayerCulling;

    [Token(Token = "0x4006F40")]
    [FieldOffset(Offset = "0x88")]
    private AudioMixerParamsController _mixerParamsController;

    [Token(Token = "0x4006F41")]
    [FieldOffset(Offset = "0x90")]
    private readonly List<BaseAmbientSoundPlayer> _activeTickablePlayers;

    [Token(Token = "0x4006F42")]
    [FieldOffset(Offset = "0x98")]
    private Action _unsubOnDestroy;

    [Token(Token = "0x4006F43")]
    [FieldOffset(Offset = "0xA0")]
    [CompilerGenerated]
    private ESeasonStatus CurrentSeasonStatus__BackingField;

    [Token(Token = "0x4006F44")]
    [FieldOffset(Offset = "0xA8")]
    [CompilerGenerated]
    private SeasonAmbientSoundDataSO AmbientSoundData__BackingField;

    [Token(Token = "0x4006F45")]
    [FieldOffset(Offset = "0xB0")]
    [CompilerGenerated]
    private bool Initialized__BackingField;

    [Token(Token = "0x17001216")]
    public ESeasonStatus CurrentSeasonStatus
    {
        [Token(Token = "0x6007721")]
        [Address(RVA = "0xD2D350", Offset = "0xD2BD50", VA = "0x180D2D350")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06007721 nativeRVA=0xD2D350.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurrentSeasonStatus__BackingField;
        }
        [Token(Token = "0x6007722")]
        [Address(RVA = "0x7A1C00", Offset = "0x7A0600", VA = "0x1807A1C00")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06007722 nativeRVA=0x7A1C00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CurrentSeasonStatus__BackingField = value;
        }
    }

    [Token(Token = "0x17001217")]
    public SeasonAmbientSoundDataSO AmbientSoundData
    {
        [Token(Token = "0x6007723")]
        [Address(RVA = "0x702D20", Offset = "0x701720", VA = "0x180702D20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06007723 nativeRVA=0x702D20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AmbientSoundData__BackingField;
        }
        [Token(Token = "0x6007724")]
        [Address(RVA = "0x722B60", Offset = "0x721560", VA = "0x180722B60")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007724 token=0x6007724 RVA=0x722B60"); }
    }

    [Token(Token = "0x17001218")]
    public bool UseSimpleUnderRoofCheck
    {
        [Token(Token = "0x6007725")]
        [Address(RVA = "0xA1E640", Offset = "0xA1D040", VA = "0x180A1E640")]
        get
        {
            // Reimplemented token=0x06007725 nativeRVA=0xA1E640.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._useSimpleUnderRoofCheck;
        }
    }

    [Token(Token = "0x17001219")]
    public bool Initialized
    {
        [Token(Token = "0x6007726")]
        [Address(RVA = "0xBD0070", Offset = "0xBCEA70", VA = "0x180BD0070")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06007726 nativeRVA=0xBD0070.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Initialized__BackingField;
        }
        [Token(Token = "0x6007727")]
        [Address(RVA = "0xBD0080", Offset = "0xBCEA80", VA = "0x180BD0080")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06007727 nativeRVA=0xBD0080.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Initialized__BackingField = value;
        }
    }

    [Token(Token = "0x6007728")]
    [Address(RVA = "0x2235000", Offset = "0x2233A00", VA = "0x182235000", Slot = "4")]
    public override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007728 token=0x6007728 RVA=0x2235000");
    }

    [Token(Token = "0x6007729")]
    [Address(RVA = "0x22350B0", Offset = "0x2233AB0", VA = "0x1822350B0")]
    private void PreInit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007729 token=0x6007729 RVA=0x22350B0");
    }

    [Token(Token = "0x600772A")]
    [Address(RVA = "0x22355D0", Offset = "0x2233FD0", VA = "0x1822355D0")]
    public void Initialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600772A token=0x600772A RVA=0x22355D0");
    }

    [Token(Token = "0x600772B")]
    [Address(RVA = "0x22355E0", Offset = "0x2233FE0", VA = "0x1822355E0")]
    private void CheckSoundData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600772B token=0x600772B RVA=0x22355E0");
    }

    [Token(Token = "0x600772C")]
    [Address(RVA = "0x2235720", Offset = "0x2234120", VA = "0x182235720")]
    private void SetListenerInAudioCulling()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600772C token=0x600772C RVA=0x2235720");
    }

    [Token(Token = "0x600772D")]
    [Address(RVA = "0x2235900", Offset = "0x2234300", VA = "0x182235900")]
    private void Subscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600772D token=0x600772D RVA=0x2235900");
    }

    [Token(Token = "0x600772E")]
    [Address(RVA = "0x2235CF0", Offset = "0x22346F0", VA = "0x182235CF0")]
    private void AudioEngineResetHandler(AudioEngineResetEvent audioEngineResetEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600772E token=0x600772E RVA=0x2235CF0");
    }

    [Token(Token = "0x600772F")]
    private static void NotifyAudioEngineReset<T>(IReadOnlyList<T> components, double dspOffset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600772F token=0x600772F RVA=unavailable");
    }

    [Token(Token = "0x6007730")]
    [Address(RVA = "0x2235D80", Offset = "0x2234780", VA = "0x182235D80")]
    private void RainIntensityChangedHandler(RainIntensityChangedEvent rainIntensityChangedEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007730 token=0x6007730 RVA=0x2235D80");
    }

    [Token(Token = "0x6007731")]
    [Address(RVA = "0x2235EC0", Offset = "0x22348C0", VA = "0x182235EC0")]
    private void WindSpeedChangedHandler(AudioWindSpeedChangedEvent windSpeedChangedEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007731 token=0x6007731 RVA=0x2235EC0");
    }

    [Token(Token = "0x6007732")]
    [Address(RVA = "0x2236000", Offset = "0x2234A00", VA = "0x182236000")]
    private void InitSplineEmitterControllers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007732 token=0x6007732 RVA=0x2236000");
    }

    [Token(Token = "0x6007733")]
    [Address(RVA = "0x2236210", Offset = "0x2234C10", VA = "0x182236210")]
    private void HandleSeasonController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007733 token=0x6007733 RVA=0x2236210");
    }

    [Token(Token = "0x6007734")]
    [Address(RVA = "0x22363B0", Offset = "0x2234DB0", VA = "0x1822363B0")]
    private void OnSeasonControllerInitialized(ISeasonsController seasonsController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007734 token=0x6007734 RVA=0x22363B0");
    }

    [Token(Token = "0x6007735")]
    [Address(RVA = "0x22364B0", Offset = "0x2234EB0", VA = "0x1822364B0")]
    private void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007735 token=0x6007735 RVA=0x22364B0");
    }

    [Token(Token = "0x6007736")]
    [Address(RVA = "0x2236B90", Offset = "0x2235590", VA = "0x182236B90")]
    public void RegisterPlayerInCulling(BaseAmbientSoundPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007736 token=0x6007736 RVA=0x2236B90");
    }

    [Token(Token = "0x6007737")]
    [Address(RVA = "0x2236BF0", Offset = "0x22355F0", VA = "0x182236BF0")]
    public void RemovePlayerFromCulling(BaseAmbientSoundPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007737 token=0x6007737 RVA=0x2236BF0");
    }

    [Token(Token = "0x6007738")]
    [Address(RVA = "0x2236C50", Offset = "0x2235650", VA = "0x182236C50")]
    public void RegisterPlayerForTick(BaseAmbientSoundPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007738 token=0x6007738 RVA=0x2236C50");
    }

    [Token(Token = "0x6007739")]
    [Address(RVA = "0x2236D60", Offset = "0x2235760", VA = "0x182236D60")]
    public void RemovePlayerFromTick(BaseAmbientSoundPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007739 token=0x6007739 RVA=0x2236D60");
    }

    [Token(Token = "0x600773A")]
    [Address(RVA = "0x2236DC0", Offset = "0x22357C0", VA = "0x182236DC0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600773A token=0x600773A RVA=0x2236DC0");
    }

    [Token(Token = "0x600773B")]
    [Address(RVA = "0x22370A0", Offset = "0x2235AA0", VA = "0x1822370A0")]
    private void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600773B token=0x600773B RVA=0x22370A0");
    }

    [Token(Token = "0x600773C")]
    [Address(RVA = "0x2237120", Offset = "0x2235B20", VA = "0x182237120")]
    private bool CanUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600773C token=0x600773C RVA=0x2237120");
    }

    [Token(Token = "0x600773D")]
    [Address(RVA = "0x2237140", Offset = "0x2235B40", VA = "0x182237140")]
    private void InitEventsController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600773D token=0x600773D RVA=0x2237140");
    }

    [Token(Token = "0x600773E")]
    [Address(RVA = "0x2237200", Offset = "0x2235C00", VA = "0x182237200")]
    private EEventType ResolveAudioEventType(GlobalConfiguration globalConfig)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600773E token=0x600773E RVA=0x2237200");
    }

    [Token(Token = "0x600773F")]
    [Address(RVA = "0x2237480", Offset = "0x2235E80", VA = "0x182237480", Slot = "5")]
    public override void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600773F token=0x600773F RVA=0x2237480");
    }

    [Token(Token = "0x6007740")]
    [Address(RVA = "0x2237530", Offset = "0x2235F30", VA = "0x182237530", Slot = "6")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007740 token=0x6007740 RVA=0x2237530");
    }

    [Token(Token = "0x6007741")]
    [Address(RVA = "0x2237B70", Offset = "0x2236570", VA = "0x182237B70")]
    public void Restart()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007741 token=0x6007741 RVA=0x2237B70");
    }

    [Token(Token = "0x6007742")]
    [Address(RVA = "0x2237BA0", Offset = "0x22365A0", VA = "0x182237BA0")]
    public AmbientAudioSystem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007742 token=0x6007742 RVA=0x2237BA0");
    }
}
