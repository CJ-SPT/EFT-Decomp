// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Audio.AuxiliaryAudioUtils;
using Audio.SpatialSystem.Utils;
using Il2CppDummyDll;
using Unity.Jobs;
using UnityEngine;

namespace Audio.SpatialSystem;

[Token(Token = "0x200115D")]
public sealed class ParallelSoundPropagationCalculator : AbstractSpatialAudioCalculator
{
    [Token(Token = "0x4006A6D")]
    [FieldOffset(Offset = "0x20")]
    private readonly AudioSourcePriorityCalculator _priorityCalculator;

    [Token(Token = "0x4006A6E")]
    [FieldOffset(Offset = "0x28")]
    private float _qualityFactor;

    [Token(Token = "0x4006A6F")]
    [FieldOffset(Offset = "0x2C")]
    private float _propagationScore;

    [Token(Token = "0x4006A70")]
    [FieldOffset(Offset = "0x30")]
    private uint _prevRoomPairID;

    [Token(Token = "0x4006A71")]
    [FieldOffset(Offset = "0x34")]
    private bool _isPositionChanged;

    [Token(Token = "0x4006A72")]
    [FieldOffset(Offset = "0x35")]
    private bool _isForceUpdateRequested;

    [Token(Token = "0x4006A73")]
    [FieldOffset(Offset = "0x38")]
    private readonly PositionChangeChecker _positionChangeChecker;

    [Token(Token = "0x4006A74")]
    [FieldOffset(Offset = "0x40")]
    private bool _earlyOutThisFrame;

    [Token(Token = "0x4006A75")]
    [FieldOffset(Offset = "0x44")]
    private float _maxCompressionQualityFactor;

    [Token(Token = "0x4006A76")]
    [FieldOffset(Offset = "0x48")]
    private SoundPropagationJobScheduler _propagationJobScheduler;

    [Token(Token = "0x1700115B")]
    public JobHandle LastHandle
    {
        [Token(Token = "0x6007291")]
        [Address(RVA = "0x21E7270", Offset = "0x21E5C70", VA = "0x1821E7270")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007291 token=0x6007291 RVA=0x21E7270"); }
    }

    [Token(Token = "0x6007292")]
    [Address(RVA = "0x21E72A0", Offset = "0x21E5CA0", VA = "0x1821E72A0")]
    public ParallelSoundPropagationCalculator(SpatialAudioSystem system)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007292 token=0x6007292 RVA=0x21E72A0");
    }

    [Token(Token = "0x6007293")]
    [Address(RVA = "0x21E7550", Offset = "0x21E5F50", VA = "0x1821E7550", Slot = "10")]
    protected override void OnWarmUp()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007293 token=0x6007293 RVA=0x21E7550");
    }

    [Token(Token = "0x6007294")]
    [Address(RVA = "0x21E7790", Offset = "0x21E6190", VA = "0x1821E7790", Slot = "11")]
    protected override void OnUpdate(AudioSourceContainer sourceContainer, Vector3 listenerPosition, bool forceUpdate = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007294 token=0x6007294 RVA=0x21E7790");
    }

    [Token(Token = "0x6007295")]
    [Address(RVA = "0x21E7C70", Offset = "0x21E6670", VA = "0x1821E7C70", Slot = "12")]
    protected override void OnLateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007295 token=0x6007295 RVA=0x21E7C70");
    }

    [Token(Token = "0x6007296")]
    [Address(RVA = "0x8E9200", Offset = "0x8E7C00", VA = "0x1808E9200", Slot = "8")]
    public override float GetScore()
    {
        // Reimplemented token=0x06007296 nativeRVA=0x8E9200.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._propagationScore;
    }

    [Token(Token = "0x6007297")]
    [Address(RVA = "0x21E7D70", Offset = "0x21E6770", VA = "0x1821E7D70")]
    private void SetImmediateScore(float score)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007297 token=0x6007297 RVA=0x21E7D70");
    }

    [Token(Token = "0x6007298")]
    [Address(RVA = "0x21E7D90", Offset = "0x21E6790", VA = "0x1821E7D90", Slot = "13")]
    protected override void OnReset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007298 token=0x6007298 RVA=0x21E7D90");
    }

    [Token(Token = "0x6007299")]
    [Address(RVA = "0x21E7DA0", Offset = "0x21E67A0", VA = "0x1821E7DA0", Slot = "14")]
    protected override void OnDispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007299 token=0x6007299 RVA=0x21E7DA0");
    }
}
