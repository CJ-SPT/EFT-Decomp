// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Collections.Generic;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.Achievements;
using EFT.Quests;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001FE7")]
public interface IQuestSession : IImageLoader
{
    [Token(Token = "0x600CE61")]
    Task<List<QuestTemplate>> RequestQuestsTemplates(bool withCompleted);

    [Token(Token = "0x600CE62")]
    Task<Dictionary<string, string[]>> RequestQuestChains();

    [Token(Token = "0x600CE63")]
    Task<RepeatableQuestsRange[]> GetDailyQuests();

    [Token(Token = "0x600CE64")]
    Task<IResult> QuestChange(string qid);

    [Token(Token = "0x600CE65")]
    Task<IResult> QuestAccept(string questId, bool isRepeatable);

    [Token(Token = "0x600CE66")]
    Task<IResult> AchievementComplete(string qid, bool removeExcessItems);

    [Token(Token = "0x600CE67")]
    Task<IEnumerable<AchievementTemplate>> RequestAchievementsTemplates(bool withCompleted);

    [Token(Token = "0x600CE68")]
    Task<Dictionary<MongoID, float>> RequestAchievementsGlobalProgress();

    [Token(Token = "0x600CE69")]
    Task<List<QuestTemplate>> GetQuestsByCompletableItem(MongoID completableItemTemplateId);

    [Token(Token = "0x600CE6A")]
    Task<IResult> QuestFail(string qid);

    [Token(Token = "0x600CE6B")]
    void AddQuestNote(string qid, MongoID conditionId, MongoID noteId);

    [Token(Token = "0x600CE6C")]
    Task<Result<AutoStartQuestsDTO>> SendQuestComplete(string questId);

    [Token(Token = "0x600CE6D")]
    Task<Result<AutoStartQuestsDTO>> SendQuestFail(string questId);
}
