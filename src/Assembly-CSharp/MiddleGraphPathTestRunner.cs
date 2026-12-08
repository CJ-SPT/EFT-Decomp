// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000299")]
public class MiddleGraphPathTestRunner : MonoBehaviour
{
    [Token(Token = "0x4000D40")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private AIMiddleGraphContainer _graph;

    [Token(Token = "0x4000D41")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Transform _start;

    [Token(Token = "0x4000D42")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Transform _finish;

    [Token(Token = "0x4000D43")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    [Min(0.1f)]
    private float _debugDrawDuration;

    [Token(Token = "0x4000D44")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    private float _lineYOffset;

    [Token(Token = "0x4000D45")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private Color _directPathColor;

    [Token(Token = "0x4000D46")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private Color _detourPathColor;

    [Token(Token = "0x170003E6")]
    public AIMiddleGraphContainer Graph
    {
        [Token(Token = "0x6000F23")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06000F23 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._graph;
        }
    }

    [Token(Token = "0x170003E7")]
    public Transform StartTransform
    {
        [Token(Token = "0x6000F24")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06000F24 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._start;
        }
    }

    [Token(Token = "0x170003E8")]
    public Transform FinishTransform
    {
        [Token(Token = "0x6000F25")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06000F25 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._finish;
        }
    }

    [Token(Token = "0x6000F26")]
    [Address(RVA = "0x22C7700", Offset = "0x22C6100", VA = "0x1822C7700")]
    public void BuildAndDrawRoutes()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F26 token=0x6000F26 RVA=0x22C7700");
    }

    [Token(Token = "0x6000F27")]
    [Address(RVA = "0x22C88F0", Offset = "0x22C72F0", VA = "0x1822C88F0")]
    private MiddleGraphPoint FindNearestGraphPoint(Vector3 worldPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F27 token=0x6000F27 RVA=0x22C88F0");
    }

    [Token(Token = "0x6000F28")]
    [Address(RVA = "0x22C8B10", Offset = "0x22C7510", VA = "0x1822C8B10")]
    private void DrawPathWithDebug(IReadOnlyList<MiddleGraphPoint> path, Color color)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F28 token=0x6000F28 RVA=0x22C8B10");
    }

    [Token(Token = "0x6000F29")]
    [Address(RVA = "0x22C8FE0", Offset = "0x22C79E0", VA = "0x1822C8FE0")]
    public MiddleGraphPathTestRunner()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F29 token=0x6000F29 RVA=0x22C8FE0");
    }
}
