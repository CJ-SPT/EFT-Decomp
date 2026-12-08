// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion;

[Serializable]
[Token(Token = "0x20014AF")]
public class BipedReferences
{
    [Token(Token = "0x20014B0")]
    public struct AutoDetectParams
    {
        [Token(Token = "0x4007DAF")]
        [FieldOffset(Offset = "0x0")]
        public bool legsParentInSpine;

        [Token(Token = "0x4007DB0")]
        [FieldOffset(Offset = "0x1")]
        public bool includeEyes;

        [Token(Token = "0x170013AA")]
        public static AutoDetectParams Default
        {
            [Token(Token = "0x6008547")]
            [Address(RVA = "0x2382FD0", Offset = "0x23819D0", VA = "0x182382FD0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008547 token=0x6008547 RVA=0x2382FD0"); }
        }

        [Token(Token = "0x6008546")]
        [Address(RVA = "0x1C97160", Offset = "0x1C95B60", VA = "0x181C97160")]
        public AutoDetectParams(bool legsParentInSpine, bool includeEyes)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008546 token=0x6008546 RVA=0x1C97160");
        }
    }

    [Token(Token = "0x4007D9E")]
    [FieldOffset(Offset = "0x10")]
    public Transform root;

    [Token(Token = "0x4007D9F")]
    [FieldOffset(Offset = "0x18")]
    public Transform pelvis;

    [Token(Token = "0x4007DA0")]
    [FieldOffset(Offset = "0x20")]
    public Transform leftThigh;

    [Token(Token = "0x4007DA1")]
    [FieldOffset(Offset = "0x28")]
    public Transform leftCalf;

    [Token(Token = "0x4007DA2")]
    [FieldOffset(Offset = "0x30")]
    public Transform leftFoot;

    [Token(Token = "0x4007DA3")]
    [FieldOffset(Offset = "0x38")]
    public Transform rightThigh;

    [Token(Token = "0x4007DA4")]
    [FieldOffset(Offset = "0x40")]
    public Transform rightCalf;

    [Token(Token = "0x4007DA5")]
    [FieldOffset(Offset = "0x48")]
    public Transform rightFoot;

    [Token(Token = "0x4007DA6")]
    [FieldOffset(Offset = "0x50")]
    public Transform leftUpperArm;

    [Token(Token = "0x4007DA7")]
    [FieldOffset(Offset = "0x58")]
    public Transform leftForearm;

    [Token(Token = "0x4007DA8")]
    [FieldOffset(Offset = "0x60")]
    public Transform leftHand;

    [Token(Token = "0x4007DA9")]
    [FieldOffset(Offset = "0x68")]
    public Transform rightUpperArm;

    [Token(Token = "0x4007DAA")]
    [FieldOffset(Offset = "0x70")]
    public Transform rightForearm;

    [Token(Token = "0x4007DAB")]
    [FieldOffset(Offset = "0x78")]
    public Transform rightHand;

    [Token(Token = "0x4007DAC")]
    [FieldOffset(Offset = "0x80")]
    public Transform head;

    [Token(Token = "0x4007DAD")]
    [FieldOffset(Offset = "0x88")]
    public Transform[] spine;

    [Token(Token = "0x4007DAE")]
    [FieldOffset(Offset = "0x90")]
    public Transform[] eyes;

    [Token(Token = "0x170013A8")]
    public virtual bool isFilled
    {
        [Token(Token = "0x600852E")]
        [Address(RVA = "0x237BDF0", Offset = "0x237A7F0", VA = "0x18237BDF0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600852E token=0x600852E RVA=0x237BDF0"); }
    }

    [Token(Token = "0x170013A9")]
    public bool isEmpty
    {
        [Token(Token = "0x600852F")]
        [Address(RVA = "0x237C860", Offset = "0x237B260", VA = "0x18237C860")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600852F token=0x600852F RVA=0x237C860"); }
    }

    [Token(Token = "0x6008530")]
    [Address(RVA = "0x237C880", Offset = "0x237B280", VA = "0x18237C880", Slot = "5")]
    public virtual bool IsEmpty(bool includeRoot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008530 token=0x6008530 RVA=0x237C880");
    }

    [Token(Token = "0x6008531")]
    [Address(RVA = "0x237D350", Offset = "0x237BD50", VA = "0x18237D350", Slot = "6")]
    public virtual bool Contains(Transform t, bool ignoreRoot = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008531 token=0x6008531 RVA=0x237D350");
    }

    [Token(Token = "0x6008532")]
    [Address(RVA = "0x237E300", Offset = "0x237CD00", VA = "0x18237E300")]
    public static bool AutoDetectReferences(ref BipedReferences references, Transform root, AutoDetectParams autoDetectParams)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008532 token=0x6008532 RVA=0x237E300");
    }

    [Token(Token = "0x6008533")]
    [Address(RVA = "0x237E630", Offset = "0x237D030", VA = "0x18237E630")]
    public static void DetectReferencesByNaming(ref BipedReferences references, Transform root, AutoDetectParams autoDetectParams)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008533 token=0x6008533 RVA=0x237E630");
    }

    [Token(Token = "0x6008534")]
    [Address(RVA = "0x237F4C0", Offset = "0x237DEC0", VA = "0x18237F4C0")]
    public static void AssignHumanoidReferences(ref BipedReferences references, Animator animator, AutoDetectParams autoDetectParams)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008534 token=0x6008534 RVA=0x237F4C0");
    }

    [Token(Token = "0x6008535")]
    [Address(RVA = "0x237FF30", Offset = "0x237E930", VA = "0x18237FF30")]
    public static bool SetupError(BipedReferences references, ref string errorMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008535 token=0x6008535 RVA=0x237FF30");
    }

    [Token(Token = "0x6008536")]
    [Address(RVA = "0x23800B0", Offset = "0x237EAB0", VA = "0x1823800B0")]
    public static bool SetupWarning(BipedReferences references, ref string warningMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008536 token=0x6008536 RVA=0x23800B0");
    }

    [Token(Token = "0x6008537")]
    [Address(RVA = "0x23801A0", Offset = "0x237EBA0", VA = "0x1823801A0")]
    private static bool IsNeckBone(Transform bone, Transform leftUpperArm)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008537 token=0x6008537 RVA=0x23801A0");
    }

    [Token(Token = "0x6008538")]
    [Address(RVA = "0x23803A0", Offset = "0x237EDA0", VA = "0x1823803A0")]
    private static bool AddBoneToEyes(Transform bone, ref BipedReferences references, AutoDetectParams autoDetectParams)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008538 token=0x6008538 RVA=0x23803A0");
    }

    [Token(Token = "0x6008539")]
    [Address(RVA = "0x2380580", Offset = "0x237EF80", VA = "0x182380580")]
    private static bool AddBoneToSpine(Transform bone, ref BipedReferences references, AutoDetectParams autoDetectParams)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008539 token=0x6008539 RVA=0x2380580");
    }

    [Token(Token = "0x600853A")]
    [Address(RVA = "0x2380970", Offset = "0x237F370", VA = "0x182380970")]
    private static void DetectLimb(
        BipedNaming.BoneType boneType,
        BipedNaming.BoneSide boneSide,
        ref Transform firstBone,
        ref Transform secondBone,
        ref Transform lastBone,
        Transform[] transforms
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600853A token=0x600853A RVA=0x2380970");
    }

    [Token(Token = "0x600853B")]
    [Address(RVA = "0x2380C40", Offset = "0x237F640", VA = "0x182380C40")]
    private static void AddBoneToHierarchy(ref Transform[] bones, Transform transform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600853B token=0x600853B RVA=0x2380C40");
    }

    [Token(Token = "0x600853C")]
    [Address(RVA = "0x2380D90", Offset = "0x237F790", VA = "0x182380D90")]
    private static bool LimbError(Transform bone1, Transform bone2, Transform bone3, ref string errorMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600853C token=0x600853C RVA=0x2380D90");
    }

    [Token(Token = "0x600853D")]
    [Address(RVA = "0x23815C0", Offset = "0x237FFC0", VA = "0x1823815C0")]
    private static bool LimbWarning(Transform bone1, Transform bone2, Transform bone3, ref string warningMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600853D token=0x600853D RVA=0x23815C0");
    }

    [Token(Token = "0x600853E")]
    [Address(RVA = "0x2381AA0", Offset = "0x23804A0", VA = "0x182381AA0")]
    private static bool SpineError(BipedReferences references, ref string errorMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600853E token=0x600853E RVA=0x2381AA0");
    }

    [Token(Token = "0x600853F")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680")]
    private static bool SpineWarning(BipedReferences references, ref string warningMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600853F token=0x600853F RVA=0x6C3680");
    }

    [Token(Token = "0x6008540")]
    [Address(RVA = "0x2381F70", Offset = "0x2380970", VA = "0x182381F70")]
    private static bool EyesError(BipedReferences references, ref string errorMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008540 token=0x6008540 RVA=0x2381F70");
    }

    [Token(Token = "0x6008541")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680")]
    private static bool EyesWarning(BipedReferences references, ref string warningMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008541 token=0x6008541 RVA=0x6C3680");
    }

    [Token(Token = "0x6008542")]
    [Address(RVA = "0x2382240", Offset = "0x2380C40", VA = "0x182382240")]
    private static bool RootHeightWarning(BipedReferences references, ref string warningMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008542 token=0x6008542 RVA=0x2382240");
    }

    [Token(Token = "0x6008543")]
    [Address(RVA = "0x23827E0", Offset = "0x23811E0", VA = "0x1823827E0")]
    private static bool FacingAxisWarning(BipedReferences references, ref string warningMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008543 token=0x6008543 RVA=0x23827E0");
    }

    [Token(Token = "0x6008544")]
    [Address(RVA = "0x2382D50", Offset = "0x2381750", VA = "0x182382D50")]
    private static float GetVerticalOffset(Vector3 p1, Vector3 p2, Quaternion rotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008544 token=0x6008544 RVA=0x2382D50");
    }

    [Token(Token = "0x6008545")]
    [Address(RVA = "0x2382EC0", Offset = "0x23818C0", VA = "0x182382EC0")]
    public BipedReferences()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008545 token=0x6008545 RVA=0x2382EC0");
    }
}
