// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000B40")]
public class BipodViewController : MonoBehaviour
{
    [Token(Token = "0x400439D")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    [SerializeField]
    private EBipodToggleDirection BipodToggleDirection__BackingField;

    [Token(Token = "0x17000C57")]
    public EBipodToggleDirection BipodToggleDirection
    {
        [Token(Token = "0x6004FE9")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06004FE9 nativeRVA=0x8093C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BipodToggleDirection__BackingField;
        }
        [Token(Token = "0x6004FEA")]
        [Address(RVA = "0x8093D0", Offset = "0x807DD0", VA = "0x1808093D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06004FEA nativeRVA=0x8093D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.BipodToggleDirection__BackingField = value;
        }
    }

    [Token(Token = "0x6004FEB")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public BipodViewController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FEB token=0x6004FEB RVA=0x6C3700");
    }
}
