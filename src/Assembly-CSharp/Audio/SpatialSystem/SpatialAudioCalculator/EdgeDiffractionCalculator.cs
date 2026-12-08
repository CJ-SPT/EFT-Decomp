// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using Audio.SpatialSystem.Data;
using Il2CppDummyDll;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace Audio.SpatialSystem.SpatialAudioCalculator;

[Token(Token = "0x20011BC")]
public sealed class EdgeDiffractionCalculator : IAudioOcclusionCalculator, IDisposable
{
    [Token(Token = "0x4006C8F")]
    private const float SPHERECAST_RADIUS = 0.05f;

    [Token(Token = "0x4006C90")]
    private const float MIN_PATH_FACTOR = 1f;

    [Token(Token = "0x4006C91")]
    private const int MIN_EDGE_SEARCH_RAY_COUNT = 1;

    [Token(Token = "0x4006C92")]
    private const float MIN_EDGE_SEARCH_RAY_LENGTH = 0.01f;

    [Token(Token = "0x4006C93")]
    private const float MIN_EDGE_VALIDATION_RAY_OFFSET = 0.001f;

    [Token(Token = "0x4006C94")]
    private const float DIRECT_DISTANCE_MIN_FACTOR = 2f;

    [Token(Token = "0x4006C95")]
    private const float ZERO_VECTOR_LENGTH_SQR_EPSILON = 0.0001f;

    [Token(Token = "0x4006C96")]
    private const float MIN_NORMALIZATION_DISTANCE = 0.01f;

    [Token(Token = "0x4006C97")]
    private const float NORMALIZED_SCORE_MIN = 0f;

    [Token(Token = "0x4006C98")]
    private const float NORMALIZED_SCORE_MAX = 1f;

    [Token(Token = "0x4006C99")]
    private const int INITIAL_SPHERECAST_COUNT = 2;

    [Token(Token = "0x4006C9A")]
    private const int SEARCH_RAY_DIRECTION_FACTOR = 2;

    [Token(Token = "0x4006C9B")]
    private const int MAX_RAYCAST_BATCH_SIZE = 4;

    [Token(Token = "0x4006C9C")]
    private const int MAX_VALIDATION_BATCH_SIZE = 8;

