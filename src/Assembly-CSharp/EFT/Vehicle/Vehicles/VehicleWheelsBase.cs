// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Vehicle.Vehicles;

[Token(Token = "0x2003229")]
public class VehicleWheelsBase : MonoBehaviour
{
    [Token(Token = "0x401043C")]
    private const float MIN_TURN_DIRECTION_SQR = 0.0001f;

    [Token(Token = "0x401043D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public Transform surfaceChecker;

    [Token(Token = "0x401043E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    public Transform horizontalAxis;

    [Token(Token = "0x401043F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    public float diameterWheel;

    [Token(Token = "0x4010440")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
    public float maxTurnAngle;

    [Token(Token = "0x4010441")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    public float lerpTurn;

    [Token(Token = "0x4010442")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
    public float turnSpeedTrashHold;

    [Token(Token = "0x4010443")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    public float heightWheel;

    [Token(Token = "0x4010444")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
    public float heightMaxPosLimit;

    [Token(Token = "0x4010445")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    public float heightMinPosLimit;

    [Token(Token = "0x4010446")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
    public float heightOffset;

    [Token(Token = "0x4010447")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    public float snapDeltaThreshold;

    [Token(Token = "0x4010448")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x54")]
    private bool _turnOn;

    [Token(Token = "0x4010449")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x55")]
    private bool _rotateOn;

    [Token(Token = "0x401044A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x56")]
    private bool _rotateForward;

    [Token(Token = "0x401044B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private float _vehicleSpeed;

    [Token(Token = "0x401044C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
    private Vector3 _previousPosition;

    [Token(Token = "0x401044D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private Quaternion _defaultRotation;

    [Token(Token = "0x401044E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private Vector3 _mainDirectionSumm;

    [Token(Token = "0x401044F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x84")]
    private int _stackDirectionCount;

    [Token(Token = "0x4010450")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private int _stackDirectionCapacity;

    [Token(Token = "0x4010451")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8C")]
    public float lerpToTargetHeight;

    [Token(Token = "0x4010452")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    public float snapToSurfaceTimer;

    [Token(Token = "0x4010453")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x94")]
    private float _snapToSurfaceTimerTemp;

    [Token(Token = "0x4010454")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private float _targetWheelHeight;

    [Token(Token = "0x4010455")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x9C")]
    private float _targetWheelHeightDefault;

    [Token(Token = "0x4010456")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private Transform _transformCache;

    [Token(Token = "0x4010457")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private RaycastHit[] snapHitInfo;

    [Token(Token = "0x601309C")]
    [Address(RVA = "0x11F25A0", Offset = "0x11F0FA0", VA = "0x1811F25A0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601309C token=0x601309C RVA=0x11F25A0");
    }

    [Token(Token = "0x601309D")]
    [Address(RVA = "0x11F2820", Offset = "0x11F1220", VA = "0x1811F2820")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601309D token=0x601309D RVA=0x11F2820");
    }

    [Token(Token = "0x601309E")]
    [Address(RVA = "0x11F2830", Offset = "0x11F1230", VA = "0x1811F2830")]
    private void SnapToSurface()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601309E token=0x601309E RVA=0x11F2830");
    }

    [Token(Token = "0x601309F")]
    [Address(RVA = "0x11F2AC0", Offset = "0x11F14C0", VA = "0x1811F2AC0")]
    public void SetWheelSettings(
        float diameter,
        float height,
        float offset,
        float heightWheelMax,
        float heightWheelMin,
        float snapToSurfaceSpeed,
        float checkSurfaceForWheelsTimer
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601309F token=0x601309F RVA=0x11F2AC0");
    }

    [Token(Token = "0x60130A0")]
    [Address(RVA = "0x11F2B10", Offset = "0x11F1510", VA = "0x1811F2B10")]
    public void RotateWheel(
        bool rotateOn,
        bool rotateForward,
        float vehicleSpeed,
        [Optional] [DefaultParameterValue(false)] bool turnOn,
        [Optional] VehicleWheelsBase linkWheel
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060130A0 token=0x60130A0 RVA=0x11F2B10");
    }

    [Token(Token = "0x60130A1")]
    [Address(RVA = "0x11F3640", Offset = "0x11F2040", VA = "0x1811F3640")]
    private void CalculateTargetWheelHeight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060130A1 token=0x60130A1 RVA=0x11F3640");
    }

    [Token(Token = "0x60130A2")]
    [Address(RVA = "0x11F3AE0", Offset = "0x11F24E0", VA = "0x1811F3AE0")]
    private Vector3 CalculateMainWheelDirection(Vector3 newDirection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060130A2 token=0x60130A2 RVA=0x11F3AE0");
    }

    [Token(Token = "0x60130A3")]
    [Address(RVA = "0x11F3BD0", Offset = "0x11F25D0", VA = "0x1811F3BD0")]
    private void TurnToDefault()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060130A3 token=0x60130A3 RVA=0x11F3BD0");
    }

    [Token(Token = "0x60130A4")]
    [Address(RVA = "0x11F3DB0", Offset = "0x11F27B0", VA = "0x1811F3DB0")]
    private void RotateBySpeed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060130A4 token=0x60130A4 RVA=0x11F3DB0");
    }

    [Token(Token = "0x60130A5")]
    [Address(RVA = "0x11F3FA0", Offset = "0x11F29A0", VA = "0x1811F3FA0")]
    public VehicleWheelsBase()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060130A5 token=0x60130A5 RVA=0x11F3FA0");
    }
}
