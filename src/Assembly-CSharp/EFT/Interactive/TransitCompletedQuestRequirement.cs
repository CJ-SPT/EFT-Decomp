// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Quests;
using Il2CppDummyDll;

namespace EFT.Interactive;

[Serializable]
[Token(Token = "0x2003522")]
public sealed class TransitCompletedQuestRequirement : TransitRequirement
{
    [Token(Token = "0x4010FD8")]
    [FieldOffset(Offset = "0x18")]
    private readonly string _completedQuestId;

    [Token(Token = "0x6014593")]
    [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
    public TransitCompletedQuestRequirement(string completedQuestId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014593 token=0x6014593 RVA=0x759C30");
    }

    [Token(Token = "0x6014594")]
    [Address(RVA = "0xA8D1C0", Offset = "0xA8BBC0", VA = "0x180A8D1C0", Slot = "8")]
    public override string GetLocalizedTip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014594 token=0x6014594 RVA=0xA8D1C0");
    }

    [Token(Token = "0x6014595")]
    [Address(RVA = "0x13644F0", Offset = "0x1362EF0", VA = "0x1813644F0", Slot = "9")]
    public override bool Met(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014595 token=0x6014595 RVA=0x13644F0");
    }

    [Token(Token = "0x6014596")]
    [Address(RVA = "0x13648A0", Offset = "0x13632A0", VA = "0x1813648A0")]
    private static bool MatchesCompletedQuest(string questTemplateId, QuestController questController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014596 token=0x6014596 RVA=0x13648A0");
    }

    [Token(Token = "0x6014597")]
    [Address(RVA = "0x1364910", Offset = "0x1363310", VA = "0x181364910")]
    private static Quest FindQuest(string questTemplateId, QuestController questController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014597 token=0x6014597 RVA=0x1364910");
    }
}
