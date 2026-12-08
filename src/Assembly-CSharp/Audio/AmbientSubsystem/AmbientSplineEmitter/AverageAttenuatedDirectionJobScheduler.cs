// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace Audio.AmbientSubsystem.AmbientSplineEmitter;

[Token(Token = "0x20012B9")]
internal sealed class AverageAttenuatedDirectionJobScheduler
{
    [Token(Token = "0x4007170")]
    [FieldOffset(Offset = "0x10")]
    private NativeArray<Vector3> _points;

    [Token(Token = "0x4007171")]
    [FieldOffset(Offset = "0x20")]
    private NativeArray<Vector3> _lineStarts;

    [Token(Token = "0x4007172")]
    [FieldOffset(Offset = "0x30")]
    private NativeArray<Vector3> _lineEnds;

    [Token(Token = "0x4007173")]
    [FieldOffset(Offset = "0x40")]
    private NativeArray<Vector3> _calculatedClosestPoints;

    [Token(Token = "0x4007174")]
    [FieldOffset(Offset = "0x50")]
    private NativeArray<double> _calculatedSqrDistances;

    [Token(Token = "0x4007175")]
    [FieldOffset(Offset = "0x60")]
    private NativeArray<Vector3> _segmentDirections;

    [Token(Token = "0x4007176")]
    [FieldOffset(Offset = "0x70")]
    private NativeArray<double> _segmentWeights;

    [Token(Token = "0x4007177")]
    [FieldOffset(Offset = "0x80")]
    private NativeArray<bool> _segmentInRange;

    [Token(Token = "0x4007178")]
    [FieldOffset(Offset = "0x90")]
    private NativeArray<AverageAttenuatedDirection> _result;

    [Token(Token = "0x4007179")]
    [FieldOffset(Offset = "0xA0")]
    private NativeArray<int> _crossingNumber;

    [Token(Token = "0x400717A")]
    [FieldOffset(Offset = "0xB0")]
    private readonly int _resolution;

    [Token(Token = "0x400717B")]
    [FieldOffset(Offset = "0xB4")]
    private readonly float _calculationRadius;

    [Token(Token = "0x400717C")]
    [FieldOffset(Offset = "0xB8")]
    private readonly int _innerLoopBatchCount;

    [Token(Token = "0x400717D")]
    [FieldOffset(Offset = "0xBC")]
    [CompilerGenerated]
    private bool Disposed__BackingField;

    [Token(Token = "0x17001268")]
    public bool Disposed
    {
        [Token(Token = "0x60079DE")]
        [Address(RVA = "0xE25980", Offset = "0xE24380", VA = "0x180E25980")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060079DE nativeRVA=0xE25980.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Disposed__BackingField;
        }
        [Token(Token = "0x60079DF")]
        [Address(RVA = "0xE25990", Offset = "0xE24390", VA = "0x180E25990")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060079DF nativeRVA=0xE25990.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Disposed__BackingField = value;
        }
    }

    [Token(Token = "0x60079E0")]
    [Address(RVA = "0x225FED0", Offset = "0x225E8D0", VA = "0x18225FED0")]
    public AverageAttenuatedDirectionJobScheduler(
        Vector3[] points,
        Vector3[] lineStarts,
        Vector3[] lineEnds,
        NativeArray<AverageAttenuatedDirection> result,
        int resolution,
        float calculationRadius
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079E0 token=0x60079E0 RVA=0x225FED0");
    }

    [Token(Token = "0x60079E1")]
    [Address(RVA = "0x22604F0", Offset = "0x225EEF0", VA = "0x1822604F0")]
    public JobHandle Schedule(JobHandle dependency, Vector3 listenerPos, bool projectToXZ = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079E1 token=0x60079E1 RVA=0x22604F0");
    }

    [Token(Token = "0x60079E2")]
    [Address(RVA = "0x2260DD0", Offset = "0x225F7D0", VA = "0x182260DD0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079E2 token=0x60079E2 RVA=0x2260DD0");
    }
}
