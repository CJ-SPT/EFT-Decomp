// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Audio.AuxiliaryAudioUtils;
using Audio.SpatialSystem.Data;
using Audio.SpatialSystem.SpatialAudioCalculator;
using Audio.SpatialSystem.SpatialAudioCalculator.CombinedOcclusionCalculator;
using Audio.SpatialSystem.Utils;
using Il2CppDummyDll;
using Unity.Jobs;
using UnityEngine;

namespace Audio.SpatialSystem;

[Token(Token = "0x2001165")]
public sealed class SpatialAudioOcclusionCombinedCalculator : AbstractSpatialAudioCalculator
{
    [Token(Token = "0x2001166")]
    private enum ECombinedStep
    {
        [Token(Token = "0x4006ACC")]
        Idle,

        [Token(Token = "0x4006ACD")]
        DirectTestScheduled,

        [Token(Token = "0x4006ACE")]
        TDScheduled,

        [Token(Token = "0x4006ACF")]
        RScheduled,

        [Token(Token = "0x4006AD0")]
        Complete,
    }

    [Token(Token = "0x4006AAE")]
    [FieldOffset(Offset = "0x20")]
    private readonly float _maxDistance;

    [Token(Token = "0x4006AAF")]
    [FieldOffset(Offset = "0x24")]
    private readonly LayerMask _occlusionLayerMask;

    [Token(Token = "0x4006AB0")]
    [FieldOffset(Offset = "0x28")]
    private readonly float _transmissionThreshold;

    [Token(Token = "0x4006AB1")]
    [FieldOffset(Offset = "0x2C")]
    private readonly float _diffractionThreshold;

    [Token(Token = "0x4006AB2")]
    [FieldOffset(Offset = "0x30")]
    private readonly float _minClearPathScore;

    [Token(Token = "0x4006AB3")]
    [FieldOffset(Offset = "0x34")]
    private Vector3 _listenerPosition;

    [Token(Token = "0x4006AB4")]
    [FieldOffset(Offset = "0x40")]
    private Vector3 _sourcePosition;

    [Token(Token = "0x4006AB5")]
    [FieldOffset(Offset = "0x4C")]
    private float _sqrMaxDistance;

    [Token(Token = "0x4006AB6")]
    [FieldOffset(Offset = "0x50")]
    private float _currentMaxDistance;

    [Token(Token = "0x4006AB7")]
    [FieldOffset(Offset = "0x54")]
    private bool _isCalculating;

    [Token(Token = "0x4006AB8")]
    [FieldOffset(Offset = "0x55")]
    private bool _needsRecalculation;

    [Token(Token = "0x4006AB9")]
    [FieldOffset(Offset = "0x58")]
    private readonly IAudioOcclusionCalculator _reflectionCalculator;

    [Token(Token = "0x4006ABA")]
    [FieldOffset(Offset = "0x60")]
    private readonly IAudioOcclusionCalculator _diffractionCalculator;

    [Token(Token = "0x4006ABB")]
    [FieldOffset(Offset = "0x68")]
    private readonly TransmissionCalculator _transmissionCalculator;

    [Token(Token = "0x4006ABC")]
    [FieldOffset(Offset = "0x70")]
    private readonly List<IAudioOcclusionCalculator> _occlusionCalculators;

    [Token(Token = "0x4006ABD")]
    [FieldOffset(Offset = "0x78")]
    private readonly PositionChangeChecker _positionChangeChecker;

    [Token(Token = "0x4006ABE")]
    [FieldOffset(Offset = "0x80")]
    private JobHandle _reflectionHandle;

    [Token(Token = "0x4006ABF")]
    [FieldOffset(Offset = "0x90")]
    private JobHandle _transmissionHandle;

    [Token(Token = "0x4006AC0")]
    [FieldOffset(Offset = "0xA0")]
    private JobHandle _diffractionHandle;

    [Token(Token = "0x4006AC1")]
    [FieldOffset(Offset = "0xB0")]
    private ECombinedStep _combinedStep;

    [Token(Token = "0x4006AC2")]
    [FieldOffset(Offset = "0xB4")]
    private bool _ranTransmission;

    [Token(Token = "0x4006AC3")]
    [FieldOffset(Offset = "0xB5")]
    private bool _ranDiffraction;

    [Token(Token = "0x4006AC4")]
    [FieldOffset(Offset = "0xB6")]
    private bool _ranReflection;

    [Token(Token = "0x4006AC5")]
    [FieldOffset(Offset = "0xB8")]
    private float _lastTScore;

    [Token(Token = "0x4006AC6")]
    [FieldOffset(Offset = "0xBC")]
    private float _lastDScore;

    [Token(Token = "0x4006AC7")]
    [FieldOffset(Offset = "0xC0")]
    private float _lastRScore;

    [Token(Token = "0x4006AC8")]
    [FieldOffset(Offset = "0xC8")]
    private readonly AudioSourcePriorityCalculator _priorityCalculator;

    [Token(Token = "0x4006AC9")]
    [FieldOffset(Offset = "0xD0")]
    private int _currentPriority;

