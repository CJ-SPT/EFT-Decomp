// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Communications;

[Token(Token = "0x200240A")]
public abstract class NotificationWithText : Notification
{
	[Token(Token = "0x400CCB4")]
	[FieldOffset(Offset = "0x30")]
	[JsonProperty("text")]
	public string Text;

	[Token(Token = "0x170020C0")]
	public override string Description
	{
		[Token(Token = "0x600E3DD")]
		[Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440", Slot = "4")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E3DD token=0x600E3DD RVA=0x78C440");
		}
	}

	[Token(Token = "0x600E3DE")]
	[Address(RVA = "0xC9AB50", Offset = "0xC99550", VA = "0x180C9AB50")]
	protected NotificationWithText()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E3DE token=0x600E3DE RVA=0xC9AB50");
	}
}
