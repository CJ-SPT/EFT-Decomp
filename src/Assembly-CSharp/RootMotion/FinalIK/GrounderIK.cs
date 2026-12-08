// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.FinalIK;

[Token(Token = "0x20014DA")]
[HelpURL("http://www.root-motion.com/finalikdox/html/page11.html")]
[AddComponentMenu("Scripts/RootMotion.FinalIK/Grounder/Grounder IK")]
public class GrounderIK : Grounder
{
    [Token(Token = "0x4007E9B")]
    [FieldOffset(Offset = "0x48")]
    public IK[] legs;

    [Token(Token = "0x4007E9C")]
    [FieldOffset(Offset = "0x50")]
    [Tooltip("The pelvis transform. Common ancestor of all the legs.")]
    public Transform pelvis;

    [Token(Token = "0x4007E9D")]
    [FieldOffset(Offset = "0x58")]
    [Tooltip("The root Transform of the character, with the rigidbody and the collider.")]
    public Transform characterRoot;

    [Token(Token = "0x4007E9E")]
    [FieldOffset(Offset = "0x60")]
    [Tooltip("The weight of rotating the character root to the ground normal (range: 0 - 1).")]
    [Range(0f, 1f)]
    public float rootRotationWeight;

    [Token(Token = "0x4007E9F")]
    [FieldOffset(Offset = "0x64")]
    [Tooltip("The speed of rotating the character root to the ground normal (range: 0 - inf).")]
    public float rootRotationSpeed;

    [Token(Token = "0x4007EA0")]
    [FieldOffset(Offset = "0x68")]
    [Tooltip("The maximum angle of root rotation (range: 0 - 90).")]
    public float maxRootRotationAngle;

    [Token(Token = "0x4007EA1")]
    [FieldOffset(Offset = "0x70")]
    private Transform[] feet;

    [Token(Token = "0x4007EA2")]
    [FieldOffset(Offset = "0x78")]
    private Quaternion[] footRotations;

    [Token(Token = "0x4007EA3")]
    [FieldOffset(Offset = "0x80")]
    private Vector3 animatedPelvisLocalPosition;

    [Token(Token = "0x4007EA4")]
    [FieldOffset(Offset = "0x8C")]
    private Vector3 solvedPelvisLocalPosition;

    [Token(Token = "0x4007EA5")]
    [FieldOffset(Offset = "0x98")]
    private int solvedFeet;

    [Token(Token = "0x4007EA6")]
    [FieldOffset(Offset = "0x9C")]
    private bool solved;

    [Token(Token = "0x4007EA7")]
    [FieldOffset(Offset = "0xA0")]
    private float lastWeight;

    [Token(Token = "0x600864E")]
    [Address(RVA = "0x239BC90", Offset = "0x239A690", VA = "0x18239BC90", Slot = "5")]
    [ContextMenu("User Manual")]
    protected override void OpenUserManual()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600864E token=0x600864E RVA=0x239BC90");
    }

    [Token(Token = "0x600864F")]
    [Address(RVA = "0x239BCF0", Offset = "0x239A6F0", VA = "0x18239BCF0", Slot = "6")]
    [ContextMenu("Scrpt Reference")]
    protected override void OpenScriptReference()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600864F token=0x600864F RVA=0x239BCF0");
    }

    [Token(Token = "0x6008650")]
    [Address(RVA = "0x239BD50", Offset = "0x239A750", VA = "0x18239BD50", Slot = "4")]
    public override void ResetPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008650 token=0x6008650 RVA=0x239BD50");
    }

    [Token(Token = "0x6008651")]
    [Address(RVA = "0x239BD70", Offset = "0x239A770", VA = "0x18239BD70")]
    private bool IsReadyToInitiate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008651 token=0x6008651 RVA=0x239BD70");
    }

    [Token(Token = "0x6008652")]
    [Address(RVA = "0x239C070", Offset = "0x239AA70", VA = "0x18239C070")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008652 token=0x6008652 RVA=0x239C070");
    }

    [Token(Token = "0x6008653")]
    [Address(RVA = "0x239C200", Offset = "0x239AC00", VA = "0x18239C200")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008653 token=0x6008653 RVA=0x239C200");
    }

    [Token(Token = "0x6008654")]
    [Address(RVA = "0x239CB20", Offset = "0x239B520", VA = "0x18239CB20")]
    private void Initiate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008654 token=0x6008654 RVA=0x239CB20");
    }

    [Token(Token = "0x6008655")]
    [Address(RVA = "0x239D360", Offset = "0x239BD60", VA = "0x18239D360")]
    private void OnSolverUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008655 token=0x6008655 RVA=0x239D360");
    }

    [Token(Token = "0x6008656")]
    [Address(RVA = "0x239DA10", Offset = "0x239C410", VA = "0x18239DA10")]
    private void SetLegIK(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008656 token=0x6008656 RVA=0x239DA10");
    }

    [Token(Token = "0x6008657")]
    [Address(RVA = "0x239DBE0", Offset = "0x239C5E0", VA = "0x18239DBE0")]
    private void OnPostSolverUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008657 token=0x6008657 RVA=0x239DBE0");
    }

    [Token(Token = "0x6008658")]
    [Address(RVA = "0x239E080", Offset = "0x239CA80", VA = "0x18239E080")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008658 token=0x6008658 RVA=0x239E080");
    }

    [Token(Token = "0x6008659")]
    [Address(RVA = "0x239E370", Offset = "0x239CD70", VA = "0x18239E370")]
    public GrounderIK()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008659 token=0x6008659 RVA=0x239E370");
    }
}
