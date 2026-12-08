// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.Tutorial;

[Token(Token = "0x2002352")]
public abstract class BaseTutorialHintController : IDisposable
{
	[Token(Token = "0x400CAB8")]
	[FieldOffset(Offset = "0x10")]
	[CompilerGenerated]
	private readonly TutorialHintData Hint__BackingField;

	[Token(Token = "0x400CAB9")]
	[FieldOffset(Offset = "0x18")]
	[CompilerGenerated]
	private readonly Player Player__BackingField;

	[Token(Token = "0x400CABA")]
	[FieldOffset(Offset = "0x20")]
	private readonly Action<TutorialHintData> _showHint;

	[Token(Token = "0x400CABB")]
	[FieldOffset(Offset = "0x28")]
	private readonly Action<TutorialHintData> _closeHint;

	[Token(Token = "0x1700200A")]
	protected TutorialHintData Hint
	{
		[Token(Token = "0x600E15F")]
		[Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
		[CompilerGenerated]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E15F token=0x600E15F RVA=0x747140");
		}
	}

	[Token(Token = "0x1700200B")]
	protected Player Player
	{
		[Token(Token = "0x600E160")]
		[Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
		[CompilerGenerated]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E160 token=0x600E160 RVA=0x765DD0");
		}
	}

	[Token(Token = "0x600E161")]
	[Address(RVA = "0xC7D540", Offset = "0xC7BF40", VA = "0x180C7D540")]
	protected BaseTutorialHintController(TutorialHintData hint, Player player, Action<TutorialHintData> showHint, Action<TutorialHintData> closeHint)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E161 token=0x600E161 RVA=0xC7D540");
	}

	[Token(Token = "0x600E162")]
	[Address(RVA = "0xC7D690", Offset = "0xC7C090", VA = "0x180C7D690")]
	protected void ShowHint()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E162 token=0x600E162 RVA=0xC7D690");
	}

	[Token(Token = "0x600E163")]
	[Address(RVA = "0xC7D6B0", Offset = "0xC7C0B0", VA = "0x180C7D6B0")]
	protected void CloseHint()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E163 token=0x600E163 RVA=0xC7D6B0");
	}

	[Token(Token = "0x600E164")]
	[Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
	public virtual void Dispose()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E164 token=0x600E164 RVA=0x6C2000");
	}
}
