// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.FinalIK;

[Token(Token = "0x20014ED")]
public class FBBIKHeadEffector : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x20014EE")]
    public class BendBone
    {
        [Token(Token = "0x4007F3C")]
        [FieldOffset(Offset = "0x10")]
        [Tooltip("Assign spine and/or neck bones.")]
        public Transform transform;

        [Token(Token = "0x4007F3D")]
        [FieldOffset(Offset = "0x18")]
        [Tooltip("The weight of rotating this bone.")]
        [Range(0f, 1f)]
        public float weight;

        [Token(Token = "0x4007F3E")]
        [FieldOffset(Offset = "0x1C")]
        private Quaternion defaultLocalRotation;

        [Token(Token = "0x6008706")]
        [Address(RVA = "0x23B33F0", Offset = "0x23B1DF0", VA = "0x1823B33F0")]
        public BendBone()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008706 token=0x6008706 RVA=0x23B33F0");
        }

        [Token(Token = "0x6008707")]
        [Address(RVA = "0x23B3440", Offset = "0x23B1E40", VA = "0x1823B3440")]
        public BendBone(Transform transform, float weight)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008707 token=0x6008707 RVA=0x23B3440");
        }

        [Token(Token = "0x6008708")]
        [Address(RVA = "0x23B3500", Offset = "0x23B1F00", VA = "0x1823B3500")]
        public void StoreDefaultLocalState()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008708 token=0x6008708 RVA=0x23B3500");
        }

        [Token(Token = "0x6008709")]
        [Address(RVA = "0x23B35C0", Offset = "0x23B1FC0", VA = "0x1823B35C0")]
        public void FixTransforms()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008709 token=0x6008709 RVA=0x23B35C0");
        }
    }

    [Token(Token = "0x4007F0F")]
    [FieldOffset(Offset = "0x20")]
    [Tooltip("Reference to the FBBIK component.")]
    public FullBodyBipedIK ik;

    [Token(Token = "0x4007F10")]
    [FieldOffset(Offset = "0x28")]
    [LargeHeader("Position")]
    [Tooltip("Master weight for positioning the head.")]
    [Range(0f, 1f)]
    public float positionWeight;

    [Token(Token = "0x4007F11")]
    [FieldOffset(Offset = "0x2C")]
    [Tooltip("The weight of moving the body along with the head")]
    [Range(0f, 1f)]
    public float bodyWeight;

    [Token(Token = "0x4007F12")]
    [FieldOffset(Offset = "0x30")]
    [Tooltip("The weight of moving the thighs along with the head")]
    [Range(0f, 1f)]
    public float thighWeight;

    [Token(Token = "0x4007F13")]
    [FieldOffset(Offset = "0x34")]
    [LargeHeader("Rotation")]
    [Tooltip("The weight of rotating the head bone after solving")]
    [Range(0f, 1f)]
    public float rotationWeight;

    [Token(Token = "0x4007F14")]
    [FieldOffset(Offset = "0x38")]
    [Tooltip("Clamping the rotation of the body")]
    [Range(0f, 1f)]
    public float bodyClampWeight;

    [Token(Token = "0x4007F15")]
    [FieldOffset(Offset = "0x3C")]
    [Tooltip("Clamping the rotation of the head")]
    [Range(0f, 1f)]
    public float headClampWeight;

    [Token(Token = "0x4007F16")]
    [FieldOffset(Offset = "0x40")]
    [Tooltip(
        "The master weight of bending/twisting the spine to the rotation of the head effector. This is similar to CCD, but uses the rotation of the head effector not the position."
    )]
    [Range(0f, 1f)]
    public float bendWeight;

    [Token(Token = "0x4007F17")]
    [FieldOffset(Offset = "0x48")]
    [Tooltip("The bones to use for bending.")]
    public BendBone[] bendBones;

    [Token(Token = "0x4007F18")]
    [FieldOffset(Offset = "0x50")]
    [LargeHeader("CCD")]
    [Tooltip(
        "Optional. The master weight of the CCD (Cyclic Coordinate Descent) IK effect that bends the spine towards the head effector before FBBIK solves."
    )]
    [Range(0f, 1f)]
    public float CCDWeight;

    [Token(Token = "0x4007F19")]
    [FieldOffset(Offset = "0x54")]
    [Tooltip("The weight of rolling the bones in towards the target")]
    [Range(0f, 1f)]
    public float roll;

    [Token(Token = "0x4007F1A")]
    [FieldOffset(Offset = "0x58")]
    [Tooltip("Smoothing the CCD effect.")]
    [Range(0f, 1000f)]
    public float damper;

    [Token(Token = "0x4007F1B")]
    [FieldOffset(Offset = "0x60")]
    [Tooltip("Bones to use for the CCD pass. Assign spine and/or neck bones.")]
    public Transform[] CCDBones;

    [Token(Token = "0x4007F1C")]
    [FieldOffset(Offset = "0x68")]
    [LargeHeader("Stretching")]
    [Tooltip(
        "Stretching the spine/neck to help reach the target. This is useful for making sure the head stays locked relative to the VR headset. NB! Stretching is done after FBBIK has solved so if you have the hand effectors pinned and spine bones included in the 'Stretch Bones', the hands might become offset from their target positions."
    )]
    [Range(0f, 1f)]
    public float postStretchWeight;

    [Token(Token = "0x4007F1D")]
    [FieldOffset(Offset = "0x6C")]
    [Tooltip("Stretch magnitude limit.")]
    public float maxStretch;

    [Token(Token = "0x4007F1E")]
    [FieldOffset(Offset = "0x70")]
    [Tooltip("If > 0, dampers the stretching effect.")]
    public float stretchDamper;

    [Token(Token = "0x4007F1F")]
    [FieldOffset(Offset = "0x74")]
    [Tooltip(
        "If true, will fix head position to this Transform no matter what. Good for making sure the head will not budge away from the VR headset"
    )]
    public bool fixHead;

    [Token(Token = "0x4007F20")]
    [FieldOffset(Offset = "0x78")]
    [Tooltip("Bones to use for stretching. The more bones you add, the less noticable the effect.")]
    public Transform[] stretchBones;

    [Token(Token = "0x4007F21")]
    [FieldOffset(Offset = "0x80")]
    [LargeHeader("Chest Direction")]
    public Vector3 chestDirection;

    [Token(Token = "0x4007F22")]
    [FieldOffset(Offset = "0x8C")]
    [Range(0f, 1f)]
    public float chestDirectionWeight;

    [Token(Token = "0x4007F23")]
    [FieldOffset(Offset = "0x90")]
    public Transform[] chestBones;

    [Token(Token = "0x4007F24")]
    [FieldOffset(Offset = "0x98")]
    public IKSolver.UpdateDelegate OnPostHeadEffectorFK;

    [Token(Token = "0x4007F25")]
    [FieldOffset(Offset = "0xA0")]
    private Vector3 offset;

    [Token(Token = "0x4007F26")]
    [FieldOffset(Offset = "0xAC")]
    private Vector3 headToBody;

    [Token(Token = "0x4007F27")]
    [FieldOffset(Offset = "0xB8")]
    private Vector3 shoulderCenterToHead;

    [Token(Token = "0x4007F28")]
    [FieldOffset(Offset = "0xC4")]
    private Vector3 headToLeftThigh;

    [Token(Token = "0x4007F29")]
    [FieldOffset(Offset = "0xD0")]
    private Vector3 headToRightThigh;

    [Token(Token = "0x4007F2A")]
    [FieldOffset(Offset = "0xDC")]
    private Vector3 leftShoulderPos;

    [Token(Token = "0x4007F2B")]
    [FieldOffset(Offset = "0xE8")]
    private Vector3 rightShoulderPos;

    [Token(Token = "0x4007F2C")]
    [FieldOffset(Offset = "0xF4")]
    private float shoulderDist;

    [Token(Token = "0x4007F2D")]
    [FieldOffset(Offset = "0xF8")]
    private float leftShoulderDist;

    [Token(Token = "0x4007F2E")]
    [FieldOffset(Offset = "0xFC")]
    private float rightShoulderDist;

    [Token(Token = "0x4007F2F")]
    [FieldOffset(Offset = "0x100")]
    private Quaternion chestRotation;

    [Token(Token = "0x4007F30")]
    [FieldOffset(Offset = "0x110")]
    private Quaternion headRotationRelativeToRoot;

    [Token(Token = "0x4007F31")]
    [FieldOffset(Offset = "0x120")]
    private Quaternion[] ccdDefaultLocalRotations;

    [Token(Token = "0x4007F32")]
    [FieldOffset(Offset = "0x128")]
    private Vector3 headLocalPosition;

    [Token(Token = "0x4007F33")]
    [FieldOffset(Offset = "0x134")]
    private Quaternion headLocalRotation;

    [Token(Token = "0x4007F34")]
    [FieldOffset(Offset = "0x148")]
    private Vector3[] stretchLocalPositions;

    [Token(Token = "0x4007F35")]
    [FieldOffset(Offset = "0x150")]
    private Quaternion[] stretchLocalRotations;

    [Token(Token = "0x4007F36")]
    [FieldOffset(Offset = "0x158")]
    private Vector3[] chestLocalPositions;

    [Token(Token = "0x4007F37")]
    [FieldOffset(Offset = "0x160")]
    private Quaternion[] chestLocalRotations;

    [Token(Token = "0x4007F38")]
    [FieldOffset(Offset = "0x168")]
    private int bendBonesCount;

    [Token(Token = "0x4007F39")]
    [FieldOffset(Offset = "0x16C")]
    private int ccdBonesCount;

    [Token(Token = "0x4007F3A")]
    [FieldOffset(Offset = "0x170")]
    private int stretchBonesCount;

    [Token(Token = "0x4007F3B")]
    [FieldOffset(Offset = "0x174")]
    private int chestBonesCount;

    [Token(Token = "0x60086F8")]
    [Address(RVA = "0x23ACA70", Offset = "0x23AB470", VA = "0x1823ACA70")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060086F8 token=0x60086F8 RVA=0x23ACA70");
    }

    [Token(Token = "0x60086F9")]
    [Address(RVA = "0x23AD380", Offset = "0x23ABD80", VA = "0x1823AD380")]
    private void OnStoreDefaultLocalState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060086F9 token=0x60086F9 RVA=0x23AD380");
    }

    [Token(Token = "0x60086FA")]
    [Address(RVA = "0x23ADD20", Offset = "0x23AC720", VA = "0x1823ADD20")]
    private void OnFixTransforms()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060086FA token=0x60086FA RVA=0x23ADD20");
    }

    [Token(Token = "0x60086FB")]
    [Address(RVA = "0x23AE740", Offset = "0x23AD140", VA = "0x1823AE740")]
    private void OnPreRead()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060086FB token=0x60086FB RVA=0x23AE740");
    }

    [Token(Token = "0x60086FC")]
    [Address(RVA = "0x23AF0B0", Offset = "0x23ADAB0", VA = "0x1823AF0B0")]
    private void SpineBend()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060086FC token=0x60086FC RVA=0x23AF0B0");
    }

    [Token(Token = "0x60086FD")]
    [Address(RVA = "0x23AF9A0", Offset = "0x23AE3A0", VA = "0x1823AF9A0")]
    private void CCDPass()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060086FD token=0x60086FD RVA=0x23AF9A0");
    }

    [Token(Token = "0x60086FE")]
    [Address(RVA = "0x23B03E0", Offset = "0x23AEDE0", VA = "0x1823B03E0")]
    private void Iterate(int iteration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060086FE token=0x60086FE RVA=0x23B03E0");
    }

    [Token(Token = "0x60086FF")]
    [Address(RVA = "0x23B1260", Offset = "0x23AFC60", VA = "0x1823B1260")]
    private void OnPostUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060086FF token=0x60086FF RVA=0x23B1260");
    }

    [Token(Token = "0x6008700")]
    [Address(RVA = "0x23B18A0", Offset = "0x23B02A0", VA = "0x1823B18A0")]
    private void ChestDirection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008700 token=0x6008700 RVA=0x23B18A0");
    }

    [Token(Token = "0x6008701")]
    [Address(RVA = "0x23B1EA0", Offset = "0x23B08A0", VA = "0x1823B1EA0")]
    private void PostStretching()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008701 token=0x6008701 RVA=0x23B1EA0");
    }

    [Token(Token = "0x6008702")]
    [Address(RVA = "0x23B2630", Offset = "0x23B1030", VA = "0x1823B2630")]
    private void LerpSolverPosition(IKEffector effector, Vector3 position, float weight, Vector3 offset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008702 token=0x6008702 RVA=0x23B2630");
    }

    [Token(Token = "0x6008703")]
    [Address(RVA = "0x23B27A0", Offset = "0x23B11A0", VA = "0x1823B27A0")]
    private void Solve(ref Vector3 pos1, ref Vector3 pos2, float nominalDistance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008703 token=0x6008703 RVA=0x23B27A0");
    }

    [Token(Token = "0x6008704")]
    [Address(RVA = "0x23B2960", Offset = "0x23B1360", VA = "0x1823B2960")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008704 token=0x6008704 RVA=0x23B2960");
    }

    [Token(Token = "0x6008705")]
    [Address(RVA = "0x23B2FB0", Offset = "0x23B19B0", VA = "0x1823B2FB0")]
    public FBBIKHeadEffector()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008705 token=0x6008705 RVA=0x23B2FB0");
    }
}
