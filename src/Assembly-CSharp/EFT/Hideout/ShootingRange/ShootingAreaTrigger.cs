// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Hideout.ShootingRange;

[Token(Token = "0x20026BF")]
public class ShootingAreaTrigger : MonoBehaviour, IPhysicsTrigger
{
    [Token(Token = "0x400D912")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private InteractiveShootingRange[] _targetControllers;

    [Token(Token = "0x400D913")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private readonly string Description__BackingField;

    [Token(Token = "0x17002337")]
    public string Description
    {
        [Token(Token = "0x600F2BF")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0", Slot = "8")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F2BF nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Description__BackingField;
        }
    }

    [Token(Token = "0x600F2BD")]
    [Address(RVA = "0xDE2820", Offset = "0xDE1220", VA = "0x180DE2820", Slot = "4")]
    public void OnTriggerEnter(Collider collider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2BD token=0x600F2BD RVA=0xDE2820");
    }

    [Token(Token = "0x600F2BE")]
    [Address(RVA = "0xDE2890", Offset = "0xDE1290", VA = "0x180DE2890", Slot = "5")]
    public void OnTriggerExit(Collider collider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2BE token=0x600F2BE RVA=0xDE2890");
    }

    [Token(Token = "0x600F2C0")]
    [Address(RVA = "0xDE2900", Offset = "0xDE1300", VA = "0x180DE2900")]
    public ShootingAreaTrigger()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2C0 token=0x600F2C0 RVA=0xDE2900");
    }

    [Token(Token = "0x600F2C1")]
    [Address(RVA = "0x8209B0", Offset = "0x81F3B0", VA = "0x1808209B0", Slot = "6")]
    private bool IPhysicsTrigger_002Eget_enabled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2C1 token=0x600F2C1 RVA=0x8209B0");
    }

    [Token(Token = "0x600F2C2")]
    [Address(RVA = "0x820A50", Offset = "0x81F450", VA = "0x180820A50", Slot = "7")]
    private void IPhysicsTrigger_002Eset_enabled(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2C2 token=0x600F2C2 RVA=0x820A50");
    }
}
