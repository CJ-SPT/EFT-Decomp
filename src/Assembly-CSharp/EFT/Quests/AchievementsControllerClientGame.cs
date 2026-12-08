// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.LanguageExtensions;
using EFT.Achievements;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.Quests;

[Token(Token = "0x200427E")]
public sealed class AchievementsControllerClientGame : AchievementsControllerClient
{
	[Token(Token = "0x40157BC")]
	[FieldOffset(Offset = "0x78")]
	private readonly QuestBook _questBook;

	[Token(Token = "0x40157BD")]
	[FieldOffset(Offset = "0x80")]
	private ConditionsConnectorsManagerClientGame<Achievement> _connectorsManager;

	[Token(Token = "0x17003F1B")]
	public override bool FromServer
	{
		[Token(Token = "0x6019409")]
		[Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "13")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019409 token=0x6019409 RVA=0x746A10");
		}
	}

	[Token(Token = "0x17003F1C")]
	public ConditionsConnectorsManagerClientGame<Achievement> ConditionsConnectorsManagerClientGame
	{
		[Token(Token = "0x601940A")]
		[Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601940A token=0x601940A RVA=0x702D60");
		}
		[Token(Token = "0x601940B")]
		[Address(RVA = "0x1A0B2B0", Offset = "0x1A09CB0", VA = "0x181A0B2B0")]
		private set
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601940B token=0x601940B RVA=0x1A0B2B0");
		}
	}

	[Token(Token = "0x601940C")]
	[Address(RVA = "0x1A0B3A0", Offset = "0x1A09DA0", VA = "0x181A0B3A0")]
	public AchievementsControllerClientGame(Profile profile, InventoryController inventoryController, QuestBook questBook, IQuestSession session, bool updateAchievements)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601940C token=0x601940C RVA=0x1A0B3A0");
	}

	[Token(Token = "0x601940D")]
	[Address(RVA = "0x1A0B420", Offset = "0x1A09E20", VA = "0x181A0B420", Slot = "20")]
	protected override void InitConditionsConnectorsManager()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601940D token=0x601940D RVA=0x1A0B420");
	}

	[Token(Token = "0x601940E")]
	[Address(RVA = "0x1A0B5D0", Offset = "0x1A09FD0", VA = "0x181A0B5D0", Slot = "27")]
	public override OperationResult<ConditionalFinishResult<Achievement>> ApplyReward(Achievement conditional, ItemController itemController, bool simulate)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601940E token=0x601940E RVA=0x1A0B5D0");
	}
}
