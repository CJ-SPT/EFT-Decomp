// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using Audio.AmbientSubsystem.PathMoverStrategy;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AmbientSubsystem.AmbientSplineEmitter;

[Token(Token = "0x20012C2")]
public class SplineEmitterPathMover : BaseSplineEmitterCalculator
{
    [Token(Token = "0x20012C3")]
    private enum EMovementAction : byte
    {
        [Token(Token = "0x40071D0")]
        Stop,

        [Token(Token = "0x40071D1")]
        Continue,

        [Token(Token = "0x40071D2")]
        Repeat,

        [Token(Token = "0x40071D3")]
        Reverse,
    }

    [Token(Token = "0x40071C1")]
    private const float PATH_MOVER_SEGMENT_SAMPLE_STEP = 0.01f;

    [Token(Token = "0x40071C2")]
    private const float MIN_FADE_TIME = 0.5f;

    [Token(Token = "0x40071C3")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private EMovementStrategy MovementStrategy;

    [Token(Token = "0x40071C4")]
    [FieldOffset(Offset = "0x81")]
    [SerializeField]
    private EMovementAction _movementActionOnCompleted;

    [Token(Token = "0x40071C5")]
    [FieldOffset(Offset = "0x84")]
    [SerializeField]
    private Vector2 _startMovementRandomDelayRange;

    [Token(Token = "0x40071C6")]
    [FieldOffset(Offset = "0x8C")]
    [SerializeField]
    private float _movementSpeed;

    [Token(Token = "0x40071C7")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private bool _resetPositionOnMovementEnd;

    [Token(Token = "0x40071C8")]
    [FieldOffset(Offset = "0x91")]
    [SerializeField]
    private bool _fadeEmitter;

    [Token(Token = "0x40071C9")]
    [FieldOffset(Offset = "0x98")]
    private readonly Dictionary<EMovementStrategy, IPathMovementStrategy> _movementStrategies;

    [Token(Token = "0x40071CA")]
    [FieldOffset(Offset = "0xA0")]
    private IPathMovementStrategy _currentStrategy;

    [Token(Token = "0x40071CB")]
    [FieldOffset(Offset = "0xA8")]
    private EMovementAction _currentAction;

    [Token(Token = "0x40071CC")]
    [FieldOffset(Offset = "0xB0")]
    private float[] _segmentLengths;

    [Token(Token = "0x40071CD")]
    [FieldOffset(Offset = "0xB8")]
    private float _totalSegmentLength;

    [Token(Token = "0x40071CE")]
    [FieldOffset(Offset = "0xC0")]
    private IEnumerator _delayCoroutine;

    [Token(Token = "0x6007A0C")]
    [Address(RVA = "0x2263FD0", Offset = "0x22629D0", VA = "0x182263FD0", Slot = "7")]
    public override void Init(Transform target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A0C token=0x6007A0C RVA=0x2263FD0");
    }

    [Token(Token = "0x6007A0D")]
    [Address(RVA = "0x2264250", Offset = "0x2262C50", VA = "0x182264250")]
    private void CalculateSegmentLengths()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A0D token=0x6007A0D RVA=0x2264250");
    }

    [Token(Token = "0x6007A0E")]
    [Address(RVA = "0x22643C0", Offset = "0x2262DC0", VA = "0x1822643C0")]
    private static void ComputeSegmentLengthsFromPoints(Vector3[] points, out float[] segmentLengths, out float totalLength)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A0E token=0x6007A0E RVA=0x22643C0");
    }

    [Token(Token = "0x6007A0F")]
    [Address(RVA = "0x2264530", Offset = "0x2262F30", VA = "0x182264530")]
    private static float CalculateSegmentLengthAt(Vector3[] points, int startIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A0F token=0x6007A0F RVA=0x2264530");
    }

