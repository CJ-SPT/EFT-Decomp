// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x200183E")]
public sealed class AvailableCustomization
{
	[Token(Token = "0x40090EC")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
	[CompilerGenerated]
	private readonly MongoID Id__BackingField;

	[Token(Token = "0x40090ED")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	[CompilerGenerated]
	private readonly ECustomizationType Type__BackingField;

	[Token(Token = "0x40090EE")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
	[CompilerGenerated]
	private readonly ECustomizationSource Source__BackingField;

	[Token(Token = "0x170017BD")]
	[JsonProperty("id")]
	public MongoID Id
	{
		[Token(Token = "0x6009AE2")]
		[Address(RVA = "0x7FA000", Offset = "0x7F8A00", VA = "0x1807FA000")]
		[CompilerGenerated]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009AE2 token=0x6009AE2 RVA=0x7FA000");
		}
	}

	[Token(Token = "0x170017BE")]
	[JsonProperty("type")]
	public ECustomizationType Type
	{
		[Token(Token = "0x6009AE3")]
		[Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90")]
		[CompilerGenerated]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009AE3 token=0x6009AE3 RVA=0x75EB90");
		}
	}

	[Token(Token = "0x170017BF")]
	[JsonProperty("source")]
	public ECustomizationSource Source
	{
		[Token(Token = "0x6009AE4")]
		[Address(RVA = "0x871A50", Offset = "0x870450", VA = "0x180871A50")]
		[CompilerGenerated]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009AE4 token=0x6009AE4 RVA=0x871A50");
		}
	}

	[Token(Token = "0x6009AE1")]
	[Address(RVA = "0x129A3C0", Offset = "0x1298DC0", VA = "0x18129A3C0")]
	[JsonConstructor]
	public AvailableCustomization([JsonProperty("id")] MongoID id, [JsonProperty("type")] ECustomizationType type, [Optional][MetadataOffset(Offset = "0x10C259")][JsonProperty("source")] ECustomizationSource source)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009AE1 token=0x6009AE1 RVA=0x129A3C0");
	}

	[Token(Token = "0x6009AE5")]
	[Address(RVA = "0x25425A0", Offset = "0x2540FA0", VA = "0x1825425A0", Slot = "0")]
	public override bool Equals(object otherObject)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009AE5 token=0x6009AE5 RVA=0x25425A0");
	}

	[Token(Token = "0x6009AE6")]
	[Address(RVA = "0x2542670", Offset = "0x2541070", VA = "0x182542670", Slot = "2")]
	public override int GetHashCode()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009AE6 token=0x6009AE6 RVA=0x2542670");
	}
}