    [Token(Token = "0x4006C9D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly float _probeOffsetSideways;

    [Token(Token = "0x4006C9E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
    private readonly float _probeOffsetForward;

    [Token(Token = "0x4006C9F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly float _maxDiffractionPathFactor;

    [Token(Token = "0x4006CA0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
    private readonly int _edgeSearchRayCount;

    [Token(Token = "0x4006CA1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly float _edgeSearchRayLength;

    [Token(Token = "0x4006CA2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
    private readonly float _edgeValidationRayOffset;

    [Token(Token = "0x4006CA3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private JobHandle _lastCalculationHandle;

    [Token(Token = "0x4006CA4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private bool _isCalculationInProgress;

    [Token(Token = "0x4006CA5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
    private QueryParameters _inputQueryParams;

    [Token(Token = "0x4006CA6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
    private float _sourceMaxDistance;

    [Token(Token = "0x4006CA7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private float _overallMaxDistance;

    [Token(Token = "0x4006CA8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private NativeArray<SpherecastCommand> _initialSphereCommands;

    [Token(Token = "0x4006CA9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private NativeArray<RaycastHit> _initialSphereHits;

    [Token(Token = "0x4006CAA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private NativeArray<RaycastCommand> _edgeSearchRayCommands;

    [Token(Token = "0x4006CAB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private NativeArray<RaycastHit> _edgeSearchRayHits;

    [Token(Token = "0x4006CAC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private NativeList<float3> _candidateEdgePoints;

    [Token(Token = "0x4006CAD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private NativeArray<RaycastCommand> _validationRayCommands;

    [Token(Token = "0x4006CAE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private NativeArray<RaycastHit> _validationRayHits;

    [Token(Token = "0x4006CAF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private NativeArray<int> _candidateCount;

    [Token(Token = "0x4006CB0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    private NativeArray<EdgeCheckResult> _edgeCheckResult;

    [Token(Token = "0x4006CB1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private NativeArray<DiffractionPathResult> _resultBuffer;

    [Token(Token = "0x4006CB2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private bool _buffersAllocated;

    [Token(Token = "0x4006CB3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF4")]
    private int _dynamicEdgeSearchRayCount;

    [Token(Token = "0x170011E6")]
    public bool IsCalculationInProgress
    {
        [Token(Token = "0x6007567")]
        [Address(RVA = "0x73CB70", Offset = "0x73B570", VA = "0x18073CB70", Slot = "8")]
        get
        {
            // Reimplemented token=0x06007567 nativeRVA=0x73CB70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isCalculationInProgress;
        }
    }

    [Token(Token = "0x170011E7")]
    public JobHandle LastJobHandle
    {
        [Token(Token = "0x6007568")]
        [Address(RVA = "0xCE8870", Offset = "0xCE7270", VA = "0x180CE8870", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007568 token=0x6007568 RVA=0xCE8870"); }
    }

    [Token(Token = "0x6007566")]
    [Address(RVA = "0x2217B00", Offset = "0x2216500", VA = "0x182217B00")]
    public EdgeDiffractionCalculator(DiffractionSettings settings, QueryParameters queryParameters, float overallMaxDistance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007566 token=0x6007566 RVA=0x2217B00");
    }

    [Token(Token = "0x6007569")]
    [Address(RVA = "0x22180C0", Offset = "0x2216AC0", VA = "0x1822180C0")]
    public JobHandle StartCalculation(
        Vector3 listenerPosition,
        Vector3 sourcePosition,
        float maxDistance,
        QueryParameters queryParameters,
        JobHandle inputDeps
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007569 token=0x6007569 RVA=0x22180C0");
    }

    [Token(Token = "0x600756A")]
    [Address(RVA = "0x2219000", Offset = "0x2217A00", VA = "0x182219000")]
    public DiffractionPathResult GetResult()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600756A token=0x600756A RVA=0x2219000");
    }

    [Token(Token = "0x600756B")]
    [Address(RVA = "0x2219100", Offset = "0x2217B00", VA = "0x182219100")]
    public void CompleteCurrentCalculation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600756B token=0x600756B RVA=0x2219100");
    }

    [Token(Token = "0x600756C")]
    [Address(RVA = "0x2219140", Offset = "0x2217B40", VA = "0x182219140", Slot = "7")]
    public float GetNormalizedPathScore()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600756C token=0x600756C RVA=0x2219140");
    }

    [Token(Token = "0x600756D")]
    [Address(RVA = "0xCE8870", Offset = "0xCE7270", VA = "0x180CE8870", Slot = "5")]
    public JobHandle UpdateCalculationStep([Optional] JobHandle inputDeps)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600756D token=0x600756D RVA=0xCE8870");
    }

    [Token(Token = "0x600756E")]
    [Address(RVA = "0x2219100", Offset = "0x2217B00", VA = "0x182219100", Slot = "6")]
    public void CompleteCalculation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600756E token=0x600756E RVA=0x2219100");
    }

    [Token(Token = "0x600756F")]
    [Address(RVA = "0x22192B0", Offset = "0x2217CB0", VA = "0x1822192B0", Slot = "4")]
    public JobHandle StartCalculation(
        Vector3 listenerPosition,
        Vector3 sourcePosition,
        float maxDistance,
        [Optional] [DefaultParameterValue(1f)] float qualityFactor,
        [Optional] JobHandle inputDeps
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600756F token=0x600756F RVA=0x22192B0");
    }

    [Token(Token = "0x6007570")]
    [Address(RVA = "0x22193A0", Offset = "0x2217DA0", VA = "0x1822193A0", Slot = "10")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007570 token=0x6007570 RVA=0x22193A0");
    }

    [Token(Token = "0x6007571")]
    [Address(RVA = "0x22193B0", Offset = "0x2217DB0", VA = "0x1822193B0")]
    private void DisposeInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007571 token=0x6007571 RVA=0x22193B0");
    }
}
