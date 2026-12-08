// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Audio.ReverbSubsystem;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.SpatialSystem;

[Token(Token = "0x2001180")]
[RequireComponent(typeof(AudioSource))]
public abstract class BaseSpatialAudioSource : MonoBehaviour, ISpatialized, IReverberated, IManualUpdated
{
    [Token(Token = "0x4006B61")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private AudioSource ParentSource__BackingField;

    [Token(Token = "0x1700117A")]
    protected AudioSource ParentSource
    {
        [Token(Token = "0x6007377")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06007377 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ParentSource__BackingField;
        }
        [Token(Token = "0x6007378")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007378 token=0x6007378 RVA=0x710A20"); }
    }

    [Token(Token = "0x1700117B")]
    public abstract bool EnableSpatialization
    {
        [Token(Token = "0x6007379")]
        get;
        [Token(Token = "0x600737A")]
        set;
    }

    [Token(Token = "0x1700117C")]
    public abstract float HrtfIntensity
    {
        [Token(Token = "0x600737B")]
        get;
        [Token(Token = "0x600737C")]
        set;
    }

    [Token(Token = "0x1700117D")]
    public abstract float DirectivityIntensity
    {
        [Token(Token = "0x600737D")]
        get;
        [Token(Token = "0x600737E")]
        set;
    }

    [Token(Token = "0x1700117E")]
    public abstract bool EnableReverb
    {
        [Token(Token = "0x600737F")]
        get;
        [Token(Token = "0x6007380")]
        set;
    }

    [Token(Token = "0x1700117F")]
    public abstract bool EnableDirectSound
    {
        [Token(Token = "0x6007381")]
        get;
        [Token(Token = "0x6007382")]
        set;
    }

    [Token(Token = "0x17001180")]
    public abstract float ReverbSendDB
    {
        [Token(Token = "0x6007383")]
        get;
        [Token(Token = "0x6007384")]
        set;
    }

    [Token(Token = "0x17001181")]
    public abstract float EarlyReflectionsSendDB
    {
        [Token(Token = "0x6007385")]
        get;
        [Token(Token = "0x6007386")]
        set;
    }

    [Token(Token = "0x17001182")]
    public abstract float ReverbReach
    {
        [Token(Token = "0x6007387")]
        get;
        [Token(Token = "0x6007388")]
        set;
    }

    [Token(Token = "0x17001183")]
    public abstract float VolumetricRadius
    {
        [Token(Token = "0x6007389")]
        get;
        [Token(Token = "0x600738A")]
        set;
    }

    [Token(Token = "0x17001184")]
    public abstract bool DirectSoundEnabled
    {
        [Token(Token = "0x600738B")]
        get;
        [Token(Token = "0x600738C")]
        set;
    }

    [Token(Token = "0x600738D")]
    public abstract void SetParameters(AudioGroupPreset preset);

    [Token(Token = "0x600738E")]
    public abstract void UpdateParameters();

    [Token(Token = "0x600738F")]
    [Address(RVA = "0x21FEA00", Offset = "0x21FD400", VA = "0x1821FEA00", Slot = "39")]
    protected virtual void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600738F token=0x600738F RVA=0x21FEA00");
    }

    [Token(Token = "0x6007390")]
    public abstract void ManualUpdate();

    [Token(Token = "0x6007391")]
    public abstract void SetActive(bool active);

    [Token(Token = "0x6007392")]
    public abstract void ApplyAcousticSettings(AudioGroupPreset.AcousticSettings settings);

    [Token(Token = "0x6007393")]
    public abstract void ApplySpatializerSettings(AudioGroupPreset.SpatializerSettings settings);

    [Token(Token = "0x6007394")]
    public abstract void ResetToDefault();

    [Token(Token = "0x6007395")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    protected BaseSpatialAudioSource()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007395 token=0x6007395 RVA=0x6C3700");
    }
}
