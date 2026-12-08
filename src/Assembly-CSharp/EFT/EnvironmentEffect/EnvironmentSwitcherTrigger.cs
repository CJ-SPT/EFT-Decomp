// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.EnvironmentEffect;

[Token(Token = "0x20033B1")]
[Obsolete]
[RequireComponent(typeof(Collider))]
public class EnvironmentSwitcherTrigger : MonoBehaviour, IPhysicsTriggerWithStay, IPhysicsTrigger
{
    [Token(Token = "0x4010925")]
    [FieldOffset(Offset = "0x20")]
    [Header("Синяя стрелка (ось Z) должна указывать наружу помещения")]
    public float MaxDaylight;

    [Token(Token = "0x4010926")]
    [FieldOffset(Offset = "0x24")]
    public bool ChangeHarmonics;

    [Token(Token = "0x4010927")]
    [FieldOffset(Offset = "0x28")]
    public float FadeTime;

    [Token(Token = "0x4010928")]
    [FieldOffset(Offset = "0x2C")]
    public Color IndorColor;

    [Token(Token = "0x4010929")]
    [FieldOffset(Offset = "0x3C")]
    [Space(15f)]
    public float SSAOIntensity;

    [Token(Token = "0x401092A")]
    [FieldOffset(Offset = "0x40")]
    public int IndorShadowDistance;

    [Token(Token = "0x401092B")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private readonly string Description__BackingField;

    [Token(Token = "0x170032F2")]
    public string Description
    {
        [Token(Token = "0x60139B5")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780", Slot = "9")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060139B5 nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Description__BackingField;
        }
    }

    [Token(Token = "0x60139B6")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
    public void OnTriggerEnter(Collider col)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139B6 token=0x60139B6 RVA=0x6C2000");
    }

    [Token(Token = "0x60139B7")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "4")]
    private void IPhysicsTriggerWithStay_002EOnTriggerStayCustom(Collider enteredCollider, Collider triggerCollider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139B7 token=0x60139B7 RVA=0x6C2000");
    }

    [Token(Token = "0x60139B8")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    public void OnTriggerExit(Collider col)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139B8 token=0x60139B8 RVA=0x6C2000");
    }

    [Token(Token = "0x60139B9")]
    [Address(RVA = "0x1272CF0", Offset = "0x12716F0", VA = "0x181272CF0")]
    public void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139B9 token=0x60139B9 RVA=0x1272CF0");
    }

    [Token(Token = "0x60139BA")]
    [Address(RVA = "0x1273670", Offset = "0x1272070", VA = "0x181273670")]
    public void OnDrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139BA token=0x60139BA RVA=0x1273670");
    }

    [Token(Token = "0x60139BB")]
    [Address(RVA = "0x1273900", Offset = "0x1272300", VA = "0x181273900")]
    public EnvironmentSwitcherTrigger()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139BB token=0x60139BB RVA=0x1273900");
    }

    [Token(Token = "0x60139BC")]
    [Address(RVA = "0x8209B0", Offset = "0x81F3B0", VA = "0x1808209B0", Slot = "7")]
    private bool IPhysicsTrigger_002Eget_enabled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139BC token=0x60139BC RVA=0x8209B0");
    }

    [Token(Token = "0x60139BD")]
    [Address(RVA = "0x820A50", Offset = "0x81F450", VA = "0x180820A50", Slot = "8")]
    private void IPhysicsTrigger_002Eset_enabled(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139BD token=0x60139BD RVA=0x820A50");
    }
}
