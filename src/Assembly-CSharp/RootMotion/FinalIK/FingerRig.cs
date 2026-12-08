// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.FinalIK;

[Token(Token = "0x20014D4")]
public class FingerRig : SolverManager
{
    [Token(Token = "0x4007E80")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [Tooltip("The master weight for all fingers.")]
    [Range(0f, 1f)]
    public float weight;

    [Token(Token = "0x4007E81")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    public Finger[] fingers;

    [Token(Token = "0x4007E82")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private bool initiated__BackingField;

    [Token(Token = "0x170013BA")]
    public bool initiated
    {
        [Token(Token = "0x600861A")]
        [Address(RVA = "0xC20910", Offset = "0xC1F310", VA = "0x180C20910")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600861A nativeRVA=0xC20910.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.initiated__BackingField;
        }
        [Token(Token = "0x600861B")]
        [Address(RVA = "0xC20920", Offset = "0xC1F320", VA = "0x180C20920")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600861B nativeRVA=0xC20920.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.initiated__BackingField = value;
        }
    }

    [Token(Token = "0x600861C")]
    [Address(RVA = "0x2396880", Offset = "0x2395280", VA = "0x182396880")]
    public bool IsValid(ref string errorMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600861C token=0x600861C RVA=0x2396880");
    }

    [Token(Token = "0x600861D")]
    [Address(RVA = "0x2396900", Offset = "0x2395300", VA = "0x182396900")]
    [ContextMenu("Auto-detect")]
    public void AutoDetect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600861D token=0x600861D RVA=0x2396900");
    }

    [Token(Token = "0x600861E")]
    [Address(RVA = "0x2396F20", Offset = "0x2395920", VA = "0x182396F20")]
    public void AddFinger(Transform bone1, Transform bone2, Transform bone3, Transform tip, [Optional] Transform target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600861E token=0x600861E RVA=0x2396F20");
    }

    [Token(Token = "0x600861F")]
    [Address(RVA = "0x2397230", Offset = "0x2395C30", VA = "0x182397230")]
    public void RemoveFinger(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600861F token=0x600861F RVA=0x2397230");
    }

    [Token(Token = "0x6008620")]
    [Address(RVA = "0x2397420", Offset = "0x2395E20", VA = "0x182397420")]
    private void AddChildrenRecursive(Transform parent, ref Transform[] array)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008620 token=0x6008620 RVA=0x2397420");
    }

    [Token(Token = "0x6008621")]
    [Address(RVA = "0x2397590", Offset = "0x2395F90", VA = "0x182397590", Slot = "4")]
    protected override void InitiateSolver()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008621 token=0x6008621 RVA=0x2397590");
    }

    [Token(Token = "0x6008622")]
    [Address(RVA = "0x2397700", Offset = "0x2396100", VA = "0x182397700")]
    public void UpdateFingerSolvers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008622 token=0x6008622 RVA=0x2397700");
    }

    [Token(Token = "0x6008623")]
    [Address(RVA = "0x2397780", Offset = "0x2396180", VA = "0x182397780")]
    public void FixFingerTransforms()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008623 token=0x6008623 RVA=0x2397780");
    }

    [Token(Token = "0x6008624")]
    [Address(RVA = "0x2397700", Offset = "0x2396100", VA = "0x182397700", Slot = "5")]
    protected override void UpdateSolver()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008624 token=0x6008624 RVA=0x2397700");
    }

    [Token(Token = "0x6008625")]
    [Address(RVA = "0x2397A30", Offset = "0x2396430", VA = "0x182397A30", Slot = "6")]
    protected override void FixTransforms()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008625 token=0x6008625 RVA=0x2397A30");
    }

    [Token(Token = "0x6008626")]
    [Address(RVA = "0x2397A40", Offset = "0x2396440", VA = "0x182397A40")]
    public FingerRig()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008626 token=0x6008626 RVA=0x2397A40");
    }
}
