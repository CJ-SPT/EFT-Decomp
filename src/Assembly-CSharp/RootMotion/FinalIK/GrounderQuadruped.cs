// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.FinalIK;

[Token(Token = "0x20014DB")]
[HelpURL("http://www.root-motion.com/finalikdox/html/page11.html")]
[AddComponentMenu("Scripts/RootMotion.FinalIK/Grounder/Grounder Quadruped")]
public class GrounderQuadruped : Grounder
{
    [Token(Token = "0x20014DC")]
    public struct Foot
    {
        [Token(Token = "0x4007EC4")]
        [FieldOffset(Offset = "0x0")]
        public IKSolver solver;

        [Token(Token = "0x4007EC5")]
        [FieldOffset(Offset = "0x8")]
        public Transform transform;

        [Token(Token = "0x4007EC6")]
        [FieldOffset(Offset = "0x10")]
        public Quaternion rotation;

        [Token(Token = "0x4007EC7")]
        [FieldOffset(Offset = "0x20")]
        public Grounding.Leg leg;

        [Token(Token = "0x600866C")]
        [Address(RVA = "0x23A2E40", Offset = "0x23A1840", VA = "0x1823A2E40")]
        public Foot(IKSolver solver, Transform transform)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600866C token=0x600866C RVA=0x23A2E40");
        }
    }

    [Token(Token = "0x4007EA8")]
    [FieldOffset(Offset = "0x48")]
    [Tooltip("The Grounding solver for the forelegs.")]
    public Grounding forelegSolver;

    [Token(Token = "0x4007EA9")]
    [FieldOffset(Offset = "0x50")]
    [Tooltip("The weight of rotating the character root to the ground angle (range: 0 - 1).")]
    [Range(0f, 1f)]
    public float rootRotationWeight;

    [Token(Token = "0x4007EAA")]
    [FieldOffset(Offset = "0x54")]
    [Tooltip("The maximum angle of rotating the quadruped downwards (going downhill, range: -90 - 0).")]
    [Range(-90f, 0f)]
    public float minRootRotation;

    [Token(Token = "0x4007EAB")]
    [FieldOffset(Offset = "0x58")]
    [Tooltip("The maximum angle of rotating the quadruped upwards (going uphill, range: 0 - 90).")]
    [Range(0f, 90f)]
    public float maxRootRotation;

    [Token(Token = "0x4007EAC")]
    [FieldOffset(Offset = "0x5C")]
    [Tooltip("The speed of interpolating the character root rotation (range: 0 - inf).")]
    public float rootRotationSpeed;

    [Token(Token = "0x4007EAD")]
    [FieldOffset(Offset = "0x60")]
    [Tooltip("The maximum IK offset for the legs (range: 0 - inf).")]
    public float maxLegOffset;

    [Token(Token = "0x4007EAE")]
    [FieldOffset(Offset = "0x64")]
    [Tooltip("The maximum IK offset for the forelegs (range: 0 - inf).")]
    public float maxForeLegOffset;

    [Token(Token = "0x4007EAF")]
    [FieldOffset(Offset = "0x68")]
    [Tooltip("The weight of maintaining the head's rotation as it was before solving the Grounding (range: 0 - 1).")]
    [Range(0f, 1f)]
    public float maintainHeadRotationWeight;

    [Token(Token = "0x4007EB0")]
    [FieldOffset(Offset = "0x70")]
    [Tooltip("The root Transform of the character, with the rigidbody and the collider.")]
    public Transform characterRoot;

    [Token(Token = "0x4007EB1")]
    [FieldOffset(Offset = "0x78")]
    [Tooltip("The pelvis transform. Common ancestor of both legs and the spine.")]
    public Transform pelvis;

    [Token(Token = "0x4007EB2")]
    [FieldOffset(Offset = "0x80")]
    [Tooltip("The last bone in the spine that is the common parent for both forelegs.")]
    public Transform lastSpineBone;

    [Token(Token = "0x4007EB3")]
    [FieldOffset(Offset = "0x88")]
    [Tooltip("The head (optional, if you intend to maintain it's rotation).")]
    public Transform head;

    [Token(Token = "0x4007EB4")]
    [FieldOffset(Offset = "0x90")]
    public IK[] legs;

    [Token(Token = "0x4007EB5")]
    [FieldOffset(Offset = "0x98")]
    public IK[] forelegs;

    [Token(Token = "0x4007EB6")]
    [FieldOffset(Offset = "0xA0")]
    [HideInInspector]
    public Vector3 gravity;

    [Token(Token = "0x4007EB7")]
    [FieldOffset(Offset = "0xB0")]
    private Foot[] feet;

    [Token(Token = "0x4007EB8")]
    [FieldOffset(Offset = "0xB8")]
    private Vector3 animatedPelvisLocalPosition;

    [Token(Token = "0x4007EB9")]
    [FieldOffset(Offset = "0xC4")]
    private Quaternion animatedPelvisLocalRotation;

    [Token(Token = "0x4007EBA")]
    [FieldOffset(Offset = "0xD4")]
    private Quaternion animatedHeadLocalRotation;

    [Token(Token = "0x4007EBB")]
    [FieldOffset(Offset = "0xE4")]
    private Vector3 solvedPelvisLocalPosition;

    [Token(Token = "0x4007EBC")]
    [FieldOffset(Offset = "0xF0")]
    private Quaternion solvedPelvisLocalRotation;

    [Token(Token = "0x4007EBD")]
    [FieldOffset(Offset = "0x100")]
    private Quaternion solvedHeadLocalRotation;

    [Token(Token = "0x4007EBE")]
    [FieldOffset(Offset = "0x110")]
    private int solvedFeet;

    [Token(Token = "0x4007EBF")]
    [FieldOffset(Offset = "0x114")]
    private bool solved;

    [Token(Token = "0x4007EC0")]
    [FieldOffset(Offset = "0x118")]
    private float angle;

    [Token(Token = "0x4007EC1")]
    [FieldOffset(Offset = "0x120")]
    private Transform forefeetRoot;

    [Token(Token = "0x4007EC2")]
    [FieldOffset(Offset = "0x128")]
    private Quaternion headRotation;

    [Token(Token = "0x4007EC3")]
    [FieldOffset(Offset = "0x138")]
    private float lastWeight;

    [Token(Token = "0x600865A")]
    [Address(RVA = "0x239E490", Offset = "0x239CE90", VA = "0x18239E490", Slot = "5")]
    [ContextMenu("User Manual")]
    protected override void OpenUserManual()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600865A token=0x600865A RVA=0x239E490");
    }

    [Token(Token = "0x600865B")]
    [Address(RVA = "0x239E4F0", Offset = "0x239CEF0", VA = "0x18239E4F0", Slot = "6")]
    [ContextMenu("Scrpt Reference")]
    protected override void OpenScriptReference()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600865B token=0x600865B RVA=0x239E4F0");
    }

    [Token(Token = "0x600865C")]
    [Address(RVA = "0x239E550", Offset = "0x239CF50", VA = "0x18239E550", Slot = "4")]
    public override void ResetPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600865C token=0x600865C RVA=0x239E550");
    }

    [Token(Token = "0x600865D")]
    [Address(RVA = "0x239E590", Offset = "0x239CF90", VA = "0x18239E590")]
    private bool IsReadyToInitiate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600865D token=0x600865D RVA=0x239E590");
    }

    [Token(Token = "0x600865E")]
    [Address(RVA = "0x239E810", Offset = "0x239D210", VA = "0x18239E810")]
    private bool IsReadyToInitiateLegs(IK[] ikComponents)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600865E token=0x600865E RVA=0x239E810");
    }

    [Token(Token = "0x600865F")]
    [Address(RVA = "0x239EA70", Offset = "0x239D470", VA = "0x18239EA70")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600865F token=0x600865F RVA=0x239EA70");
    }

    [Token(Token = "0x6008660")]
    [Address(RVA = "0x239EAF0", Offset = "0x239D4F0", VA = "0x18239EAF0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008660 token=0x6008660 RVA=0x239EAF0");
    }

    [Token(Token = "0x6008661")]
    [Address(RVA = "0x239EB50", Offset = "0x239D550", VA = "0x18239EB50")]
    private void Initiate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008661 token=0x6008661 RVA=0x239EB50");
    }

    [Token(Token = "0x6008662")]
    [Address(RVA = "0x239F2A0", Offset = "0x239DCA0", VA = "0x18239F2A0")]
    private Transform[] InitiateFeet(IK[] ikComponents, ref Foot[] f, int indexOffset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008662 token=0x6008662 RVA=0x239F2A0");
    }

    [Token(Token = "0x6008663")]
    [Address(RVA = "0x239F970", Offset = "0x239E370", VA = "0x18239F970")]
    private void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008663 token=0x6008663 RVA=0x239F970");
    }

    [Token(Token = "0x6008664")]
    [Address(RVA = "0x239FA50", Offset = "0x239E450", VA = "0x18239FA50")]
    private void RootRotation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008664 token=0x6008664 RVA=0x239FA50");
    }

    [Token(Token = "0x6008665")]
    [Address(RVA = "0x23A0180", Offset = "0x239EB80", VA = "0x1823A0180")]
    private void OnSolverUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008665 token=0x6008665 RVA=0x23A0180");
    }

    [Token(Token = "0x6008666")]
    [Address(RVA = "0x23A1690", Offset = "0x23A0090", VA = "0x1823A1690")]
    private void UpdateForefeetRoot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008666 token=0x6008666 RVA=0x23A1690");
    }

    [Token(Token = "0x6008667")]
    [Address(RVA = "0x23A1E20", Offset = "0x23A0820", VA = "0x1823A1E20")]
    private void SetFootIK(Foot foot, float maxOffset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008667 token=0x6008667 RVA=0x23A1E20");
    }

    [Token(Token = "0x6008668")]
    [Address(RVA = "0x23A2080", Offset = "0x23A0A80", VA = "0x1823A2080")]
    private void OnPostSolverUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008668 token=0x6008668 RVA=0x23A2080");
    }

    [Token(Token = "0x6008669")]
    [Address(RVA = "0x23A2940", Offset = "0x23A1340", VA = "0x1823A2940")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008669 token=0x6008669 RVA=0x23A2940");
    }

    [Token(Token = "0x600866A")]
    [Address(RVA = "0x23A2980", Offset = "0x23A1380", VA = "0x1823A2980")]
    private void DestroyLegs(IK[] ikComponents)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600866A token=0x600866A RVA=0x23A2980");
    }

    [Token(Token = "0x600866B")]
    [Address(RVA = "0x23A2C60", Offset = "0x23A1660", VA = "0x1823A2C60")]
    public GrounderQuadruped()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600866B token=0x600866B RVA=0x23A2C60");
    }
}
