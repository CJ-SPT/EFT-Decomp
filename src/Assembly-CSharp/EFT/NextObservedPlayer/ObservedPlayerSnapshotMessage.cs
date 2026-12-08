// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;
using UnityEngine;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A3A")]
public struct ObservedPlayerSnapshotMessage : Snapshot, ISerializableMessage
{
    [Token(Token = "0x400E8CC")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private double remoteTime__BackingField;

    [Token(Token = "0x400E8CD")]
    [FieldOffset(Offset = "0x8")]
    [CompilerGenerated]
    private double localTime__BackingField;

    [Token(Token = "0x400E8CE")]
    [FieldOffset(Offset = "0x10")]
    public float ClientTime;

    [Token(Token = "0x400E8CF")]
    [FieldOffset(Offset = "0x14")]
    public float WorldTime;

    [Token(Token = "0x400E8D0")]
    [FieldOffset(Offset = "0x18")]
    public Vector3 BodyPosition;

    [Token(Token = "0x400E8D1")]
    [FieldOffset(Offset = "0x24")]
    public Vector2 BodyRotation;

    [Token(Token = "0x400E8D2")]
    [FieldOffset(Offset = "0x2C")]
    public Vector3 WeaponLocalPosition;

    [Token(Token = "0x400E8D3")]
    [FieldOffset(Offset = "0x38")]
    public Vector3 WeaponLocalRotation;

    [Token(Token = "0x400E8D4")]
    [FieldOffset(Offset = "0x44")]
    public Vector2 HeadRotation;

    [Token(Token = "0x400E8D5")]
    [FieldOffset(Offset = "0x4C")]
    public Vector2 MovementDirection;

    [Token(Token = "0x400E8D6")]
    [FieldOffset(Offset = "0x54")]
    public Vector3 Velocity;

    [Token(Token = "0x400E8D7")]
    [FieldOffset(Offset = "0x60")]
    public float Tilt;

    [Token(Token = "0x400E8D8")]
    [FieldOffset(Offset = "0x64")]
    public int Step;

    [Token(Token = "0x400E8D9")]
    [FieldOffset(Offset = "0x68")]
    public int BlindFire;

    [Token(Token = "0x400E8DA")]
    [FieldOffset(Offset = "0x6C")]
    public int StateAnimatorIndex;

    [Token(Token = "0x400E8DB")]
    [FieldOffset(Offset = "0x70")]
    public EPlayerState State;

    [Token(Token = "0x400E8DC")]
    [FieldOffset(Offset = "0x74")]
    public EPhysicalCondition PhysicalCondition;

    [Token(Token = "0x400E8DD")]
    [FieldOffset(Offset = "0x78")]
    public float MovementSpeed;

    [Token(Token = "0x400E8DE")]
    [FieldOffset(Offset = "0x7C")]
    public float SprintSpeed;

    [Token(Token = "0x400E8DF")]
    [FieldOffset(Offset = "0x80")]
    public float MaxSpeed;

    [Token(Token = "0x400E8E0")]
    [FieldOffset(Offset = "0x84")]
    public EPlayerPose Pose;

    [Token(Token = "0x400E8E1")]
    [FieldOffset(Offset = "0x88")]
    public float PoseLevel;

    [Token(Token = "0x400E8E2")]
    [FieldOffset(Offset = "0x8C")]
    public float InHandsObjectOverlap;

    [Token(Token = "0x400E8E3")]
    [FieldOffset(Offset = "0x90")]
    public bool IsGrounded;

    [Token(Token = "0x400E8E4")]
    [FieldOffset(Offset = "0x94")]
    public float JumpHeight;

    [Token(Token = "0x400E8E5")]
    [FieldOffset(Offset = "0x98")]
    public float FallHeight;

    [Token(Token = "0x400E8E6")]
    [FieldOffset(Offset = "0x9C")]
    public float FallTime;

    [Token(Token = "0x400E8E7")]
    [FieldOffset(Offset = "0xA0")]
    public bool LeftStance;

    [Token(Token = "0x400E8E8")]
    [FieldOffset(Offset = "0xA4")]
    public float AimRotation;

    [Token(Token = "0x400E8E9")]
    [FieldOffset(Offset = "0xA8")]
    public Quaternion FootRotation;

    [Token(Token = "0x400E8EA")]
    private const float BODY_ROTATION_VERTICAL_MIN = -90f;

    [Token(Token = "0x400E8EB")]
    private const float BODY_ROTATION_VERTICAL_MAX = 90f;

    [Token(Token = "0x400E8EC")]
    private const float HEAD_ROTATION_X_MIN = -50f;

    [Token(Token = "0x400E8ED")]
    private const float HEAD_ROTATION_X_MAX = 20f;

    [Token(Token = "0x400E8EE")]
    private const float HEAD_ROTATION_Y_MIN = -40f;

    [Token(Token = "0x400E8EF")]
    private const float HEAD_ROTATION_Y_MAX = 40f;

    [Token(Token = "0x400E8F0")]
    private const float MOVEMENT_DIRECTION_MIN = -1f;

    [Token(Token = "0x400E8F1")]
    private const float MOVEMENT_DIRECTION_MAX = 1f;

    [Token(Token = "0x400E8F2")]
    private const float VELOCITY_MIN = -25f;

    [Token(Token = "0x400E8F3")]
    private const float VELOCITY_MAX = 25f;

    [Token(Token = "0x400E8F4")]
    private const float TILT_MIN = -5f;

    [Token(Token = "0x400E8F5")]
    private const float TILT_MAX = 5f;

    [Token(Token = "0x400E8F6")]
    private const int STEP_MIN = -1;

    [Token(Token = "0x400E8F7")]
    private const int STEP_MAX = 1;

    [Token(Token = "0x400E8F8")]
    private const int BLIND_FIRE_MIN = -1;

    [Token(Token = "0x400E8F9")]
    private const int BLIND_FIRE_MAX = 1;

    [Token(Token = "0x400E8FA")]
    private const float SPEED_MIN = 0f;

    [Token(Token = "0x400E8FB")]
    private const float SPEED_MAX = 1f;

    [Token(Token = "0x400E8FC")]
    private const float POSE_LEVEL_MIN = 0f;

    [Token(Token = "0x400E8FD")]
    private const float POSE_LEVEL_MAX = 1f;

    [Token(Token = "0x400E8FE")]
    private const float IN_HANDS_OBJECT_OVERLAP_MIN = 0f;

    [Token(Token = "0x400E8FF")]
    private const float IN_HANDS_OBJECT_OVERLAP_MAX = 1f;

    [Token(Token = "0x400E900")]
    private const float JUMP_HEIGHT_MIN = -5f;

    [Token(Token = "0x400E901")]
    private const float JUMP_HEIGHT_MAX = 5f;

    [Token(Token = "0x400E902")]
    private const float FALL_HEIGHT_MIN = 0f;

    [Token(Token = "0x400E903")]
    private const float FALL_HEIGHT_MAX = 10f;

    [Token(Token = "0x400E904")]
    private const float FALL_TIME_MIN = 0f;

    [Token(Token = "0x400E905")]
    private const float FALL_TIME_MAX = 5f;

    [Token(Token = "0x170027EB")]
    public double remoteTime
    {
        [Token(Token = "0x6010782")]
        [Address(RVA = "0xF3F1D0", Offset = "0xF3DBD0", VA = "0x180F3F1D0", Slot = "4")]
        [CompilerGenerated]
        readonly get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010782 token=0x6010782 RVA=0xF3F1D0"); }
        [Token(Token = "0x6010783")]
        [Address(RVA = "0xF3F1E0", Offset = "0xF3DBE0", VA = "0x180F3F1E0", Slot = "5")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010783 token=0x6010783 RVA=0xF3F1E0"); }
    }

    [Token(Token = "0x170027EC")]
    public double localTime
    {
        [Token(Token = "0x6010784")]
        [Address(RVA = "0xF3F1F0", Offset = "0xF3DBF0", VA = "0x180F3F1F0", Slot = "6")]
        [CompilerGenerated]
        readonly get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010784 token=0x6010784 RVA=0xF3F1F0"); }
        [Token(Token = "0x6010785")]
        [Address(RVA = "0xF3F200", Offset = "0xF3DC00", VA = "0x180F3F200", Slot = "7")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010785 token=0x6010785 RVA=0xF3F200"); }
    }

    [Token(Token = "0x6010781")]
    [Address(RVA = "0xF3F1B0", Offset = "0xF3DBB0", VA = "0x180F3F1B0")]
    public static ObservedPlayerSnapshotMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010781 token=0x6010781 RVA=0xF3F1B0");
    }

    [Token(Token = "0x6010786")]
    [Address(RVA = "0xF3F210", Offset = "0xF3DC10", VA = "0x180F3F210", Slot = "8")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010786 token=0x6010786 RVA=0xF3F210");
    }

    [Token(Token = "0x6010787")]
    [Address(RVA = "0xF3F700", Offset = "0xF3E100", VA = "0x180F3F700", Slot = "9")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010787 token=0x6010787 RVA=0xF3F700");
    }

    [Token(Token = "0x6010788")]
    [Address(RVA = "0xF3FC70", Offset = "0xF3E670", VA = "0x180F3FC70")]
    private void BodyRotationSerialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010788 token=0x6010788 RVA=0xF3FC70");
    }

    [Token(Token = "0x6010789")]
    [Address(RVA = "0xF3FD90", Offset = "0xF3E790", VA = "0x180F3FD90")]
    private void BodyRotationDeserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010789 token=0x6010789 RVA=0xF3FD90");
    }

