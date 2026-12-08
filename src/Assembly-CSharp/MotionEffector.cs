// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Animations;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x2000B6F")]
public class MotionEffector : IEffector
{
    [Token(Token = "0x4004489")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Transform Transform__BackingField;

    [Token(Token = "0x400448A")]
    [FieldOffset(Offset = "0x18")]
    public Vector3 Motion;

    [Token(Token = "0x400448B")]
    [FieldOffset(Offset = "0x24")]
    public Vector3 Velocity;

    [Token(Token = "0x400448C")]
    [FieldOffset(Offset = "0x30")]
    public float RotationInputClamp;

    [Token(Token = "0x400448D")]
    [FieldOffset(Offset = "0x34")]
    private Vector3 _lastPosition;

    [Token(Token = "0x400448E")]
    [FieldOffset(Offset = "0x40")]
    private Vector3 _lastForward;

    [Token(Token = "0x400448F")]
    [FieldOffset(Offset = "0x4C")]
    public Vector3 PositionVelocity;

    [Token(Token = "0x4004490")]
    [FieldOffset(Offset = "0x58")]
    public Vector2 RotationVelocity;

    [Token(Token = "0x4004491")]
    [FieldOffset(Offset = "0x60")]
    public Vector3 PositionAcceleration;

    [Token(Token = "0x4004492")]
    [FieldOffset(Offset = "0x6C")]
    public Vector2 RotationAcceleration;

    [Token(Token = "0x4004493")]
    [FieldOffset(Offset = "0x74")]
    public Vector3 SwayFactors;

    [Token(Token = "0x4004494")]
    [FieldOffset(Offset = "0x80")]
    private Vector3 _lastPositionVelocity;

    [Token(Token = "0x4004495")]
    [FieldOffset(Offset = "0x8C")]
    private Vector2 _lastRotationVelocity;

    [Token(Token = "0x4004496")]
    [FieldOffset(Offset = "0x94")]
    private Vector2 _rotVelSum;

    [Token(Token = "0x4004497")]
    [FieldOffset(Offset = "0x9C")]
    private Vector2 _rotAccSum;

    [Token(Token = "0x4004498")]
    [FieldOffset(Offset = "0xA4")]
    private Vector3 lastRotation;

    [Token(Token = "0x4004499")]
    [FieldOffset(Offset = "0xB0")]
    public float Intensity;

    [Token(Token = "0x400449A")]
    [FieldOffset(Offset = "0xB4")]
    public float BipodModifier;

    [Token(Token = "0x400449B")]
    [FieldOffset(Offset = "0xB8")]
    private Vector3 _platformMovement;

    [Token(Token = "0x400449C")]
    [FieldOffset(Offset = "0xC4")]
    private Vector2 v;

    [Token(Token = "0x400449D")]
    [FieldOffset(Offset = "0xCC")]
    private Vector2 v4;

    [Token(Token = "0x400449E")]
    [FieldOffset(Offset = "0xD8")]
    private BetterValProcessor[] _mouseProcessors;

    [Token(Token = "0x400449F")]
    [FieldOffset(Offset = "0xE0")]
    private ValProcessor[] _movementProcessors;

    [Token(Token = "0x40044A0")]
    [FieldOffset(Offset = "0xE8")]
    public MotionEffectorParameters MouseParameters;

    [Token(Token = "0x40044A1")]
    [FieldOffset(Offset = "0xF0")]
    public MotionEffectorParameters MovementParameters;

    [Token(Token = "0x40044A2")]
    [FieldOffset(Offset = "0xF8")]
    private bool _isMounted;

    [Token(Token = "0x40044A3")]
    [FieldOffset(Offset = "0xF9")]
    private bool _isBipodUsed;

    [Token(Token = "0x40044A4")]
    [FieldOffset(Offset = "0xFA")]
    private bool _initialized;

    [Token(Token = "0x40044A5")]
    [FieldOffset(Offset = "0xFC")]
    private Vector3 v2;

    [Token(Token = "0x40044A6")]
    [FieldOffset(Offset = "0x108")]
    private Vector3 v3;

    [Token(Token = "0x40044A7")]
    [FieldOffset(Offset = "0x114")]
    private bool _needReset;

    [Token(Token = "0x17000C9B")]
    public Transform Transform
    {
        [Token(Token = "0x6005139")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06005139 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Transform__BackingField;
        }
        [Token(Token = "0x600513A")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600513A token=0x600513A RVA=0x700780"); }
    }

    [Token(Token = "0x600513B")]
    [Address(RVA = "0x1E8FAD0", Offset = "0x1E8E4D0", VA = "0x181E8FAD0", Slot = "4")]
    public void Initialize(PlayerSpring playerSpring)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600513B token=0x600513B RVA=0x1E8FAD0");
    }

    [Token(Token = "0x600513C")]
    [Address(RVA = "0x1E8FE00", Offset = "0x1E8E800", VA = "0x181E8FE00")]
    public void AddPlatformMovement(Vector3 movement)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600513C token=0x600513C RVA=0x1E8FE00");
    }

    [Token(Token = "0x600513D")]
    [Address(RVA = "0x1E8FE50", Offset = "0x1E8E850", VA = "0x181E8FE50")]
    public void FixedTracking(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600513D token=0x600513D RVA=0x1E8FE50");
    }

    [Token(Token = "0x600513E")]
    [Address(RVA = "0x1E90540", Offset = "0x1E8EF40", VA = "0x181E90540")]
    private Vector2 GetGyro()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600513E token=0x600513E RVA=0x1E90540");
    }

    [Token(Token = "0x600513F")]
    [Address(RVA = "0x1E906B0", Offset = "0x1E8F0B0", VA = "0x181E906B0", Slot = "5")]
    public void Process(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600513F token=0x600513F RVA=0x1E906B0");
    }

    [Token(Token = "0x6005140")]
    [Address(RVA = "0x7C3D10", Offset = "0x7C2710", VA = "0x1807C3D10")]
    public void SetMounting(bool isMounted)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005140 token=0x6005140 RVA=0x7C3D10");
    }

    [Token(Token = "0x6005141")]
    [Address(RVA = "0x1401590", Offset = "0x13FFF90", VA = "0x181401590")]
    public void SetBipod(bool isBipodUsed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005141 token=0x6005141 RVA=0x1401590");
    }

    [Token(Token = "0x6005142")]
    [Address(RVA = "0x1E90830", Offset = "0x1E8F230", VA = "0x181E90830", Slot = "6")]
    public string DebugOutput()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005142 token=0x6005142 RVA=0x1E90830");
    }

    [Token(Token = "0x6005143")]
    [Address(RVA = "0x1E90B00", Offset = "0x1E8F500", VA = "0x181E90B00")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005143 token=0x6005143 RVA=0x1E90B00");
    }

    [Token(Token = "0x6005144")]
    [Address(RVA = "0x1E90B10", Offset = "0x1E8F510", VA = "0x181E90B10")]
    private void ResetNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005144 token=0x6005144 RVA=0x1E90B10");
    }

    [Token(Token = "0x6005145")]
    [Address(RVA = "0x1E90F80", Offset = "0x1E8F980", VA = "0x181E90F80")]
    public MotionEffector()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005145 token=0x6005145 RVA=0x1E90F80");
    }
}
