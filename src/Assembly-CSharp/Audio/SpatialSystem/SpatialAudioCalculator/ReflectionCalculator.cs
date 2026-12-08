// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Audio.SpatialSystem.Data;
using Il2CppDummyDll;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace Audio.SpatialSystem.SpatialAudioCalculator;

[Token(Token = "0x20011C8")]
public sealed class ReflectionCalculator : IAudioOcclusionCalculator, IDisposable
{
    [Token(Token = "0x20011C9")]
    [BurstCompile]
    private struct ClearPathPointInfosJob : IJob
    {
        [Token(Token = "0x4006D53")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public NativeList<PathPointInfo> pathPointInfos;

        [Token(Token = "0x600759A")]
        [Address(RVA = "0x2220010", Offset = "0x221EA10", VA = "0x182220010", Slot = "4")]
        public void Execute()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600759A token=0x600759A RVA=0x2220010");
        }
    }

    [Token(Token = "0x4006D2A")]
    private const float RAY_OFFSET = 0.001f;

    [Token(Token = "0x4006D2B")]
    private const float SPHERECAST_RADIUS = 0.03f;

    [Token(Token = "0x4006D2C")]
    private const float LISTENER_CHECK_SPHERECAST_RADIUS = 0.05f;

    [Token(Token = "0x4006D2D")]
    private const float MIN_VALID_REFLECTION_ENERGY = 0.05f;

    [Token(Token = "0x4006D2E")]
    private const int INITIAL_PATH_POINT_INFOS_CAPACITY = 2048;

