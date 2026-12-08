// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace Audio.AmbientSubsystem.AmbientSplineEmitter.SplineSoundEmitter;

[Token(Token = "0x20012CC")]
public class SplineTriggerChecker : BaseSplineEmitterCalculator
{
    [Token(Token = "0x20012CD")]
    [BurstCompile]
    private struct DistanceCalculationJob : IJobParallelFor
    {
        [Token(Token = "0x40071F5")]
        [FieldOffset(Offset = "0x0")]
        [ReadOnly]
        public float sqrDetectionMaxRadius;

        [Token(Token = "0x40071F6")]
        [FieldOffset(Offset = "0x4")]
        [ReadOnly]
        public Vector3 emitterPosition;

        [Token(Token = "0x40071F7")]
        [FieldOffset(Offset = "0x10")]
        [ReadOnly]
        public NativeArray<Vector3> triggerPositions;

        [Token(Token = "0x40071F8")]
        [FieldOffset(Offset = "0x20")]
        [ReadOnly]
        public NativeArray<EntityId> triggerIDs;

        [Token(Token = "0x40071F9")]
        [FieldOffset(Offset = "0x30")]
        public NativeParallelHashSet<EntityId>.ParallelWriter validTriggerIDs;

        [Token(Token = "0x6007A75")]
        [Address(RVA = "0x226A2A0", Offset = "0x2268CA0", VA = "0x18226A2A0", Slot = "4")]
        public void Execute(int index)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A75 token=0x6007A75 RVA=0x226A2A0");
        }
    }

    [Token(Token = "0x40071E8")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private float _checkCooldown;

    [Token(Token = "0x40071E9")]
    [FieldOffset(Offset = "0x84")]
    [SerializeField]
    private float _checkMaxRadius;

    [Token(Token = "0x40071EA")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private float _checkPositionDiff;

    [Token(Token = "0x40071EB")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private List<SplineTriggerAbstract> _cachedTriggers;

    [Token(Token = "0x40071EC")]
    [FieldOffset(Offset = "0x98")]
    private readonly Dictionary<EntityId, SplineTriggerAbstract> _triggersMap;

    [Token(Token = "0x40071ED")]
    [FieldOffset(Offset = "0xA0")]
    private float _sqrDetectionMaxRadius;

    [Token(Token = "0x40071EE")]
    [FieldOffset(Offset = "0xA4")]
    private float _nextCheckTime;

    [Token(Token = "0x40071EF")]
    [FieldOffset(Offset = "0xA8")]
    private Vector3 _emitterLastPos;

    [Token(Token = "0x40071F0")]
    [FieldOffset(Offset = "0xB8")]
    private JobHandle _jobHandle;

    [Token(Token = "0x40071F1")]
    [FieldOffset(Offset = "0xC8")]
    private Vector3 _targetPosition;

    [Token(Token = "0x40071F2")]
    [FieldOffset(Offset = "0xD8")]
    private NativeArray<Vector3> _triggersPositions;

    [Token(Token = "0x40071F3")]
    [FieldOffset(Offset = "0xE8")]
    private NativeArray<EntityId> _triggersIDs;

    [Token(Token = "0x40071F4")]
    [FieldOffset(Offset = "0xF8")]
    private NativeParallelHashSet<EntityId> _validTriggersIDs;

    [Token(Token = "0x6007A6D")]
    [Address(RVA = "0x2268EF0", Offset = "0x22678F0", VA = "0x182268EF0", Slot = "7")]
    public override void Init(Transform target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A6D token=0x6007A6D RVA=0x2268EF0");
    }

    [Token(Token = "0x6007A6E")]
    [Address(RVA = "0x2269260", Offset = "0x2267C60", VA = "0x182269260")]
    private void AllocateNativeContainers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A6E token=0x6007A6E RVA=0x2269260");
    }

    [Token(Token = "0x6007A6F")]
    [Address(RVA = "0x2269690", Offset = "0x2268090", VA = "0x182269690")]
    private void DisposeNativeContainers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A6F token=0x6007A6F RVA=0x2269690");
    }

    [Token(Token = "0x6007A70")]
    [Address(RVA = "0x2269820", Offset = "0x2268220", VA = "0x182269820", Slot = "8")]
    public override void Tick()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A70 token=0x6007A70 RVA=0x2269820");
    }

    [Token(Token = "0x6007A71")]
    [Address(RVA = "0x2269C60", Offset = "0x2268660", VA = "0x182269C60", Slot = "9")]
    public override void LateTick(float dt = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A71 token=0x6007A71 RVA=0x2269C60");
    }

    [Token(Token = "0x6007A72")]
    [Address(RVA = "0x2269FC0", Offset = "0x22689C0", VA = "0x182269FC0")]
    private bool IsEmitterPositionChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A72 token=0x6007A72 RVA=0x2269FC0");
    }

    [Token(Token = "0x6007A73")]
    [Address(RVA = "0x226A0D0", Offset = "0x2268AD0", VA = "0x18226A0D0", Slot = "13")]
    protected override void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A73 token=0x6007A73 RVA=0x226A0D0");
    }

    [Token(Token = "0x6007A74")]
    [Address(RVA = "0x226A0E0", Offset = "0x2268AE0", VA = "0x18226A0E0")]
    public SplineTriggerChecker()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A74 token=0x6007A74 RVA=0x226A0E0");
    }
}
