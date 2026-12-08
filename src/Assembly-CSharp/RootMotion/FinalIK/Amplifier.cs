// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.FinalIK;

[Token(Token = "0x2001534")]
public class Amplifier : OffsetModifier
{
    [Serializable]
    [Token(Token = "0x2001535")]
    public class Body
    {
        [Serializable]
        [Token(Token = "0x2001536")]
        public class EffectorLink
        {
            [Token(Token = "0x4008145")]
            [FieldOffset(Offset = "0x10")]
            [Tooltip("Type of the FBBIK effector to use")]
            public FullBodyBipedEffector effector;

            [Token(Token = "0x4008146")]
            [FieldOffset(Offset = "0x14")]
            [Tooltip("Weight of using this effector")]
            public float weight;

            [Token(Token = "0x60089AA")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public EffectorLink()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089AA token=0x60089AA RVA=0x6C2000");
            }
        }

        [Token(Token = "0x400813C")]
        [FieldOffset(Offset = "0x10")]
        [Tooltip("The Transform that's motion we are reading.")]
        public Transform transform;

        [Token(Token = "0x400813D")]
        [FieldOffset(Offset = "0x18")]
        [Tooltip("Amplify the 'transform's' position relative to this Transform.")]
        public Transform relativeTo;

        [Token(Token = "0x400813E")]
        [FieldOffset(Offset = "0x20")]
        [Tooltip("Linking the body to effectors. One Body can be used to offset more than one effector.")]
        public EffectorLink[] effectorLinks;

        [Token(Token = "0x400813F")]
        [FieldOffset(Offset = "0x28")]
        [Tooltip("Amplification magnitude along the up axis of the character.")]
        public float verticalWeight;

        [Token(Token = "0x4008140")]
        [FieldOffset(Offset = "0x2C")]
        [Tooltip("Amplification magnitude along the horizontal axes of the character.")]
        public float horizontalWeight;

        [Token(Token = "0x4008141")]
        [FieldOffset(Offset = "0x30")]
        [Tooltip("Speed of the amplifier. 0 means instant.")]
        public float speed;

        [Token(Token = "0x4008142")]
        [FieldOffset(Offset = "0x34")]
        private Vector3 lastRelativePos;

        [Token(Token = "0x4008143")]
        [FieldOffset(Offset = "0x40")]
        private Vector3 smoothDelta;

        [Token(Token = "0x4008144")]
        [FieldOffset(Offset = "0x4C")]
        private bool firstUpdate;

        [Token(Token = "0x60089A7")]
        [Address(RVA = "0x240A120", Offset = "0x2408B20", VA = "0x18240A120")]
        public void Update(IKSolverFullBodyBiped solver, float w, float deltaTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089A7 token=0x60089A7 RVA=0x240A120");
        }

        [Token(Token = "0x60089A8")]
        [Address(RVA = "0x240A870", Offset = "0x2409270", VA = "0x18240A870")]
        private static Vector3 Multiply(Vector3 v1, Vector3 v2)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089A8 token=0x60089A8 RVA=0x240A870");
        }

        [Token(Token = "0x60089A9")]
        [Address(RVA = "0x240A8B0", Offset = "0x24092B0", VA = "0x18240A8B0")]
        public Body()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089A9 token=0x60089A9 RVA=0x240A8B0");
        }
    }

    [Token(Token = "0x400813B")]
    [FieldOffset(Offset = "0x38")]
    [Tooltip("The amplified bodies.")]
    public Body[] bodies;

    [Token(Token = "0x60089A5")]
    [Address(RVA = "0x2409F80", Offset = "0x2408980", VA = "0x182409F80", Slot = "4")]
    protected override void OnModifyOffset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089A5 token=0x60089A5 RVA=0x2409F80");
    }

    [Token(Token = "0x60089A6")]
    [Address(RVA = "0xDFFFB0", Offset = "0xDFE9B0", VA = "0x180DFFFB0")]
    public Amplifier()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089A6 token=0x60089A6 RVA=0xDFFFB0");
    }
}
