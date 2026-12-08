// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using BitPacking;
using EFT.DataProviding;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.GlobalEvents;

[Token(Token = "0x2000008")]
[Obfuscation(Exclude = true)]
public class CommonEventData : ISyncDataContainer, IDataContainer, IDisposable
{
	[Token(Token = "0x2000009")]
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass18_0
	{
		[Token(Token = "0x400000E")]
		[FieldOffset(Offset = "0x10")]
		public Type type;

		[Token(Token = "0x6000024")]
		[Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
		public _003C_003Ec__DisplayClass18_0()
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000024 token=0x6000024 RVA=0x6C2000");
		}

		[Token(Token = "0x6000025")]
		[Address(RVA = "0x4427C40", Offset = "0x4426640", VA = "0x184427C40")]
		internal IEvent _003CAdd_003Eb__0()
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000025 token=0x6000025 RVA=0x4427C40");
		}
	}

	[Token(Token = "0x4000005")]
	private const int POOL_SIZE = 20;

	[Token(Token = "0x4000006")]
	[FieldOffset(Offset = "0x10")]
	[CompilerGenerated]
	private bool IsUpdated__BackingField;

	[Token(Token = "0x4000007")]
	[FieldOffset(Offset = "0x18")]
	private readonly Dictionary<Type, List<IEvent>> _events;

	[Token(Token = "0x4000008")]
	[FieldOffset(Offset = "0x20")]
	[JsonIgnore]
	private readonly Dictionary<Type, List<IEvent>> _eventsToApply;

	[Token(Token = "0x4000009")]
	[FieldOffset(Offset = "0x28")]
	[JsonIgnore]
	private readonly Dictionary<Type, ObjectPool<IEvent>> _pools;

	[Token(Token = "0x400000A")]
	[FieldOffset(Offset = "0x30")]
	[JsonIgnore]
	private readonly Dictionary<Type, int> _serializeSentEventMap;

	[Token(Token = "0x400000B")]
	[FieldOffset(Offset = "0x38")]
	[JsonIgnore]
	private readonly Dictionary<int, Type> _deserializeSentEventMap;

	[Token(Token = "0x400000C")]
	[FieldOffset(Offset = "0x40")]
	[JsonIgnore]
	private readonly Dictionary<string, Type> _nameEventMap;

	[Token(Token = "0x400000D")]
	[FieldOffset(Offset = "0x48")]
	private int _nextEventID;

	[Token(Token = "0x17000002")]
	public bool IsUpdated
	{
		[Token(Token = "0x6000010")]
		[Address(RVA = "0x805030", Offset = "0x803A30", VA = "0x180805030", Slot = "4")]
		[CompilerGenerated]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000010 token=0x6000010 RVA=0x805030");
		}
		[Token(Token = "0x6000011")]
		[Address(RVA = "0x805040", Offset = "0x803A40", VA = "0x180805040", Slot = "5")]
		[CompilerGenerated]
		set
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000011 token=0x6000011 RVA=0x805040");
		}
	}

	[Token(Token = "0x17000003")]
	private Type Outgoing
	{
		[Token(Token = "0x6000012")]
		[Address(RVA = "0x44250D0", Offset = "0x4423AD0", VA = "0x1844250D0")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000012 token=0x6000012 RVA=0x44250D0");
		}
	}

	[Token(Token = "0x17000004")]
	private Type Incoming
	{
		[Token(Token = "0x6000013")]
		[Address(RVA = "0x4425150", Offset = "0x4423B50", VA = "0x184425150")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000013 token=0x6000013 RVA=0x4425150");
		}
	}

	[Token(Token = "0x6000014")]
	[Address(RVA = "0x44251D0", Offset = "0x4423BD0", VA = "0x1844251D0")]
	public CommonEventData()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000014 token=0x6000014 RVA=0x44251D0");
	}

	[Token(Token = "0x6000015")]
	private void Add<T>() where T : IEvent
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000015 token=0x6000015 RVA=unavailable");
	}

	[Token(Token = "0x6000016")]
	[Address(RVA = "0x44256F0", Offset = "0x44240F0", VA = "0x1844256F0")]
	private void Add(Type type)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000016 token=0x6000016 RVA=0x44256F0");
	}

	[Token(Token = "0x6000017")]
	public T Create<T>() where T : BaseEvent
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000017 token=0x6000017 RVA=unavailable");
	}

	[Token(Token = "0x6000018")]
	[Address(RVA = "0x4425C90", Offset = "0x4424690", VA = "0x184425C90")]
	private IEvent Create(Type type)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000018 token=0x6000018 RVA=0x4425C90");
	}

	[Token(Token = "0x6000019")]
	[Address(RVA = "0x4425DB0", Offset = "0x44247B0", VA = "0x184425DB0")]
	public void Dispatch(Dictionary<string, object> eventData)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000019 token=0x6000019 RVA=0x4425DB0");
	}

	[Token(Token = "0x600001A")]
	public void Dispatch<T>(T eventObject) where T : IEvent
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001A token=0x600001A RVA=unavailable");
	}

	[Token(Token = "0x600001B")]
	[Address(RVA = "0x4426030", Offset = "0x4424A30", VA = "0x184426030")]
	public void Dispatch(Type type, IEvent eventObject)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001B token=0x600001B RVA=0x4426030");
	}

	[Token(Token = "0x600001C")]
	public bool TryGet<T>(out List<T> eventList) where T : IEvent
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001C token=0x600001C RVA=unavailable");
	}

	[Token(Token = "0x600001D")]
	[Address(RVA = "0x4426240", Offset = "0x4424C40", VA = "0x184426240")]
	public bool TryGet(string eventName, out List<IEvent> eventList)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001D token=0x600001D RVA=0x4426240");
	}

	[Token(Token = "0x600001E")]
	private bool TryGet<T>(Type type, out List<T> eventList)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001E token=0x600001E RVA=unavailable");
	}

	[Token(Token = "0x600001F")]
	[Address(RVA = "0x44262D0", Offset = "0x4424CD0", VA = "0x1844262D0")]
	public void Apply()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001F token=0x600001F RVA=0x44262D0");
	}

	[Token(Token = "0x6000020")]
	[Address(RVA = "0x44266B0", Offset = "0x44250B0", VA = "0x1844266B0")]
	public void Clear()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000020 token=0x6000020 RVA=0x44266B0");
	}

	[Token(Token = "0x6000021")]
	[Address(RVA = "0x4426AC0", Offset = "0x44254C0", VA = "0x184426AC0", Slot = "6")]
	public void Serialize(ref IBitWriterStream writerStream, bool isFullUpdate = false)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000021 token=0x6000021 RVA=0x4426AC0");
	}

	[Token(Token = "0x6000022")]
	[Address(RVA = "0x4427280", Offset = "0x4425C80", VA = "0x184427280", Slot = "7")]
	public void Deserialize(ref IBitReaderStream readerStream, int sourcePlayerRaideId)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000022 token=0x6000022 RVA=0x4427280");
	}

	[Token(Token = "0x6000023")]
	[Address(RVA = "0x44275B0", Offset = "0x4425FB0", VA = "0x1844275B0", Slot = "9")]
	public void Dispose()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000023 token=0x6000023 RVA=0x44275B0");
	}
}
