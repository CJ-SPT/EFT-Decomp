// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using Unity.Mathematics;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A85")]
public struct ObservedPlayerMovementBurst
{
    [Token(Token = "0x400EAEF")]
    [FieldOffset(Offset = "0x0")]
    public float3 BodyPosition;

    [Token(Token = "0x400EAF0")]
    [FieldOffset(Offset = "0xC")]
    public float3 HeadRotation;

    [Token(Token = "0x400EAF1")]
    [FieldOffset(Offset = "0x18")]
    public float2 MovementDirection;

    [Token(Token = "0x400EAF2")]
    [FieldOffset(Offset = "0x20")]
    public float3 Velocity;

    [Token(Token = "0x400EAF3")]
    [FieldOffset(Offset = "0x2C")]
    public float Tilt;

    [Token(Token = "0x400EAF4")]
    [FieldOffset(Offset = "0x30")]
    public int Step;

    [Token(Token = "0x400EAF5")]
    [FieldOffset(Offset = "0x34")]
    public int BlindFire;

    [Token(Token = "0x400EAF6")]
    [FieldOffset(Offset = "0x38")]
    public int StateAnimatorIndex;

    [Token(Token = "0x400EAF7")]
    [FieldOffset(Offset = "0x3C")]
    public int State;

    [Token(Token = "0x400EAF8")]
    [FieldOffset(Offset = "0x40")]
    public int PhysicalCondition;

    [Token(Token = "0x400EAF9")]
    [FieldOffset(Offset = "0x44")]
    public float MovementSpeed;

    [Token(Token = "0x400EAFA")]
    [FieldOffset(Offset = "0x48")]
    public float SprintSpeed;

    [Token(Token = "0x400EAFB")]
    [FieldOffset(Offset = "0x4C")]
    public float MaxSpeed;

    [Token(Token = "0x400EAFC")]
    [FieldOffset(Offset = "0x50")]
    public int Pose;

    [Token(Token = "0x400EAFD")]
    [FieldOffset(Offset = "0x54")]
    public float PoseLevel;

    [Token(Token = "0x400EAFE")]
    [FieldOffset(Offset = "0x58")]
    public float InHandsObjectOverlap;

    [Token(Token = "0x400EAFF")]
    [FieldOffset(Offset = "0x5C")]
    public byte IsGrounded;

    [Token(Token = "0x400EB00")]
    [FieldOffset(Offset = "0x60")]
    public float JumpHeight;

    [Token(Token = "0x400EB01")]
    [FieldOffset(Offset = "0x64")]
    public float FallHeight;

    [Token(Token = "0x400EB02")]
    [FieldOffset(Offset = "0x68")]
    public float FallTime;

    [Token(Token = "0x400EB03")]
    [FieldOffset(Offset = "0x6C")]
    public byte LeftStance;

    [Token(Token = "0x400EB04")]
    [FieldOffset(Offset = "0x70")]
    public float AimRotation;

    [Token(Token = "0x400EB05")]
    [FieldOffset(Offset = "0x74")]
    public quaternion FootRotation;

    [Token(Token = "0x400EB06")]
    [FieldOffset(Offset = "0x84")]
    public float3 WeaponLocalPosition;

    [Token(Token = "0x400EB07")]
    [FieldOffset(Offset = "0x90")]
    public float3 WeaponLocalRotation;
}
