// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Audio.Effects;
using Audio.SpatialSystem.Utils;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.SpatialSystem;

[Token(Token = "0x2001178")]
public abstract class SpatialAudioOccluder : ISpatialAudioOccluder, IAudioOccluded
{
    [Token(Token = "0x4006B2A")]
    private const float MIN_OCCLUSION_THRESHOLD = 0.001f;

    [Token(Token = "0x4006B2B")]
    protected const float CHECK_DISTANCE_OFFSET = 5f;

    [Token(Token = "0x4006B2C")]
    protected const float HOLD_LOW_PASS_FREQUENCY = 20f;

    [Token(Token = "0x4006B2D")]
    [FieldOffset(Offset = "0x10")]
    protected readonly OcclusionParameters CurrentParameters;

    [Token(Token = "0x4006B2E")]
    [FieldOffset(Offset = "0x18")]
    protected readonly SpatialAudioSystem AudioSystem;

    [Token(Token = "0x4006B2F")]
    [FieldOffset(Offset = "0x20")]
    protected readonly Transform ListenerTransform;

    [Token(Token = "0x4006B30")]
    [FieldOffset(Offset = "0x28")]
    protected readonly AbstractLogger Logger;

    [Token(Token = "0x4006B31")]
    [FieldOffset(Offset = "0x30")]
    protected AudioSourceContainer SourceContainer;

    [Token(Token = "0x4006B32")]
    [FieldOffset(Offset = "0x38")]
    private readonly FloorHeightCalculator _floorHeightCalculator;

    [Token(Token = "0x4006B33")]
    [FieldOffset(Offset = "0x40")]
    private readonly DistancePercentageCalculator _distancePercentageCalculator;

    [Token(Token = "0x4006B34")]
    [FieldOffset(Offset = "0x48")]
    private readonly DirectionalWeightCalculator _directionalWeightCalculator;

    [Token(Token = "0x4006B35")]
    [FieldOffset(Offset = "0x50")]
    private readonly FilterCutoffCalculator _filterCutoffCalculator;

    [Token(Token = "0x4006B36")]
    [FieldOffset(Offset = "0x58")]
    private readonly ResonanceCalculator _resonanceCalculator;

    [Token(Token = "0x4006B37")]
    [FieldOffset(Offset = "0x60")]
    private bool _isDisposed;

    [Token(Token = "0x4006B38")]
    [FieldOffset(Offset = "0x64")]
    [CompilerGenerated]
    private float PropagationEffect__BackingField;

