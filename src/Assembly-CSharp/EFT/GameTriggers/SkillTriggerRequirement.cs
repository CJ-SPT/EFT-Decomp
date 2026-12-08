// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.GameTriggers;

[Serializable]
[Token(Token = "0x200337B")]
public class SkillTriggerRequirement : ITriggerRequirement, IDisposable
{
    [Token(Token = "0x4010860")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    private ESkillId _skillId;

    [Token(Token = "0x4010861")]
    [FieldOffset(Offset = "0x14")]
    [SerializeField]
    private int _minLevel;

    [Token(Token = "0x6013838")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "4")]
    public void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013838 token=0x6013838 RVA=0x6C2000");
    }

    [Token(Token = "0x6013839")]
    [Address(RVA = "0x1262BB0", Offset = "0x12615B0", VA = "0x181262BB0", Slot = "5")]
    public bool Check(InventoryController inventoryController, SkillManager skillManager)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013839 token=0x6013839 RVA=0x1262BB0");
    }

    [Token(Token = "0x601383A")]
    [Address(RVA = "0x1262CF0", Offset = "0x12616F0", VA = "0x181262CF0", Slot = "6")]
    public bool TryRedeem(InventoryController inventoryController, SkillManager skillManager)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601383A token=0x601383A RVA=0x1262CF0");
    }

    [Token(Token = "0x601383B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601383B token=0x601383B RVA=0x6C2000");
    }

    [Token(Token = "0x601383C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public SkillTriggerRequirement()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601383C token=0x601383C RVA=0x6C2000");
    }
}
