// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.Quests;
using Il2CppDummyDll;

namespace EFT.Interactive;

[Serializable]
[Token(Token = "0x2003520")]
public sealed class QuestRequirement : TransitRequirement
{
    [Token(Token = "0x4010FD5")]
    [FieldOffset(Offset = "0x18")]
    private List<string> _questTemplateIds;

    [Token(Token = "0x601458C")]
    [Address(RVA = "0x1363D80", Offset = "0x1362780", VA = "0x181363D80")]
    public QuestRequirement(IReadOnlyList<string> questTemplateIds, string conditionsQuestRequirementTipKey)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601458C token=0x601458C RVA=0x1363D80");
    }

    [Token(Token = "0x601458D")]
    [Address(RVA = "0x1363EB0", Offset = "0x13628B0", VA = "0x181363EB0", Slot = "9")]
    public override bool Met(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601458D token=0x601458D RVA=0x1363EB0");
    }

    [Token(Token = "0x601458E")]
    [Address(RVA = "0x1364060", Offset = "0x1362A60", VA = "0x181364060")]
    private bool CheckQuest(string questTemplateId, QuestController questController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601458E token=0x601458E RVA=0x1364060");
    }
}