    [Token(Token = "0x6007A10")]
    [Address(RVA = "0x2264870", Offset = "0x2263270", VA = "0x182264870")]
    private void InitStrategies()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A10 token=0x6007A10 RVA=0x2264870");
    }

    [Token(Token = "0x6007A11")]
    [Address(RVA = "0x2264B40", Offset = "0x2263540", VA = "0x182264B40")]
    public void SetMovementStrategy(EMovementStrategy strategy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A11 token=0x6007A11 RVA=0x2264B40");
    }

    [Token(Token = "0x6007A12")]
    [Address(RVA = "0x2264CE0", Offset = "0x22636E0", VA = "0x182264CE0")]
    private void Subscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A12 token=0x6007A12 RVA=0x2264CE0");
    }

    [Token(Token = "0x6007A13")]
    [Address(RVA = "0x2264DE0", Offset = "0x22637E0", VA = "0x182264DE0")]
    private void OnStartEmit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A13 token=0x6007A13 RVA=0x2264DE0");
    }

    [Token(Token = "0x6007A14")]
    [Address(RVA = "0x2264E00", Offset = "0x2263800", VA = "0x182264E00")]
    private void OnEmitterStopped()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A14 token=0x6007A14 RVA=0x2264E00");
    }

    [Token(Token = "0x6007A15")]
    [Address(RVA = "0x2264E70", Offset = "0x2263870", VA = "0x182264E70")]
    public void ExecuteCurrentStrategy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A15 token=0x6007A15 RVA=0x2264E70");
    }

    [Token(Token = "0x6007A16")]
    [Address(RVA = "0x2265090", Offset = "0x2263A90", VA = "0x182265090")]
    private void OnExecute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A16 token=0x6007A16 RVA=0x2265090");
    }

    [Token(Token = "0x6007A17")]
    [Address(RVA = "0x2265170", Offset = "0x2263B70", VA = "0x182265170")]
    public void ResetCurrentStrategy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A17 token=0x6007A17 RVA=0x2265170");
    }

    [Token(Token = "0x6007A18")]
    [Address(RVA = "0x22651D0", Offset = "0x2263BD0", VA = "0x1822651D0")]
    public void SetMovementSpeed(float durationSec)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A18 token=0x6007A18 RVA=0x22651D0");
    }

    [Token(Token = "0x6007A19")]
    [Address(RVA = "0x2265240", Offset = "0x2263C40", VA = "0x182265240")]
    private void MotionCompletedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A19 token=0x6007A19 RVA=0x2265240");
    }

    [Token(Token = "0x6007A1A")]
    [Address(RVA = "0x2265360", Offset = "0x2263D60", VA = "0x182265360")]
    private void OnStopAction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A1A token=0x6007A1A RVA=0x2265360");
    }

    [Token(Token = "0x6007A1B")]
    [Address(RVA = "0x22653F0", Offset = "0x2263DF0", VA = "0x1822653F0")]
    private void OnRepeatAction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A1B token=0x6007A1B RVA=0x22653F0");
    }

    [Token(Token = "0x6007A1C")]
    [Address(RVA = "0x2265400", Offset = "0x2263E00", VA = "0x182265400")]
    private void OnReverseAction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A1C token=0x6007A1C RVA=0x2265400");
    }

    [Token(Token = "0x6007A1D")]
    [Address(RVA = "0x22655B0", Offset = "0x2263FB0", VA = "0x1822655B0")]
    private void Unsubscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A1D token=0x6007A1D RVA=0x22655B0");
    }

    [Token(Token = "0x6007A1E")]
    [Address(RVA = "0x22656B0", Offset = "0x22640B0", VA = "0x1822656B0")]
    private void StopDelayedCoroutine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A1E token=0x6007A1E RVA=0x22656B0");
    }

    [Token(Token = "0x6007A1F")]
    [Address(RVA = "0x22656C0", Offset = "0x22640C0", VA = "0x1822656C0", Slot = "13")]
    protected override void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A1F token=0x6007A1F RVA=0x22656C0");
    }

    [Token(Token = "0x6007A20")]
    [Address(RVA = "0x2265890", Offset = "0x2264290", VA = "0x182265890")]
    public SplineEmitterPathMover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A20 token=0x6007A20 RVA=0x2265890");
    }
}
