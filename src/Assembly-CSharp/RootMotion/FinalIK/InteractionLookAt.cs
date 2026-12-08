// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.FinalIK;

[Serializable]
[Token(Token = "0x2001512")]
public class InteractionLookAt
{
    [Token(Token = "0x4008086")]
    [FieldOffset(Offset = "0x10")]
    [Tooltip(
        "(Optional) reference to the LookAtIK component that will be used to make the character look at the objects that it is interacting with."
    )]
    public LookAtIK ik;

    [Token(Token = "0x4008087")]
    [FieldOffset(Offset = "0x18")]
    [Tooltip("Interpolation speed of the LookAtIK target.")]
    public float lerpSpeed;

    [Token(Token = "0x4008088")]
    [FieldOffset(Offset = "0x1C")]
    [Tooltip("Interpolation speed of the LookAtIK weight.")]
    public float weightSpeed;

    [Token(Token = "0x4008089")]
    [FieldOffset(Offset = "0x20")]
    [HideInInspector]
    public bool isPaused;

    [Token(Token = "0x400808A")]
    [FieldOffset(Offset = "0x28")]
    private Transform lookAtTarget;

    [Token(Token = "0x400808B")]
    [FieldOffset(Offset = "0x30")]
    private float stopLookTime;

    [Token(Token = "0x400808C")]
    [FieldOffset(Offset = "0x34")]
    private float weight;

    [Token(Token = "0x400808D")]
    [FieldOffset(Offset = "0x38")]
    private bool firstFBBIKSolve;

    [Token(Token = "0x60088AD")]
    [Address(RVA = "0x23F2820", Offset = "0x23F1220", VA = "0x1823F2820")]
    public void Look(Transform target, float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088AD token=0x60088AD RVA=0x23F2820");
    }

    [Token(Token = "0x60088AE")]
    [Address(RVA = "0x23F2AC0", Offset = "0x23F14C0", VA = "0x1823F2AC0")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088AE token=0x60088AE RVA=0x23F2AC0");
    }

    [Token(Token = "0x60088AF")]
    [Address(RVA = "0x23F2F50", Offset = "0x23F1950", VA = "0x1823F2F50")]
    public void SolveSpine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088AF token=0x60088AF RVA=0x23F2F50");
    }

    [Token(Token = "0x60088B0")]
    [Address(RVA = "0x23F30E0", Offset = "0x23F1AE0", VA = "0x1823F30E0")]
    public void SolveHead()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088B0 token=0x60088B0 RVA=0x23F30E0");
    }

    [Token(Token = "0x60088B1")]
    [Address(RVA = "0x23F3220", Offset = "0x23F1C20", VA = "0x1823F3220")]
    public InteractionLookAt()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088B1 token=0x60088B1 RVA=0x23F3220");
    }
}
