// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using Audio.AmbientSubsystem.Data;
using Audio.AuxiliaryAudioUtils;
using Audio.Data;
using CommonAssets.Scripts.Audio;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Audio;

namespace Audio.AmbientSubsystem;

[Serializable]
[Token(Token = "0x200126E")]
public class AmbientSoundBlender : MonoBehaviour, IDisposable
{
    [Token(Token = "0x400701E")]
    private const float MIN_MIXER_VOLUME_DB = -80f;

    [Token(Token = "0x400701F")]
    private const float MAX_MIXER_PARAM_VALUE = 1f;

    [Token(Token = "0x4007020")]
    private const float MAX_LOWPASS_FREQ = 22000f;

    [Token(Token = "0x4007021")]
    private const float MIN_MIXER_PARAM_VALUE = 0f;

    [Token(Token = "0x4007022")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [Header("Default Transitions")]
    [Tooltip("Fade type for indoor context (entering indoor, being inside, muffling outdoor)")]
    [SerializeField]
    private EAudioFadeType fadeInType;

    [Token(Token = "0x4007023")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
    [Tooltip("Fade type for outdoor context (going outdoor, being outside, opening outdoor)")]
    [SerializeField]
    private EAudioFadeType fadeOutType;

    [Token(Token = "0x4007024")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [SerializeField]
    private float _fadeInDuration;

    [Token(Token = "0x4007025")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
    [SerializeField]
    private float _fadeOutDuration;

    [Token(Token = "0x4007026")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [SerializeField]
    private float _fromOutToInTransitionTime;

    [Token(Token = "0x4007027")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
    [SerializeField]
    private float _fromInToOutTransitionTime;

    [Token(Token = "0x4007028")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [SerializeField]
    private AudioMixerParametersData _outdoorMixerParams;

    [Token(Token = "0x4007029")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    [SerializeField]
    private AudioMixerParametersData _indoorMixerParams;

    [Token(Token = "0x400702A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [SerializeField]
    private AnimationCurve _volumeCurve;

    [Token(Token = "0x400702B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    [SerializeField]
    private AnimationCurve _occlusionCurve;

    [Token(Token = "0x400702C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    [SerializeField]
    private float _blendSpeed;

    [Token(Token = "0x400702D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
    [Tooltip("Outdoor blend speed when no portal is available")]
    [SerializeField]
    private float _noPortalBlendSpeed;

    [Token(Token = "0x400702E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    [SerializeField]
    private float _blendDurationMult;

    [Token(Token = "0x400702F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x64")]
    [Header("Filters Settings")]
    [SerializeField]
    private float _maxHighPassFreq;

    [Token(Token = "0x4007030")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    [SerializeField]
    private float _minHighPassFreq;

    [Token(Token = "0x4007031")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x6C")]
    [SerializeField]
    private float _minLowpassFreq;

    [Token(Token = "0x4007032")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private float _maxLowpassFreq;

    [Token(Token = "0x4007033")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x74")]
    [Header("Effects Send")]
    [SerializeField]
    private float _maxOutdoorReverbSendDb;

    [Token(Token = "0x4007034")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private float _maxOutdoorDelaySendDb;

    [Token(Token = "0x4007035")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private AudioMixer _masterMixer;

    [Token(Token = "0x4007036")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private IAudioMixerFader _outdoorMixerFader;

    [Token(Token = "0x4007037")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private IAudioMixerFader _indoorMixerFader;

    [Token(Token = "0x4007038")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private AudioMixerParamsContainer[] _resolvedOutdoorParams;

    [Token(Token = "0x4007039")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private AudioMixerParamsContainer[] _resolvedIndoorParams;

    [Token(Token = "0x400703A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private float _currentOutdoorFilterValue;

    [Token(Token = "0x60078A7")]
    [Address(RVA = "0x2249ED0", Offset = "0x22488D0", VA = "0x182249ED0")]
    public void Init(AudioMixer masterMixer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078A7 token=0x60078A7 RVA=0x2249ED0");
    }

    [Token(Token = "0x60078A8")]
    [Address(RVA = "0x224A150", Offset = "0x2248B50", VA = "0x18224A150")]
    private static AudioMixerParamsContainer[] ResolveMixerParams(AudioMixerParametersData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078A8 token=0x60078A8 RVA=0x224A150");
    }

    [Token(Token = "0x60078A9")]
    [Address(RVA = "0x224A330", Offset = "0x2248D30", VA = "0x18224A330")]
    public void CalculateAndApplyMixerParameters(
        in PortalCalculatedData portalData,
        Vector3 listenerPos,
        float maxOutdoorVolume,
        float maxOutdoorFreq,
        float depthCalculationMult,
        float listenerHeightWeight,
        float dt
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078A9 token=0x60078A9 RVA=0x224A330");
    }

    [Token(Token = "0x60078AA")]
    [Address(RVA = "0x224A4C0", Offset = "0x2248EC0", VA = "0x18224A4C0")]
    public void SetOutdoorMixerParams(
        float value,
        float maxOutdoorVolume,
        float maxOutdoorFreq,
        [Optional] [DefaultParameterValue(0.5f)] float targetBlendDuration,
        [Optional] [DefaultParameterValue(true)] bool immediate,
        [Optional] EAudioFadeType? fadeType
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078AA token=0x60078AA RVA=0x224A4C0");
    }

    [Token(Token = "0x60078AB")]
    [Address(RVA = "0x224A860", Offset = "0x2249260", VA = "0x18224A860")]
    private void ApplyOutdoorMixerParams(
        float volumeDb,
        float lowPassFreq,
        float highPassFreq,
        float reverbSendDb,
        float delaySendDb,
        float duration,
        EAudioFadeType fadeType
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078AB token=0x60078AB RVA=0x224A860");
    }

    [Token(Token = "0x60078AC")]
    [Address(RVA = "0x224A9D0", Offset = "0x22493D0", VA = "0x18224A9D0")]
    private void ApplyMixerParams(
        EMixerParameterType parameterType,
        AudioMixerParamsContainer[] resolvedParams,
        IAudioMixerFader fader,
        float value,
        [Optional] [DefaultParameterValue(0f)] float duration,
        [Optional] [MetadataOffset(Offset = "0x107150")] EAudioFadeType fadeType
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078AC token=0x60078AC RVA=0x224A9D0");
    }

    [Token(Token = "0x60078AD")]
    [Address(RVA = "0x224AB70", Offset = "0x2249570", VA = "0x18224AB70")]
    public void BlendToIndoor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078AD token=0x60078AD RVA=0x224AB70");
    }

    [Token(Token = "0x60078AE")]
    [Address(RVA = "0x224ABE0", Offset = "0x22495E0", VA = "0x18224ABE0")]
    public void BlendToOutdoor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078AE token=0x60078AE RVA=0x224ABE0");
    }

    [Token(Token = "0x60078AF")]
    [Address(RVA = "0x224ACA0", Offset = "0x22496A0", VA = "0x18224ACA0")]
    public void BlendToTargetValue(float value, float maxOutdoorVolume, float maxOutdoorFreq)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078AF token=0x60078AF RVA=0x224ACA0");
    }

    [Token(Token = "0x60078B0")]
    [Address(RVA = "0x224AD50", Offset = "0x2249750", VA = "0x18224AD50")]
    public void BlendToTargetPerFrame(float targetValue, float maxOutdoorFreq, float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078B0 token=0x60078B0 RVA=0x224AD50");
    }

    [Token(Token = "0x60078B1")]
    [Address(RVA = "0x224ADC0", Offset = "0x22497C0", VA = "0x18224ADC0")]
    public void SetIndoorMixerParams(
        float value,
        [Optional] [DefaultParameterValue(0.5f)] float targetBlendDuration,
        [Optional] [DefaultParameterValue(true)] bool immediate,
        [Optional] EAudioFadeType? fadeType
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078B1 token=0x60078B1 RVA=0x224ADC0");
    }

    [Token(Token = "0x60078B2")]
    [Address(RVA = "0x224AF30", Offset = "0x2249930", VA = "0x18224AF30")]
    private float CalculateOutdoorFilterValue(float portalDepth, float currentDistance, float depthMult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078B2 token=0x60078B2 RVA=0x224AF30");
    }

    [Token(Token = "0x60078B3")]
    [Address(RVA = "0x224AF70", Offset = "0x2249970", VA = "0x18224AF70")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078B3 token=0x60078B3 RVA=0x224AF70");
    }

    [Token(Token = "0x60078B4")]
    [Address(RVA = "0x224AF80", Offset = "0x2249980", VA = "0x18224AF80", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078B4 token=0x60078B4 RVA=0x224AF80");
    }

    [Token(Token = "0x60078B5")]
    [Address(RVA = "0x224B0B0", Offset = "0x2249AB0", VA = "0x18224B0B0")]
    public AmbientSoundBlender()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078B5 token=0x60078B5 RVA=0x224B0B0");
    }
}