    [Token(Token = "0x601078A")]
    [Address(RVA = "0xF3FE60", Offset = "0xF3E860", VA = "0x180F3FE60")]
    private void HeadRotationSerialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601078A token=0x601078A RVA=0xF3FE60");
    }

    [Token(Token = "0x601078B")]
    [Address(RVA = "0xF3FF20", Offset = "0xF3E920", VA = "0x180F3FF20")]
    private void HeadRotationDeserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601078B token=0x601078B RVA=0xF3FF20");
    }

    [Token(Token = "0x601078C")]
    [Address(RVA = "0xF40010", Offset = "0xF3EA10", VA = "0x180F40010")]
    private void MovementDirectionSerialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601078C token=0x601078C RVA=0xF40010");
    }

    [Token(Token = "0x601078D")]
    [Address(RVA = "0xF400C0", Offset = "0xF3EAC0", VA = "0x180F400C0")]
    private void MovementDirectionDeserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601078D token=0x601078D RVA=0xF400C0");
    }

    [Token(Token = "0x601078E")]
    [Address(RVA = "0xF401C0", Offset = "0xF3EBC0", VA = "0x180F401C0")]
    private void VelocitySerialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601078E token=0x601078E RVA=0xF401C0");
    }

    [Token(Token = "0x601078F")]
    [Address(RVA = "0xF402A0", Offset = "0xF3ECA0", VA = "0x180F402A0")]
    private void VelocityDeserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601078F token=0x601078F RVA=0xF402A0");
    }

    [Token(Token = "0x6010790")]
    [Address(RVA = "0xF40420", Offset = "0xF3EE20", VA = "0x180F40420")]
    private void TiltSerialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010790 token=0x6010790 RVA=0xF40420");
    }

    [Token(Token = "0x6010791")]
    [Address(RVA = "0xF40480", Offset = "0xF3EE80", VA = "0x180F40480")]
    private void TiltDeserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010791 token=0x6010791 RVA=0xF40480");
    }

    [Token(Token = "0x6010792")]
    [Address(RVA = "0xF40500", Offset = "0xF3EF00", VA = "0x180F40500")]
    private void StepSerialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010792 token=0x6010792 RVA=0xF40500");
    }

    [Token(Token = "0x6010793")]
    [Address(RVA = "0xF40560", Offset = "0xF3EF60", VA = "0x180F40560")]
    private void StepDeserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010793 token=0x6010793 RVA=0xF40560");
    }

    [Token(Token = "0x6010794")]
    [Address(RVA = "0xF405E0", Offset = "0xF3EFE0", VA = "0x180F405E0")]
    private void BlindFireSerialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010794 token=0x6010794 RVA=0xF405E0");
    }

    [Token(Token = "0x6010795")]
    [Address(RVA = "0xF40640", Offset = "0xF3F040", VA = "0x180F40640")]
    private void BlindFireDeserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010795 token=0x6010795 RVA=0xF40640");
    }

    [Token(Token = "0x6010796")]
    [Address(RVA = "0xF406C0", Offset = "0xF3F0C0", VA = "0x180F406C0")]
    private void StateAnimatorIndexSerialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010796 token=0x6010796 RVA=0xF406C0");
    }

    [Token(Token = "0x6010797")]
    [Address(RVA = "0xF406F0", Offset = "0xF3F0F0", VA = "0x180F406F0")]
    private void StateAnimatorIndexDeserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010797 token=0x6010797 RVA=0xF406F0");
    }

    [Token(Token = "0x6010798")]
    [Address(RVA = "0xF40750", Offset = "0xF3F150", VA = "0x180F40750")]
    private void MovementSpeedSerialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010798 token=0x6010798 RVA=0xF40750");
    }

    [Token(Token = "0x6010799")]
    [Address(RVA = "0xF407A0", Offset = "0xF3F1A0", VA = "0x180F407A0")]
    private void MovementSpeedDeserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010799 token=0x6010799 RVA=0xF407A0");
    }

    [Token(Token = "0x601079A")]
    [Address(RVA = "0xF40820", Offset = "0xF3F220", VA = "0x180F40820")]
    private void SprintSpeedSerialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601079A token=0x601079A RVA=0xF40820");
    }

    [Token(Token = "0x601079B")]
    [Address(RVA = "0xF40870", Offset = "0xF3F270", VA = "0x180F40870")]
    private void SprintSpeedDeserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601079B token=0x601079B RVA=0xF40870");
    }

    [Token(Token = "0x601079C")]
    [Address(RVA = "0xF408F0", Offset = "0xF3F2F0", VA = "0x180F408F0")]
    private void MaxSpeedSerialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601079C token=0x601079C RVA=0xF408F0");
    }

    [Token(Token = "0x601079D")]
    [Address(RVA = "0xF40950", Offset = "0xF3F350", VA = "0x180F40950")]
    private void MaxSpeedDeserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601079D token=0x601079D RVA=0xF40950");
    }

    [Token(Token = "0x601079E")]
    [Address(RVA = "0xF409D0", Offset = "0xF3F3D0", VA = "0x180F409D0")]
    private void PoseLevelSerialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601079E token=0x601079E RVA=0xF409D0");
    }

    [Token(Token = "0x601079F")]
    [Address(RVA = "0xF40A30", Offset = "0xF3F430", VA = "0x180F40A30")]
    private void PoseLevelDeserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601079F token=0x601079F RVA=0xF40A30");
    }

    [Token(Token = "0x60107A0")]
    [Address(RVA = "0xF40AB0", Offset = "0xF3F4B0", VA = "0x180F40AB0")]
    private void InHandsObjectOverlapSerialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060107A0 token=0x60107A0 RVA=0xF40AB0");
    }

    [Token(Token = "0x60107A1")]
    [Address(RVA = "0xF40B10", Offset = "0xF3F510", VA = "0x180F40B10")]
    private void InHandsObjectOverlapDeserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060107A1 token=0x60107A1 RVA=0xF40B10");
    }

    [Token(Token = "0x60107A2")]
    [Address(RVA = "0xF40B90", Offset = "0xF3F590", VA = "0x180F40B90")]
    private void JumpHeightSerialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060107A2 token=0x60107A2 RVA=0xF40B90");
    }

    [Token(Token = "0x60107A3")]
    [Address(RVA = "0xF40BF0", Offset = "0xF3F5F0", VA = "0x180F40BF0")]
    private void JumpHeightDeserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060107A3 token=0x60107A3 RVA=0xF40BF0");
    }

    [Token(Token = "0x60107A4")]
    [Address(RVA = "0xF40C70", Offset = "0xF3F670", VA = "0x180F40C70")]
    private void FallHeightSerialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060107A4 token=0x60107A4 RVA=0xF40C70");
    }

    [Token(Token = "0x60107A5")]
    [Address(RVA = "0xF40CD0", Offset = "0xF3F6D0", VA = "0x180F40CD0")]
    private void FallHeightDeserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060107A5 token=0x60107A5 RVA=0xF40CD0");
    }

    [Token(Token = "0x60107A6")]
    [Address(RVA = "0xF40D50", Offset = "0xF3F750", VA = "0x180F40D50")]
    private void FallTimeSerialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060107A6 token=0x60107A6 RVA=0xF40D50");
    }

    [Token(Token = "0x60107A7")]
    [Address(RVA = "0xF40DB0", Offset = "0xF3F7B0", VA = "0x180F40DB0")]
    private void FallTimeDeserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060107A7 token=0x60107A7 RVA=0xF40DB0");
    }

    [Token(Token = "0x60107A8")]
    [Address(RVA = "0xF40E30", Offset = "0xF3F830", VA = "0x180F40E30")]
    public static ObservedPlayerSnapshotMessage Interpolate(
        ObservedPlayerSnapshotMessage fromSnapshot,
        ObservedPlayerSnapshotMessage toSnapshot,
        float t
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060107A8 token=0x60107A8 RVA=0xF40E30");
    }
}
