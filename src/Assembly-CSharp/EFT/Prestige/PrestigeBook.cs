// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.Quests;
using Il2CppDummyDll;

namespace EFT.Prestige;

[Token(Token = "0x2002813")]
public sealed class PrestigeBook : ConditionalBook<PrestigeLevel>, IDisposable
{
    [Token(Token = "0x400E033")]
    [FieldOffset(Offset = "0x88")]
    private readonly IEnumerable<PrestigeStatusData> _completedStatuses;

    [Token(Token = "0x400E034")]
    [FieldOffset(Offset = "0x90")]
    private readonly IReadOnlyList<PrestigeTemplate> _templates;

    [Token(Token = "0x600FA53")]
    [Address(RVA = "0xE799E0", Offset = "0xE783E0", VA = "0x180E799E0")]
    public PrestigeBook(
        string profileId,
        EPlayerSide profileGroup,
        IEnumerable<PrestigeStatusData> prestigeStatusData,
        Dictionary<MongoID, TaskConditionCounter> conditionCounters
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA53 token=0x600FA53 RVA=0xE799E0");
    }

    [Token(Token = "0x600FA54")]
    [Address(RVA = "0xE79C20", Offset = "0xE78620", VA = "0x180E79C20")]
    private void CreatePrestigeLevel(PrestigeTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA54 token=0x600FA54 RVA=0xE79C20");
    }

    [Token(Token = "0x600FA55")]
    [Address(RVA = "0xE79CE0", Offset = "0xE786E0", VA = "0x180E79CE0", Slot = "33")]
    public override void LoadAll()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA55 token=0x600FA55 RVA=0xE79CE0");
    }

    [Token(Token = "0x600FA56")]
    [Address(RVA = "0xE79EA0", Offset = "0xE788A0", VA = "0x180E79EA0")]
    private PrestigeStatusData GetStatus(PrestigeTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA56 token=0x600FA56 RVA=0xE79EA0");
    }

    [Token(Token = "0x600FA57")]
    [Address(RVA = "0xE7A0E0", Offset = "0xE78AE0", VA = "0x180E7A0E0")]
    private void TryCreatePrestigeLevel(PrestigeTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA57 token=0x600FA57 RVA=0xE7A0E0");
    }

    [Token(Token = "0x600FA58")]
    [Address(RVA = "0xE7A330", Offset = "0xE78D30", VA = "0x180E7A330", Slot = "34")]
    public override void RemoveConditionalsWithoutTemplate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA58 token=0x600FA58 RVA=0xE7A330");
    }

    [Token(Token = "0x600FA59")]
    [Address(RVA = "0xE7A460", Offset = "0xE78E60", VA = "0x180E7A460")]
    private bool ContainsTemplate(MongoID templateId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA59 token=0x600FA59 RVA=0xE7A460");
    }

    [Token(Token = "0x600FA5A")]
    [Address(RVA = "0xE7A5C0", Offset = "0xE78FC0", VA = "0x180E7A5C0", Slot = "35")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA5A token=0x600FA5A RVA=0xE7A5C0");
    }
}
