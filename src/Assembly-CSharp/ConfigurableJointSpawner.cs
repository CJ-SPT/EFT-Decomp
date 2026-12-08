// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200078C")]
[DisallowMultipleComponent]
public class ConfigurableJointSpawner : JointSpawner
{
    [Serializable]
    [Token(Token = "0x200078D")]
    public struct SoftJointLimitSpring_
    {
        [Token(Token = "0x4002CB1")]
        [FieldOffset(Offset = "0x0")]
        public float spring;

        [Token(Token = "0x4002CB2")]
        [FieldOffset(Offset = "0x4")]
        public float damper;

        [Token(Token = "0x600364B")]
        [Address(RVA = "0x1C468B0", Offset = "0x1C452B0", VA = "0x181C468B0")]
        public static implicit operator SoftJointLimitSpring_(SoftJointLimitSpring softJointLimitSpring)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600364B token=0x600364B RVA=0x1C468B0");
        }

        [Token(Token = "0x600364C")]
        [Address(RVA = "0x1C468B0", Offset = "0x1C452B0", VA = "0x181C468B0")]
        public static implicit operator SoftJointLimitSpring(SoftJointLimitSpring_ softJointLimitSpring)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600364C token=0x600364C RVA=0x1C468B0");
        }
    }

    [Serializable]
    [Token(Token = "0x200078E")]
    public struct SoftJointLimit_
    {
        [Token(Token = "0x4002CB3")]
        [FieldOffset(Offset = "0x0")]
        public float limit;

        [Token(Token = "0x4002CB4")]
        [FieldOffset(Offset = "0x4")]
        public float bounciness;

        [Token(Token = "0x4002CB5")]
        [FieldOffset(Offset = "0x8")]
        public float contactDistance;

        [Token(Token = "0x600364D")]
        [Address(RVA = "0xBE71E0", Offset = "0xBE5BE0", VA = "0x180BE71E0")]
        public static implicit operator SoftJointLimit_(SoftJointLimit softJointLimit)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600364D token=0x600364D RVA=0xBE71E0");
        }

        [Token(Token = "0x600364E")]
        [Address(RVA = "0xBE71E0", Offset = "0xBE5BE0", VA = "0x180BE71E0")]
        public static implicit operator SoftJointLimit(SoftJointLimit_ softJointLimit)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600364E token=0x600364E RVA=0xBE71E0");
        }
    }

    [Serializable]
    [Token(Token = "0x200078F")]
    public struct JointDrive_
    {
        [Token(Token = "0x4002CB6")]
        [FieldOffset(Offset = "0x0")]
        public float positionSpring;

        [Token(Token = "0x4002CB7")]
        [FieldOffset(Offset = "0x4")]
        public float positionDamper;

        [Token(Token = "0x4002CB8")]
        [FieldOffset(Offset = "0x8")]
        public float maximumForce;

        [Token(Token = "0x600364F")]
        [Address(RVA = "0xBE71E0", Offset = "0xBE5BE0", VA = "0x180BE71E0")]
        public static implicit operator JointDrive_(JointDrive jointDrive)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600364F token=0x600364F RVA=0xBE71E0");
        }

        [Token(Token = "0x6003650")]
        [Address(RVA = "0x1C47C30", Offset = "0x1C46630", VA = "0x181C47C30")]
        public static implicit operator JointDrive(JointDrive_ jointDrive)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003650 token=0x6003650 RVA=0x1C47C30");
        }
    }

    [Token(Token = "0x4002C92")]
    [FieldOffset(Offset = "0x60")]
    public float projectionAngle;

    [Token(Token = "0x4002C93")]
    [FieldOffset(Offset = "0x64")]
    public float projectionDistance;

    [Token(Token = "0x4002C94")]
    [FieldOffset(Offset = "0x68")]
    [EnumBitMask(typeof(JointProjectionMode))]
    public JointProjectionMode projectionMode;

    [Token(Token = "0x4002C95")]
    [FieldOffset(Offset = "0x6C")]
    public JointDrive_ slerpDrive;

    [Token(Token = "0x4002C96")]
    [FieldOffset(Offset = "0x78")]
    public JointDrive_ angularYZDrive;

    [Token(Token = "0x4002C97")]
    [FieldOffset(Offset = "0x84")]
    public JointDrive_ angularXDrive;

    [Token(Token = "0x4002C98")]
    [FieldOffset(Offset = "0x90")]
    [EnumBitMask(typeof(RotationDriveMode))]
    public RotationDriveMode rotationDriveMode;

    [Token(Token = "0x4002C99")]
    [FieldOffset(Offset = "0x94")]
    public Vector3 targetAngularVelocity;

    [Token(Token = "0x4002C9A")]
    [FieldOffset(Offset = "0xA0")]
    public Quaternion targetRotation;

    [Token(Token = "0x4002C9B")]
    [FieldOffset(Offset = "0xB0")]
    public JointDrive_ zDrive;

    [Token(Token = "0x4002C9C")]
    [FieldOffset(Offset = "0xBC")]
    public JointDrive_ yDrive;

    [Token(Token = "0x4002C9D")]
    [FieldOffset(Offset = "0xC8")]
    public JointDrive_ xDrive;

    [Token(Token = "0x4002C9E")]
    [FieldOffset(Offset = "0xD4")]
    public Vector3 targetVelocity;

    [Token(Token = "0x4002C9F")]
    [FieldOffset(Offset = "0xE0")]
    public Vector3 targetPosition;

    [Token(Token = "0x4002CA0")]
    [FieldOffset(Offset = "0xEC")]
    public SoftJointLimit_ angularZLimit;

    [Token(Token = "0x4002CA1")]
    [FieldOffset(Offset = "0xF8")]
    public SoftJointLimit_ angularYLimit;

    [Token(Token = "0x4002CA2")]
    [FieldOffset(Offset = "0x104")]
    public SoftJointLimit_ highAngularXLimit;

    [Token(Token = "0x4002CA3")]
    [FieldOffset(Offset = "0x110")]
    public SoftJointLimit_ lowAngularXLimit;

    [Token(Token = "0x4002CA4")]
    [FieldOffset(Offset = "0x11C")]
    public SoftJointLimit_ linearLimit;

    [Token(Token = "0x4002CA5")]
    [FieldOffset(Offset = "0x128")]
    public SoftJointLimitSpring_ angularYZLimitSpring;

    [Token(Token = "0x4002CA6")]
    [FieldOffset(Offset = "0x130")]
    public SoftJointLimitSpring_ angularXLimitSpring;

    [Token(Token = "0x4002CA7")]
    [FieldOffset(Offset = "0x138")]
    public SoftJointLimitSpring_ linearLimitSpring;

    [Token(Token = "0x4002CA8")]
    [FieldOffset(Offset = "0x140")]
    [EnumBitMask(typeof(ConfigurableJointMotion))]
    public ConfigurableJointMotion angularZMotion;

    [Token(Token = "0x4002CA9")]
    [FieldOffset(Offset = "0x144")]
    [EnumBitMask(typeof(ConfigurableJointMotion))]
    public ConfigurableJointMotion angularYMotion;

    [Token(Token = "0x4002CAA")]
    [FieldOffset(Offset = "0x148")]
    [EnumBitMask(typeof(ConfigurableJointMotion))]
    public ConfigurableJointMotion angularXMotion;

    [Token(Token = "0x4002CAB")]
    [FieldOffset(Offset = "0x14C")]
    [EnumBitMask(typeof(ConfigurableJointMotion))]
    public ConfigurableJointMotion zMotion;

    [Token(Token = "0x4002CAC")]
    [FieldOffset(Offset = "0x150")]
    [EnumBitMask(typeof(ConfigurableJointMotion))]
    public ConfigurableJointMotion yMotion;

    [Token(Token = "0x4002CAD")]
    [FieldOffset(Offset = "0x154")]
    [EnumBitMask(typeof(ConfigurableJointMotion))]
    public ConfigurableJointMotion xMotion;

    [Token(Token = "0x4002CAE")]
    [FieldOffset(Offset = "0x158")]
    public Vector3 secondaryAxis;

    [Token(Token = "0x4002CAF")]
    [FieldOffset(Offset = "0x164")]
    public bool configuredInWorldSpace;

    [Token(Token = "0x4002CB0")]
    [FieldOffset(Offset = "0x165")]
    public bool swapBodies;

    [Token(Token = "0x6003648")]
    [Address(RVA = "0x1C468D0", Offset = "0x1C452D0", VA = "0x181C468D0", Slot = "4")]
    public override Joint Create()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003648 token=0x6003648 RVA=0x1C468D0");
    }

    [Token(Token = "0x6003649")]
    [Address(RVA = "0x1C47BD0", Offset = "0x1C465D0", VA = "0x181C47BD0", Slot = "5")]
    protected override Joint CreateComponent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003649 token=0x6003649 RVA=0x1C47BD0");
    }

    [Token(Token = "0x600364A")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public ConfigurableJointSpawner()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600364A token=0x600364A RVA=0x6C3700");
    }
}
