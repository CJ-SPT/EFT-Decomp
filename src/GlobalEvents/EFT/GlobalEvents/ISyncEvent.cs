// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using BitPacking;
using Il2CppDummyDll;

namespace EFT.GlobalEvents;

[Token(Token = "0x200000F")]
public interface ISyncEvent : IEvent
{
	[Token(Token = "0x600003B")]
	void Serialize(ref IBitWriterStream writerStream);

	[Token(Token = "0x600003C")]
	void Deserialize(ref IBitReaderStream readerStream);
}
