// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x20035A3")]
public class TriggerWithId : MonoBehaviour, IPhysicsTrigger, IInteractive
{
    [Token(Token = "0x40112C5")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private string _id;

    [Token(Token = "0x40112C6")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private readonly string Description__BackingField;

    [Token(Token = "0x170035CF")]
    public string Id
    {
        [Token(Token = "0x601493C")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x0601493C nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._id;
        }
    }

    [Token(Token = "0x170035D0")]
    public string Description
    {
        [Token(Token = "0x601493D")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0", Slot = "8")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601493D nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Description__BackingField;
        }
    }

    [Token(Token = "0x601493E")]
    [Address(RVA = "0x13A8DD0", Offset = "0x13A77D0", VA = "0x1813A8DD0", Slot = "9")]
    protected virtual void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601493E token=0x601493E RVA=0x13A8DD0");
    }

    [Token(Token = "0x601493F")]
    [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
    public void SetId(string id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601493F token=0x601493F RVA=0x710A20");
    }

    [Token(Token = "0x6014940")]
    [Address(RVA = "0x13A8E40", Offset = "0x13A7840", VA = "0x1813A8E40", Slot = "4")]
    public void OnTriggerEnter(Collider col)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014940 token=0x6014940 RVA=0x13A8E40");
    }

    [Token(Token = "0x6014941")]
    [Address(RVA = "0x13A8F90", Offset = "0x13A7990", VA = "0x1813A8F90", Slot = "10")]
    protected virtual void TriggerEnter(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014941 token=0x6014941 RVA=0x13A8F90");
    }

    [Token(Token = "0x6014942")]
    [Address(RVA = "0x13A9070", Offset = "0x13A7A70", VA = "0x1813A9070", Slot = "5")]
    public void OnTriggerExit(Collider col)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014942 token=0x6014942 RVA=0x13A9070");
    }

    [Token(Token = "0x6014943")]
    [Address(RVA = "0x13A91C0", Offset = "0x13A7BC0", VA = "0x1813A91C0", Slot = "11")]
    protected virtual void TriggerExit(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014943 token=0x6014943 RVA=0x13A91C0");
    }

    [Token(Token = "0x6014944")]
    [Address(RVA = "0x13A9260", Offset = "0x13A7C60", VA = "0x1813A9260")]
    public TriggerWithId()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014944 token=0x6014944 RVA=0x13A9260");
    }

    [Token(Token = "0x6014945")]
    [Address(RVA = "0x8209B0", Offset = "0x81F3B0", VA = "0x1808209B0", Slot = "6")]
    private bool IPhysicsTrigger_002Eget_enabled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014945 token=0x6014945 RVA=0x8209B0");
    }

    [Token(Token = "0x6014946")]
    [Address(RVA = "0x820A50", Offset = "0x81F450", VA = "0x180820A50", Slot = "7")]
    private void IPhysicsTrigger_002Eset_enabled(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014946 token=0x6014946 RVA=0x820A50");
    }
}
