// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Audio.AmbientSubsystem.AmbientSplineEmitter.SplineSoundEmitter;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AmbientSubsystem.PathMoverStrategy;

[Token(Token = "0x2001293")]
public abstract class PathMovementStrategyBase : IPathMovementStrategy
{
    [Token(Token = "0x40070EA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    protected readonly MonoBehaviour Behaviour;

    [Token(Token = "0x40070EB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    protected readonly IPositionTranslator PosTranslator;

    [Token(Token = "0x40070EC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    protected readonly Vector3[] Points;

    [Token(Token = "0x40070ED")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    protected readonly float TotalSegmentLength;

    [Token(Token = "0x40070EE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
    protected float Speed;

    [Token(Token = "0x40070EF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private int _currentRndIndex;

    [Token(Token = "0x40070F0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
    private Vector3 _currentPoint;

    [Token(Token = "0x40070F1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private readonly float[] _segmentLengths;

    [Token(Token = "0x40070F2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private Action m_MovementCompleted;

    [Token(Token = "0x40070F3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private bool IsCompleted__BackingField;

    [Token(Token = "0x17001262")]
    public bool IsCompleted
    {
        [Token(Token = "0x600796D")]
        [Address(RVA = "0x7187F0", Offset = "0x7171F0", VA = "0x1807187F0", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600796D nativeRVA=0x7187F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsCompleted__BackingField;
        }
        [Token(Token = "0x600796E")]
        [Address(RVA = "0x718800", Offset = "0x717200", VA = "0x180718800")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600796E nativeRVA=0x718800.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsCompleted__BackingField = value;
        }
    }

    [Token(Token = "0x17001263")]
    public abstract EMovementStrategy MovementStrategy
    {
        [Token(Token = "0x600796F")]
        get;
    }

    [Token(Token = "0x14000149")]
    public event Action MovementCompleted
    {
        [Token(Token = "0x600796B")]
        [Address(RVA = "0x2257AC0", Offset = "0x22564C0", VA = "0x182257AC0", Slot = "6")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600796B token=0x600796B RVA=0x2257AC0"); }
        [Token(Token = "0x600796C")]
        [Address(RVA = "0x2257BB0", Offset = "0x22565B0", VA = "0x182257BB0", Slot = "7")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600796C token=0x600796C RVA=0x2257BB0"); }
    }

    [Token(Token = "0x600796A")]
    [Address(RVA = "0x22578E0", Offset = "0x22562E0", VA = "0x1822578E0")]
    protected PathMovementStrategyBase(
        MonoBehaviour behaviour,
        IPositionTranslator posTranslator,
        Vector3[] points,
        float[] segmentLengths,
        float totalLength
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600796A token=0x600796A RVA=0x22578E0");
    }

    [Token(Token = "0x6007970")]
    [Address(RVA = "0x8E9210", Offset = "0x8E7C10", VA = "0x1808E9210", Slot = "9")]
    public void SetSpeed(float duration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007970 token=0x6007970 RVA=0x8E9210");
    }

    [Token(Token = "0x6007971")]
    [Address(RVA = "0x2257CA0", Offset = "0x22566A0", VA = "0x182257CA0", Slot = "8")]
    public void Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007971 token=0x6007971 RVA=0x2257CA0");
    }

    [Token(Token = "0x6007972")]
    [Address(RVA = "0x2257D50", Offset = "0x2256750", VA = "0x182257D50")]
    private void OnMovementCompleted()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007972 token=0x6007972 RVA=0x2257D50");
    }

    [Token(Token = "0x6007973")]
    protected abstract void OnExecute([Optional] Action onDone);

    [Token(Token = "0x6007974")]
    [Address(RVA = "0x2257D80", Offset = "0x2256780", VA = "0x182257D80", Slot = "10")]
    public void Stop(bool resetPosition = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007974 token=0x6007974 RVA=0x2257D80");
    }

    [Token(Token = "0x6007975")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "13")]
    protected virtual void ResetParameters(bool resetPosition = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007975 token=0x6007975 RVA=0x6C2000");
    }

    [Token(Token = "0x6007976")]
    [Address(RVA = "0x2257DD0", Offset = "0x22567D0", VA = "0x182257DD0")]
    protected Vector3 GetRandomPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007976 token=0x6007976 RVA=0x2257DD0");
    }

    [Token(Token = "0x6007977")]
    [Address(RVA = "0x2257F60", Offset = "0x2256960", VA = "0x182257F60")]
    protected Vector3 GetPointByArcLength(float arcLength)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007977 token=0x6007977 RVA=0x2257F60");
    }

    [Token(Token = "0x6007978")]
    [Address(RVA = "0x2258280", Offset = "0x2256C80", VA = "0x182258280")]
    private void ShufflePoints()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007978 token=0x6007978 RVA=0x2258280");
    }
}
