// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT.SynchronizableObjects;

[Token(Token = "0x20027D7")]
public interface ISyncEnvironment
{
	[Token(Token = "0x600F8A3")]
	void TriggerTripwire(TripwireSynchronizableObject tripwire);

	[Token(Token = "0x600F8A4")]
	void DeActivateTripwire(TripwireSynchronizableObject tripwire);
}
