// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.FinalIK;

[Token(Token = "0x20014D5")]
public abstract class Grounder : MonoBehaviour
{
    [Token(Token = "0x20014D6")]
    public delegate void GrounderDelegate();

    [Token(Token = "0x4007E83")]
    [FieldOffset(Offset = "0x20")]
    [Tooltip("The master weight. Use this to fade in/out the grounding effect.")]
    [Range(0f, 1f)]
    public float weight;

    [Token(Token = "0x4007E84")]
    [FieldOffset(Offset = "0x28")]
    [Tooltip("The Grounding solver. Not to confuse with IK solvers.")]
    public Grounding solver;

    [Token(Token = "0x4007E85")]
    [FieldOffset(Offset = "0x30")]
    public GrounderDelegate OnPreGrounder;

    [Token(Token = "0x4007E86")]
    [FieldOffset(Offset = "0x38")]
    public GrounderDelegate OnPostGrounder;

    [Token(Token = "0x4007E87")]
    [FieldOffset(Offset = "0x40")]
    protected bool initiated;

    [Token(Token = "0x6008627")]
    public abstract void ResetPosition();

    [Token(Token = "0x6008628")]
    [Address(RVA = "0x2397B10", Offset = "0x2396510", VA = "0x182397B10")]
    protected Vector3 GetSpineOffsetTarget()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008628 token=0x6008628 RVA=0x2397B10");
    }

    [Token(Token = "0x6008629")]
    [Address(RVA = "0x23928E0", Offset = "0x23912E0", VA = "0x1823928E0")]
    protected void LogWarning(string message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008629 token=0x6008629 RVA=0x23928E0");
    }

    [Token(Token = "0x600862A")]
    [Address(RVA = "0x2397C50", Offset = "0x2396650", VA = "0x182397C50")]
    private Vector3 GetLegSpineBendVector(Grounding.Leg leg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600862A token=0x600862A RVA=0x2397C50");
    }

    [Token(Token = "0x600862B")]
    [Address(RVA = "0x2397F40", Offset = "0x2396940", VA = "0x182397F40")]
    private Vector3 GetLegSpineTangent(Grounding.Leg leg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600862B token=0x600862B RVA=0x2397F40");
    }

    [Token(Token = "0x600862C")]
    protected abstract void OpenUserManual();

    [Token(Token = "0x600862D")]
    protected abstract void OpenScriptReference();

    [Token(Token = "0x600862E")]
    [Address(RVA = "0x2398270", Offset = "0x2396C70", VA = "0x182398270")]
    protected Grounder()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600862E token=0x600862E RVA=0x2398270");
    }
}
