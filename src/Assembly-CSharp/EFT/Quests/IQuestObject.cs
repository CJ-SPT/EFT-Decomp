// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT.Quests;

[Token(Token = "0x200425A")]
public interface IQuestObject
{
    [Token(Token = "0x17003EE6")]
    string Id
    {
        [Token(Token = "0x6019341")]
        get;
    }

    [Token(Token = "0x17003EE7")]
    string QuestTemplateId
    {
        [Token(Token = "0x6019342")]
        get;
    }

    [Token(Token = "0x17003EE8")]
    string ConditionId
    {
        [Token(Token = "0x6019343")]
        get;
    }

    [Token(Token = "0x17003EE9")]
    int NetworkId
    {
        [Token(Token = "0x6019344")]
        get;
    }

    [Token(Token = "0x6019345")]
    void SetQuestObjectActiveState(bool state);
}
