// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.FinalIK;

[Token(Token = "0x2001532")]
public class AimPoser : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x2001533")]
    public class Pose
    {
        [Token(Token = "0x4008135")]
        [FieldOffset(Offset = "0x10")]
        public bool visualize;

        [Token(Token = "0x4008136")]
        [FieldOffset(Offset = "0x18")]
        public string name;

        [Token(Token = "0x4008137")]
        [FieldOffset(Offset = "0x20")]
        public Vector3 direction;

        [Token(Token = "0x4008138")]
        [FieldOffset(Offset = "0x2C")]
        public float yaw;

        [Token(Token = "0x4008139")]
        [FieldOffset(Offset = "0x30")]
        public float pitch;

        [Token(Token = "0x400813A")]
        [FieldOffset(Offset = "0x34")]
        private float angleBuffer;

        [Token(Token = "0x60089A2")]
        [Address(RVA = "0x2409C10", Offset = "0x2408610", VA = "0x182409C10")]
        public bool IsInDirection(Vector3 d)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089A2 token=0x60089A2 RVA=0x2409C10");
        }

        [Token(Token = "0x60089A3")]
        [Address(RVA = "0xE7E640", Offset = "0xE7D040", VA = "0x180E7E640")]
        public void SetAngleBuffer(float value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089A3 token=0x60089A3 RVA=0xE7E640");
        }

        [Token(Token = "0x60089A4")]
        [Address(RVA = "0x2409F60", Offset = "0x2408960", VA = "0x182409F60")]
        public Pose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089A4 token=0x60089A4 RVA=0x2409F60");
        }
    }

    [Token(Token = "0x4008133")]
    [FieldOffset(Offset = "0x20")]
    public float angleBuffer;

    [Token(Token = "0x4008134")]
    [FieldOffset(Offset = "0x28")]
    public Pose[] poses;

    [Token(Token = "0x600899F")]
    [Address(RVA = "0x24099D0", Offset = "0x24083D0", VA = "0x1824099D0")]
    public Pose GetPose(Vector3 localDirection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600899F token=0x600899F RVA=0x24099D0");
    }

    [Token(Token = "0x60089A0")]
    [Address(RVA = "0x2409AC0", Offset = "0x24084C0", VA = "0x182409AC0")]
    public void SetPoseActive(Pose pose)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089A0 token=0x60089A0 RVA=0x2409AC0");
    }

    [Token(Token = "0x60089A1")]
    [Address(RVA = "0x2409B40", Offset = "0x2408540", VA = "0x182409B40")]
    public AimPoser()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089A1 token=0x60089A1 RVA=0x2409B40");
    }
}
