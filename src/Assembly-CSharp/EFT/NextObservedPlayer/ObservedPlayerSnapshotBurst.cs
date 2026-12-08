// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using Unity.Mathematics;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A84")]
public struct ObservedPlayerSnapshotBurst
{
    [Token(Token = "0x400EAD4")]
    [FieldOffset(Offset = "0x0")]
    public float WorldTime;

    [Token(Token = "0x400EAD5")]
    [FieldOffset(Offset = "0x8")]
    public double LocalTime;

    [Token(Token = "0x400EAD6")]
    [FieldOffset(Offset = "0x10")]
    public float BodyRotationX;

    [Token(Token = "0x400EAD7")]
    [FieldOffset(Offset = "0x14")]
    public float BodyRotationY;

    [Token(Token = "0x400EAD8")]
    [FieldOffset(Offset = "0x18")]
    public float3 BodyPosition;

    [Token(Token = "0x400EAD9")]
    [FieldOffset(Offset = "0x24")]
    public float2 HeadRotation;

    [Token(Token = "0x400EADA")]
    [FieldOffset(Offset = "0x2C")]
    public float2 MovementDirection;

    [Token(Token = "0x400EADB")]
    [FieldOffset(Offset = "0x34")]
    public float3 Velocity;

    [Token(Token = "0x400EADC")]
    [FieldOffset(Offset = "0x40")]
    public float Tilt;

    [Token(Token = "0x400EADD")]
    [FieldOffset(Offset = "0x44")]
    public int Step;

    [Token(Token = "0x400EADE")]
    [FieldOffset(Offset = "0x48")]
    public int BlindFire;

    [Token(Token = "0x400EADF")]
    [FieldOffset(Offset = "0x4C")]
    public int StateAnimatorIndex;

    [Token(Token = "0x400EAE0")]
    [FieldOffset(Offset = "0x50")]
    public int State;

    [Token(Token = "0x400EAE1")]
    [FieldOffset(Offset = "0x54")]
    public int PhysicalCondition;

    [Token(Token = "0x400EAE2")]
    [FieldOffset(Offset = "0x58")]
    public float MovementSpeed;

    [Token(Token = "0x400EAE3")]
    [FieldOffset(Offset = "0x5C")]
    public float SprintSpeed;

    [Token(Token = "0x400EAE4")]
    [FieldOffset(Offset = "0x60")]
    public float MaxSpeed;

    [Token(Token = "0x400EAE5")]
    [FieldOffset(Offset = "0x64")]
    public int Pose;

    [Token(Token = "0x400EAE6")]
    [FieldOffset(Offset = "0x68")]
    public float PoseLevel;

    [Token(Token = "0x400EAE7")]
    [FieldOffset(Offset = "0x6C")]
    public float InHandsObjectOverlap;

    [Token(Token = "0x400EAE8")]
    [FieldOffset(Offset = "0x70")]
    public byte IsGrounded;

    [Token(Token = "0x400EAE9")]
    [FieldOffset(Offset = "0x74")]
    public float JumpHeight;

    [Token(Token = "0x400EAEA")]
    [FieldOffset(Offset = "0x78")]
    public float FallHeight;

    [Token(Token = "0x400EAEB")]
    [FieldOffset(Offset = "0x7C")]
    public float FallTime;

    [Token(Token = "0x400EAEC")]
    [FieldOffset(Offset = "0x80")]
    public byte LeftStance;

    [Token(Token = "0x400EAED")]
    [FieldOffset(Offset = "0x84")]
    public float3 WeaponLocalPosition;

    [Token(Token = "0x400EAEE")]
    [FieldOffset(Offset = "0x90")]
    public float3 WeaponLocalRotation;
}
