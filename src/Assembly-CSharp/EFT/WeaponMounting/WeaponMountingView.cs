// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.WeaponMounting;

[Token(Token = "0x2002838")]
public class WeaponMountingView : MonoBehaviour
{
    [Token(Token = "0x400E0E8")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    [SerializeField]
    private Transform GridRoot__BackingField;

    [Token(Token = "0x17002523")]
    public Transform GridRoot
    {
        [Token(Token = "0x600FB9F")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FB9F nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GridRoot__BackingField;
        }
        [Token(Token = "0x600FBA0")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FBA0 token=0x600FBA0 RVA=0x710A20"); }
    }

    [Token(Token = "0x600FBA1")]
    [Address(RVA = "0xE86D40", Offset = "0xE85740", VA = "0x180E86D40")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FBA1 token=0x600FBA1 RVA=0xE86D40");
    }

    [Token(Token = "0x600FBA2")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public WeaponMountingView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FBA2 token=0x600FBA2 RVA=0x6C3700");
    }
}
