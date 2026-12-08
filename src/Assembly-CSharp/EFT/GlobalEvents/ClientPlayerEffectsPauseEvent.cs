// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.GlobalEvents;

[Token(Token = "0x200328F")]
public class ClientPlayerEffectsPauseEvent : BaseEvent
{
	[Token(Token = "0x4010586")]
	[FieldOffset(Offset = "0x18")]
	private bool _isPaused;

	[Token(Token = "0x4010587")]
	[FieldOffset(Offset = "0x20")]
	private string _playerProfileID;

	[Token(Token = "0x17003145")]
	public bool IsPaused
	{
		[Token(Token = "0x60132E6")]
		[Address(RVA = "0x8BBC40", Offset = "0x8BA640", VA = "0x1808BBC40")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132E6 token=0x60132E6 RVA=0x8BBC40");
		}
	}

	[Token(Token = "0x17003146")]
	public string PlayerProfileID
	{
		[Token(Token = "0x60132E7")]
		[Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132E7 token=0x60132E7 RVA=0x710A10");
		}
	}

	[Token(Token = "0x60132E8")]
	[Address(RVA = "0x121FC80", Offset = "0x121E680", VA = "0x18121FC80")]
	public void Invoke(string playerProfileID, bool isPaused)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132E8 token=0x60132E8 RVA=0x121FC80");
	}

	[Token(Token = "0x60132E9")]
	[Address(RVA = "0x121FCE0", Offset = "0x121E6E0", VA = "0x18121FCE0", Slot = "7")]
	public override void Reset()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132E9 token=0x60132E9 RVA=0x121FCE0");
	}

	[Token(Token = "0x60132EA")]
	[Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
	public ClientPlayerEffectsPauseEvent()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132EA token=0x60132EA RVA=0x6C2000");
	}
}
