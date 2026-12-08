// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT.GlobalEvents;

[Token(Token = "0x200000D")]
public interface ISyncFromClientEvent : ISyncEvent, IEvent
{
	[Token(Token = "0x17000006")]
	int OriginPlayerRaidId
	{
		[Token(Token = "0x6000039")]
		get;
		[Token(Token = "0x600003A")]
		set;
	}
}
