// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.FinalIK;

[Token(Token = "0x200153E")]
public class Inertia : OffsetModifier
{
    [Serializable]
    [Token(Token = "0x200153F")]
    public class Body
    {
        [Serializable]
        [Token(Token = "0x2001540")]
        public class EffectorLink
        {
            [Token(Token = "0x4008179")]
            [FieldOffset(Offset = "0x10")]
            [Tooltip("Type of the FBBIK effector to use")]
            public FullBodyBipedEffector effector;

            [Token(Token = "0x400817A")]
            [FieldOffset(Offset = "0x14")]
            [Tooltip("Weight of using this effector")]
            public float weight;

            [Token(Token = "0x60089D4")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public EffectorLink()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089D4 token=0x60089D4 RVA=0x6C2000");
            }
        }

        [Token(Token = "0x400816E")]
        [FieldOffset(Offset = "0x10")]
        [Tooltip("The Transform to follow, can be any bone of the character")]
        public Transform transform;

        [Token(Token = "0x400816F")]
        [FieldOffset(Offset = "0x18")]
        [Tooltip("Linking the body to effectors. One Body can be used to offset more than one effector")]
        public EffectorLink[] effectorLinks;

        [Token(Token = "0x4008170")]
        [FieldOffset(Offset = "0x20")]
        [Tooltip("The speed to follow the Transform")]
        public float speed;

        [Token(Token = "0x4008171")]
        [FieldOffset(Offset = "0x24")]
        [Tooltip("The acceleration, smaller values means lazyer following")]
        public float acceleration;

        [Token(Token = "0x4008172")]
        [FieldOffset(Offset = "0x28")]
        [Tooltip("Matching target velocity")]
        [Range(0f, 1f)]
        public float matchVelocity;

        [Token(Token = "0x4008173")]
        [FieldOffset(Offset = "0x2C")]
        [Tooltip("gravity applied to the Body")]
        public float gravity;

        [Token(Token = "0x4008174")]
        [FieldOffset(Offset = "0x30")]
        private Vector3 delta;

        [Token(Token = "0x4008175")]
        [FieldOffset(Offset = "0x3C")]
        private Vector3 lazyPoint;

        [Token(Token = "0x4008176")]
        [FieldOffset(Offset = "0x48")]
        private Vector3 direction;

        [Token(Token = "0x4008177")]
        [FieldOffset(Offset = "0x54")]
        private Vector3 lastPosition;

        [Token(Token = "0x4008178")]
        [FieldOffset(Offset = "0x60")]
        private bool firstUpdate;

        [Token(Token = "0x60089D1")]
        [Address(RVA = "0x240CD00", Offset = "0x240B700", VA = "0x18240CD00")]
        public void Reset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089D1 token=0x60089D1 RVA=0x240CD00");
        }

        [Token(Token = "0x60089D2")]
        [Address(RVA = "0x240CF80", Offset = "0x240B980", VA = "0x18240CF80")]
        public void Update(IKSolverFullBodyBiped solver, float weight, float deltaTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089D2 token=0x60089D2 RVA=0x240CF80");
        }

        [Token(Token = "0x60089D3")]
        [Address(RVA = "0x240D5E0", Offset = "0x240BFE0", VA = "0x18240D5E0")]
        public Body()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089D3 token=0x60089D3 RVA=0x240D5E0");
        }
    }

    [Token(Token = "0x400816C")]
    [FieldOffset(Offset = "0x38")]
    [Tooltip("The array of Bodies")]
    public Body[] bodies;

    [Token(Token = "0x400816D")]
    [FieldOffset(Offset = "0x40")]
    [Tooltip("The array of OffsetLimits")]
    public OffsetLimits[] limits;

    [Token(Token = "0x60089CE")]
    [Address(RVA = "0x240C910", Offset = "0x240B310", VA = "0x18240C910")]
    public void ResetBodies()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089CE token=0x60089CE RVA=0x240C910");
    }

    [Token(Token = "0x60089CF")]
    [Address(RVA = "0x240CBF0", Offset = "0x240B5F0", VA = "0x18240CBF0", Slot = "4")]
    protected override void OnModifyOffset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089CF token=0x60089CF RVA=0x240CBF0");
    }

    [Token(Token = "0x60089D0")]
    [Address(RVA = "0xDFFFB0", Offset = "0xDFE9B0", VA = "0x180DFFFB0")]
    public Inertia()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089D0 token=0x60089D0 RVA=0xDFFFB0");
    }
}
