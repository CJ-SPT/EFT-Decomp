// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.FinalIK;

[Token(Token = "0x2001546")]
public class Recoil : OffsetModifier
{
    [Serializable]
    [Token(Token = "0x2001547")]
    public class RecoilOffset
    {
        [Serializable]
        [Token(Token = "0x2001548")]
        public class EffectorLink
        {
            [Token(Token = "0x40081AC")]
            [FieldOffset(Offset = "0x10")]
            [Tooltip("Type of the FBBIK effector to use")]
            public FullBodyBipedEffector effector;

            [Token(Token = "0x40081AD")]
            [FieldOffset(Offset = "0x14")]
            [Tooltip("Weight of using this effector")]
            public float weight;

            [Token(Token = "0x60089F9")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public EffectorLink()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089F9 token=0x60089F9 RVA=0x6C2000");
            }
        }

        [Token(Token = "0x40081A6")]
        [FieldOffset(Offset = "0x10")]
        [Tooltip("Offset vector for the associated effector when doing recoil.")]
        public Vector3 offset;

        [Token(Token = "0x40081A7")]
        [FieldOffset(Offset = "0x1C")]
        [Tooltip("When firing before the last recoil has faded, how much of the current recoil offset will be maintained?")]
        [Range(0f, 1f)]
        public float additivity;

        [Token(Token = "0x40081A8")]
        [FieldOffset(Offset = "0x20")]
        [Tooltip("Max additive recoil for automatic fire.")]
        public float maxAdditiveOffsetMag;

        [Token(Token = "0x40081A9")]
        [FieldOffset(Offset = "0x28")]
        [Tooltip("Linking this recoil offset to FBBIK effectors.")]
        public EffectorLink[] effectorLinks;

        [Token(Token = "0x40081AA")]
        [FieldOffset(Offset = "0x30")]
        private Vector3 additiveOffset;

        [Token(Token = "0x40081AB")]
        [FieldOffset(Offset = "0x3C")]
        private Vector3 lastOffset;

        [Token(Token = "0x60089F6")]
        [Address(RVA = "0x2410C40", Offset = "0x240F640", VA = "0x182410C40")]
        public void Start()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089F6 token=0x60089F6 RVA=0x2410C40");
        }

