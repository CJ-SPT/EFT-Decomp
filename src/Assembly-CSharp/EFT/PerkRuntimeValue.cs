// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001BA6")]
public abstract class PerkRuntimeValue
{
	[Token(Token = "0x400A0D3")]
	[FieldOffset(Offset = "0x10")]
	[CompilerGenerated]
	private readonly EPerkRuntimeStatId Id__BackingField;

	[Token(Token = "0x17001B1A")]
	public EPerkRuntimeStatId Id
	{
		[Token(Token = "0x600B52D")]
		[Address(RVA = "0x805030", Offset = "0x803A30", VA = "0x180805030")]
		[CompilerGenerated]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B52D token=0x600B52D RVA=0x805030");
		}
	}

	[Token(Token = "0x17001B1B")]
	public abstract EPerkRuntimeValueKind Kind
	{
		[Token(Token = "0x600B52E")]
		get;
	}

	[Token(Token = "0x600B52F")]
	[Address(RVA = "0x805040", Offset = "0x803A40", VA = "0x180805040")]
	protected PerkRuntimeValue(EPerkRuntimeStatId id)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B52F token=0x600B52F RVA=0x805040");
	}

	[Token(Token = "0x600B530")]
	public abstract void Reset();
}
