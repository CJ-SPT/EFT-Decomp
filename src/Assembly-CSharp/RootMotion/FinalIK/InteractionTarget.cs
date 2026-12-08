// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.FinalIK;

[Token(Token = "0x200151D")]
[HelpURL("https://www.youtube.com/watch?v=r5jiZnsDH3M")]
[AddComponentMenu("Scripts/RootMotion.FinalIK/Interaction System/Interaction Target")]
public class InteractionTarget : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x200151E")]
    public class Multiplier
    {
        [Token(Token = "0x40080D9")]
        [FieldOffset(Offset = "0x10")]
        [Tooltip("The curve type (InteractionObject.WeightCurve.Type).")]
        public InteractionObject.WeightCurve.Type curve;

        [Token(Token = "0x40080DA")]
        [FieldOffset(Offset = "0x14")]
        [Tooltip("Multiplier of the curve's value.")]
        public float multiplier;

        [Token(Token = "0x6008926")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Multiplier()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008926 token=0x6008926 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x40080CF")]
    [FieldOffset(Offset = "0x20")]
    [Tooltip("The type of the FBBIK effector.")]
    public FullBodyBipedEffector effectorType;

    [Token(Token = "0x40080D0")]
    [FieldOffset(Offset = "0x28")]
    [Tooltip("InteractionObject weight curve multipliers for this effector target.")]
    public Multiplier[] multipliers;

    [Token(Token = "0x40080D1")]
    [FieldOffset(Offset = "0x30")]
    [Tooltip(
        "The interaction speed multiplier for this effector. This can be used to make interactions faster/slower for specific effectors."
    )]
    public float interactionSpeedMlp;

    [Token(Token = "0x40080D2")]
    [FieldOffset(Offset = "0x38")]
    [Tooltip(
        "The pivot to twist/swing this interaction target about. For symmetric objects that can be interacted with from a certain angular range."
    )]
    public Transform pivot;

    [Token(Token = "0x40080D3")]
    [FieldOffset(Offset = "0x40")]
    [Tooltip("The axis of twisting the interaction target (blue line).")]
    public Vector3 twistAxis;

    [Token(Token = "0x40080D4")]
    [FieldOffset(Offset = "0x4C")]
    [Tooltip("The weight of twisting the interaction target towards the effector bone in the start of the interaction.")]
    public float twistWeight;

    [Token(Token = "0x40080D5")]
    [FieldOffset(Offset = "0x50")]
    [Tooltip(
        "The weight of swinging the interaction target towards the effector bone in the start of the interaction. Swing is defined as a 3-DOF rotation around any axis, while twist is only around the twist axis."
    )]
    public float swingWeight;

    [Token(Token = "0x40080D6")]
    [FieldOffset(Offset = "0x54")]
    [Tooltip(
        "If true, will twist/swing around the pivot only once at the start of the interaction. If false, will continue rotating throuout the whole interaction."
    )]
    public bool rotateOnce;

    [Token(Token = "0x40080D7")]
    [FieldOffset(Offset = "0x58")]
    private Quaternion defaultLocalRotation;

    [Token(Token = "0x40080D8")]
    [FieldOffset(Offset = "0x68")]
    private Transform lastPivot;

    [Token(Token = "0x600891A")]
    [Address(RVA = "0x23FB9F0", Offset = "0x23FA3F0", VA = "0x1823FB9F0")]
    [ContextMenu("TUTORIAL VIDEO (PART 1: BASICS)")]
    private void OpenTutorial1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600891A token=0x600891A RVA=0x23FB9F0");
    }

    [Token(Token = "0x600891B")]
    [Address(RVA = "0x23FBA50", Offset = "0x23FA450", VA = "0x1823FBA50")]
    [ContextMenu("TUTORIAL VIDEO (PART 2: PICKING UP...)")]
    private void OpenTutorial2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600891B token=0x600891B RVA=0x23FBA50");
    }

    [Token(Token = "0x600891C")]
    [Address(RVA = "0x23FBAB0", Offset = "0x23FA4B0", VA = "0x1823FBAB0")]
    [ContextMenu("TUTORIAL VIDEO (PART 3: ANIMATION)")]
    private void OpenTutorial3()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600891C token=0x600891C RVA=0x23FBAB0");
    }

    [Token(Token = "0x600891D")]
    [Address(RVA = "0x23FBB10", Offset = "0x23FA510", VA = "0x1823FBB10")]
    [ContextMenu("TUTORIAL VIDEO (PART 4: TRIGGERS)")]
    private void OpenTutorial4()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600891D token=0x600891D RVA=0x23FBB10");
    }

    [Token(Token = "0x600891E")]
    [Address(RVA = "0x23FBB70", Offset = "0x23FA570", VA = "0x1823FBB70")]
    [ContextMenu("Support Group")]
    private void SupportGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600891E token=0x600891E RVA=0x23FBB70");
    }

    [Token(Token = "0x600891F")]
    [Address(RVA = "0x23FBBD0", Offset = "0x23FA5D0", VA = "0x1823FBBD0")]
    [ContextMenu("Asset Store Thread")]
    private void ASThread()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600891F token=0x600891F RVA=0x23FBBD0");
    }

    [Token(Token = "0x6008920")]
    [Address(RVA = "0x23FBC30", Offset = "0x23FA630", VA = "0x1823FBC30")]
    public float GetValue(InteractionObject.WeightCurve.Type curveType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008920 token=0x6008920 RVA=0x23FBC30");
    }

    [Token(Token = "0x6008921")]
    [Address(RVA = "0x23FBCB0", Offset = "0x23FA6B0", VA = "0x1823FBCB0")]
    public void ResetRotation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008921 token=0x6008921 RVA=0x23FBCB0");
    }

    [Token(Token = "0x6008922")]
    [Address(RVA = "0x23FBE10", Offset = "0x23FA810", VA = "0x1823FBE10")]
    public void RotateTo(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008922 token=0x6008922 RVA=0x23FBE10");
    }

    [Token(Token = "0x6008923")]
    [Address(RVA = "0x23FCE90", Offset = "0x23FB890", VA = "0x1823FCE90")]
    [ContextMenu("User Manual")]
    private void OpenUserManual()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008923 token=0x6008923 RVA=0x23FCE90");
    }

    [Token(Token = "0x6008924")]
    [Address(RVA = "0x23FCEF0", Offset = "0x23FB8F0", VA = "0x1823FCEF0")]
    [ContextMenu("Scrpt Reference")]
    private void OpenScriptReference()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008924 token=0x6008924 RVA=0x23FCEF0");
    }

    [Token(Token = "0x6008925")]
    [Address(RVA = "0x23FCF50", Offset = "0x23FB950", VA = "0x1823FCF50")]
    public InteractionTarget()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008925 token=0x6008925 RVA=0x23FCF50");
    }
}
