// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.FinalIK;

[Serializable]
[Token(Token = "0x20014D3")]
public class Finger
{
    [Token(Token = "0x4007E75")]
    [FieldOffset(Offset = "0x10")]
    [Tooltip("Master Weight for the finger.")]
    [Range(0f, 1f)]
    public float weight;

    [Token(Token = "0x4007E76")]
    [FieldOffset(Offset = "0x18")]
    [Tooltip("The first bone of the finger.")]
    public Transform bone1;

    [Token(Token = "0x4007E77")]
    [FieldOffset(Offset = "0x20")]
    [Tooltip("The second bone of the finger.")]
    public Transform bone2;

    [Token(Token = "0x4007E78")]
    [FieldOffset(Offset = "0x28")]
    [Tooltip("The (optional) third bone of the finger. This can be ignored for thumbs.")]
    public Transform bone3;

    [Token(Token = "0x4007E79")]
    [FieldOffset(Offset = "0x30")]
    [Tooltip(
        "The fingertip object. If your character doesn't have tip bones, you can create an empty GameObject and parent it to the last bone in the finger. Place it to the tip of the finger."
    )]
    public Transform tip;

    [Token(Token = "0x4007E7A")]
    [FieldOffset(Offset = "0x38")]
    [Tooltip("The IK target (optional, can use IKPosition and IKRotation directly).")]
    public Transform target;

    [Token(Token = "0x4007E7B")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private bool initiated__BackingField;

    [Token(Token = "0x4007E7C")]
    [FieldOffset(Offset = "0x48")]
    private IKSolverLimb solver;

    [Token(Token = "0x4007E7D")]
    [FieldOffset(Offset = "0x50")]
    private Quaternion bone3RelativeToTarget;

    [Token(Token = "0x4007E7E")]
    [FieldOffset(Offset = "0x60")]
    private Vector3 bone3DefaultLocalPosition;

    [Token(Token = "0x4007E7F")]
    [FieldOffset(Offset = "0x6C")]
    private Quaternion bone3DefaultLocalRotation;

    [Token(Token = "0x170013B7")]
    public bool initiated
    {
        [Token(Token = "0x600860F")]
        [Address(RVA = "0x756830", Offset = "0x755230", VA = "0x180756830")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600860F nativeRVA=0x756830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.initiated__BackingField;
        }
        [Token(Token = "0x6008610")]
        [Address(RVA = "0x756840", Offset = "0x755240", VA = "0x180756840")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06008610 nativeRVA=0x756840.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.initiated__BackingField = value;
        }
    }

    [Token(Token = "0x170013B8")]
    public Vector3 IKPosition
    {
        [Token(Token = "0x6008611")]
        [Address(RVA = "0x23953B0", Offset = "0x2393DB0", VA = "0x1823953B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008611 token=0x6008611 RVA=0x23953B0"); }
        [Token(Token = "0x6008612")]
        [Address(RVA = "0x23953E0", Offset = "0x2393DE0", VA = "0x1823953E0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008612 token=0x6008612 RVA=0x23953E0"); }
    }

    [Token(Token = "0x170013B9")]
    public Quaternion IKRotation
    {
        [Token(Token = "0x6008613")]
        [Address(RVA = "0x2395410", Offset = "0x2393E10", VA = "0x182395410")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008613 token=0x6008613 RVA=0x2395410"); }
        [Token(Token = "0x6008614")]
        [Address(RVA = "0x2395440", Offset = "0x2393E40", VA = "0x182395440")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008614 token=0x6008614 RVA=0x2395440"); }
    }

    [Token(Token = "0x6008615")]
    [Address(RVA = "0x2395460", Offset = "0x2393E60", VA = "0x182395460")]
    public bool IsValid(ref string errorMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008615 token=0x6008615 RVA=0x2395460");
    }

    [Token(Token = "0x6008616")]
    [Address(RVA = "0x23956E0", Offset = "0x23940E0", VA = "0x1823956E0")]
    public void Initiate(Transform hand, int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008616 token=0x6008616 RVA=0x23956E0");
    }

    [Token(Token = "0x6008617")]
    [Address(RVA = "0x2395E40", Offset = "0x2394840", VA = "0x182395E40")]
    public void FixTransforms()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008617 token=0x6008617 RVA=0x2395E40");
    }

    [Token(Token = "0x6008618")]
    [Address(RVA = "0x2396090", Offset = "0x2394A90", VA = "0x182396090")]
    public void Update(float masterWeight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008618 token=0x6008618 RVA=0x2396090");
    }

    [Token(Token = "0x6008619")]
    [Address(RVA = "0x9252D0", Offset = "0x923CD0", VA = "0x1809252D0")]
    public Finger()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008619 token=0x6008619 RVA=0x9252D0");
    }
}
