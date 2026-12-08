// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.Hideout;

[Token(Token = "0x20024BC")]
public abstract class ControlledObject
{
	[Token(Token = "0x400CF7F")]
	[FieldOffset(Offset = "0x10")]
	[CompilerGenerated]
	private bool MainObject__BackingField;

	[Token(Token = "0x400CF80")]
	[FieldOffset(Offset = "0x18")]
	[CompilerGenerated]
	private MultiObjectAmbiance.AmbianceAffectedObjects Parent__BackingField;

	[Token(Token = "0x17002168")]
	public bool MainObject
	{
		[Token(Token = "0x600E737")]
		[Address(RVA = "0x805030", Offset = "0x803A30", VA = "0x180805030")]
		[CompilerGenerated]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E737 token=0x600E737 RVA=0x805030");
		}
		[Token(Token = "0x600E738")]
		[Address(RVA = "0x805040", Offset = "0x803A40", VA = "0x180805040")]
		[CompilerGenerated]
		set
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E738 token=0x600E738 RVA=0x805040");
		}
	}

	[Token(Token = "0x17002169")]
	public MultiObjectAmbiance.AmbianceAffectedObjects Parent
	{
		[Token(Token = "0x600E739")]
		[Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
		[CompilerGenerated]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E739 token=0x600E739 RVA=0x765DD0");
		}
		[Token(Token = "0x600E73A")]
		[Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
		[CompilerGenerated]
		set
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E73A token=0x600E73A RVA=0x759C30");
		}
	}

	[Token(Token = "0x600E73B")]
	public abstract void PerformTransition();

	[Token(Token = "0x600E73C")]
	public abstract void Destroy();

	[Token(Token = "0x600E73D")]
	public abstract void Disable();

	[Token(Token = "0x600E73E")]
	[Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
	protected ControlledObject()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E73E token=0x600E73E RVA=0x6C2000");
	}
}
