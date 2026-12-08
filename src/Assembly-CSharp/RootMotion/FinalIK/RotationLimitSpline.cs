// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.FinalIK;

[Token(Token = "0x2001531")]
[HelpURL("http://www.root-motion.com/finalikdox/html/page12.html")]
[AddComponentMenu("Scripts/RootMotion.FinalIK/Rotation Limits/Rotation Limit Spline")]
public class RotationLimitSpline : RotationLimit
{
    [Token(Token = "0x4008131")]
    [FieldOffset(Offset = "0x40")]
    [Range(0f, 180f)]
    public float twistLimit;

    [Token(Token = "0x4008132")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    [HideInInspector]
    public AnimationCurve spline;

    [Token(Token = "0x6008997")]
    [Address(RVA = "0x2409010", Offset = "0x2407A10", VA = "0x182409010")]
    [ContextMenu("User Manual")]
    private void OpenUserManual()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008997 token=0x6008997 RVA=0x2409010");
    }

    [Token(Token = "0x6008998")]
    [Address(RVA = "0x2409070", Offset = "0x2407A70", VA = "0x182409070")]
    [ContextMenu("Scrpt Reference")]
    private void OpenScriptReference()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008998 token=0x6008998 RVA=0x2409070");
    }

    [Token(Token = "0x6008999")]
    [Address(RVA = "0x24090D0", Offset = "0x2407AD0", VA = "0x1824090D0")]
    [ContextMenu("Support Group")]
    private void SupportGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008999 token=0x6008999 RVA=0x24090D0");
    }

    [Token(Token = "0x600899A")]
    [Address(RVA = "0x2409130", Offset = "0x2407B30", VA = "0x182409130")]
    [ContextMenu("Asset Store Thread")]
    private void ASThread()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600899A token=0x600899A RVA=0x2409130");
    }

    [Token(Token = "0x600899B")]
    [Address(RVA = "0x2409190", Offset = "0x2407B90", VA = "0x182409190")]
    public void SetSpline(Keyframe[] keyframes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600899B token=0x600899B RVA=0x2409190");
    }

    [Token(Token = "0x600899C")]
    [Address(RVA = "0x24091B0", Offset = "0x2407BB0", VA = "0x1824091B0", Slot = "4")]
    protected override Quaternion LimitRotation(Quaternion rotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600899C token=0x600899C RVA=0x24091B0");
    }

    [Token(Token = "0x600899D")]
    [Address(RVA = "0x2409260", Offset = "0x2407C60", VA = "0x182409260")]
    public Quaternion LimitSwing(Quaternion rotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600899D token=0x600899D RVA=0x2409260");
    }

    [Token(Token = "0x600899E")]
    [Address(RVA = "0x24099C0", Offset = "0x24083C0", VA = "0x1824099C0")]
    public RotationLimitSpline()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600899E token=0x600899E RVA=0x24099C0");
    }
}
