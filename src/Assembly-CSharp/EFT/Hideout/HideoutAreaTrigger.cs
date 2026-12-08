// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Hideout;

[Token(Token = "0x20024EA")]
public sealed class HideoutAreaTrigger : MonoBehaviour, IPhysicsTrigger
{
    [Token(Token = "0x400D05C")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private List<HideoutInteractionTrigger> _levelTriggers;

    [Token(Token = "0x400D05D")]
    [FieldOffset(Offset = "0x28")]
    private HideoutArea _area;

    [Token(Token = "0x400D05E")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private readonly string Description__BackingField;

    [Token(Token = "0x17002195")]
    public string Description
    {
        [Token(Token = "0x600E83D")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440", Slot = "8")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E83D nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Description__BackingField;
        }
    }

    [Token(Token = "0x600E83E")]
    [Address(RVA = "0xCF2840", Offset = "0xCF1240", VA = "0x180CF2840")]
    public void Init(HideoutArea area)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E83E token=0x600E83E RVA=0xCF2840");
    }

    [Token(Token = "0x600E83F")]
    [Address(RVA = "0xCF2A70", Offset = "0xCF1470", VA = "0x180CF2A70", Slot = "4")]
    public void OnTriggerEnter(Collider col)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E83F token=0x600E83F RVA=0xCF2A70");
    }

    [Token(Token = "0x600E840")]
    [Address(RVA = "0xCF2C80", Offset = "0xCF1680", VA = "0x180CF2C80", Slot = "5")]
    public void OnTriggerExit(Collider col)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E840 token=0x600E840 RVA=0xCF2C80");
    }

    [Token(Token = "0x600E841")]
    [Address(RVA = "0xCF2E90", Offset = "0xCF1890", VA = "0x180CF2E90")]
    public HideoutAreaTrigger()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E841 token=0x600E841 RVA=0xCF2E90");
    }

    [Token(Token = "0x600E842")]
    [Address(RVA = "0x8209B0", Offset = "0x81F3B0", VA = "0x1808209B0", Slot = "6")]
    private bool IPhysicsTrigger_002Eget_enabled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E842 token=0x600E842 RVA=0x8209B0");
    }

    [Token(Token = "0x600E843")]
    [Address(RVA = "0x820A50", Offset = "0x81F450", VA = "0x180820A50", Slot = "7")]
    private void IPhysicsTrigger_002Eset_enabled(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E843 token=0x600E843 RVA=0x820A50");
    }
}
