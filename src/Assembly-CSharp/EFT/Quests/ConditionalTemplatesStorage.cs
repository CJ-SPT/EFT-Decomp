// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using EFT.Achievements;
using Il2CppDummyDll;

namespace EFT.Quests;

[Token(Token = "0x2004178")]
public sealed class ConditionalTemplatesStorage
{
    [Token(Token = "0x2004179")]
    public struct FreeChangesCount
    {
        [Token(Token = "0x4015477")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int CurrentValue;

        [Token(Token = "0x4015478")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4")]
        public int MaxValue;

        [Token(Token = "0x6018F8C")]
        [Address(RVA = "0x6C2020", Offset = "0x6C0A20", VA = "0x1806C2020")]
        public FreeChangesCount(int currentValue, int maxValue)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F8C token=0x6018F8C RVA=0x6C2020");
        }
    }

    [Token(Token = "0x4015470")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly Lazy<ConditionalTemplatesStorage> _instance;

    [Token(Token = "0x4015471")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    public readonly QuestTemplatesCollection GlobalQuestTemplates;

    [Token(Token = "0x4015472")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    public readonly AchievementTemplatesCollection GlobalAchievementTemplates;

    [Token(Token = "0x4015473")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly Dictionary<string, QuestTemplatesCollection> _profileQuestTemplates;

    [Token(Token = "0x4015474")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private readonly Dictionary<string, QuestChangeRequirement> _questRequirements;

    [Token(Token = "0x4015475")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private readonly Dictionary<string, FreeChangesCount> _freeChanges;

    [Token(Token = "0x4015476")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private readonly Dictionary<string, string[]> _questChains;

    [Token(Token = "0x17003E49")]
    public static ConditionalTemplatesStorage Instance
    {
        [Token(Token = "0x6018F78")]
        [Address(RVA = "0x19CFB60", Offset = "0x19CE560", VA = "0x1819CFB60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F78 token=0x6018F78 RVA=0x19CFB60"); }
    }

    [Token(Token = "0x17003E4A")]
    public IReadOnlyDictionary<string, string[]> QuestChains
    {
        [Token(Token = "0x6018F79")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F79 token=0x6018F79 RVA=0x72C150"); }
    }

    [Token(Token = "0x6018F7A")]
    [Address(RVA = "0x19CFBE0", Offset = "0x19CE5E0", VA = "0x1819CFBE0")]
    public IReadOnlyCollection<QuestTemplate> GetAllProfileQuestTemplates(string profileId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F7A token=0x6018F7A RVA=0x19CFBE0");
    }

    [Token(Token = "0x6018F7B")]
    [Address(RVA = "0x19CFC40", Offset = "0x19CE640", VA = "0x1819CFC40")]
    public IReadOnlyCollection<QuestTemplate> GetAllQuestTemplates()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F7B token=0x6018F7B RVA=0x19CFC40");
    }

    [Token(Token = "0x6018F7C")]
    [Address(RVA = "0x19CFCB0", Offset = "0x19CE6B0", VA = "0x1819CFCB0")]
    public IReadOnlyCollection<AchievementTemplate> GetAllAchievementTemplates()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F7C token=0x6018F7C RVA=0x19CFCB0");
    }

    [Token(Token = "0x6018F7D")]
    private IReadOnlyCollection<TTemplate> GetAllTemplates<TTemplate, TTemplateCollection>(
        IReadOnlyCollection<TTemplate> templatesCollection,
        [Optional] Dictionary<string, TTemplateCollection> profileTemplatesDict,
        string profileId = ""
    )
        where TTemplate : class
        where TTemplateCollection : ConditionalTemplatesCollection<TTemplate>
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F7D token=0x6018F7D RVA=unavailable");
    }

    [Token(Token = "0x6018F7E")]
    [Address(RVA = "0x19CFD20", Offset = "0x19CE720", VA = "0x1819CFD20")]
    public void AddGlobalQuestTemplates(IEnumerable<QuestTemplate> globalTemplates)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F7E token=0x6018F7E RVA=0x19CFD20");
    }

    [Token(Token = "0x6018F7F")]
    [Address(RVA = "0x19CFD80", Offset = "0x19CE780", VA = "0x1819CFD80")]
    public void AddGlobalAchievementTemplates(IEnumerable<AchievementTemplate> globalTemplates)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F7F token=0x6018F7F RVA=0x19CFD80");
    }

    [Token(Token = "0x6018F80")]
    [Address(RVA = "0x19CFDE0", Offset = "0x19CE7E0", VA = "0x1819CFDE0")]
    public void RemoveProfileQuestTemplate(string profileId, QuestTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F80 token=0x6018F80 RVA=0x19CFDE0");
    }

    [Token(Token = "0x6018F81")]
    [Address(RVA = "0x19CFE70", Offset = "0x19CE870", VA = "0x1819CFE70")]
    public void AddProfileQuestTemplates(string profileId, IEnumerable<QuestTemplate> profileTemplates)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F81 token=0x6018F81 RVA=0x19CFE70");
    }

    [Token(Token = "0x6018F82")]
    [Address(RVA = "0x19CFF00", Offset = "0x19CE900", VA = "0x1819CFF00")]
    public bool AddProfileQuestTemplate(string profileId, QuestTemplate profileTemplate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F82 token=0x6018F82 RVA=0x19CFF00");
    }

    [Token(Token = "0x6018F83")]
    [Address(RVA = "0x19CFF90", Offset = "0x19CE990", VA = "0x1819CFF90")]
    public void SetQuestChains(Dictionary<string, string[]> questChains)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F83 token=0x6018F83 RVA=0x19CFF90");
    }

    [Token(Token = "0x6018F84")]
    private TTemplatesCollection GetTemplatesCollection<TTemplate, TTemplatesCollection>(
        string profileId,
        IDictionary<string, TTemplatesCollection> conditionalTemplatesCollection
    )
        where TTemplate : class
        where TTemplatesCollection : ConditionalTemplatesCollection<TTemplate>, new()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F84 token=0x6018F84 RVA=unavailable");
    }