    [Token(Token = "0x4006D2F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly int _initialRayCount;

    [Token(Token = "0x4006D30")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
    private readonly int _maxReflections;

    [Token(Token = "0x4006D31")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly QueryParameters _queryParameters;

    [Token(Token = "0x4006D32")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private readonly float _reflectionEnergyLossFactor;

    [Token(Token = "0x4006D33")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
    private readonly float _minEnergyAtMaxDistance;

    [Token(Token = "0x4006D34")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private readonly int _maxCommandsPerBatch;

    [Token(Token = "0x4006D35")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private readonly List<Vector3> _debugShortestReflectedPathPoints;

    [Token(Token = "0x4006D36")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private float _sourceMaxDistance;

    [Token(Token = "0x4006D37")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
    private float _overallMaxDistance;

    [Token(Token = "0x4006D38")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private int _currentReflectionLevel;

    [Token(Token = "0x4006D39")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
    private bool _calculationInProgress;

    [Token(Token = "0x4006D3A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private int _directPathCommandIndex;

    [Token(Token = "0x4006D3B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x54")]
    private Vector3 _inputListenerPosition;

    [Token(Token = "0x4006D3C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private Vector3 _inputSourcePosition;

    [Token(Token = "0x4006D3D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x6C")]
    private bool _isDisposed;

    [Token(Token = "0x4006D3E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private NativeArray<Vector3> _initialDirections;

    [Token(Token = "0x4006D3F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private NativeArray<ReflectionRayState> _rayStates;

    [Token(Token = "0x4006D40")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private NativeArray<SpherecastCommand> _spherecastCommands;

    [Token(Token = "0x4006D41")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private NativeArray<RaycastHit> _spherecastHits;

    [Token(Token = "0x4006D42")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private NativeArray<int2> _commandIndicesMap;

    [Token(Token = "0x4006D43")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private NativeArray<float> _minPathLengths;

    [Token(Token = "0x4006D44")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    private NativeArray<float> _pathEnergies;

    [Token(Token = "0x4006D45")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private NativeArray<byte> _pathEndStatuses;

    [Token(Token = "0x4006D46")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private NativeList<PathPointInfo> _pathPointInfos;

    [Token(Token = "0x4006D47")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    private NativeArray<ShortestPathResultData> _batchShortestPathResult;

    [Token(Token = "0x4006D48")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    private NativeArray<BatchProcessingOutput> _batchProcessingResultBuffer;

    [Token(Token = "0x4006D49")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    private NativeArray<SpherecastCommand> _compactedSpherecastCommands;

    [Token(Token = "0x4006D4A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    private bool _jobOutputAllocated;

    [Token(Token = "0x4006D4B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    private JobHandle _finalHandle;

    [Token(Token = "0x4006D4C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    private ReflectionPathResult _shortestOverallPathFound;

    [Token(Token = "0x4006D4D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    private ReflectionPathResult _shortestReflectedPathFound;

    [Token(Token = "0x4006D4E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    private ShortestPathResultData _currentBestOverallData;

    [Token(Token = "0x4006D4F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1E0")]
    private ShortestPathResultData _currentBestReflectedData;

    [Token(Token = "0x4006D50")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x270")]
    private int _currentInitialRayCount;

    [Token(Token = "0x4006D51")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x274")]
    private float _lastNormalizedScore;

    [Token(Token = "0x4006D52")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x278")]
    [CompilerGenerated]
    private bool IsDirectPathClear__BackingField;

    [Token(Token = "0x170011EA")]
    public JobHandle LastJobHandle
    {
        [Token(Token = "0x6007586")]
        [Address(RVA = "0x72C8A0", Offset = "0x72B2A0", VA = "0x18072C8A0", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007586 token=0x6007586 RVA=0x72C8A0"); }
    }

    [Token(Token = "0x170011EB")]
    public bool IsCalculationInProgress
    {
        [Token(Token = "0x6007587")]
        [Address(RVA = "0xBE6A60", Offset = "0xBE5460", VA = "0x180BE6A60", Slot = "8")]
        get
        {
            // Reimplemented token=0x06007587 nativeRVA=0xBE6A60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._calculationInProgress;
        }
    }

    [Token(Token = "0x170011EC")]
    public bool IsDirectPathClear
    {
        [Token(Token = "0x6007588")]
        [Address(RVA = "0x987630", Offset = "0x986030", VA = "0x180987630")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06007588 nativeRVA=0x987630.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsDirectPathClear__BackingField;
        }
        [Token(Token = "0x6007589")]
        [Address(RVA = "0x987640", Offset = "0x986040", VA = "0x180987640")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06007589 nativeRVA=0x987640.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsDirectPathClear__BackingField = value;
        }
    }

    [Token(Token = "0x600758A")]
    [Address(RVA = "0x221D2B0", Offset = "0x221BCB0", VA = "0x18221D2B0")]
    public ReflectionCalculator(ReflectionSettings settings, QueryParameters queryParameters, float sourceMaxDistance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600758A token=0x600758A RVA=0x221D2B0");
    }

    [Token(Token = "0x600758B")]
    [Address(RVA = "0x221D6D0", Offset = "0x221C0D0", VA = "0x18221D6D0")]
    private void AllocateJobOutputBuffers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600758B token=0x600758B RVA=0x221D6D0");
    }

    [Token(Token = "0x600758C")]
    [Address(RVA = "0x221DC90", Offset = "0x221C690", VA = "0x18221DC90")]
    private void DisposeJobOutputBuffers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600758C token=0x600758C RVA=0x221DC90");
    }

    [Token(Token = "0x600758D")]
    [Address(RVA = "0x221DE80", Offset = "0x221C880", VA = "0x18221DE80")]
    private bool InitializeCalculation(Vector3 listenerPosition, Vector3 sourcePosition, float maxDistance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600758D token=0x600758D RVA=0x221DE80");
    }

    [Token(Token = "0x600758E")]
    [Address(RVA = "0x221E020", Offset = "0x221CA20", VA = "0x18221E020")]
    private int ScheduleInitialBatch(Vector3 sourcePosition, out int commandCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600758E token=0x600758E RVA=0x221E020");
    }

    [Token(Token = "0x600758F")]
    [Address(RVA = "0x221E570", Offset = "0x221CF70", VA = "0x18221E570")]
    private JobHandle ScheduleProcessHits(JobHandle spherecastBatchHandle)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600758F token=0x600758F RVA=0x221E570");
    }

    [Token(Token = "0x6007590")]
    [Address(RVA = "0x221EA60", Offset = "0x221D460", VA = "0x18221EA60")]
    private JobHandle ScheduleReflectionLevel(int level, JobHandle deps)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007590 token=0x6007590 RVA=0x221EA60");
    }

    [Token(Token = "0x6007591")]
    [Address(RVA = "0x221EE60", Offset = "0x221D860", VA = "0x18221EE60", Slot = "4")]
    public JobHandle StartCalculation(
        Vector3 listenerPosition,
        Vector3 sourcePosition,
        float maxDistance,
        [Optional] [DefaultParameterValue(1f)] float qualityFactor,
        [Optional] JobHandle inputDeps
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007591 token=0x6007591 RVA=0x221EE60");
    }

    [Token(Token = "0x6007592")]
    [Address(RVA = "0x221F400", Offset = "0x221DE00", VA = "0x18221F400")]
    private void UpdateDebugPointsForReflectedPath(ShortestPathResultData reflectedData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007592 token=0x6007592 RVA=0x221F400");
    }

    [Token(Token = "0x6007593")]
    [Address(RVA = "0x221F7D0", Offset = "0x221E1D0", VA = "0x18221F7D0", Slot = "7")]
    public float GetNormalizedPathScore()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007593 token=0x6007593 RVA=0x221F7D0");
    }

    [Token(Token = "0x6007594")]
    [Address(RVA = "0x221F860", Offset = "0x221E260", VA = "0x18221F860")]
    public void CompleteCalculationAndWait()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007594 token=0x6007594 RVA=0x221F860");
    }

    [Token(Token = "0x6007595")]
    [Address(RVA = "0x221F8C0", Offset = "0x221E2C0", VA = "0x18221F8C0")]
    private void ProcessFinalBatchResults()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007595 token=0x6007595 RVA=0x221F8C0");
    }

    [Token(Token = "0x6007596")]
    [Address(RVA = "0x221FCD0", Offset = "0x221E6D0", VA = "0x18221FCD0", Slot = "10")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007596 token=0x6007596 RVA=0x221FCD0");
    }

    [Token(Token = "0x6007597")]
    [Address(RVA = "0x221FCD0", Offset = "0x221E6D0", VA = "0x18221FCD0")]
    private void OnDispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007597 token=0x6007597 RVA=0x221FCD0");
    }

    [Token(Token = "0x6007598")]
    [Address(RVA = "0x221FDF0", Offset = "0x221E7F0", VA = "0x18221FDF0", Slot = "5")]
    public JobHandle UpdateCalculationStep([Optional] JobHandle inputDeps)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007598 token=0x6007598 RVA=0x221FDF0");
    }

    [Token(Token = "0x6007599")]
    [Address(RVA = "0x221F860", Offset = "0x221E260", VA = "0x18221F860", Slot = "6")]
    public void CompleteCalculation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007599 token=0x6007599 RVA=0x221F860");
    }
}
