// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.FinalIK;

[Token(Token = "0x200152B")]
public abstract class RotationLimit : MonoBehaviour
{
    [Token(Token = "0x400811A")]
    [FieldOffset(Offset = "0x20")]
    public Vector3 axis;

    [Token(Token = "0x400811B")]
    [FieldOffset(Offset = "0x2C")]
    [HideInInspector]
    public Quaternion defaultLocalRotation;

    [Token(Token = "0x400811C")]
    [FieldOffset(Offset = "0x3C")]
    private bool initiated;

    [Token(Token = "0x400811D")]
    [FieldOffset(Offset = "0x3D")]
    private bool applicationQuit;

    [Token(Token = "0x17001414")]
    public Vector3 secondaryAxis
    {
        [Token(Token = "0x6008967")]
        [Address(RVA = "0x24042D0", Offset = "0x2402CD0", VA = "0x1824042D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008967 token=0x6008967 RVA=0x24042D0"); }
    }

    [Token(Token = "0x17001415")]
    public Vector3 crossAxis
    {
        [Token(Token = "0x6008968")]
        [Address(RVA = "0x24042F0", Offset = "0x2402CF0", VA = "0x1824042F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008968 token=0x6008968 RVA=0x24042F0"); }
    }

    [Token(Token = "0x6008963")]
    [Address(RVA = "0x2403C30", Offset = "0x2402630", VA = "0x182403C30")]
    public void SetDefaultLocalRotation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008963 token=0x6008963 RVA=0x2403C30");
    }

    [Token(Token = "0x6008964")]
    [Address(RVA = "0x2403D00", Offset = "0x2402700", VA = "0x182403D00")]
    public Quaternion GetLimitedLocalRotation(Quaternion localRotation, out bool changed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008964 token=0x6008964 RVA=0x2403D00");
    }

    [Token(Token = "0x6008965")]
    [Address(RVA = "0x24040F0", Offset = "0x2402AF0", VA = "0x1824040F0")]
    public bool Apply()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008965 token=0x6008965 RVA=0x24040F0");
    }

    [Token(Token = "0x6008966")]
    [Address(RVA = "0x24042A0", Offset = "0x2402CA0", VA = "0x1824042A0")]
    public void Disable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008966 token=0x6008966 RVA=0x24042A0");
    }

    [Token(Token = "0x6008969")]
    protected abstract Quaternion LimitRotation(Quaternion rotation);

    [Token(Token = "0x600896A")]
    [Address(RVA = "0x2404370", Offset = "0x2402D70", VA = "0x182404370")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600896A token=0x600896A RVA=0x2404370");
    }

    [Token(Token = "0x600896B")]
    [Address(RVA = "0x2404520", Offset = "0x2402F20", VA = "0x182404520")]
    private void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600896B token=0x600896B RVA=0x2404520");
    }

    [Token(Token = "0x600896C")]
    [Address(RVA = "0x23928E0", Offset = "0x23912E0", VA = "0x1823928E0")]
    public void LogWarning(string message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600896C token=0x600896C RVA=0x23928E0");
    }

    [Token(Token = "0x600896D")]
    [Address(RVA = "0x2404530", Offset = "0x2402F30", VA = "0x182404530")]
    protected static Quaternion Limit1DOF(Quaternion rotation, Vector3 axis)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600896D token=0x600896D RVA=0x2404530");
    }

    [Token(Token = "0x600896E")]
    [Address(RVA = "0x2404870", Offset = "0x2403270", VA = "0x182404870")]
    protected static Quaternion LimitTwist(Quaternion rotation, Vector3 axis, Vector3 orthoAxis, float twistLimit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600896E token=0x600896E RVA=0x2404870");
    }

    [Token(Token = "0x600896F")]
    [Address(RVA = "0x2404D40", Offset = "0x2403740", VA = "0x182404D40")]
    protected static float GetOrthogonalAngle(Vector3 v1, Vector3 v2, Vector3 normal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600896F token=0x600896F RVA=0x2404D40");
    }

    [Token(Token = "0x6008970")]
    [Address(RVA = "0x2404E20", Offset = "0x2403820", VA = "0x182404E20")]
    protected RotationLimit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008970 token=0x6008970 RVA=0x2404E20");
    }
}
