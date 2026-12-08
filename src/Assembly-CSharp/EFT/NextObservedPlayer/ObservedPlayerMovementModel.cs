// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using UnityEngine;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002B0F")]
public struct ObservedPlayerMovementModel
{
    [Token(Token = "0x400EE3C")]
    [FieldOffset(Offset = "0x0")]
    public Vector3 BodyPosition;

    [Token(Token = "0x400EE3D")]
    [FieldOffset(Offset = "0xC")]
    public Vector3 HeadRotation;

    [Token(Token = "0x400EE3E")]
    [FieldOffset(Offset = "0x18")]
    public Vector2 MovementDirection;

    [Token(Token = "0x400EE3F")]
    [FieldOffset(Offset = "0x20")]
    public Vector3 Velocity;

    [Token(Token = "0x400EE40")]
    [FieldOffset(Offset = "0x2C")]
    public float Tilt;

    [Token(Token = "0x400EE41")]
    [FieldOffset(Offset = "0x30")]
    public int Step;

    [Token(Token = "0x400EE42")]
    [FieldOffset(Offset = "0x34")]
    public int BlindFire;

    [Token(Token = "0x400EE43")]
    [FieldOffset(Offset = "0x38")]
    public int StateAnimatorIndex;

    [Token(Token = "0x400EE44")]
    [FieldOffset(Offset = "0x3C")]
    public EPlayerState State;

    [Token(Token = "0x400EE45")]
    [FieldOffset(Offset = "0x40")]
    public EPhysicalCondition PhysicalCondition;

    [Token(Token = "0x400EE46")]
    [FieldOffset(Offset = "0x44")]
    public float MovementSpeed;

    [Token(Token = "0x400EE47")]
    [FieldOffset(Offset = "0x48")]
    public float SprintSpeed;

    [Token(Token = "0x400EE48")]
    [FieldOffset(Offset = "0x4C")]
    public float MaxSpeed;

    [Token(Token = "0x400EE49")]
    [FieldOffset(Offset = "0x50")]
    public EPlayerPose Pose;

    [Token(Token = "0x400EE4A")]
    [FieldOffset(Offset = "0x54")]
    public float PoseLevel;

    [Token(Token = "0x400EE4B")]
    [FieldOffset(Offset = "0x58")]
    public float InHandsObjectOverlap;

    [Token(Token = "0x400EE4C")]
    [FieldOffset(Offset = "0x5C")]
    public bool IsGrounded;

    [Token(Token = "0x400EE4D")]
    [FieldOffset(Offset = "0x60")]
    public float JumpHeight;

    [Token(Token = "0x400EE4E")]
    [FieldOffset(Offset = "0x64")]
    public float FallHeight;

    [Token(Token = "0x400EE4F")]
    [FieldOffset(Offset = "0x68")]
    public float FallTime;

    [Token(Token = "0x400EE50")]
    [FieldOffset(Offset = "0x6C")]
    public bool LeftStance;

    [Token(Token = "0x400EE51")]
    [FieldOffset(Offset = "0x70")]
    public float AimRotation;

    [Token(Token = "0x400EE52")]
    [FieldOffset(Offset = "0x74")]
    public Quaternion FootRotation;

    [Token(Token = "0x400EE53")]
    [FieldOffset(Offset = "0x84")]
    public Vector3 WeaponLocalPosition;

    [Token(Token = "0x400EE54")]
    [FieldOffset(Offset = "0x90")]
    public Vector3 WeaponLocalRotation;
}
