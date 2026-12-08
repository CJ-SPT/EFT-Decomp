// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000933")]
public class ApproachState : MovementState
{
    [Token(Token = "0x4003600")]
    [FieldOffset(Offset = "0xA0")]
    private float _stateTime;

    [Token(Token = "0x4003601")]
    [FieldOffset(Offset = "0xA4")]
    private float _enterTime;

    [Token(Token = "0x4003602")]
    [FieldOffset(Offset = "0xA8")]
    private float _approachTime;

    [Token(Token = "0x4003603")]
    [FieldOffset(Offset = "0xAC")]
    public Vector2 ApproachSpeed;

    [Token(Token = "0x4003604")]
    [FieldOffset(Offset = "0xB4")]
    public float ApproachAngularSpeed;

    [Token(Token = "0x4003605")]
    [FieldOffset(Offset = "0xB8")]
    public float TMinus;

    [Token(Token = "0x4003606")]
    [FieldOffset(Offset = "0xC0")]
    public AnimationCurve ApproachCurve;

    [Token(Token = "0x4003607")]
    [FieldOffset(Offset = "0xC8")]
    private Vector3 _interactPosition;

    [Token(Token = "0x4003608")]
    [FieldOffset(Offset = "0xD4")]
    private Vector3 _viewTargetPosition;

    [Token(Token = "0x4003609")]
    [FieldOffset(Offset = "0xE0")]
    private bool _snap;

    [Token(Token = "0x400360A")]
    [FieldOffset(Offset = "0xE4")]
    private Vector2 _initialRotation;

    [Token(Token = "0x400360B")]
    [FieldOffset(Offset = "0xEC")]
    private float _initialBodyRotation;

    [Token(Token = "0x400360C")]
    [FieldOffset(Offset = "0xF0")]
    private float _initLevel;

    [Token(Token = "0x400360D")]
    [FieldOffset(Offset = "0xF4")]
    private Vector3 _initialPlayerPosition;

    [Token(Token = "0x400360E")]
    [FieldOffset(Offset = "0x100")]
    private float _initialSpeed;

    [Token(Token = "0x400360F")]
    [FieldOffset(Offset = "0x104")]
    private bool _raise;

    [Token(Token = "0x4003610")]
    [FieldOffset(Offset = "0x105")]
    private bool _lower;

    [Token(Token = "0x4003611")]
    [FieldOffset(Offset = "0x106")]
    private bool _approached;

    [Token(Token = "0x4003612")]
    [FieldOffset(Offset = "0x108")]
    private Vector2 _viewDir;

    [Token(Token = "0x4003613")]
    [FieldOffset(Offset = "0x110")]
    private Vector3 _localDirection;

    [Token(Token = "0x17000A78")]
    public bool ApproachDone
    {
        [Token(Token = "0x6004292")]
        [Address(RVA = "0x1D64C20", Offset = "0x1D63620", VA = "0x181D64C20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004292 token=0x6004292 RVA=0x1D64C20"); }
    }

    [Token(Token = "0x17000A79")]
    public float ApproachProgress
    {
        [Token(Token = "0x6004293")]
        [Address(RVA = "0x1D64C40", Offset = "0x1D63640", VA = "0x181D64C40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004293 token=0x6004293 RVA=0x1D64C40"); }
    }

    [Token(Token = "0x6004291")]
    [Address(RVA = "0x1D64A60", Offset = "0x1D63460", VA = "0x181D64A60")]
    public ApproachState(MovementContext movementContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004291 token=0x6004291 RVA=0x1D64A60");
    }

    [Token(Token = "0x6004294")]
    [Address(RVA = "0x1D64C60", Offset = "0x1D63660", VA = "0x181D64C60", Slot = "10")]
    public override void Enter(bool isFromSameState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004294 token=0x6004294 RVA=0x1D64C60");
    }

    [Token(Token = "0x6004295")]
    [Address(RVA = "0x1D656D0", Offset = "0x1D640D0", VA = "0x181D656D0")]
    private void Approach(float stateTime, float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004295 token=0x6004295 RVA=0x1D656D0");
    }

    [Token(Token = "0x6004296")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "38")]
    public override void Prone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004296 token=0x6004296 RVA=0x6C2000");
    }

    [Token(Token = "0x6004297")]
    [Address(RVA = "0x1D65C50", Offset = "0x1D64650", VA = "0x181D65C50", Slot = "14")]
    protected override void ManualAnimatorMoveUpdate(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004297 token=0x6004297 RVA=0x1D65C50");
    }

    [Token(Token = "0x6004298")]
    [Address(RVA = "0x1D65D70", Offset = "0x1D64770", VA = "0x181D65D70", Slot = "11")]
    public override void Exit(bool toSameState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004298 token=0x6004298 RVA=0x1D65D70");
    }

    [Token(Token = "0x6004299")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "46")]
    public override void BlindFire(int b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004299 token=0x6004299 RVA=0x6C2000");
    }
}
