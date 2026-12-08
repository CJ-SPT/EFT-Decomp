// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.Airdrop;

[Token(Token = "0x20027EB")]
public interface IAirdropDataSender
{
	[Token(Token = "0x600F929")]
	void SendAirdropContainerData(EAirdropType containerType, Item item, int ObjectId);

	[Token(Token = "0x600F92A")]
	void SendFlareSuccessEvent(string profileId, bool canSendAirdrop);
}
