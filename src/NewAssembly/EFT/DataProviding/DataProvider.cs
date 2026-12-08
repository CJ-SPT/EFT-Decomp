// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using BitPacking;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.DataProviding;

[Token(Token = "0x2000005")]
public sealed class DataProvider
{
	[Token(Token = "0x4000003")]
	[FieldOffset(Offset = "0x0")]
	private static DataProvider _instance;

	[Token(Token = "0x4000004")]
	[FieldOffset(Offset = "0x10")]
	private readonly TypesDictionary<IDataContainer> _permanentData;

	[Token(Token = "0x4000005")]
	[FieldOffset(Offset = "0x18")]
	private readonly Dictionary<int, Type> _idToType;

	[Token(Token = "0x4000006")]
	[FieldOffset(Offset = "0x20")]
	private readonly Dictionary<Type, int> _typeToId;

	[Token(Token = "0x4000007")]
	[FieldOffset(Offset = "0x28")]
	private readonly Dictionary<Type, EDataLifeTime> _typeToLifeTime;

	[Token(Token = "0x4000008")]
	[FieldOffset(Offset = "0x30")]
	private readonly Dictionary<EDataLifeTime, List<IDataContainer>> _dataByLifeTime;

	[Token(Token = "0x4000009")]
	[FieldOffset(Offset = "0x38")]
	private readonly Dictionary<EDataLifeTime, List<ISyncDataContainer>> _syncDataContainers;

	[Token(Token = "0x400000A")]
	[FieldOffset(Offset = "0x40")]
	private int _packetId;

	[Token(Token = "0x17000002")]
	public static DataProvider Instance
	{
		[Token(Token = "0x600000D")]
		[Address(RVA = "0x4874B30", Offset = "0x4873530", VA = "0x184874B30")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000D token=0x600000D RVA=0x4874B30");
		}
	}

	[Token(Token = "0x17000003")]
	public Dictionary<Type, IDataContainer>.ValueCollection AllInitedData
	{
		[Token(Token = "0x600000E")]
		[Address(RVA = "0x4874BF0", Offset = "0x48735F0", VA = "0x184874BF0")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000E token=0x600000E RVA=0x4874BF0");
		}
	}

	[Token(Token = "0x17000004")]
	public bool HasDataToTransfer
	{
		[Token(Token = "0x600000F")]
		[Address(RVA = "0x4874C60", Offset = "0x4873660", VA = "0x184874C60")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000F token=0x600000F RVA=0x4874C60");
		}
	}

	[Token(Token = "0x6000010")]
	[Address(RVA = "0x4874FA0", Offset = "0x48739A0", VA = "0x184874FA0")]
	private DataProvider()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000010 token=0x6000010 RVA=0x4874FA0");
	}

	[Token(Token = "0x6000011")]
	[Address(RVA = "0x48753E0", Offset = "0x4873DE0", VA = "0x1848753E0")]
	private void FillTypeIdDict()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000011 token=0x6000011 RVA=0x48753E0");
	}

	[Token(Token = "0x6000012")]
	private List<Type> GetDataContainersTypes<T>() where T : IDataContainer
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000012 token=0x6000012 RVA=unavailable");
	}

	[Token(Token = "0x6000013")]
	[Address(RVA = "0x48756A0", Offset = "0x48740A0", VA = "0x1848756A0")]
	public void Serialize(ref IBitWriterStream writerStream, bool isFullUpdate = false)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000013 token=0x6000013 RVA=0x48756A0");
	}

	[Token(Token = "0x6000014")]
	[Address(RVA = "0x4875AE0", Offset = "0x48744E0", VA = "0x184875AE0")]
	public void Deserialize(IBitReaderStream readerStream, [CanBeNull] int sourcePlayerRaidId)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000014 token=0x6000014 RVA=0x4875AE0");
	}

	[Token(Token = "0x6000015")]
	public static bool TryGetData<T>(out T dataContainer) where T : class, IDataContainer
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000015 token=0x6000015 RVA=unavailable");
	}

	[Token(Token = "0x6000016")]
	[Address(RVA = "0x4875E00", Offset = "0x4874800", VA = "0x184875E00")]
	public static bool TryGetData(Type containerType, out IDataContainer dataContainer)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000016 token=0x6000016 RVA=0x4875E00");
	}

	[Token(Token = "0x6000017")]
	public static T GetData<T>() where T : IDataContainer
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000017 token=0x6000017 RVA=unavailable");
	}

	[Token(Token = "0x6000018")]
	public static bool CreateData<T>(EDataLifeTime dataLifeTime)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000018 token=0x6000018 RVA=unavailable");
	}

	[Token(Token = "0x6000019")]
	[Address(RVA = "0x4875EC0", Offset = "0x48748C0", VA = "0x184875EC0")]
	private bool CreateData(Type type, EDataLifeTime dataLifeTime)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000019 token=0x6000019 RVA=0x4875EC0");
	}

	[Token(Token = "0x600001A")]
	[Address(RVA = "0x48763F0", Offset = "0x4874DF0", VA = "0x1848763F0")]
	public void Dispose()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001A token=0x600001A RVA=0x48763F0");
	}
}
