// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.HealthSystem;
using Il2CppDummyDll;
using JsonType;
using Newtonsoft.Json;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002E88")]
public class FoodDrinkTemplate : ItemTemplate, IFoodDrinkComponentTemplate, IHealthEffectsComponentTemplate, IStimulatorBuffsComponentTemplate
{
	[Token(Token = "0x400F782")]
	[FieldOffset(Offset = "0x148")]
	public float MaxResource;

	[Token(Token = "0x400F783")]
	[FieldOffset(Offset = "0x14C")]
	[JsonProperty("foodUseTime")]
	public int UseTime;

	[Token(Token = "0x400F784")]
	[FieldOffset(Offset = "0x150")]
	[JsonProperty("effects_health")]
	public Dictionary<EHealthFactorType, HealthEffectSpecification> HealthEffects;

	[Token(Token = "0x400F785")]
	[FieldOffset(Offset = "0x158")]
	[JsonProperty("effects_damage")]
	public Dictionary<EDamageEffectType, DamageEffectSpecification> DamageEffects;

	[Token(Token = "0x400F786")]
	[FieldOffset(Offset = "0x160")]
	public string StimulatorBuffs;

	[Token(Token = "0x17002CCE")]
	private float EFT_002EInventoryLogic_002EIFoodDrinkComponentTemplate_002EMaxResource
	{
		[Token(Token = "0x6011DB1")]
		[Address(RVA = "0x10BAD50", Offset = "0x10B9750", VA = "0x1810BAD50", Slot = "12")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011DB1 token=0x6011DB1 RVA=0x10BAD50");
		}
	}

	[Token(Token = "0x17002CCF")]
	private float EFT_002EInventoryLogic_002EIHealthEffectsComponentTemplate_002EUseTime
	{
		[Token(Token = "0x6011DB2")]
		[Address(RVA = "0x10C0DA0", Offset = "0x10BF7A0", VA = "0x1810C0DA0", Slot = "13")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011DB2 token=0x6011DB2 RVA=0x10C0DA0");
		}
	}

	[Token(Token = "0x17002CD0")]
	private KeyValuePair<EBodyPart, float>[] EFT_002EInventoryLogic_002EIHealthEffectsComponentTemplate_002EBodyPartTimeMults
	{
		[Token(Token = "0x6011DB3")]
		[Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "14")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011DB3 token=0x6011DB3 RVA=0x6C36F0");
		}
	}

	[Token(Token = "0x17002CD1")]
	private Dictionary<EHealthFactorType, HealthEffectSpecification> EFT_002EInventoryLogic_002EIHealthEffectsComponentTemplate_002EHealthEffects
	{
		[Token(Token = "0x6011DB4")]
		[Address(RVA = "0x809620", Offset = "0x808020", VA = "0x180809620", Slot = "15")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011DB4 token=0x6011DB4 RVA=0x809620");
		}
	}

	[Token(Token = "0x17002CD2")]
	private Dictionary<EDamageEffectType, DamageEffectSpecification> EFT_002EInventoryLogic_002EIHealthEffectsComponentTemplate_002EDamageEffects
	{
		[Token(Token = "0x6011DB5")]
		[Address(RVA = "0x809690", Offset = "0x808090", VA = "0x180809690", Slot = "16")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011DB5 token=0x6011DB5 RVA=0x809690");
		}
	}

	[Token(Token = "0x17002CD3")]
	private string EFT_002EInventoryLogic_002EIStimulatorBuffsComponentTemplate_002EStimulatorBuffs
	{
		[Token(Token = "0x6011DB6")]
		[Address(RVA = "0x809700", Offset = "0x808100", VA = "0x180809700", Slot = "17")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011DB6 token=0x6011DB6 RVA=0x809700");
		}
	}

	[Token(Token = "0x6011DB7")]
	[Address(RVA = "0x10B9FC0", Offset = "0x10B89C0", VA = "0x1810B9FC0")]
	public FoodDrinkTemplate()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011DB7 token=0x6011DB7 RVA=0x10B9FC0");
	}
}
