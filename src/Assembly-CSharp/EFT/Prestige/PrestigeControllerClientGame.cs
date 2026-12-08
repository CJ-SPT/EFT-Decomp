// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using EFT.Quests;
using Il2CppDummyDll;

namespace EFT.Prestige;

[Token(Token = "0x2002826")]
public sealed class PrestigeControllerClientGame : PrestigeControllerClient
{
	[Token(Token = "0x400E061")]
	[FieldOffset(Offset = "0x68")]
	private readonly QuestBook _questBook;

	[Token(Token = "0x400E062")]
	[FieldOffset(Offset = "0x70")]
	private ConditionsConnectorsManagerClientGame<PrestigeLevel> _conditionsConnectorsManagerClientGame;

	[Token(Token = "0x170024B8")]
	public ConditionsConnectorsManagerClientGame<PrestigeLevel> ConditionsConnectorsManagerClientGame
	{
		[Token(Token = "0x600FA9E")]
		[Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA9E token=0x600FA9E RVA=0x6F3AD0");
		}
		[Token(Token = "0x600FA9F")]
		[Address(RVA = "0xE7E320", Offset = "0xE7CD20", VA = "0x180E7E320")]
		private set
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA9F token=0x600FA9F RVA=0xE7E320");
		}
	}

	[Token(Token = "0x170024B9")]
	public override bool FromServer
	{
		[Token(Token = "0x600FAA0")]
		[Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "13")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FAA0 token=0x600FAA0 RVA=0x746A10");
		}
	}

	[Token(Token = "0x170024BA")]
	public override bool CanUpgrade
	{
		[Token(Token = "0x600FAA1")]
		[Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "38")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FAA1 token=0x600FAA1 RVA=0x6C3680");
		}
	}

	[Token(Token = "0x600FAA2")]
	[Address(RVA = "0xE7DF40", Offset = "0xE7C940", VA = "0x180E7DF40")]
	public PrestigeControllerClientGame(Profile profile, InventoryController inventoryController, QuestBook questBook, IQuestSession session)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FAA2 token=0x600FAA2 RVA=0xE7DF40");
	}

	[Token(Token = "0x600FAA3")]
	[Address(RVA = "0xE7E410", Offset = "0xE7CE10", VA = "0x180E7E410", Slot = "20")]
	protected override void InitConditionsConnectorsManager()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FAA3 token=0x600FAA3 RVA=0xE7E410");
	}
}