        [Token(Token = "0x60089F7")]
        [Address(RVA = "0x2410D80", Offset = "0x240F780", VA = "0x182410D80")]
        public void Apply(IKSolverFullBodyBiped solver, Quaternion rotation, float masterWeight, float length, float timeLeft)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089F7 token=0x60089F7 RVA=0x2410D80");
        }

        [Token(Token = "0x60089F8")]
        [Address(RVA = "0x24112E0", Offset = "0x240FCE0", VA = "0x1824112E0")]
        public RecoilOffset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089F8 token=0x60089F8 RVA=0x24112E0");
        }
    }

    [Serializable]
    [Token(Token = "0x2001549")]
    public enum Handedness
    {
        [Token(Token = "0x40081AF")]
        Right,

        [Token(Token = "0x40081B0")]
        Left,
    }

    [Token(Token = "0x4008191")]
    [FieldOffset(Offset = "0x38")]
    [Tooltip("Reference to the AimIK component. Optional, only used to getting the aiming direction.")]
    public AimIK aimIK;

    [Token(Token = "0x4008192")]
    [FieldOffset(Offset = "0x40")]
    [Tooltip("Which hand is holding the weapon?")]
    public Handedness handedness;

    [Token(Token = "0x4008193")]
    [FieldOffset(Offset = "0x44")]
    [Tooltip("Check for 2-handed weapons.")]
    public bool twoHanded;

    [Token(Token = "0x4008194")]
    [FieldOffset(Offset = "0x48")]
    [Tooltip("Weight curve for the recoil offsets. Recoil procedure is as long as this curve.")]
    public AnimationCurve recoilWeight;

    [Token(Token = "0x4008195")]
    [FieldOffset(Offset = "0x50")]
    [Tooltip("How much is the magnitude randomized each time Recoil is called?")]
    public float magnitudeRandom;

    [Token(Token = "0x4008196")]
    [FieldOffset(Offset = "0x54")]
    [Tooltip("How much is the rotation randomized each time Recoil is called?")]
    public Vector3 rotationRandom;

    [Token(Token = "0x4008197")]
    [FieldOffset(Offset = "0x60")]
    [Tooltip("Rotating the primary hand bone for the recoil (in local space).")]
    public Vector3 handRotationOffset;

    [Token(Token = "0x4008198")]
    [FieldOffset(Offset = "0x6C")]
    [Tooltip("Time of blending in another recoil when doing automatic fire.")]
    public float blendTime;

    [Token(Token = "0x4008199")]
    [FieldOffset(Offset = "0x70")]
    [Space(10f)]
    [Tooltip("FBBIK effector position offsets for the recoil (in aiming direction space).")]
    public RecoilOffset[] offsets;

    [Token(Token = "0x400819A")]
    [FieldOffset(Offset = "0x78")]
    [HideInInspector]
    public Quaternion rotationOffset;

    [Token(Token = "0x400819B")]
    [FieldOffset(Offset = "0x88")]
    private float magnitudeMlp;

    [Token(Token = "0x400819C")]
    [FieldOffset(Offset = "0x8C")]
    private float endTime;

    [Token(Token = "0x400819D")]
    [FieldOffset(Offset = "0x90")]
    private Quaternion handRotation;

    [Token(Token = "0x400819E")]
    [FieldOffset(Offset = "0xA0")]
    private Quaternion secondaryHandRelativeRotation;

    [Token(Token = "0x400819F")]
    [FieldOffset(Offset = "0xB0")]
    private Quaternion randomRotation;

    [Token(Token = "0x40081A0")]
    [FieldOffset(Offset = "0xC0")]
    private float length;

    [Token(Token = "0x40081A1")]
    [FieldOffset(Offset = "0xC4")]
    private bool initiated;

    [Token(Token = "0x40081A2")]
    [FieldOffset(Offset = "0xC8")]
    private float blendWeight;

    [Token(Token = "0x40081A3")]
    [FieldOffset(Offset = "0xCC")]
    private float w;

    [Token(Token = "0x40081A4")]
    [FieldOffset(Offset = "0xD0")]
    private Quaternion primaryHandRotation;

    [Token(Token = "0x40081A5")]
    [FieldOffset(Offset = "0xE0")]
    private bool handRotationsSet;

    [Token(Token = "0x17001422")]
    private IKEffector primaryHandEffector
    {
        [Token(Token = "0x60089F0")]
        [Address(RVA = "0x24107A0", Offset = "0x240F1A0", VA = "0x1824107A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089F0 token=0x60089F0 RVA=0x24107A0"); }
    }

    [Token(Token = "0x17001423")]
    private IKEffector secondaryHandEffector
    {
        [Token(Token = "0x60089F1")]
        [Address(RVA = "0x2410800", Offset = "0x240F200", VA = "0x182410800")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089F1 token=0x60089F1 RVA=0x2410800"); }
    }

    [Token(Token = "0x17001424")]
    private Transform primaryHand
    {
        [Token(Token = "0x60089F2")]
        [Address(RVA = "0x2410860", Offset = "0x240F260", VA = "0x182410860")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089F2 token=0x60089F2 RVA=0x2410860"); }
    }

    [Token(Token = "0x17001425")]
    private Transform secondaryHand
    {
        [Token(Token = "0x60089F3")]
        [Address(RVA = "0x24108D0", Offset = "0x240F2D0", VA = "0x1824108D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089F3 token=0x60089F3 RVA=0x24108D0"); }
    }

    [Token(Token = "0x60089EC")]
    [Address(RVA = "0x240EEE0", Offset = "0x240D8E0", VA = "0x18240EEE0")]
    public void SetHandRotations(Quaternion leftHandRotation, Quaternion rightHandRotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089EC token=0x60089EC RVA=0x240EEE0");
    }

    [Token(Token = "0x60089ED")]
    [Address(RVA = "0x240EF10", Offset = "0x240D910", VA = "0x18240EF10")]
    public void Fire(float magnitude)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089ED token=0x60089ED RVA=0x240EF10");
    }

    [Token(Token = "0x60089EE")]
    [Address(RVA = "0x240F340", Offset = "0x240DD40", VA = "0x18240F340", Slot = "4")]
    protected override void OnModifyOffset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089EE token=0x60089EE RVA=0x240F340");
    }

    [Token(Token = "0x60089EF")]
    [Address(RVA = "0x24103C0", Offset = "0x240EDC0", VA = "0x1824103C0")]
    private void AfterFBBIK()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089EF token=0x60089EF RVA=0x24103C0");
    }

    [Token(Token = "0x60089F4")]
    [Address(RVA = "0x2410940", Offset = "0x240F340", VA = "0x182410940", Slot = "6")]
    protected override void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089F4 token=0x60089F4 RVA=0x2410940");
    }

    [Token(Token = "0x60089F5")]
    [Address(RVA = "0x2410B50", Offset = "0x240F550", VA = "0x182410B50")]
    public Recoil()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089F5 token=0x60089F5 RVA=0x2410B50");
    }
}
