// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using BezierSplineTools;
using Il2CppDummyDll;

namespace EFT.Interactive;

[Token(Token = "0x2003524")]
public class CarExtraction : ExfiltrationSubscriber
{
    [Token(Token = "0x4010FDA")]
    [FieldOffset(Offset = "0x30")]
    public BezierSpline Spline;

    [Token(Token = "0x4010FDB")]
    [FieldOffset(Offset = "0x38")]
    public WheelDrive Driver;

    [Token(Token = "0x4010FDC")]
    [FieldOffset(Offset = "0x40")]
    public float _previousT;

    [Token(Token = "0x4010FDD")]
    [FieldOffset(Offset = "0x44")]
    public float Step;

    [Token(Token = "0x4010FDE")]
    [FieldOffset(Offset = "0x48")]
    private float _currentTime;

    [Token(Token = "0x4010FDF")]
    [FieldOffset(Offset = "0x4C")]
    private float _lifeTime;

    [Token(Token = "0x4010FE0")]
    private const float _maxLifeTime = 45f;

    [Token(Token = "0x4010FE1")]
    [FieldOffset(Offset = "0x50")]
    private bool _idle;

    [Token(Token = "0x601459C")]
    [Address(RVA = "0x1364AF0", Offset = "0x13634F0", VA = "0x181364AF0", Slot = "7")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601459C token=0x601459C RVA=0x1364AF0");
    }

    [Token(Token = "0x601459D")]
    [Address(RVA = "0x1364D40", Offset = "0x1363740", VA = "0x181364D40", Slot = "6")]
    public override void Play(bool force = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601459D token=0x601459D RVA=0x1364D40");
    }

    [Token(Token = "0x601459E")]
    [Address(RVA = "0x1364DE0", Offset = "0x13637E0", VA = "0x181364DE0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601459E token=0x601459E RVA=0x1364DE0");
    }

    [Token(Token = "0x601459F")]
    [Address(RVA = "0x1365020", Offset = "0x1363A20", VA = "0x181365020")]
    public CarExtraction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601459F token=0x601459F RVA=0x1365020");
    }
}
