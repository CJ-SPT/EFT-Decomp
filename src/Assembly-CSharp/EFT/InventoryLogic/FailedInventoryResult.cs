// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Comfort.Common;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002DE1")]
public sealed class FailedInventoryResult : IResult
{
	[Token(Token = "0x400F5C4")]
	[FieldOffset(Offset = "0x10")]
	private readonly InventoryError _inventoryError;

	[Token(Token = "0x17002C08")]
	public bool Failed
	{
		[Token(Token = "0x6011AF9")]
		[Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "6")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AF9 token=0x6011AF9 RVA=0x746A10");
		}
	}

	[Token(Token = "0x17002C09")]
	public bool Succeed
	{
		[Token(Token = "0x6011AFA")]
		[Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "7")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AFA token=0x6011AFA RVA=0x6C3680");
		}
	}

	[Token(Token = "0x17002C0A")]
	public int ErrorCode
	{
		[Token(Token = "0x6011AFB")]
		[Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "5")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AFB token=0x6011AFB RVA=0x6C36F0");
		}
	}

	[Token(Token = "0x17002C0B")]
	public string Error
	{
		[Token(Token = "0x6011AFC")]
		[Address(RVA = "0x10847F0", Offset = "0x10831F0", VA = "0x1810847F0", Slot = "4")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AFC token=0x6011AFC RVA=0x10847F0");
		}
	}

	[Token(Token = "0x6011AFD")]
	[Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
	public FailedInventoryResult(InventoryError error)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AFD token=0x6011AFD RVA=0x700780");
	}
}
