// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.FinalIK;

[Token(Token = "0x200152C")]
[HelpURL("http://www.root-motion.com/finalikdox/html/page12.html")]
[AddComponentMenu("Scripts/RootMotion.FinalIK/Rotation Limits/Rotation Limit Angle")]
public class RotationLimitAngle : RotationLimit
{
    [Token(Token = "0x400811E")]
    [FieldOffset(Offset = "0x40")]
    [Range(0f, 180f)]
    public float limit;

    [Token(Token = "0x400811F")]
    [FieldOffset(Offset = "0x44")]
    [Range(0f, 180f)]
    public float twistLimit;

    [Token(Token = "0x6008971")]
    [Address(RVA = "0x2404EB0", Offset = "0x24038B0", VA = "0x182404EB0")]
    [ContextMenu("User Manual")]
    private void OpenUserManual()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008971 token=0x6008971 RVA=0x2404EB0");
    }

    [Token(Token = "0x6008972")]
    [Address(RVA = "0x2404F10", Offset = "0x2403910", VA = "0x182404F10")]
    [ContextMenu("Scrpt Reference")]
    private void OpenScriptReference()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008972 token=0x6008972 RVA=0x2404F10");
    }

    [Token(Token = "0x6008973")]
    [Address(RVA = "0x2404F70", Offset = "0x2403970", VA = "0x182404F70")]
    [ContextMenu("Support Group")]
    private void SupportGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008973 token=0x6008973 RVA=0x2404F70");
    }

    [Token(Token = "0x6008974")]
    [Address(RVA = "0x2404FD0", Offset = "0x24039D0", VA = "0x182404FD0")]
    [ContextMenu("Asset Store Thread")]
    private void ASThread()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008974 token=0x6008974 RVA=0x2404FD0");
    }

    [Token(Token = "0x6008975")]
    [Address(RVA = "0x2405030", Offset = "0x2403A30", VA = "0x182405030", Slot = "4")]
    protected override Quaternion LimitRotation(Quaternion rotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008975 token=0x6008975 RVA=0x2405030");
    }

    [Token(Token = "0x6008976")]
    [Address(RVA = "0x24050E0", Offset = "0x2403AE0", VA = "0x1824050E0")]
    private Quaternion LimitSwing(Quaternion rotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008976 token=0x6008976 RVA=0x24050E0");
    }

    [Token(Token = "0x6008977")]
    [Address(RVA = "0x2405640", Offset = "0x2404040", VA = "0x182405640")]
    public RotationLimitAngle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008977 token=0x6008977 RVA=0x2405640");
    }
}
