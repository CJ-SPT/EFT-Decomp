// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.FinalIK;

[Token(Token = "0x200152D")]
[HelpURL("http://www.root-motion.com/finalikdox/html/page12.html")]
[AddComponentMenu("Scripts/RootMotion.FinalIK/Rotation Limits/Rotation Limit Hinge")]
public class RotationLimitHinge : RotationLimit
{
    [Token(Token = "0x4008120")]
    [FieldOffset(Offset = "0x40")]
    public bool useLimits;

    [Token(Token = "0x4008121")]
    [FieldOffset(Offset = "0x44")]
    public float min;

    [Token(Token = "0x4008122")]
    [FieldOffset(Offset = "0x48")]
    public float max;

    [Token(Token = "0x4008123")]
    [FieldOffset(Offset = "0x4C")]
    [HideInInspector]
    public float zeroAxisDisplayOffset;

    [Token(Token = "0x4008124")]
    [FieldOffset(Offset = "0x50")]
    private Quaternion lastRotation;

    [Token(Token = "0x4008125")]
    [FieldOffset(Offset = "0x60")]
    private float lastAngle;

    [Token(Token = "0x6008978")]
    [Address(RVA = "0x2405660", Offset = "0x2404060", VA = "0x182405660")]
    [ContextMenu("User Manual")]
    private void OpenUserManual()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008978 token=0x6008978 RVA=0x2405660");
    }

    [Token(Token = "0x6008979")]
    [Address(RVA = "0x24056C0", Offset = "0x24040C0", VA = "0x1824056C0")]
    [ContextMenu("Scrpt Reference")]
    private void OpenScriptReference()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008979 token=0x6008979 RVA=0x24056C0");
    }

    [Token(Token = "0x600897A")]
    [Address(RVA = "0x2405720", Offset = "0x2404120", VA = "0x182405720")]
    [ContextMenu("Support Group")]
    private void SupportGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600897A token=0x600897A RVA=0x2405720");
    }

    [Token(Token = "0x600897B")]
    [Address(RVA = "0x2405780", Offset = "0x2404180", VA = "0x182405780")]
    [ContextMenu("Asset Store Thread")]
    private void ASThread()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600897B token=0x600897B RVA=0x2405780");
    }

    [Token(Token = "0x600897C")]
    [Address(RVA = "0x24057E0", Offset = "0x24041E0", VA = "0x1824057E0", Slot = "4")]
    protected override Quaternion LimitRotation(Quaternion rotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600897C token=0x600897C RVA=0x24057E0");
    }

    [Token(Token = "0x600897D")]
    [Address(RVA = "0x2405830", Offset = "0x2404230", VA = "0x182405830")]
    private Quaternion LimitHinge(Quaternion rotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600897D token=0x600897D RVA=0x2405830");
    }

    [Token(Token = "0x600897E")]
    [Address(RVA = "0x2405E20", Offset = "0x2404820", VA = "0x182405E20")]
    public RotationLimitHinge()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600897E token=0x600897E RVA=0x2405E20");
    }
}
