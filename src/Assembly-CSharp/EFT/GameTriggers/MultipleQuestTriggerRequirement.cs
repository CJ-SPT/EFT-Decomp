// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using EFT.Quests;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.GameTriggers;

[Serializable]
[Token(Token = "0x2003379")]
public class MultipleQuestTriggerRequirement : ITriggerRequirement, IDisposable
{
    [Token(Token = "0x401085B")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    private string[] _questTemplateIds;

    [Token(Token = "0x401085C")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private bool _requireAll;

    [Token(Token = "0x401085D")]
    [FieldOffset(Offset = "0x19")]
    [SerializeField]
    private bool _includeMarkedAsFailed;

    [Token(Token = "0x601382D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "4")]
    public void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601382D token=0x601382D RVA=0x6C2000");
    }

    [Token(Token = "0x601382E")]
    [Address(RVA = "0x1262240", Offset = "0x1260C40", VA = "0x181262240", Slot = "5")]
    public bool Check(InventoryController inventoryController, SkillManager skillManager)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601382E token=0x601382E RVA=0x1262240");
    }

    [Token(Token = "0x601382F")]
    [Address(RVA = "0x1262520", Offset = "0x1260F20", VA = "0x181262520")]
    private bool CheckQuest(string questTemplateId, QuestController questController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601382F token=0x601382F RVA=0x1262520");
    }

    [Token(Token = "0x6013830")]
    [Address(RVA = "0x1262760", Offset = "0x1261160", VA = "0x181262760", Slot = "6")]
    public bool TryRedeem(InventoryController inventoryController, SkillManager skillManager)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013830 token=0x6013830 RVA=0x1262760");
    }

    [Token(Token = "0x6013831")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013831 token=0x6013831 RVA=0x6C2000");
    }

    [Token(Token = "0x6013832")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public MultipleQuestTriggerRequirement()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013832 token=0x6013832 RVA=0x6C2000");
    }
}
