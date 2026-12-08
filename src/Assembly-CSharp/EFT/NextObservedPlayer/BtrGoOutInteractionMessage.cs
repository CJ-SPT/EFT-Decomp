// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x20029C3")]
public class BtrGoOutInteractionMessage : ICommandMessage, ISerializableMessage, IDisposable
{
	[Token(Token = "0x400E733")]
	[FieldOffset(Offset = "0x10")]
	[CompilerGenerated]
	private byte BtrSideId__BackingField;

	[Token(Token = "0x400E734")]
	[FieldOffset(Offset = "0x11")]
	[CompilerGenerated]
	private byte BtrSlotId__BackingField;

	[Token(Token = "0x400E735")]
	[FieldOffset(Offset = "0x12")]
	[CompilerGenerated]
	private bool Fast__BackingField;

	[Token(Token = "0x1700277D")]
	public CommandMessageType Type
	{
		[Token(Token = "0x6010479")]
		[Address(RVA = "0xF0A8D0", Offset = "0xF092D0", VA = "0x180F0A8D0", Slot = "4")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010479 token=0x6010479 RVA=0xF0A8D0");
		}
	}

	[Token(Token = "0x1700277E")]
	public byte BtrSideId
	{
		[Token(Token = "0x601047B")]
		[Address(RVA = "0x805030", Offset = "0x803A30", VA = "0x180805030")]
		[CompilerGenerated]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601047B token=0x601047B RVA=0x805030");
		}
		[Token(Token = "0x601047C")]
		[Address(RVA = "0x805040", Offset = "0x803A40", VA = "0x180805040")]
		[CompilerGenerated]
		set
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601047C token=0x601047C RVA=0x805040");
		}
	}

	[Token(Token = "0x1700277F")]
	public byte BtrSlotId
	{
		[Token(Token = "0x601047D")]
		[Address(RVA = "0xDBB600", Offset = "0xDBA000", VA = "0x180DBB600")]
		[CompilerGenerated]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601047D token=0x601047D RVA=0xDBB600");
		}
		[Token(Token = "0x601047E")]
		[Address(RVA = "0xF0A6B0", Offset = "0xF090B0", VA = "0x180F0A6B0")]
		[CompilerGenerated]
		set
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601047E token=0x601047E RVA=0xF0A6B0");
		}
	}

	[Token(Token = "0x17002780")]
	public bool Fast
	{
		[Token(Token = "0x601047F")]
		[Address(RVA = "0xF0A6C0", Offset = "0xF090C0", VA = "0x180F0A6C0")]
		[CompilerGenerated]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601047F token=0x601047F RVA=0xF0A6C0");
		}
		[Token(Token = "0x6010480")]
		[Address(RVA = "0xF0A6D0", Offset = "0xF090D0", VA = "0x180F0A6D0")]
		[CompilerGenerated]
		set
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010480 token=0x6010480 RVA=0xF0A6D0");
		}
	}

	[Token(Token = "0x601047A")]
	[Address(RVA = "0xF0A8E0", Offset = "0xF092E0", VA = "0x180F0A8E0")]
	public static BtrGoOutInteractionMessage CreateInstance()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601047A token=0x601047A RVA=0xF0A8E0");
	}

	[Token(Token = "0x6010481")]
	[Address(RVA = "0xF0A6E0", Offset = "0xF090E0", VA = "0x180F0A6E0", Slot = "6")]
	public void Serialize(NetworkWriter writer)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010481 token=0x6010481 RVA=0xF0A6E0");
	}

	[Token(Token = "0x6010482")]
	[Address(RVA = "0xF0A780", Offset = "0xF09180", VA = "0x180F0A780", Slot = "7")]
	public void Deserialize(NetworkReader reader)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010482 token=0x6010482 RVA=0xF0A780");
	}

	[Token(Token = "0x6010483")]
	[Address(RVA = "0xF0A920", Offset = "0xF09320", VA = "0x180F0A920", Slot = "5")]
	public ICommandMessage CloneCommand()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010483 token=0x6010483 RVA=0xF0A920");
	}

	[Token(Token = "0x6010484")]
	[Address(RVA = "0xF0A8C0", Offset = "0xF092C0", VA = "0x180F0A8C0", Slot = "8")]
	public void Dispose()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010484 token=0x6010484 RVA=0xF0A8C0");
	}

	[Token(Token = "0x6010485")]
	[Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
	public BtrGoOutInteractionMessage()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010485 token=0x6010485 RVA=0x6C2000");
	}
}
