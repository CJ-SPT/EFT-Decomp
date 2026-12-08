// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion;

[Token(Token = "0x20014B9")]
public class SolverManager : MonoBehaviour
{
    [Token(Token = "0x4007DD3")]
    [FieldOffset(Offset = "0x20")]
    [Tooltip(
        "If zero, will update the solver in every LateUpdate(). Use this for chains that are animated. If > 0, will be used as updating frequency so that the solver will reach its target in the same time on all machines."
    )]
    public float timeStep;

    [Token(Token = "0x4007DD4")]
    [FieldOffset(Offset = "0x24")]
    [Tooltip(
        "If true, will fix all the Transforms used by the solver to their initial state in each Update. This prevents potential problems with unanimated bones and animator culling with a small cost of performance. Not recommended for CCD and FABRIK solvers."
    )]
    public bool fixTransforms;

    [Token(Token = "0x4007DD5")]
    [FieldOffset(Offset = "0x28")]
    private float lastTime;

    [Token(Token = "0x4007DD6")]
    [FieldOffset(Offset = "0x30")]
    private Animator animator;

    [Token(Token = "0x4007DD7")]
    [FieldOffset(Offset = "0x38")]
    private Animation legacy;

    [Token(Token = "0x4007DD8")]
    [FieldOffset(Offset = "0x40")]
    private bool updateFrame;

    [Token(Token = "0x4007DD9")]
    [FieldOffset(Offset = "0x41")]
    private bool componentInitiated;

    [Token(Token = "0x4007DDA")]
    [FieldOffset(Offset = "0x42")]
    private bool skipSolverUpdate;

    [Token(Token = "0x170013AC")]
    private bool animatePhysics
    {
        [Token(Token = "0x6008588")]
        [Address(RVA = "0x2387150", Offset = "0x2385B50", VA = "0x182387150")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008588 token=0x6008588 RVA=0x2387150"); }
    }

    [Token(Token = "0x170013AD")]
    private bool isAnimated
    {
        [Token(Token = "0x600858C")]
        [Address(RVA = "0x2387720", Offset = "0x2386120", VA = "0x182387720")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600858C token=0x600858C RVA=0x2387720"); }
    }

    [Token(Token = "0x6008582")]
    [Address(RVA = "0x2386FA0", Offset = "0x23859A0", VA = "0x182386FA0")]
    public void Disable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008582 token=0x6008582 RVA=0x2386FA0");
    }

    [Token(Token = "0x6008583")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "4")]
    protected virtual void InitiateSolver()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008583 token=0x6008583 RVA=0x6C2000");
    }

    [Token(Token = "0x6008584")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
    protected virtual void UpdateSolver()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008584 token=0x6008584 RVA=0x6C2000");
    }

    [Token(Token = "0x6008585")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    protected virtual void FixTransforms()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008585 token=0x6008585 RVA=0x6C2000");
    }

    [Token(Token = "0x6008586")]
    [Address(RVA = "0x2387030", Offset = "0x2385A30", VA = "0x182387030")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008586 token=0x6008586 RVA=0x2387030");
    }

    [Token(Token = "0x6008587")]
    [Address(RVA = "0x2387100", Offset = "0x2385B00", VA = "0x182387100")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008587 token=0x6008587 RVA=0x2387100");
    }

    [Token(Token = "0x6008589")]
    [Address(RVA = "0x2387100", Offset = "0x2385B00", VA = "0x182387100")]
    private void Initiate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008589 token=0x6008589 RVA=0x2387100");
    }

    [Token(Token = "0x600858A")]
    [Address(RVA = "0x2387300", Offset = "0x2385D00", VA = "0x182387300")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600858A token=0x600858A RVA=0x2387300");
    }

    [Token(Token = "0x600858B")]
    [Address(RVA = "0x2387350", Offset = "0x2385D50", VA = "0x182387350")]
    private void FindAnimatorRecursive(Transform t, bool findInChildren)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600858B token=0x600858B RVA=0x2387350");
    }

    [Token(Token = "0x600858D")]
    [Address(RVA = "0x23878A0", Offset = "0x23862A0", VA = "0x1823878A0")]
    private void FixedUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600858D token=0x600858D RVA=0x23878A0");
    }

    [Token(Token = "0x600858E")]
    [Address(RVA = "0x23878F0", Offset = "0x23862F0", VA = "0x1823878F0")]
    private void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600858E token=0x600858E RVA=0x23878F0");
    }

    [Token(Token = "0x600858F")]
    [Address(RVA = "0x2387990", Offset = "0x2386390", VA = "0x182387990")]
    public void UpdateSolverExternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600858F token=0x600858F RVA=0x2387990");
    }

    [Token(Token = "0x6008590")]
    [Address(RVA = "0x2387AE0", Offset = "0x23864E0", VA = "0x182387AE0")]
    public SolverManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008590 token=0x6008590 RVA=0x2387AE0");
    }
}
