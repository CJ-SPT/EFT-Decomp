// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.Quests;

[Token(Token = "0x2004168")]
public interface IQuestAutoStarter
{
	[Token(Token = "0x1400050D")]
	event Action<QuestTemplate> OnQuestAutoStartCondition;

	[Token(Token = "0x6018EC9")]
	void Connect();

	[Token(Token = "0x6018ECA")]
	void Disconnect();
}
