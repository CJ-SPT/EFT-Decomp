// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

[Token(Token = "0x200067F")]
public class TargetStats
{
	[Token(Token = "0x400277C")]
	[FieldOffset(Offset = "0x10")]
	public Dictionary<int, BotDistanceStat> BotDistanceStat;

	[Token(Token = "0x400277D")]
	[FieldOffset(Offset = "0x18")]
	private int lastFireIndex;

	[Token(Token = "0x400277E")]
	[FieldOffset(Offset = "0x1C")]
	[CompilerGenerated]
	private int TotalShots__BackingField;

	[Token(Token = "0x400277F")]
	[FieldOffset(Offset = "0x20")]
	[CompilerGenerated]
	private int TotalHit__BackingField;

	[Token(Token = "0x1700083B")]
	public int TotalShots
	{
		[Token(Token = "0x6003116")]
		[Address(RVA = "0x7DDD20", Offset = "0x7DC720", VA = "0x1807DDD20")]
		[CompilerGenerated]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003116 token=0x6003116 RVA=0x7DDD20");
		}
		[Token(Token = "0x6003117")]
		[Address(RVA = "0x7DDD30", Offset = "0x7DC730", VA = "0x1807DDD30")]
		[CompilerGenerated]
		private set
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003117 token=0x6003117 RVA=0x7DDD30");
		}
	}

	[Token(Token = "0x1700083C")]
	public int TotalHit
	{
		[Token(Token = "0x6003118")]
		[Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
		[CompilerGenerated]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003118 token=0x6003118 RVA=0x8093C0");
		}
		[Token(Token = "0x6003119")]
		[Address(RVA = "0x8093D0", Offset = "0x807DD0", VA = "0x1808093D0")]
		[CompilerGenerated]
		private set
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003119 token=0x6003119 RVA=0x8093D0");
		}
	}

	[Token(Token = "0x600311A")]
	[Address(RVA = "0x1BC6AD0", Offset = "0x1BC54D0", VA = "0x181BC6AD0")]
	public TargetStats()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600311A token=0x600311A RVA=0x1BC6AD0");
	}

	[Token(Token = "0x600311B")]
	[Address(RVA = "0x1BC6DC0", Offset = "0x1BC57C0", VA = "0x181BC6DC0")]
	public void AddDistShot(float d)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600311B token=0x600311B RVA=0x1BC6DC0");
	}

	[Token(Token = "0x600311C")]
	[Address(RVA = "0x1BC6E60", Offset = "0x1BC5860", VA = "0x181BC6E60")]
	public int AddDistHit(float d, string bone, float damage, int fireIndex, EBodyPart bodyType, float armorDamage)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600311C token=0x600311C RVA=0x1BC6E60");
	}
}
