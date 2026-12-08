// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.FinalIK;

[Token(Token = "0x20014D7")]
[HelpURL("http://www.root-motion.com/finalikdox/html/page11.html")]
[AddComponentMenu("Scripts/RootMotion.FinalIK/Grounder/Grounder Biped")]
public class GrounderBipedIK : Grounder
{
    [Token(Token = "0x4007E88")]
    [FieldOffset(Offset = "0x48")]
    [Tooltip("The BipedIK componet.")]
    public BipedIK ik;

    [Token(Token = "0x4007E89")]
    [FieldOffset(Offset = "0x50")]
    [Tooltip("The amount of spine bending towards upward slopes.")]
    public float spineBend;

    [Token(Token = "0x4007E8A")]
    [FieldOffset(Offset = "0x54")]
    [Tooltip("The interpolation speed of spine bending.")]
    public float spineSpeed;

    [Token(Token = "0x4007E8B")]
    [FieldOffset(Offset = "0x58")]
    private Transform[] feet;

    [Token(Token = "0x4007E8C")]
    [FieldOffset(Offset = "0x60")]
    private Quaternion[] footRotations;

    [Token(Token = "0x4007E8D")]
    [FieldOffset(Offset = "0x68")]
    private Vector3 animatedPelvisLocalPosition;

    [Token(Token = "0x4007E8E")]
    [FieldOffset(Offset = "0x74")]
    private Vector3 solvedPelvisLocalPosition;

    [Token(Token = "0x4007E8F")]
    [FieldOffset(Offset = "0x80")]
    private Vector3 spineOffset;

    [Token(Token = "0x4007E90")]
    [FieldOffset(Offset = "0x8C")]
    private float lastWeight;

    [Token(Token = "0x6008633")]
    [Address(RVA = "0x2398390", Offset = "0x2396D90", VA = "0x182398390", Slot = "5")]
    [ContextMenu("User Manual")]
    protected override void OpenUserManual()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008633 token=0x6008633 RVA=0x2398390");
    }

    [Token(Token = "0x6008634")]
    [Address(RVA = "0x23983F0", Offset = "0x2396DF0", VA = "0x1823983F0", Slot = "6")]
    [ContextMenu("Scrpt Reference")]
    protected override void OpenScriptReference()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008634 token=0x6008634 RVA=0x23983F0");
    }

    [Token(Token = "0x6008635")]
    [Address(RVA = "0x2398450", Offset = "0x2396E50", VA = "0x182398450", Slot = "4")]
    public override void ResetPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008635 token=0x6008635 RVA=0x2398450");
    }

    [Token(Token = "0x6008636")]
    [Address(RVA = "0x23984C0", Offset = "0x2396EC0", VA = "0x1823984C0")]
    private bool IsReadyToInitiate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008636 token=0x6008636 RVA=0x23984C0");
    }

    [Token(Token = "0x6008637")]
    [Address(RVA = "0x23985E0", Offset = "0x2396FE0", VA = "0x1823985E0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008637 token=0x6008637 RVA=0x23985E0");
    }

    [Token(Token = "0x6008638")]
    [Address(RVA = "0x2398730", Offset = "0x2397130", VA = "0x182398730")]
    private void Initiate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008638 token=0x6008638 RVA=0x2398730");
    }

    [Token(Token = "0x6008639")]
    [Address(RVA = "0x2398CF0", Offset = "0x23976F0", VA = "0x182398CF0")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008639 token=0x6008639 RVA=0x2398CF0");
    }

    [Token(Token = "0x600863A")]
    [Address(RVA = "0x2398D50", Offset = "0x2397750", VA = "0x182398D50")]
    private void OnSolverUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600863A token=0x600863A RVA=0x2398D50");
    }

    [Token(Token = "0x600863B")]
    [Address(RVA = "0x2399AF0", Offset = "0x23984F0", VA = "0x182399AF0")]
    private void SetLegIK(IKSolverLimb limb, int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600863B token=0x600863B RVA=0x2399AF0");
    }

    [Token(Token = "0x600863C")]
    [Address(RVA = "0x2399C50", Offset = "0x2398650", VA = "0x182399C50")]
    private void OnPostSolverUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600863C token=0x600863C RVA=0x2399C50");
    }

    [Token(Token = "0x600863D")]
    [Address(RVA = "0x239A0E0", Offset = "0x2398AE0", VA = "0x18239A0E0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600863D token=0x600863D RVA=0x239A0E0");
    }

    [Token(Token = "0x600863E")]
    [Address(RVA = "0x239A420", Offset = "0x2398E20", VA = "0x18239A420")]
    public GrounderBipedIK()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600863E token=0x600863E RVA=0x239A420");
    }
}
