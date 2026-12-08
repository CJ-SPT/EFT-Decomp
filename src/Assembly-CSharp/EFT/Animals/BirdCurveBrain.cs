// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using BezierSplineTools;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Animals;

[Token(Token = "0x200413E")]
[RequireComponent(typeof(Bird))]
public class BirdCurveBrain : UpdateInEditorSystemComponent<BirdCurveBrain>
{
    [Token(Token = "0x4015399")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    protected BezierSpline _spline;

    [Token(Token = "0x401539A")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    protected float _baseSpeed;

    [Token(Token = "0x401539B")]
    [FieldOffset(Offset = "0x2C")]
    [SerializeField]
    protected float _gForceMult;

    [Token(Token = "0x401539C")]
    [FieldOffset(Offset = "0x30")]
    protected Vector3 _gForce;

    [Token(Token = "0x401539D")]
    [FieldOffset(Offset = "0x40")]
    protected Bird _bird;

    [Token(Token = "0x401539E")]
    [FieldOffset(Offset = "0x48")]
    protected float _splineLength;

    [Token(Token = "0x401539F")]
    [FieldOffset(Offset = "0x4C")]
    protected float _currentSpeed;

    [Token(Token = "0x40153A0")]
    [FieldOffset(Offset = "0x50")]
    protected float _currentDuration;

    [Token(Token = "0x40153A1")]
    [FieldOffset(Offset = "0x54")]
    protected float _currentSplineTime;

    [Token(Token = "0x6018DC7")]
    [Address(RVA = "0x19BE0E0", Offset = "0x19BCAE0", VA = "0x1819BE0E0")]
    protected void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DC7 token=0x6018DC7 RVA=0x19BE0E0");
    }

    [Token(Token = "0x6018DC8")]
    [Address(RVA = "0x19BE1C0", Offset = "0x19BCBC0", VA = "0x1819BE1C0")]
    protected void RecalculateSpeed(Vector3 direction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DC8 token=0x6018DC8 RVA=0x19BE1C0");
    }

    [Token(Token = "0x6018DC9")]
    [Address(RVA = "0x19BE2D0", Offset = "0x19BCCD0", VA = "0x1819BE2D0", Slot = "7")]
    public override void ManualUpdate(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DC9 token=0x6018DC9 RVA=0x19BE2D0");
    }

    [Token(Token = "0x6018DCA")]
    [Address(RVA = "0x19BE4A0", Offset = "0x19BCEA0", VA = "0x1819BE4A0")]
    public void Init(BezierSpline spline)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DCA token=0x6018DCA RVA=0x19BE4A0");
    }

    [Token(Token = "0x6018DCB")]
    [Address(RVA = "0x19BE620", Offset = "0x19BD020", VA = "0x1819BE620")]
    public BirdCurveBrain()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DCB token=0x6018DCB RVA=0x19BE620");
    }
}