    [Token(Token = "0x4006B39")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private float ObstructionEffect__BackingField;

    [Token(Token = "0x4006B3A")]
    [FieldOffset(Offset = "0x6C")]
    [CompilerGenerated]
    private float OcclusionEffect__BackingField;

    [Token(Token = "0x17001175")]
    protected Vector3 ListenerPos
    {
        [Token(Token = "0x6007338")]
        [Address(RVA = "0x21FB600", Offset = "0x21FA000", VA = "0x1821FB600")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007338 token=0x6007338 RVA=0x21FB600"); }
    }

    [Token(Token = "0x17001176")]
    public float PropagationEffect
    {
        [Token(Token = "0x6007339")]
        [Address(RVA = "0x78D420", Offset = "0x78BE20", VA = "0x18078D420", Slot = "7")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06007339 nativeRVA=0x78D420.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PropagationEffect__BackingField;
        }
        [Token(Token = "0x600733A")]
        [Address(RVA = "0xFBB7E0", Offset = "0xFBA1E0", VA = "0x180FBB7E0")]
        [CompilerGenerated]
        protected set
        {
            // Reimplemented token=0x0600733A nativeRVA=0xFBB7E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PropagationEffect__BackingField = value;
        }
    }

    [Token(Token = "0x17001177")]
    public float ObstructionEffect
    {
        [Token(Token = "0x600733B")]
        [Address(RVA = "0xBE6AB0", Offset = "0xBE54B0", VA = "0x180BE6AB0", Slot = "8")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600733B nativeRVA=0xBE6AB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ObstructionEffect__BackingField;
        }
        [Token(Token = "0x600733C")]
        [Address(RVA = "0xFBB7F0", Offset = "0xFBA1F0", VA = "0x180FBB7F0")]
        [CompilerGenerated]
        protected set
        {
            // Reimplemented token=0x0600733C nativeRVA=0xFBB7F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ObstructionEffect__BackingField = value;
        }
    }

    [Token(Token = "0x17001178")]
    public float OcclusionEffect
    {
        [Token(Token = "0x600733D")]
        [Address(RVA = "0xBE6AC0", Offset = "0xBE54C0", VA = "0x180BE6AC0", Slot = "9")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600733D nativeRVA=0xBE6AC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.OcclusionEffect__BackingField;
        }
        [Token(Token = "0x600733E")]
        [Address(RVA = "0xFBB800", Offset = "0xFBA200", VA = "0x180FBB800")]
        [CompilerGenerated]
        protected set
        {
            // Reimplemented token=0x0600733E nativeRVA=0xFBB800.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.OcclusionEffect__BackingField = value;
        }
    }

    [Token(Token = "0x17001179")]
    protected bool IsPropagationActive
    {
        [Token(Token = "0x600733F")]
        [Address(RVA = "0x21FB850", Offset = "0x21FA250", VA = "0x1821FB850")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600733F token=0x600733F RVA=0x21FB850"); }
    }

    [Token(Token = "0x6007336")]
    [Address(RVA = "0x21FB040", Offset = "0x21F9A40", VA = "0x1821FB040")]
    public static SpatialAudioOccluder Create(Transform listenerTransform, EOcclusionTest test, AbstractLogger logger)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007336 token=0x6007336 RVA=0x21FB040");
    }

    [Token(Token = "0x6007337")]
    [Address(RVA = "0x21FB050", Offset = "0x21F9A50", VA = "0x1821FB050")]
    protected SpatialAudioOccluder(SpatialAudioSystem audioSystem, Transform listenerTransform, AbstractLogger logger)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007337 token=0x6007337 RVA=0x21FB050");
    }

    [Token(Token = "0x6007340")]
    [Address(RVA = "0x117FE70", Offset = "0x117E870", VA = "0x18117FE70")]
    public void ForceUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007340 token=0x6007340 RVA=0x117FE70");
    }

