// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.FinalIK;

[Token(Token = "0x20014D8")]
[HelpURL("https://www.youtube.com/watch?v=9MiZiaJorws&index=6&list=PLVxSIA1OaTOu8Nos3CalXbJ2DrKnntMv6")]
[AddComponentMenu("Scripts/RootMotion.FinalIK/Grounder/Grounder Full Body Biped")]
public class GrounderFBBIK : Grounder
{
    [Serializable]
    [Token(Token = "0x20014D9")]
    public class SpineEffector
    {
        [Token(Token = "0x4007E98")]
        [FieldOffset(Offset = "0x10")]
        [Tooltip("The type of the effector.")]
        public FullBodyBipedEffector effectorType;

        [Token(Token = "0x4007E99")]
        [FieldOffset(Offset = "0x14")]
        [Tooltip("The weight of horizontal bend offset towards the slope.")]
        public float horizontalWeight;

        [Token(Token = "0x4007E9A")]
        [FieldOffset(Offset = "0x18")]
        [Tooltip("The vertical bend offset weight.")]
        public float verticalWeight;

        [Token(Token = "0x600864D")]
        [Address(RVA = "0xEDE9F0", Offset = "0xEDD3F0", VA = "0x180EDE9F0")]
        public SpineEffector()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600864D token=0x600864D RVA=0xEDE9F0");
        }
    }

    [Token(Token = "0x4007E91")]
    [FieldOffset(Offset = "0x48")]
    [Tooltip("Reference to the FBBIK componet.")]
    public FullBodyBipedIK ik;

    [Token(Token = "0x4007E92")]
    [FieldOffset(Offset = "0x50")]
    [Tooltip("The amount of spine bending towards upward slopes.")]
    public float spineBend;

    [Token(Token = "0x4007E93")]
    [FieldOffset(Offset = "0x54")]
    [Tooltip("The interpolation speed of spine bending.")]
    public float spineSpeed;

    [Token(Token = "0x4007E94")]
    [FieldOffset(Offset = "0x58")]
    public SpineEffector[] spine;

    [Token(Token = "0x4007E95")]
    [FieldOffset(Offset = "0x60")]
    private Transform[] feet;

    [Token(Token = "0x4007E96")]
    [FieldOffset(Offset = "0x68")]
    private Vector3 spineOffset;

    [Token(Token = "0x4007E97")]
    [FieldOffset(Offset = "0x74")]
    private bool firstSolve;

    [Token(Token = "0x600863F")]
    [Address(RVA = "0x239A550", Offset = "0x2398F50", VA = "0x18239A550")]
    [ContextMenu("TUTORIAL VIDEO")]
    private void OpenTutorial()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600863F token=0x600863F RVA=0x239A550");
    }

    [Token(Token = "0x6008640")]
    [Address(RVA = "0x239A5B0", Offset = "0x2398FB0", VA = "0x18239A5B0", Slot = "5")]
    [ContextMenu("User Manual")]
    protected override void OpenUserManual()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008640 token=0x6008640 RVA=0x239A5B0");
    }

    [Token(Token = "0x6008641")]
    [Address(RVA = "0x239A610", Offset = "0x2399010", VA = "0x18239A610", Slot = "6")]
    [ContextMenu("Scrpt Reference")]
    protected override void OpenScriptReference()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008641 token=0x6008641 RVA=0x239A610");
    }

    [Token(Token = "0x6008642")]
    [Address(RVA = "0x239A670", Offset = "0x2399070", VA = "0x18239A670", Slot = "4")]
    public override void ResetPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008642 token=0x6008642 RVA=0x239A670");
    }

    [Token(Token = "0x6008643")]
    [Address(RVA = "0x239A6E0", Offset = "0x23990E0", VA = "0x18239A6E0")]
    private bool IsReadyToInitiate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008643 token=0x6008643 RVA=0x239A6E0");
    }

    [Token(Token = "0x6008644")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008644 token=0x6008644 RVA=0x6C2000");
    }

    [Token(Token = "0x6008645")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void FixedUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008645 token=0x6008645 RVA=0x6C2000");
    }

    [Token(Token = "0x6008646")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008646 token=0x6008646 RVA=0x6C2000");
    }

    [Token(Token = "0x6008647")]
    [Address(RVA = "0x239A7E0", Offset = "0x23991E0", VA = "0x18239A7E0")]
    public void Initiate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008647 token=0x6008647 RVA=0x239A7E0");
    }

    [Token(Token = "0x6008648")]
    [Address(RVA = "0x239AB90", Offset = "0x2399590", VA = "0x18239AB90")]
    private void OnSolverUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008648 token=0x6008648 RVA=0x239AB90");
    }

    [Token(Token = "0x6008649")]
    [Address(RVA = "0x239B1A0", Offset = "0x2399BA0", VA = "0x18239B1A0")]
    private void SetLegIK(IKEffector effector, Grounding.Leg leg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008649 token=0x6008649 RVA=0x239B1A0");
    }

    [Token(Token = "0x600864A")]
    [Address(RVA = "0x239B620", Offset = "0x239A020", VA = "0x18239B620")]
    private void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600864A token=0x600864A RVA=0x239B620");
    }

    [Token(Token = "0x600864B")]
    [Address(RVA = "0x239B970", Offset = "0x239A370", VA = "0x18239B970")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600864B token=0x600864B RVA=0x239B970");
    }

    [Token(Token = "0x600864C")]
    [Address(RVA = "0x239BB70", Offset = "0x239A570", VA = "0x18239BB70")]
    public GrounderFBBIK()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600864C token=0x600864C RVA=0x239BB70");
    }
}
