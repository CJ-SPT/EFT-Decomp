// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Quests;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Dialogs;

[Token(Token = "0x20033D2")]
public sealed class BackendDialogVariableConditionData : BackendDialogNodeConditionData
{
	[Token(Token = "0x40109D8")]
	[FieldOffset(Offset = "0x28")]
	[CompilerGenerated]
	private MongoID Variable__BackingField;

	[Token(Token = "0x40109D9")]
	[FieldOffset(Offset = "0x40")]
	[CompilerGenerated]
	private int Value__BackingField;

	[Token(Token = "0x40109DA")]
	[FieldOffset(Offset = "0x44")]
	[CompilerGenerated]
	private ECompareMethod CompareMethod__BackingField;

	[Token(Token = "0x1700331B")]
	[JsonProperty("variableId")]
	public MongoID Variable
	{
		[Token(Token = "0x6013A70")]
		[Address(RVA = "0x90B890", Offset = "0x90A290", VA = "0x18090B890")]
		[CompilerGenerated]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A70 token=0x6013A70 RVA=0x90B890");
		}
		[Token(Token = "0x6013A71")]
		[Address(RVA = "0x11942C0", Offset = "0x1192CC0", VA = "0x1811942C0")]
		[CompilerGenerated]
		private set
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A71 token=0x6013A71 RVA=0x11942C0");
		}
	}

	[Token(Token = "0x1700331C")]
	[JsonProperty("value")]
	public int Value
	{
		[Token(Token = "0x6013A72")]
		[Address(RVA = "0x759E00", Offset = "0x758800", VA = "0x180759E00")]
		[CompilerGenerated]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A72 token=0x6013A72 RVA=0x759E00");
		}
		[Token(Token = "0x6013A73")]
		[Address(RVA = "0x759E10", Offset = "0x758810", VA = "0x180759E10")]
		[CompilerGenerated]
		private set
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A73 token=0x6013A73 RVA=0x759E10");
		}
	}

	[Token(Token = "0x1700331D")]
	[JsonProperty("operator")]
	public ECompareMethod CompareMethod
	{
		[Token(Token = "0x6013A74")]
		[Address(RVA = "0x954BF0", Offset = "0x9535F0", VA = "0x180954BF0")]
		[CompilerGenerated]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A74 token=0x6013A74 RVA=0x954BF0");
		}
		[Token(Token = "0x6013A75")]
		[Address(RVA = "0x954C00", Offset = "0x953600", VA = "0x180954C00")]
		[CompilerGenerated]
		private set
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A75 token=0x6013A75 RVA=0x954C00");
		}
	}

	[Token(Token = "0x1700331E")]
	public override EConditionType Type
	{
		[Token(Token = "0x6013A76")]
		[Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "4")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A76 token=0x6013A76 RVA=0x6C36F0");
		}
	}

	[Token(Token = "0x6013A77")]
	[Address(RVA = "0x1283B70", Offset = "0x1282570", VA = "0x181283B70", Slot = "5")]
	public override DialogCondition ToDialogCondition()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A77 token=0x6013A77 RVA=0x1283B70");
	}

	[Token(Token = "0x6013A78")]
	[Address(RVA = "0x1283C40", Offset = "0x1282640", VA = "0x181283C40")]
	public BackendDialogVariableConditionData()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A78 token=0x6013A78 RVA=0x1283C40");
	}
}
