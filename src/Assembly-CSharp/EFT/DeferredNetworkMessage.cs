// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001AF5")]
public class DeferredNetworkMessage
{
	[Token(Token = "0x4009D92")]
	[FieldOffset(Offset = "0x10")]
	[CompilerGenerated]
	private bool Enabled__BackingField;

	[Token(Token = "0x4009D93")]
	[FieldOffset(Offset = "0x18")]
	public List<ArraySegment<byte>> messages;

	[Token(Token = "0x17001A95")]
	public bool Enabled
	{
		[Token(Token = "0x600B119")]
		[Address(RVA = "0x805030", Offset = "0x803A30", VA = "0x180805030")]
		[CompilerGenerated]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B119 token=0x600B119 RVA=0x805030");
		}
		[Token(Token = "0x600B11A")]
		[Address(RVA = "0x805040", Offset = "0x803A40", VA = "0x180805040")]
		[CompilerGenerated]
		private set
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B11A token=0x600B11A RVA=0x805040");
		}
	}

	[Token(Token = "0x600B11B")]
	[Address(RVA = "0x81E5E0", Offset = "0x81CFE0", VA = "0x18081E5E0")]
	public void Add(ArraySegment<byte> message)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B11B token=0x600B11B RVA=0x81E5E0");
	}

	[Token(Token = "0x600B11C")]
	[Address(RVA = "0x81E6E0", Offset = "0x81D0E0", VA = "0x18081E6E0")]
	public void Finish(Action<ArraySegment<byte>> handler)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B11C token=0x600B11C RVA=0x81E6E0");
	}

	[Token(Token = "0x600B11D")]
	[Address(RVA = "0x81E8E0", Offset = "0x81D2E0", VA = "0x18081E8E0")]
	public DeferredNetworkMessage()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B11D token=0x600B11D RVA=0x81E8E0");
	}
}