    [Token(Token = "0x6007341")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "10")]
    protected virtual void OnForceUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007341 token=0x6007341 RVA=0x6C2000");
    }

    [Token(Token = "0x6007342")]
    [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0", Slot = "11")]
    public virtual void SetAudioSourceContainer(AudioSourceContainer sourceContainer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007342 token=0x6007342 RVA=0x7D5EE0");
    }

    [Token(Token = "0x6007343")]
    [Address(RVA = "0x21FB860", Offset = "0x21FA260", VA = "0x1821FB860", Slot = "5")]
    public void UpdateOcclusionEffects(AudioSourceContainer container, EOcclusionApply apply)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007343 token=0x6007343 RVA=0x21FB860");
    }

    [Token(Token = "0x6007344")]
    [Address(RVA = "0x21FB8D0", Offset = "0x21FA2D0", VA = "0x1821FB8D0", Slot = "12")]
    public virtual void ApplyCurrentOcclusionToSource(BetterSource source, bool snapFilters = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007344 token=0x6007344 RVA=0x21FB8D0");
    }

    [Token(Token = "0x6007345")]
    [Address(RVA = "0x21FBA70", Offset = "0x21FA470", VA = "0x1821FBA70")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007345 token=0x6007345 RVA=0x21FBA70");
    }

    [Token(Token = "0x6007346")]
    [Address(RVA = "0x21FBA90", Offset = "0x21FA490", VA = "0x1821FBA90")]
    public void ManualLateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007346 token=0x6007346 RVA=0x21FBA90");
    }

    [Token(Token = "0x6007347")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "13")]
    protected virtual void OnUpdateOcclusionEffects(AudioSourceContainer sourceContainer, EOcclusionApply apply)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007347 token=0x6007347 RVA=0x6C2000");
    }

    [Token(Token = "0x6007348")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "14")]
    protected virtual void OnUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007348 token=0x6007348 RVA=0x6C2000");
    }

    [Token(Token = "0x6007349")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "15")]
    protected virtual void OnLateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007349 token=0x6007349 RVA=0x6C2000");
    }

    [Token(Token = "0x600734A")]
    [Address(RVA = "0x21FBAB0", Offset = "0x21FA4B0", VA = "0x1821FBAB0", Slot = "16")]
    protected virtual void CalculateFinalOcclusionParams(ISpatialAudioRoom currentSourceRoom, BetterSource source, Vector3 sourcePos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600734A token=0x600734A RVA=0x21FBAB0");
    }

    [Token(Token = "0x600734B")]
    [Address(RVA = "0x21FC0E0", Offset = "0x21FAAE0", VA = "0x1821FC0E0", Slot = "17")]
    protected virtual void ApplyOcclusionToSource(BetterSource source, bool snapFilters = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600734B token=0x600734B RVA=0x21FC0E0");
    }

    [Token(Token = "0x600734C")]
    [Address(RVA = "0x21FC730", Offset = "0x21FB130", VA = "0x1821FC730", Slot = "18")]
    protected virtual float CalculateTotalEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600734C token=0x600734C RVA=0x21FC730");
    }

    [Token(Token = "0x600734D")]
    [Address(RVA = "0x21FC770", Offset = "0x21FB170", VA = "0x1821FC770")]
    protected float GetFinalVolumeFactor(
        ISpatialAudioRoom sourceRoom,
        Vector3 sourcePos,
        Vector3 listenerPos,
        AudioGroupOcclusionSettings settings
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600734D token=0x600734D RVA=0x21FC770");
    }

    [Token(Token = "0x600734E")]
    [Address(RVA = "0x21FCAF0", Offset = "0x21FB4F0", VA = "0x1821FCAF0")]
    private float ClampTargetVolByEnvFactor(
        ISpatialAudioRoom sourceRoom,
        AudioOcclusionEQPreset preset,
        float baseVol,
        bool isInDiffEnv,
        float isolationFactor
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600734E token=0x600734E RVA=0x21FCAF0");
    }

    [Token(Token = "0x600734F")]
    [Address(RVA = "0x21FCC60", Offset = "0x21FB660", VA = "0x1821FCC60")]
    protected float CalculateFrequencyByDistanceCurve(AnimationCurve curve)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600734F token=0x600734F RVA=0x21FCC60");
    }

    [Token(Token = "0x6007350")]
    [Address(RVA = "0x21FCCF0", Offset = "0x21FB6F0", VA = "0x1821FCCF0")]
    protected float CalculateVolumeFactorByCurve(AnimationCurve volumeCurve, float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007350 token=0x6007350 RVA=0x21FCCF0");
    }

    [Token(Token = "0x6007351")]
    [Address(RVA = "0x21FCD90", Offset = "0x21FB790", VA = "0x1821FCD90")]
    private float CalculateRolloffScale(float maxScale)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007351 token=0x6007351 RVA=0x21FCD90");
    }

    [Token(Token = "0x6007352")]
    [Address(RVA = "0x21FCDD0", Offset = "0x21FB7D0", VA = "0x1821FCDD0")]
    protected void UpdateInfo(AudioSourceContainer container)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007352 token=0x6007352 RVA=0x21FCDD0");
    }

    [Token(Token = "0x6007353")]
    [Address(RVA = "0x21FCEC0", Offset = "0x21FB8C0", VA = "0x1821FCEC0")]
    protected bool IsPropagationCalculationValid()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007353 token=0x6007353 RVA=0x21FCEC0");
    }

    [Token(Token = "0x6007354")]
    [Address(RVA = "0x21FCFD0", Offset = "0x21FB9D0", VA = "0x1821FCFD0", Slot = "19")]
    public virtual void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007354 token=0x6007354 RVA=0x21FCFD0");
    }
}
