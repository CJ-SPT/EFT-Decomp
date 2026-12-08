// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000789")]
[DisallowMultipleComponent]
public class CharacterJointSpawner : JointSpawner
{
    [Serializable]
    [Token(Token = "0x200078A")]
    public struct SoftJointLimitSpring_
    {
        [Token(Token = "0x4002C8D")]
        [FieldOffset(Offset = "0x0")]
        public float spring;

        [Token(Token = "0x4002C8E")]
        [FieldOffset(Offset = "0x4")]
        public float damper;

        [Token(Token = "0x6003644")]
        [Address(RVA = "0x1C468B0", Offset = "0x1C452B0", VA = "0x181C468B0")]
        public static implicit operator SoftJointLimitSpring_(SoftJointLimitSpring softJointLimitSpring)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003644 token=0x6003644 RVA=0x1C468B0");
        }

        [Token(Token = "0x6003645")]
        [Address(RVA = "0x1C468B0", Offset = "0x1C452B0", VA = "0x181C468B0")]
        public static implicit operator SoftJointLimitSpring(SoftJointLimitSpring_ softJointLimitSpring)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003645 token=0x6003645 RVA=0x1C468B0");
        }
    }

    [Serializable]
    [Token(Token = "0x200078B")]
    public struct SoftJointLimit_
    {
        [Token(Token = "0x4002C8F")]
        [FieldOffset(Offset = "0x0")]
        public float limit;

        [Token(Token = "0x4002C90")]
        [FieldOffset(Offset = "0x4")]
        public float bounciness;

        [Token(Token = "0x4002C91")]
        [FieldOffset(Offset = "0x8")]
        public float contactDistance;

        [Token(Token = "0x6003646")]
        [Address(RVA = "0xBE71E0", Offset = "0xBE5BE0", VA = "0x180BE71E0")]
        public static implicit operator SoftJointLimit_(SoftJointLimit softJointLimit)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003646 token=0x6003646 RVA=0xBE71E0");
        }

        [Token(Token = "0x6003647")]
        [Address(RVA = "0xBE71E0", Offset = "0xBE5BE0", VA = "0x180BE71E0")]
        public static implicit operator SoftJointLimit(SoftJointLimit_ softJointLimit)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003647 token=0x6003647 RVA=0xBE71E0");
        }
    }

    [Token(Token = "0x4002C83")]
    [FieldOffset(Offset = "0x60")]
    public Vector3 swingAxis;

    [Token(Token = "0x4002C84")]
    [FieldOffset(Offset = "0x6C")]
    public SoftJointLimitSpring_ twistLimitSpring;

    [Token(Token = "0x4002C85")]
    [FieldOffset(Offset = "0x74")]
    public SoftJointLimit_ lowTwistLimit;

    [Token(Token = "0x4002C86")]
    [FieldOffset(Offset = "0x80")]
    public SoftJointLimit_ highTwistLimit;

    [Token(Token = "0x4002C87")]
    [FieldOffset(Offset = "0x8C")]
    public SoftJointLimitSpring_ swingLimitSpring;

    [Token(Token = "0x4002C88")]
    [FieldOffset(Offset = "0x94")]
    public SoftJointLimit_ swing1Limit;

    [Token(Token = "0x4002C89")]
    [FieldOffset(Offset = "0xA0")]
    public SoftJointLimit_ swing2Limit;

    [Token(Token = "0x4002C8A")]
    [FieldOffset(Offset = "0xAC")]
    public bool enableProjection;

    [Token(Token = "0x4002C8B")]
    [FieldOffset(Offset = "0xB0")]
    public float projectionDistance;

    [Token(Token = "0x4002C8C")]
    [FieldOffset(Offset = "0xB4")]
    public float projectionAngle;

    [Token(Token = "0x6003641")]
    [Address(RVA = "0x1C46170", Offset = "0x1C44B70", VA = "0x181C46170", Slot = "4")]
    [ContextMenu("Create")]
    public override Joint Create()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003641 token=0x6003641 RVA=0x1C46170");
    }

    [Token(Token = "0x6003642")]
    [Address(RVA = "0x1C46850", Offset = "0x1C45250", VA = "0x181C46850", Slot = "5")]
    protected override Joint CreateComponent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003642 token=0x6003642 RVA=0x1C46850");
    }

    [Token(Token = "0x6003643")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public CharacterJointSpawner()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003643 token=0x6003643 RVA=0x6C3700");
    }
}
