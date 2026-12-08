// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.GameTriggers;

[Token(Token = "0x2003374")]
public interface ITriggerRequirement : IDisposable
{
	[Token(Token = "0x6013818")]
	void Start();

	[Token(Token = "0x6013819")]
	bool Check(InventoryController inventoryController, SkillManager skillManager);

	[Token(Token = "0x601381A")]
	bool TryRedeem(InventoryController inventoryController, SkillManager skillManager);
}
