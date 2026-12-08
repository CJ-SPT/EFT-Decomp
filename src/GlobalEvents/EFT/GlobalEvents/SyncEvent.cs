// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using BitPacking;
using Il2CppDummyDll;

namespace EFT.GlobalEvents;

[Token(Token = "0x2000005")]
[Obfuscation(Exclude = true)]
public abstract class SyncEvent : BaseEvent, ISyncEvent, IEvent
{
	[Token(Token = "0x6000009")]
	public abstract void Serialize(ref IBitWriterStream writerStream);

	[Token(Token = "0x600000A")]
	public abstract void Deserialize(ref IBitReaderStream readerStream);

	[Token(Token = "0x600000B")]
	[Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
	protected SyncEvent()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000B token=0x600000B RVA=0x6C2000");
	}
}
