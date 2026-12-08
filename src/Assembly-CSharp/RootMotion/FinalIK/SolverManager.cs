// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.FinalIK;

[Token(Token = "0x2001510")]
public class SolverManager : MonoBehaviour
{
    [Token(Token = "0x400805C")]
    [FieldOffset(Offset = "0x20")]
    [Tooltip(
        "If zero, will update the solver in every LateUpdate(). Use this for chains that are animated. If > 0, will be used as updating frequency so that the solver will reach its target in the same time on all machines."
    )]
    public float timeStep;

    [Token(Token = "0x400805D")]
    [FieldOffset(Offset = "0x24")]
    [Tooltip(
        "If true, will fix all the Transforms used by the solver to their initial state in each Update. This prevents potential problems with unanimated bones and animator culling with a small cost of performance. Not recommended for CCD and FABRIK solvers."
    )]
    public bool fixTransforms;

    [Token(Token = "0x400805E")]
    [FieldOffset(Offset = "0x28")]
    private float lastTime;

    [Token(Token = "0x400805F")]
    [FieldOffset(Offset = "0x30")]
    private Animator animator;

    [Token(Token = "0x4008060")]
    [FieldOffset(Offset = "0x38")]
    private Animation legacy;

    [Token(Token = "0x4008061")]
    [FieldOffset(Offset = "0x40")]
    private bool updateFrame;

    [Token(Token = "0x4008062")]
    [FieldOffset(Offset = "0x41")]
    private bool componentInitiated;

    [Token(Token = "0x4008063")]
    [FieldOffset(Offset = "0x42")]
    private bool skipSolverUpdate;

    [Token(Token = "0x17001400")]
    private bool animatePhysics
    {
        [Token(Token = "0x6008890")]
        [Address(RVA = "0x23EE6E0", Offset = "0x23ED0E0", VA = "0x1823EE6E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008890 token=0x6008890 RVA=0x23EE6E0"); }
    }

    [Token(Token = "0x17001401")]
    private bool isAnimated
    {
        [Token(Token = "0x6008894")]
        [Address(RVA = "0x23EECB0", Offset = "0x23ED6B0", VA = "0x1823EECB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008894 token=0x6008894 RVA=0x23EECB0"); }
    }

    [Token(Token = "0x600888A")]
    [Address(RVA = "0x23EE530", Offset = "0x23ECF30", VA = "0x1823EE530")]
    public void Disable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600888A token=0x600888A RVA=0x23EE530");
    }

    [Token(Token = "0x600888B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "4")]
    protected virtual void InitiateSolver()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600888B token=0x600888B RVA=0x6C2000");
    }

    [Token(Token = "0x600888C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
    protected virtual void UpdateSolver()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600888C token=0x600888C RVA=0x6C2000");
    }

    [Token(Token = "0x600888D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    protected virtual void FixTransforms()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600888D token=0x600888D RVA=0x6C2000");
    }

    [Token(Token = "0x600888E")]
    [Address(RVA = "0x23EE5C0", Offset = "0x23ECFC0", VA = "0x1823EE5C0")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600888E token=0x600888E RVA=0x23EE5C0");
    }

    [Token(Token = "0x600888F")]
    [Address(RVA = "0x23EE690", Offset = "0x23ED090", VA = "0x1823EE690")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600888F token=0x600888F RVA=0x23EE690");
    }

    [Token(Token = "0x6008891")]
    [Address(RVA = "0x23EE690", Offset = "0x23ED090", VA = "0x1823EE690")]
    private void Initiate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008891 token=0x6008891 RVA=0x23EE690");
    }

    [Token(Token = "0x6008892")]
    [Address(RVA = "0x23EE890", Offset = "0x23ED290", VA = "0x1823EE890")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008892 token=0x6008892 RVA=0x23EE890");
    }

    [Token(Token = "0x6008893")]
    [Address(RVA = "0x23EE8E0", Offset = "0x23ED2E0", VA = "0x1823EE8E0")]
    private void FindAnimatorRecursive(Transform t, bool findInChildren)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008893 token=0x6008893 RVA=0x23EE8E0");
    }

    [Token(Token = "0x6008895")]
    [Address(RVA = "0x23EEE30", Offset = "0x23ED830", VA = "0x1823EEE30")]
    private void FixedUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008895 token=0x6008895 RVA=0x23EEE30");
    }

    [Token(Token = "0x6008896")]
    [Address(RVA = "0x23EEE80", Offset = "0x23ED880", VA = "0x1823EEE80")]
    private void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008896 token=0x6008896 RVA=0x23EEE80");
    }

    [Token(Token = "0x6008897")]
    [Address(RVA = "0x2387990", Offset = "0x2386390", VA = "0x182387990")]
    private void UpdateSolverExternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008897 token=0x6008897 RVA=0x2387990");
    }

    [Token(Token = "0x6008898")]
    [Address(RVA = "0x2387AE0", Offset = "0x23864E0", VA = "0x182387AE0")]
    public SolverManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008898 token=0x6008898 RVA=0x2387AE0");
    }
}
