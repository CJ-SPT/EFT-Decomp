// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Audio.SpatialSystem.Data;
using Audio.SpatialSystem.SpatialAudioCalculator.Data;
using Il2CppDummyDll;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace Audio.SpatialSystem.SpatialAudioCalculator;

[Token(Token = "0x20011D5")]
public sealed class TransmissionCalculator : IAudioOcclusionCalculator, IDisposable
{
    [Token(Token = "0x20011D6")]
    private enum ECalculationStep : byte
    {
        [Token(Token = "0x4006DB8")]
        Idle,

        [Token(Token = "0x4006DB9")]
        CastsScheduled,

        [Token(Token = "0x4006DBA")]
        Complete,
    }

    [Token(Token = "0x4006D91")]
    private const float SPHERECAST_RADIUS = 0.05f;

    [Token(Token = "0x4006D92")]
    private const float MIN_DISTANCE_THRESHOLD = 1E-06f;

    [Token(Token = "0x4006D93")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly float _absorptionPerUnit;

    [Token(Token = "0x4006D94")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
    private readonly float _minEnergyThreshold;

    [Token(Token = "0x4006D95")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly QueryParameters _queryParams;

    [Token(Token = "0x4006D96")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private float _maxDistance;

    [Token(Token = "0x4006D97")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
    private float _overallMaxDistance;

    [Token(Token = "0x4006D98")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private readonly int _wideningRayCount;

    [Token(Token = "0x4006D99")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
    private readonly float _wideningRadius;

    [Token(Token = "0x4006D9A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private readonly float _minThicknessThreshold;

    [Token(Token = "0x4006D9B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
    private readonly float _maxThicknessThreshold;

    [Token(Token = "0x4006D9C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private readonly float _listenerHeightOffset;

    [Token(Token = "0x4006D9D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
    private readonly float _sourceHeightOffset;

    [Token(Token = "0x4006D9E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private readonly int _levelsCount;

    [Token(Token = "0x4006D9F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
    private readonly int _perLevelRayCount;

    [Token(Token = "0x4006DA0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private readonly int _totalRayCount;

    [Token(Token = "0x4006DA1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private readonly float[] _rayCosines;

    [Token(Token = "0x4006DA2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private readonly float[] _raySines;

    [Token(Token = "0x4006DA3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private JobHandle _lastCalculationHandle;

    [Token(Token = "0x4006DA4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private bool _isCalculationInProgress;

    [Token(Token = "0x4006DA5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x79")]
    private ECalculationStep _currentStep;

    [Token(Token = "0x4006DA6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private NativeArray<SpherecastCommand> _l2sCommands;

    [Token(Token = "0x4006DA7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private NativeArray<RaycastHit> _l2sHits;

    [Token(Token = "0x4006DA8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private NativeArray<SpherecastCommand> _s2lCommands;

    [Token(Token = "0x4006DA9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private NativeArray<RaycastHit> _s2lHits;

    [Token(Token = "0x4006DAA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private NativeArray<TransmissionPathResult> _resultBuffer;

    [Token(Token = "0x4006DAB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    private bool _buffersAllocated;

    [Token(Token = "0x4006DAC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD4")]
    private Vector3 _inputListenerPos;

    [Token(Token = "0x4006DAD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private Vector3 _inputSourcePos;

    [Token(Token = "0x4006DAE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private NativeArray<float3> _initialPointsPool;

    [Token(Token = "0x4006DAF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    private readonly bool _useRaycast;

    [Token(Token = "0x4006DB0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    private NativeArray<RaycastCommand> _l2sRayCommands;

    [Token(Token = "0x4006DB1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    private NativeArray<RaycastCommand> _s2lRayCommands;

    [Token(Token = "0x4006DB2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    private NativeArray<RaycastCommand> _allRayCommands;

    [Token(Token = "0x4006DB3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    private NativeArray<SpherecastCommand> _allSphereCommands;

    [Token(Token = "0x4006DB4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    private NativeArray<RaycastHit> _allHits;

    [Token(Token = "0x4006DB5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    private int _dynamicTotalRayCount;

    [Token(Token = "0x4006DB6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x15C")]
    [CompilerGenerated]
    private bool CheckHeight__BackingField;

    [Token(Token = "0x170011EE")]
    public JobHandle LastJobHandle
    {
        [Token(Token = "0x60075A3")]
        [Address(RVA = "0x2221380", Offset = "0x221FD80", VA = "0x182221380", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075A3 token=0x60075A3 RVA=0x2221380"); }
    }

    [Token(Token = "0x170011EF")]
    public bool CheckHeight
    {
        [Token(Token = "0x60075A4")]
        [Address(RVA = "0x2221390", Offset = "0x221FD90", VA = "0x182221390")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060075A4 nativeRVA=0x2221390.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CheckHeight__BackingField;
        }
        [Token(Token = "0x60075A5")]
        [Address(RVA = "0x22213A0", Offset = "0x221FDA0", VA = "0x1822213A0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060075A5 nativeRVA=0x22213A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CheckHeight__BackingField = value;
        }
    }

    [Token(Token = "0x170011F0")]
    public bool IsCalculationInProgress
    {
        [Token(Token = "0x60075A6")]
        [Address(RVA = "0xA8CCC0", Offset = "0xA8B6C0", VA = "0x180A8CCC0", Slot = "8")]
        get
        {
            // Reimplemented token=0x060075A6 nativeRVA=0xA8CCC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isCalculationInProgress;
        }
    }

    [Token(Token = "0x60075A2")]
    [Address(RVA = "0x2220B80", Offset = "0x221F580", VA = "0x182220B80")]
    public TransmissionCalculator(TransmissionSettings settings, QueryParameters queryParams, float maxDistance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075A2 token=0x60075A2 RVA=0x2220B80");
    }

    [Token(Token = "0x60075A7")]
    [Address(RVA = "0x22213B0", Offset = "0x221FDB0", VA = "0x1822213B0", Slot = "4")]
    public JobHandle StartCalculation(
        Vector3 listenerPosition,
        Vector3 sourcePosition,
        float maxDistance,
        [Optional] [DefaultParameterValue(1f)] float qualityFactor,
        [Optional] JobHandle inputDeps
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075A7 token=0x60075A7 RVA=0x22213B0");
    }

    [Token(Token = "0x60075A8")]
    [Address(RVA = "0x22219F0", Offset = "0x22203F0", VA = "0x1822219F0")]
    private void PrepareSpherecastCommands(float3 listenerPosF3, float3 sourcePosF3, float3 forwardXZ, float3 rightXZ)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075A8 token=0x60075A8 RVA=0x22219F0");
    }

    [Token(Token = "0x60075A9")]
    [Address(RVA = "0x2222160", Offset = "0x2220B60", VA = "0x182222160", Slot = "5")]
    public JobHandle UpdateCalculationStep([Optional] JobHandle inputDeps)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075A9 token=0x60075A9 RVA=0x2222160");
    }

    [Token(Token = "0x60075AA")]
    [Address(RVA = "0x22225E0", Offset = "0x2220FE0", VA = "0x1822225E0")]
    public void CompleteCurrentCalculation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075AA token=0x60075AA RVA=0x22225E0");
    }

    [Token(Token = "0x60075AB")]
    [Address(RVA = "0x2222620", Offset = "0x2221020", VA = "0x182222620")]
    public TransmissionPathResult GetResult()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075AB token=0x60075AB RVA=0x2222620");
    }

    [Token(Token = "0x60075AC")]
    [Address(RVA = "0x22226B0", Offset = "0x22210B0", VA = "0x1822226B0", Slot = "7")]
    public float GetNormalizedPathScore()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075AC token=0x60075AC RVA=0x22226B0");
    }

    [Token(Token = "0x60075AD")]
    [Address(RVA = "0x2222760", Offset = "0x2221160", VA = "0x182222760", Slot = "10")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075AD token=0x60075AD RVA=0x2222760");
    }

    [Token(Token = "0x60075AE")]
    [Address(RVA = "0x2222770", Offset = "0x2221170", VA = "0x182222770")]
    private void DisposeInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075AE token=0x60075AE RVA=0x2222770");
    }

    [Token(Token = "0x60075AF")]
    [Address(RVA = "0x22225E0", Offset = "0x2220FE0", VA = "0x1822225E0", Slot = "6")]
    public void CompleteCalculation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075AF token=0x60075AF RVA=0x22225E0");
    }
}
