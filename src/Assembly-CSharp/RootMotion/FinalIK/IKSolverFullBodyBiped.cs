// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.FinalIK;

[Serializable]
[Token(Token = "0x2001507")]
public class IKSolverFullBodyBiped : IKSolverFullBody
{
    [Token(Token = "0x400801A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    public Transform rootNode;

    [Token(Token = "0x400801B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [Range(0f, 1f)]
    public float spineStiffness;

    [Token(Token = "0x400801C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE4")]
    [Range(-1f, 1f)]
    public float pullBodyVertical;

    [Token(Token = "0x400801D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [Range(-1f, 1f)]
    public float pullBodyHorizontal;

    [Token(Token = "0x400801E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xEC")]
    [CompilerGenerated]
    private Vector3 pullBodyOffset__BackingField;

    [Token(Token = "0x400801F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    private Vector3 offset;

    [Token(Token = "0x170013DD")]
    public IKEffector bodyEffector
    {
        [Token(Token = "0x60087FD")]
        [Address(RVA = "0x23D8FC0", Offset = "0x23D79C0", VA = "0x1823D8FC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087FD token=0x60087FD RVA=0x23D8FC0"); }
    }

    [Token(Token = "0x170013DE")]
    public IKEffector leftShoulderEffector
    {
        [Token(Token = "0x60087FE")]
        [Address(RVA = "0x23D8FF0", Offset = "0x23D79F0", VA = "0x1823D8FF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087FE token=0x60087FE RVA=0x23D8FF0"); }
    }

    [Token(Token = "0x170013DF")]
    public IKEffector rightShoulderEffector
    {
        [Token(Token = "0x60087FF")]
        [Address(RVA = "0x23D9020", Offset = "0x23D7A20", VA = "0x1823D9020")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087FF token=0x60087FF RVA=0x23D9020"); }
    }

    [Token(Token = "0x170013E0")]
    public IKEffector leftThighEffector
    {
        [Token(Token = "0x6008800")]
        [Address(RVA = "0x23D9050", Offset = "0x23D7A50", VA = "0x1823D9050")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008800 token=0x6008800 RVA=0x23D9050"); }
    }

    [Token(Token = "0x170013E1")]
    public IKEffector rightThighEffector
    {
        [Token(Token = "0x6008801")]
        [Address(RVA = "0x23D9080", Offset = "0x23D7A80", VA = "0x1823D9080")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008801 token=0x6008801 RVA=0x23D9080"); }
    }

    [Token(Token = "0x170013E2")]
    public IKEffector leftHandEffector
    {
        [Token(Token = "0x6008802")]
        [Address(RVA = "0x23D90B0", Offset = "0x23D7AB0", VA = "0x1823D90B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008802 token=0x6008802 RVA=0x23D90B0"); }
    }

    [Token(Token = "0x170013E3")]
    public IKEffector rightHandEffector
    {
        [Token(Token = "0x6008803")]
        [Address(RVA = "0x23D90E0", Offset = "0x23D7AE0", VA = "0x1823D90E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008803 token=0x6008803 RVA=0x23D90E0"); }
    }

    [Token(Token = "0x170013E4")]
    public IKEffector leftFootEffector
    {
        [Token(Token = "0x6008804")]
        [Address(RVA = "0x23D9110", Offset = "0x23D7B10", VA = "0x1823D9110")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008804 token=0x6008804 RVA=0x23D9110"); }
    }

    [Token(Token = "0x170013E5")]
    public IKEffector rightFootEffector
    {
        [Token(Token = "0x6008805")]
        [Address(RVA = "0x23D9140", Offset = "0x23D7B40", VA = "0x1823D9140")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008805 token=0x6008805 RVA=0x23D9140"); }
    }

    [Token(Token = "0x170013E6")]
    public FBIKChain leftArmChain
    {
        [Token(Token = "0x6008806")]
        [Address(RVA = "0x23D9170", Offset = "0x23D7B70", VA = "0x1823D9170")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008806 token=0x6008806 RVA=0x23D9170"); }
    }

    [Token(Token = "0x170013E7")]
    public FBIKChain rightArmChain
    {
        [Token(Token = "0x6008807")]
        [Address(RVA = "0x23D91A0", Offset = "0x23D7BA0", VA = "0x1823D91A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008807 token=0x6008807 RVA=0x23D91A0"); }
    }

    [Token(Token = "0x170013E8")]
    public FBIKChain leftLegChain
    {
        [Token(Token = "0x6008808")]
        [Address(RVA = "0x23D91D0", Offset = "0x23D7BD0", VA = "0x1823D91D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008808 token=0x6008808 RVA=0x23D91D0"); }
    }

    [Token(Token = "0x170013E9")]
    public FBIKChain rightLegChain
    {
        [Token(Token = "0x6008809")]
        [Address(RVA = "0x23D9200", Offset = "0x23D7C00", VA = "0x1823D9200")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008809 token=0x6008809 RVA=0x23D9200"); }
    }

    [Token(Token = "0x170013EA")]
    public IKMappingLimb leftArmMapping
    {
        [Token(Token = "0x600880A")]
        [Address(RVA = "0x23D9230", Offset = "0x23D7C30", VA = "0x1823D9230")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600880A token=0x600880A RVA=0x23D9230"); }
    }

    [Token(Token = "0x170013EB")]
    public IKMappingLimb rightArmMapping
    {
        [Token(Token = "0x600880B")]
        [Address(RVA = "0x23D9260", Offset = "0x23D7C60", VA = "0x1823D9260")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600880B token=0x600880B RVA=0x23D9260"); }
    }

    [Token(Token = "0x170013EC")]
    public IKMappingLimb leftLegMapping
    {
        [Token(Token = "0x600880C")]
        [Address(RVA = "0x23D9290", Offset = "0x23D7C90", VA = "0x1823D9290")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600880C token=0x600880C RVA=0x23D9290"); }
    }

    [Token(Token = "0x170013ED")]
    public IKMappingLimb rightLegMapping
    {
        [Token(Token = "0x600880D")]
        [Address(RVA = "0x23D92C0", Offset = "0x23D7CC0", VA = "0x1823D92C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600880D token=0x600880D RVA=0x23D92C0"); }
    }

    [Token(Token = "0x170013EE")]
    public IKMappingBone headMapping
    {
        [Token(Token = "0x600880E")]
        [Address(RVA = "0x1173410", Offset = "0x1171E10", VA = "0x181173410")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600880E token=0x600880E RVA=0x1173410"); }
    }

    [Token(Token = "0x170013EF")]
    public Vector3 pullBodyOffset
    {
        [Token(Token = "0x600881E")]
        [Address(RVA = "0x72C6C0", Offset = "0x72B0C0", VA = "0x18072C6C0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600881E token=0x600881E RVA=0x72C6C0"); }
        [Token(Token = "0x600881F")]
        [Address(RVA = "0x72C6E0", Offset = "0x72B0E0", VA = "0x18072C6E0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600881F token=0x600881F RVA=0x72C6E0"); }
    }

    [Token(Token = "0x600880F")]
    [Address(RVA = "0x23D92F0", Offset = "0x23D7CF0", VA = "0x1823D92F0")]
    public void SetChainWeights(FullBodyBipedChain c, float pull, float reach = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600880F token=0x600880F RVA=0x23D92F0");
    }

    [Token(Token = "0x6008810")]
    [Address(RVA = "0x23D9360", Offset = "0x23D7D60", VA = "0x1823D9360")]
    public void SetEffectorWeights(FullBodyBipedEffector effector, float positionWeight, float rotationWeight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008810 token=0x6008810 RVA=0x23D9360");
    }

    [Token(Token = "0x6008811")]
    [Address(RVA = "0x23D9410", Offset = "0x23D7E10", VA = "0x1823D9410")]
    public FBIKChain GetChain(FullBodyBipedChain c)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008811 token=0x6008811 RVA=0x23D9410");
    }

    [Token(Token = "0x6008812")]
    [Address(RVA = "0x23D94A0", Offset = "0x23D7EA0", VA = "0x1823D94A0")]
    public FBIKChain GetChain(FullBodyBipedEffector effector)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008812 token=0x6008812 RVA=0x23D94A0");
    }

    [Token(Token = "0x6008813")]
    [Address(RVA = "0x23D9590", Offset = "0x23D7F90", VA = "0x1823D9590")]
    public IKEffector GetEffector(FullBodyBipedEffector effector)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008813 token=0x6008813 RVA=0x23D9590");
    }

    [Token(Token = "0x6008814")]
    [Address(RVA = "0x23D96F0", Offset = "0x23D80F0", VA = "0x1823D96F0")]
    public IKEffector GetEndEffector(FullBodyBipedChain c)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008814 token=0x6008814 RVA=0x23D96F0");
    }

    [Token(Token = "0x6008815")]
    [Address(RVA = "0x23D9780", Offset = "0x23D8180", VA = "0x1823D9780")]
    public IKMappingLimb GetLimbMapping(FullBodyBipedChain chain)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008815 token=0x6008815 RVA=0x23D9780");
    }

    [Token(Token = "0x6008816")]
    [Address(RVA = "0x23D9820", Offset = "0x23D8220", VA = "0x1823D9820")]
    public IKMappingLimb GetLimbMapping(FullBodyBipedEffector effector)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008816 token=0x6008816 RVA=0x23D9820");
    }

    [Token(Token = "0x6008817")]
    [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
    public IKMappingSpine GetSpineMapping()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008817 token=0x6008817 RVA=0x6F3AD0");
    }

    [Token(Token = "0x6008818")]
    [Address(RVA = "0x1173410", Offset = "0x1171E10", VA = "0x181173410")]
    public IKMappingBone GetHeadMapping()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008818 token=0x6008818 RVA=0x1173410");
    }

    [Token(Token = "0x6008819")]
    [Address(RVA = "0x23D9910", Offset = "0x23D8310", VA = "0x1823D9910")]
    public IKConstraintBend GetBendConstraint(FullBodyBipedChain limb)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008819 token=0x6008819 RVA=0x23D9910");
    }

    [Token(Token = "0x600881A")]
    [Address(RVA = "0x23D99A0", Offset = "0x23D83A0", VA = "0x1823D99A0", Slot = "4")]
    public override bool IsValid(ref string message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600881A token=0x600881A RVA=0x23D99A0");
    }

    [Token(Token = "0x600881B")]
    [Address(RVA = "0x23D9CB0", Offset = "0x23D86B0", VA = "0x1823D9CB0")]
    public void SetToReferences(BipedReferences references, [Optional] Transform rootNode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600881B token=0x600881B RVA=0x23D9CB0");
    }

    [Token(Token = "0x600881C")]
    [Address(RVA = "0x23DBDA0", Offset = "0x23DA7A0", VA = "0x1823DBDA0")]
    public static Transform DetectRootNodeBone(BipedReferences references)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600881C token=0x600881C RVA=0x23DBDA0");
    }

    [Token(Token = "0x600881D")]
    [Address(RVA = "0x23DC5A0", Offset = "0x23DAFA0", VA = "0x1823DC5A0")]
    public void SetLimbOrientations(BipedLimbOrientations o)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600881D token=0x600881D RVA=0x23DC5A0");
    }

    [Token(Token = "0x6008820")]
    [Address(RVA = "0x23DC610", Offset = "0x23DB010", VA = "0x1823DC610")]
    private void SetLimbOrientation(FullBodyBipedChain chain, BipedLimbOrientations.LimbOrientation limbOrientation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008820 token=0x6008820 RVA=0x23DC610");
    }

    [Token(Token = "0x6008821")]
    [Address(RVA = "0x23DC8A0", Offset = "0x23DB2A0", VA = "0x1823DC8A0")]
    private static Transform GetLeftClavicle(BipedReferences references)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008821 token=0x6008821 RVA=0x23DC8A0");
    }

    [Token(Token = "0x6008822")]
    [Address(RVA = "0x23DC9C0", Offset = "0x23DB3C0", VA = "0x1823DC9C0")]
    private static Transform GetRightClavicle(BipedReferences references)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008822 token=0x6008822 RVA=0x23DC9C0");
    }

    [Token(Token = "0x6008823")]
    [Address(RVA = "0x23DCAE0", Offset = "0x23DB4E0", VA = "0x1823DCAE0")]
    private static bool Contains(Transform[] array, Transform transform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008823 token=0x6008823 RVA=0x23DCAE0");
    }

    [Token(Token = "0x6008824")]
    [Address(RVA = "0x23DCC50", Offset = "0x23DB650", VA = "0x1823DCC50", Slot = "12")]
    protected override void ReadPose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008824 token=0x6008824 RVA=0x23DCC50");
    }

    [Token(Token = "0x6008825")]
    [Address(RVA = "0x23DCF40", Offset = "0x23DB940", VA = "0x1823DCF40")]
    private void PullBody()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008825 token=0x6008825 RVA=0x23DCF40");
    }

    [Token(Token = "0x6008826")]
    [Address(RVA = "0x23DD120", Offset = "0x23DBB20", VA = "0x1823DD120")]
    private Vector3 GetBodyOffset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008826 token=0x6008826 RVA=0x23DD120");
    }

    [Token(Token = "0x6008827")]
    [Address(RVA = "0x23DD3F0", Offset = "0x23DBDF0", VA = "0x1823DD3F0")]
    private Vector3 GetHandBodyPull(IKEffector effector, FBIKChain arm, Vector3 offset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008827 token=0x6008827 RVA=0x23DD3F0");
    }

    [Token(Token = "0x6008828")]
    [Address(RVA = "0x23DD6F0", Offset = "0x23DC0F0", VA = "0x1823DD6F0", Slot = "14")]
    protected override void ApplyBendConstraints()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008828 token=0x6008828 RVA=0x23DD6F0");
    }

    [Token(Token = "0x6008829")]
    [Address(RVA = "0x23DDB90", Offset = "0x23DC590", VA = "0x1823DDB90", Slot = "15")]
    protected override void WritePose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008829 token=0x6008829 RVA=0x23DDB90");
    }

    [Token(Token = "0x600882A")]
    [Address(RVA = "0x23DDE70", Offset = "0x23DC870", VA = "0x1823DDE70")]
    public IKSolverFullBodyBiped()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600882A token=0x600882A RVA=0x23DDE70");
    }
}