    [Token(Token = "0x4006ACA")]
    [FieldOffset(Offset = "0xD4")]
    [CompilerGenerated]
    private AggregateOcclusionResult LastAggregateResult__BackingField;

    [Token(Token = "0x17001163")]
    public bool IsCalculating
    {
        [Token(Token = "0x60072BA")]
        [Address(RVA = "0x1A08CF0", Offset = "0x1A076F0", VA = "0x181A08CF0")]
        get
        {
            // Reimplemented token=0x060072BA nativeRVA=0x1A08CF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isCalculating;
        }
    }

    [Token(Token = "0x17001164")]
    public AggregateOcclusionResult LastAggregateResult
    {
        [Token(Token = "0x60072C1")]
        [Address(RVA = "0x72C640", Offset = "0x72B040", VA = "0x18072C640")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072C1 token=0x60072C1 RVA=0x72C640"); }
        [Token(Token = "0x60072C2")]
        [Address(RVA = "0x72C660", Offset = "0x72B060", VA = "0x18072C660")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072C2 token=0x60072C2 RVA=0x72C660"); }
    }

    [Token(Token = "0x60072BB")]
    [Address(RVA = "0x21EBF90", Offset = "0x21EA990", VA = "0x1821EBF90")]
    public SpatialAudioOcclusionCombinedCalculator(AudioOcclusionSettings occlusionSettings, SpatialAudioSystem system)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072BB token=0x60072BB RVA=0x21EBF90");
    }

    [Token(Token = "0x60072BC")]
    [Address(RVA = "0x21EC4D0", Offset = "0x21EAED0", VA = "0x1821EC4D0", Slot = "10")]
    protected override void OnWarmUp()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072BC token=0x60072BC RVA=0x21EC4D0");
    }

    [Token(Token = "0x60072BD")]
    [Address(RVA = "0x21EC7A0", Offset = "0x21EB1A0", VA = "0x1821EC7A0")]
    private void WarUpInternal(
        IAudioOcclusionCalculator occlusionCalculator,
        Vector3 listenerPosition,
        Vector3 sourcePosition,
        float maxDistance
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072BD token=0x60072BD RVA=0x21EC7A0");
    }

    [Token(Token = "0x60072BE")]
    [Address(RVA = "0x21EC9B0", Offset = "0x21EB3B0", VA = "0x1821EC9B0")]
    public void StartCalculation(Vector3 listenerPosition, Vector3 sourcePosition, float maxDistance, float sqrMaxDistance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072BE token=0x60072BE RVA=0x21EC9B0");
    }

    [Token(Token = "0x60072BF")]
    [Address(RVA = "0x21ECBA0", Offset = "0x21EB5A0", VA = "0x1821ECBA0")]
    private void ProcessCalculationSteps()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072BF token=0x60072BF RVA=0x21ECBA0");
    }

    [Token(Token = "0x60072C0")]
    [Address(RVA = "0x21ECE30", Offset = "0x21EB830", VA = "0x1821ECE30")]
    public AggregateOcclusionResult FinalizeAndGetAggregateResult()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072C0 token=0x60072C0 RVA=0x21ECE30");
    }

    [Token(Token = "0x60072C3")]
    [Address(RVA = "0x21ECF90", Offset = "0x21EB990", VA = "0x1821ECF90", Slot = "8")]
    public override float GetScore()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072C3 token=0x60072C3 RVA=0x21ECF90");
    }

    [Token(Token = "0x60072C4")]
    [Address(RVA = "0x72C640", Offset = "0x72B040", VA = "0x18072C640")]
    public AggregateOcclusionResult GetLastResult()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072C4 token=0x60072C4 RVA=0x72C640");
    }

    [Token(Token = "0x60072C5")]
    [Address(RVA = "0x21ED050", Offset = "0x21EBA50", VA = "0x1821ED050", Slot = "11")]
    protected override void OnUpdate(AudioSourceContainer sourceContainer, Vector3 listenerPosition, bool forceUpdate = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072C5 token=0x60072C5 RVA=0x21ED050");
    }

    [Token(Token = "0x60072C6")]
    [Address(RVA = "0x21ED720", Offset = "0x21EC120", VA = "0x1821ED720", Slot = "12")]
    protected override void OnLateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072C6 token=0x60072C6 RVA=0x21ED720");
    }

    [Token(Token = "0x60072C7")]
    [Address(RVA = "0x21EDE20", Offset = "0x21EC820", VA = "0x1821EDE20", Slot = "14")]
    protected override void OnDispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072C7 token=0x60072C7 RVA=0x21EDE20");
    }

    [Token(Token = "0x60072C8")]
    [Address(RVA = "0x21EDEE0", Offset = "0x21EC8E0", VA = "0x1821EDEE0", Slot = "13")]
    protected override void OnReset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072C8 token=0x60072C8 RVA=0x21EDEE0");
    }

    [Token(Token = "0x60072C9")]
    [Address(RVA = "0x21EDF00", Offset = "0x21EC900", VA = "0x1821EDF00", Slot = "1")]
    ~SpatialAudioOcclusionCombinedCalculator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072C9 token=0x60072C9 RVA=0x21EDF00");
    }
}
