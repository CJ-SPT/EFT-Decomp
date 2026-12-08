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

[Token(Token = "0x2002EEE")]
public class MedsTemplate : ItemTemplate, IHealthEffectsComponentTemplate, IStimulatorBuffsComponentTemplate, IMedKitComponentTemplate
{
	[Token(Token = "0x400F8CE")]
	[FieldOffset(Offset = "0x148")]
	[JsonProperty("medUseTime")]
	public float UseTime;

	[Token(Token = "0x400F8CF")]
	[FieldOffset(Offset = "0x150")]
	[JsonProperty("bodyPartTimeMults")]
	public KeyValuePair<EBodyPart, float>[] BodyPartTimeMults;

	[Token(Token = "0x400F8D0")]
	[FieldOffset(Offset = "0x158")]
	[JsonProperty("effects_health")]
	public Dictionary<EHealthFactorType, HealthEffectSpecification> HealthEffects;

	[Token(Token = "0x400F8D1")]
	[FieldOffset(Offset = "0x160")]
	[JsonProperty("effects_damage")]
	public Dictionary<EDamageEffectType, DamageEffectSpecification> DamageEffects;

	[Token(Token = "0x400F8D2")]
	[FieldOffset(Offset = "0x168")]
	public string StimulatorBuffs;

	[Token(Token = "0x400F8D3")]
	[FieldOffset(Offset = "0x170")]
	[JsonProperty("MaxHpResource")]
	public int MaxHpResource;

	[Token(Token = "0x400F8D4")]
	[FieldOffset(Offset = "0x174")]
	[JsonProperty("hpResourceRate")]
	public float HpResourceRate;

	[Token(Token = "0x400F8D5")]
	[FieldOffset(Offset = "0x178")]
	[JsonProperty("bodyPartPriority")]
	public EBodyPart[] BodyPartPriority;

	[Token(Token = "0x17002D8F")]
	private float EFT_002EInventoryLogic_002EIHealthEffectsComponentTemplate_002EUseTime
	{
		[Token(Token = "0x6012058")]
		[Address(RVA = "0x10BAD50", Offset = "0x10B9750", VA = "0x1810BAD50", Slot = "12")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012058 token=0x6012058 RVA=0x10BAD50");
		}
	}

	[Token(Token = "0x17002D90")]
	private KeyValuePair<EBodyPart, float>[] EFT_002EInventoryLogic_002EIHealthEffectsComponentTemplate_002EBodyPartTimeMults
	{
		[Token(Token = "0x6012059")]
		[Address(RVA = "0x809620", Offset = "0x808020", VA = "0x180809620", Slot = "13")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012059 token=0x6012059 RVA=0x809620");
		}
	}

	[Token(Token = "0x17002D91")]
	private Dictionary<EHealthFactorType, HealthEffectSpecification> EFT_002EInventoryLogic_002EIHealthEffectsComponentTemplate_002EHealthEffects
	{
		[Token(Token = "0x601205A")]
		[Address(RVA = "0x809690", Offset = "0x808090", VA = "0x180809690", Slot = "14")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601205A token=0x601205A RVA=0x809690");
		}
	}

	[Token(Token = "0x17002D92")]
	private Dictionary<EDamageEffectType, DamageEffectSpecification> EFT_002EInventoryLogic_002EIHealthEffectsComponentTemplate_002EDamageEffects
	{
		[Token(Token = "0x601205B")]
		[Address(RVA = "0x809700", Offset = "0x808100", VA = "0x180809700", Slot = "15")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601205B token=0x601205B RVA=0x809700");
		}
	}

	[Token(Token = "0x17002D93")]
	private string EFT_002EInventoryLogic_002EIStimulatorBuffsComponentTemplate_002EStimulatorBuffs
	{
		[Token(Token = "0x601205C")]
		[Address(RVA = "0x809770", Offset = "0x808170", VA = "0x180809770", Slot = "16")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601205C token=0x601205C RVA=0x809770");
		}
	}

	[Token(Token = "0x17002D94")]
	private int EFT_002EInventoryLogic_002EIMedKitComponentTemplate_002EMaxHpResource
	{
		[Token(Token = "0x601205D")]
		[Address(RVA = "0x10E7170", Offset = "0x10E5B70", VA = "0x1810E7170", Slot = "17")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601205D token=0x601205D RVA=0x10E7170");
		}
	}

	[Token(Token = "0x17002D95")]
	private float EFT_002EInventoryLogic_002EIMedKitComponentTemplate_002EHpResourceRate
	{
		[Token(Token = "0x601205E")]
		[Address(RVA = "0x10DD5C0", Offset = "0x10DBFC0", VA = "0x1810DD5C0", Slot = "18")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601205E token=0x601205E RVA=0x10DD5C0");
		}
	}

	[Token(Token = "0x17002D96")]
	private EBodyPart[] EFT_002EInventoryLogic_002EIMedKitComponentTemplate_002EBodyPartPriority
	{
		[Token(Token = "0x601205F")]
		[Address(RVA = "0x70C2A0", Offset = "0x70ACA0", VA = "0x18070C2A0", Slot = "19")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601205F token=0x601205F RVA=0x70C2A0");
		}
	}

	[Token(Token = "0x6012060")]
	[Address(RVA = "0x10B9FC0", Offset = "0x10B89C0", VA = "0x1810B9FC0")]
	public MedsTemplate()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012060 token=0x6012060 RVA=0x10B9FC0");
	}
}
