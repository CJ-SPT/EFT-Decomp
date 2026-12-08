// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2003091")]
public sealed class IgnoreDiscardLimitsResult : IDestroyResult, IOperationResult, IRollable
{
	[Token(Token = "0x17002F92")]
	public ItemAddress From
	{
		[Token(Token = "0x60128C7")]
		[Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128C7 token=0x60128C7 RVA=0x6C36F0");
		}
	}

	[Token(Token = "0x17002F93")]
	public ItemAddress To
	{
		[Token(Token = "0x60128C8")]
		[Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128C8 token=0x60128C8 RVA=0x6C36F0");
		}
	}

	[Token(Token = "0x17002F94")]
	public bool ItemsDestroyRequired
	{
		[Token(Token = "0x60128C9")]
		[Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "4")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128C9 token=0x60128C9 RVA=0x6C3680");
		}
	}

	[Token(Token = "0x17002F95")]
	public bool DestroysMainItem
	{
		[Token(Token = "0x60128CA")]
		[Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "5")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128CA token=0x60128CA RVA=0x6C3680");
		}
	}

	[Token(Token = "0x17002F96")]
	public IEnumerable<ItemsCount> ItemsToDestroy
	{
		[Token(Token = "0x60128CB")]
		[Address(RVA = "0x1163E90", Offset = "0x1162890", VA = "0x181163E90", Slot = "6")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128CB token=0x60128CB RVA=0x1163E90");
		}
	}

	[Token(Token = "0x60128CC")]
	[Address(RVA = "0x1163F00", Offset = "0x1162900", VA = "0x181163F00", Slot = "7")]
	public bool Contains(Item item, out ItemsCount numberToDestroy)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128CC token=0x60128CC RVA=0x1163F00");
	}

	[Token(Token = "0x60128CD")]
	[Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "9")]
	public bool CanExecute(ItemController itemController)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128CD token=0x60128CD RVA=0x746A10");
	}

	[Token(Token = "0x60128CE")]
	[Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
	public void RaiseEvents(IItemOwner controller, CommandStatus status)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128CE token=0x60128CE RVA=0x6C2000");
	}

	[Token(Token = "0x60128CF")]
	[Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "10")]
	public void RollBack()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128CF token=0x60128CF RVA=0x6C2000");
	}

	[Token(Token = "0x60128D0")]
	[Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
	public IgnoreDiscardLimitsResult()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128D0 token=0x60128D0 RVA=0x6C2000");
	}
}
