// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Quests;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Dialogs;

[Token(Token = "0x20033D5")]
public sealed class BackendTraderReputationConditionData : BackendDialogNodeConditionData
{
	[Token(Token = "0x40109E0")]
	[FieldOffset(Offset = "0x28")]
	[CompilerGenerated]
	private MongoID TraderId__BackingField;

	[Token(Token = "0x40109E1")]
	[FieldOffset(Offset = "0x40")]
	[CompilerGenerated]
	private ECompareMethod CompareMethod__BackingField;

	[Token(Token = "0x40109E2")]
	[FieldOffset(Offset = "0x44")]
	[CompilerGenerated]
	private float Value__BackingField;

	[Token(Token = "0x17003326")]
	[JsonProperty("traderId")]
	public MongoID TraderId
	{
		[Token(Token = "0x6013A89")]
		[Address(RVA = "0x90B890", Offset = "0x90A290", VA = "0x18090B890")]
		[CompilerGenerated]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A89 token=0x6013A89 RVA=0x90B890");
		}
		[Token(Token = "0x6013A8A")]
		[Address(RVA = "0x11942C0", Offset = "0x1192CC0", VA = "0x1811942C0")]
		[CompilerGenerated]
		private set
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A8A token=0x6013A8A RVA=0x11942C0");
		}
	}

	[Token(Token = "0x17003327")]
	[JsonProperty("operator")]
	public ECompareMethod CompareMethod
	{
		[Token(Token = "0x6013A8B")]
		[Address(RVA = "0x759E00", Offset = "0x758800", VA = "0x180759E00")]
		[CompilerGenerated]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A8B token=0x6013A8B RVA=0x759E00");
		}
		[Token(Token = "0x6013A8C")]
		[Address(RVA = "0x759E10", Offset = "0x758810", VA = "0x180759E10")]
		[CompilerGenerated]
		private set
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A8C token=0x6013A8C RVA=0x759E10");
		}
	}

	[Token(Token = "0x17003328")]
	[JsonProperty("reputationValue")]
	public float Value
	{
		[Token(Token = "0x6013A8D")]
		[Address(RVA = "0xE16DA0", Offset = "0xE157A0", VA = "0x180E16DA0")]
		[CompilerGenerated]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A8D token=0x6013A8D RVA=0xE16DA0");
		}
		[Token(Token = "0x6013A8E")]
		[Address(RVA = "0xE16DB0", Offset = "0xE157B0", VA = "0x180E16DB0")]
		[CompilerGenerated]
		private set
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A8E token=0x6013A8E RVA=0xE16DB0");
		}
	}

	[Token(Token = "0x17003329")]
	public override EConditionType Type
	{
		[Token(Token = "0x6013A8F")]
		[Address(RVA = "0xB5B940", Offset = "0xB5A340", VA = "0x180B5B940", Slot = "4")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A8F token=0x6013A8F RVA=0xB5B940");
		}
	}

	[Token(Token = "0x6013A90")]
	[Address(RVA = "0x1283EF0", Offset = "0x12828F0", VA = "0x181283EF0", Slot = "5")]
	public override DialogCondition ToDialogCondition()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A90 token=0x6013A90 RVA=0x1283EF0");
	}

	[Token(Token = "0x6013A91")]
	[Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
	public BackendTraderReputationConditionData()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A91 token=0x6013A91 RVA=0x6C2000");
	}
}
