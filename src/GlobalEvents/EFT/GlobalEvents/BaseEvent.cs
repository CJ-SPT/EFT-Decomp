// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.GlobalEvents;

[Token(Token = "0x2000004")]
public abstract class BaseEvent : IEvent
{
	[Token(Token = "0x4000002")]
	[FieldOffset(Offset = "0x10")]
	public int ID;

	[Token(Token = "0x4000003")]
	[FieldOffset(Offset = "0x0")]
	[CompilerGenerated]
	private static Action<Type, BaseEvent> m_InvokeAction;

	[Token(Token = "0x14000001")]
	public static event Action<Type, BaseEvent> InvokeAction
	{
		[Token(Token = "0x6000003")]
		[Address(RVA = "0x4424D80", Offset = "0x4423780", VA = "0x184424D80")]
		[CompilerGenerated]
		add
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000003 token=0x6000003 RVA=0x4424D80");
		}
		[Token(Token = "0x6000004")]
		[Address(RVA = "0x4424EB0", Offset = "0x44238B0", VA = "0x184424EB0")]
		[CompilerGenerated]
		remove
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000004 token=0x6000004 RVA=0x4424EB0");
		}
	}

	[Token(Token = "0x6000005")]
	[Address(RVA = "0x4424FE0", Offset = "0x44239E0", VA = "0x184424FE0", Slot = "6")]
	public virtual void Invoke()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000005 token=0x6000005 RVA=0x4424FE0");
	}

	[Token(Token = "0x6000006")]
	public abstract void Reset();

	[Token(Token = "0x6000007")]
	[Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
	public virtual void ParseParams(Dictionary<string, object> data)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000007 token=0x6000007 RVA=0x6C2000");
	}

	[Token(Token = "0x6000008")]
	[Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
	protected BaseEvent()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000008 token=0x6000008 RVA=0x6C2000");
	}
}
