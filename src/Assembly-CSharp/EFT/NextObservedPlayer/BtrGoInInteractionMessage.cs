// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x20029C2")]
public class BtrGoInInteractionMessage : ICommandMessage, ISerializableMessage, IDisposable
{
	[Token(Token = "0x400E730")]
	[FieldOffset(Offset = "0x10")]
	[CompilerGenerated]
	private byte BtrSideId__BackingField;

	[Token(Token = "0x400E731")]
	[FieldOffset(Offset = "0x11")]
	[CompilerGenerated]
	private byte BtrSlotId__BackingField;

	[Token(Token = "0x400E732")]
	[FieldOffset(Offset = "0x12")]
	[CompilerGenerated]
	private bool Fast__BackingField;

	[Token(Token = "0x17002779")]
	public CommandMessageType Type
	{
		[Token(Token = "0x601046C")]
		[Address(RVA = "0xF0A660", Offset = "0xF09060", VA = "0x180F0A660", Slot = "4")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601046C token=0x601046C RVA=0xF0A660");
		}
	}

	[Token(Token = "0x1700277A")]
	public byte BtrSideId
	{
		[Token(Token = "0x601046E")]
		[Address(RVA = "0x805030", Offset = "0x803A30", VA = "0x180805030")]
		[CompilerGenerated]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601046E token=0x601046E RVA=0x805030");
		}
		[Token(Token = "0x601046F")]
		[Address(RVA = "0x805040", Offset = "0x803A40", VA = "0x180805040")]
		[CompilerGenerated]
		set
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601046F token=0x601046F RVA=0x805040");
		}
	}

	[Token(Token = "0x1700277B")]
	public byte BtrSlotId
	{
		[Token(Token = "0x6010470")]
		[Address(RVA = "0xDBB600", Offset = "0xDBA000", VA = "0x180DBB600")]
		[CompilerGenerated]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010470 token=0x6010470 RVA=0xDBB600");
		}
		[Token(Token = "0x6010471")]
		[Address(RVA = "0xF0A6B0", Offset = "0xF090B0", VA = "0x180F0A6B0")]
		[CompilerGenerated]
		set
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010471 token=0x6010471 RVA=0xF0A6B0");
		}
	}

	[Token(Token = "0x1700277C")]
	public bool Fast
	{
		[Token(Token = "0x6010472")]
		[Address(RVA = "0xF0A6C0", Offset = "0xF090C0", VA = "0x180F0A6C0")]
		[CompilerGenerated]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010472 token=0x6010472 RVA=0xF0A6C0");
		}
		[Token(Token = "0x6010473")]
		[Address(RVA = "0xF0A6D0", Offset = "0xF090D0", VA = "0x180F0A6D0")]
		[CompilerGenerated]
		set
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010473 token=0x6010473 RVA=0xF0A6D0");
		}
	}

	[Token(Token = "0x601046D")]
	[Address(RVA = "0xF0A670", Offset = "0xF09070", VA = "0x180F0A670")]
	public static BtrGoInInteractionMessage CreateInstance()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601046D token=0x601046D RVA=0xF0A670");
	}

	[Token(Token = "0x6010474")]
	[Address(RVA = "0xF0A6E0", Offset = "0xF090E0", VA = "0x180F0A6E0", Slot = "6")]
	public void Serialize(NetworkWriter writer)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010474 token=0x6010474 RVA=0xF0A6E0");
	}

	[Token(Token = "0x6010475")]
	[Address(RVA = "0xF0A780", Offset = "0xF09180", VA = "0x180F0A780", Slot = "7")]
	public void Deserialize(NetworkReader reader)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010475 token=0x6010475 RVA=0xF0A780");
	}

	[Token(Token = "0x6010476")]
	[Address(RVA = "0xF0A850", Offset = "0xF09250", VA = "0x180F0A850", Slot = "5")]
	public ICommandMessage CloneCommand()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010476 token=0x6010476 RVA=0xF0A850");
	}

	[Token(Token = "0x6010477")]
	[Address(RVA = "0xF0A8C0", Offset = "0xF092C0", VA = "0x180F0A8C0", Slot = "8")]
	public void Dispose()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010477 token=0x6010477 RVA=0xF0A8C0");
	}

	[Token(Token = "0x6010478")]
	[Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
	public BtrGoInInteractionMessage()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010478 token=0x6010478 RVA=0x6C2000");
	}
}