    [Token(Token = "0x6018F85")]
    [Address(RVA = "0x19D02C0", Offset = "0x19CECC0", VA = "0x1819D02C0")]
    public void SetChangeRequirements(Dictionary<string, QuestChangeRequirement> requirements)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F85 token=0x6018F85 RVA=0x19D02C0");
    }

    [Token(Token = "0x6018F86")]
    [Address(RVA = "0x19D0610", Offset = "0x19CF010", VA = "0x1819D0610")]
    public QuestChangeRequirement GetChangeRequirements(string templateId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F86 token=0x6018F86 RVA=0x19D0610");
    }

    [Token(Token = "0x6018F87")]
    [Address(RVA = "0x19D06C0", Offset = "0x19CF0C0", VA = "0x1819D06C0")]
    public void SetFreeChanges(string templateId, int current, int max)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F87 token=0x6018F87 RVA=0x19D06C0");
    }

    [Token(Token = "0x6018F88")]
    [Address(RVA = "0x19D0760", Offset = "0x19CF160", VA = "0x1819D0760")]
    public bool TryGetFreeChanges(string templateId, out FreeChangesCount value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F88 token=0x6018F88 RVA=0x19D0760");
    }

    [Token(Token = "0x6018F89")]
    [Address(RVA = "0x19D0830", Offset = "0x19CF230", VA = "0x1819D0830")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F89 token=0x6018F89 RVA=0x19D0830");
    }

    [Token(Token = "0x6018F8A")]
    [Address(RVA = "0x19D08F0", Offset = "0x19CF2F0", VA = "0x1819D08F0")]
    public ConditionalTemplatesStorage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F8A token=0x6018F8A RVA=0x19D08F0");
    }

    [Token(Token = "0x6018F8B")]
    [Address(RVA = "0x19D0DA0", Offset = "0x19CF7A0", VA = "0x1819D0DA0")]
    static ConditionalTemplatesStorage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F8B token=0x6018F8B RVA=0x19D0DA0");
    }
}
