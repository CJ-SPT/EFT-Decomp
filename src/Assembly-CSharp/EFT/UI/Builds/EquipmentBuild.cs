// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Builds;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JsonType;
using Newtonsoft.Json;

namespace EFT.UI.Builds;

[Token(Token = "0x20040AA")]
public sealed class EquipmentBuild : IBuild
{
	[Token(Token = "0x4015096")]
	[FieldOffset(Offset = "0x10")]
	[CompilerGenerated]
	private readonly MongoID Id__BackingField;

	[Token(Token = "0x4015097")]
	[FieldOffset(Offset = "0x28")]
	[CompilerGenerated]
	private string Name__BackingField;

	[Token(Token = "0x4015098")]
	[FieldOffset(Offset = "0x30")]
	[CompilerGenerated]
	private readonly EEquipmentBuildType BuildType__BackingField;

	[Token(Token = "0x4015099")]
	[FieldOffset(Offset = "0x34")]
	[CompilerGenerated]
	private float EquipmentWeight__BackingField;

	[Token(Token = "0x401509A")]
	[FieldOffset(Offset = "0x38")]
	[CompilerGenerated]
	private float EquipmentWeightElite__BackingField;

	[Token(Token = "0x401509B")]
	[FieldOffset(Offset = "0x40")]
	private InventoryEquipment _equipment;

	[Token(Token = "0x17003D92")]
	public MongoID Id
	{
		[Token(Token = "0x6018AB9")]
		[Address(RVA = "0x7FA000", Offset = "0x7F8A00", VA = "0x1807FA000", Slot = "4")]
		[CompilerGenerated]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AB9 token=0x6018AB9 RVA=0x7FA000");
		}
	}

	[Token(Token = "0x17003D93")]
	public string Name
	{
		[Token(Token = "0x6018ABA")]
		[Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0", Slot = "5")]
		[CompilerGenerated]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018ABA token=0x6018ABA RVA=0x7246A0");
		}
		[Token(Token = "0x6018ABB")]
		[Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
		[CompilerGenerated]
		private set
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018ABB token=0x6018ABB RVA=0x7246B0");
		}
	}

	[Token(Token = "0x17003D94")]
	public EEquipmentBuildType BuildType
	{
		[Token(Token = "0x6018ABC")]
		[Address(RVA = "0x7C63F0", Offset = "0x7C4DF0", VA = "0x1807C63F0", Slot = "6")]
		[CompilerGenerated]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018ABC token=0x6018ABC RVA=0x7C63F0");
		}
	}

	[Token(Token = "0x17003D95")]
	public float EquipmentWeight
	{
		[Token(Token = "0x6018ABD")]
		[Address(RVA = "0xCE5970", Offset = "0xCE4370", VA = "0x180CE5970")]
		[CompilerGenerated]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018ABD token=0x6018ABD RVA=0xCE5970");
		}
		[Token(Token = "0x6018ABE")]
		[Address(RVA = "0xE7E640", Offset = "0xE7D040", VA = "0x180E7E640")]
		[CompilerGenerated]
		private set
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018ABE token=0x6018ABE RVA=0xE7E640");
		}
	}

	[Token(Token = "0x17003D96")]
	public float EquipmentWeightElite
	{
		[Token(Token = "0x6018ABF")]
		[Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00")]
		[CompilerGenerated]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018ABF token=0x6018ABF RVA=0x715F00");
		}
		[Token(Token = "0x6018AC0")]
		[Address(RVA = "0x715F10", Offset = "0x714910", VA = "0x180715F10")]
		[CompilerGenerated]
		private set
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AC0 token=0x6018AC0 RVA=0x715F10");
		}
	}

	[Token(Token = "0x17003D97")]
	public InventoryEquipment Equipment
	{
		[Token(Token = "0x6018AC1")]
		[Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AC1 token=0x6018AC1 RVA=0x7397A0");
		}
		[Token(Token = "0x6018AC2")]
		[Address(RVA = "0x197FF10", Offset = "0x197E910", VA = "0x18197FF10")]
		private set
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AC2 token=0x6018AC2 RVA=0x197FF10");
		}
	}

	[Token(Token = "0x6018AC3")]
	[Address(RVA = "0x197FFF0", Offset = "0x197E9F0", VA = "0x18197FFF0")]
	public EquipmentBuild(MongoID id, string name, InventoryEquipment equipment, EEquipmentBuildType buildType = EEquipmentBuildType.Custom)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AC3 token=0x6018AC3 RVA=0x197FFF0");
	}

	[Token(Token = "0x6018AC4")]
	[Address(RVA = "0x19800C0", Offset = "0x197EAC0", VA = "0x1819800C0")]
	[JsonConstructor]
	private EquipmentBuild([JsonProperty("Id")] MongoID id, [JsonProperty("Name")] string name, [JsonProperty("Root")] MongoID rootItem, [JsonProperty("Items")] FlatItem[] items, [JsonProperty("BuildType")] EEquipmentBuildType buildType)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AC4 token=0x6018AC4 RVA=0x19800C0");
	}

	[Token(Token = "0x6018AC5")]
	[Address(RVA = "0x1980290", Offset = "0x197EC90", VA = "0x181980290")]
	private EquipmentBuild(MongoID id, string name, EEquipmentBuildType buildType)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AC5 token=0x6018AC5 RVA=0x1980290");
	}

	[Token(Token = "0x6018AC6")]
	[Address(RVA = "0x1980360", Offset = "0x197ED60", VA = "0x181980360")]
	public EquipmentBuild(string name, InventoryEquipment equipment)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AC6 token=0x6018AC6 RVA=0x1980360");
	}

	[Token(Token = "0x6018AC7")]
	[Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
	public void ChangeName(string newName)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AC7 token=0x6018AC7 RVA=0x7246B0");
	}
}
