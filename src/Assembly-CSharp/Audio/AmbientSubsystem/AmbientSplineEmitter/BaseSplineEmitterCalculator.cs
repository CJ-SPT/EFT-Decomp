// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using BezierSplineTools;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AmbientSubsystem.AmbientSplineEmitter;

[Token(Token = "0x20012BF")]
public class BaseSplineEmitterCalculator : MonoBehaviour, ISplineEmitterCalculator
{
    [Token(Token = "0x400719F")]
    protected const float MIN_SPREAD_VALUE = 0f;

    [Token(Token = "0x40071A0")]
    protected const float MAX_SPREAD_VALUE = 1f;

    [Token(Token = "0x40071A1")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    protected AbstractSplineMappedEmitter _splineEmitter;

    [Token(Token = "0x40071A2")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    protected BezierSpline _spline;

    [Token(Token = "0x40071A3")]
    [FieldOffset(Offset = "0x30")]
    [Range(2f, 100f)]
    [SerializeField]
    protected int _resolution;

    [Token(Token = "0x40071A4")]
    [FieldOffset(Offset = "0x34")]
    [Range(0f, 1000f)]
    [SerializeField]
    protected float _calculationRadius;

    [Token(Token = "0x40071A5")]
    [FieldOffset(Offset = "0x38")]
    protected Vector3[] Points;

    [Token(Token = "0x40071A6")]
    [FieldOffset(Offset = "0x40")]
    protected bool Initialized;

    [Token(Token = "0x40071A7")]
    [FieldOffset(Offset = "0x48")]
    private Transform _targetTransform;

    [Token(Token = "0x40071A8")]
    [FieldOffset(Offset = "0x50")]
    private Transform _splineCachedTransform;

    [Token(Token = "0x40071A9")]
    [FieldOffset(Offset = "0x58")]
    private double _splineRadius;

    [Token(Token = "0x40071AA")]
    [FieldOffset(Offset = "0x60")]
    private double _sqrMaxRange;

    [Token(Token = "0x40071AB")]
    [FieldOffset(Offset = "0x68")]
    protected Bounds SplineBounds;

    [Token(Token = "0x17001269")]
    public BezierSpline Spline
    {
        [Token(Token = "0x60079E9")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x060079E9 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._spline;
        }
    }

    [Token(Token = "0x1700126A")]
    protected Vector3 TargetPos
    {
        [Token(Token = "0x60079EA")]
        [Address(RVA = "0x2261CF0", Offset = "0x22606F0", VA = "0x182261CF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079EA token=0x60079EA RVA=0x2261CF0"); }
    }

    [Token(Token = "0x1700126B")]
    protected Vector3 EmitterPos
    {
        [Token(Token = "0x60079EB")]
        [Address(RVA = "0x2261DC0", Offset = "0x22607C0", VA = "0x182261DC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079EB token=0x60079EB RVA=0x2261DC0"); }
    }

    [Token(Token = "0x60079EC")]
    [Address(RVA = "0x2261E10", Offset = "0x2260810", VA = "0x182261E10", Slot = "7")]
    public virtual void Init(Transform target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079EC token=0x60079EC RVA=0x2261E10");
    }

    [Token(Token = "0x60079ED")]
    [Address(RVA = "0x2262040", Offset = "0x2260A40", VA = "0x182262040", Slot = "8")]
    public virtual void Tick()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079ED token=0x60079ED RVA=0x2262040");
    }

    [Token(Token = "0x60079EE")]
    [Address(RVA = "0x2262060", Offset = "0x2260A60", VA = "0x182262060", Slot = "9")]
    public virtual void LateTick(float dt = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079EE token=0x60079EE RVA=0x2262060");
    }

    [Token(Token = "0x60079EF")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "10")]
    protected virtual void OnTick()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079EF token=0x60079EF RVA=0x6C2000");
    }

    [Token(Token = "0x60079F0")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "11")]
    protected virtual void OnLateTick(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079F0 token=0x60079F0 RVA=0x6C2000");
    }

    [Token(Token = "0x60079F1")]
    [Address(RVA = "0x2262080", Offset = "0x2260A80", VA = "0x182262080", Slot = "12")]
    protected virtual void CalculatePoints()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079F1 token=0x60079F1 RVA=0x2262080");
    }

    [Token(Token = "0x60079F2")]
    [Address(RVA = "0x22626E0", Offset = "0x22610E0", VA = "0x1822626E0")]
    protected bool IsInRange()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079F2 token=0x60079F2 RVA=0x22626E0");
    }

    [Token(Token = "0x60079F3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "13")]
    protected virtual void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079F3 token=0x60079F3 RVA=0x6C2000");
    }

    [Token(Token = "0x60079F4")]
    [Address(RVA = "0x2262790", Offset = "0x2261190", VA = "0x182262790")]
    public BaseSplineEmitterCalculator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079F4 token=0x60079F4 RVA=0x2262790");
    }
}
