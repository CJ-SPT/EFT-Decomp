// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Interactive;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Hideout;

[Token(Token = "0x200250E")]
public sealed class HideoutInteractionTrigger : InteractableObject, IHideoutAreaWrapper, IPhysicsTrigger
{
    [Token(Token = "0x400D0F8")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private HideoutArea Area__BackingField;

    [Token(Token = "0x400D0F9")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private readonly string Description__BackingField;

    [Token(Token = "0x170021A7")]
    public HideoutArea Area
    {
        [Token(Token = "0x600E8E2")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750", Slot = "20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E8E2 nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Area__BackingField;
        }
        [Token(Token = "0x600E8E3")]
        [Address(RVA = "0x722760", Offset = "0x721160", VA = "0x180722760")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8E3 token=0x600E8E3 RVA=0x722760"); }
    }

    [Token(Token = "0x170021A8")]
    public string Description
    {
        [Token(Token = "0x600E8E4")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0", Slot = "25")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E8E4 nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Description__BackingField;
        }
    }

    [Token(Token = "0x600E8E5")]
    [Address(RVA = "0x722760", Offset = "0x721160", VA = "0x180722760")]
    public void Init(HideoutArea area)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8E5 token=0x600E8E5 RVA=0x722760");
    }

    [Token(Token = "0x600E8E6")]
    [Address(RVA = "0xD02010", Offset = "0xD00A10", VA = "0x180D02010", Slot = "21")]
    public void OnTriggerEnter(Collider col)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8E6 token=0x600E8E6 RVA=0xD02010");
    }

    [Token(Token = "0x600E8E7")]
    [Address(RVA = "0xD02210", Offset = "0xD00C10", VA = "0x180D02210", Slot = "22")]
    public void OnTriggerExit(Collider col)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8E7 token=0x600E8E7 RVA=0xD02210");
    }

    [Token(Token = "0x600E8E8")]
    [Address(RVA = "0xD02410", Offset = "0xD00E10", VA = "0x180D02410")]
    public HideoutInteractionTrigger()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8E8 token=0x600E8E8 RVA=0xD02410");
    }

    [Token(Token = "0x600E8E9")]
    [Address(RVA = "0x8209B0", Offset = "0x81F3B0", VA = "0x1808209B0", Slot = "23")]
    private bool IPhysicsTrigger_002Eget_enabled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8E9 token=0x600E8E9 RVA=0x8209B0");
    }

    [Token(Token = "0x600E8EA")]
    [Address(RVA = "0x820A50", Offset = "0x81F450", VA = "0x180820A50", Slot = "24")]
    private void IPhysicsTrigger_002Eset_enabled(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8EA token=0x600E8EA RVA=0x820A50");
    }
}
