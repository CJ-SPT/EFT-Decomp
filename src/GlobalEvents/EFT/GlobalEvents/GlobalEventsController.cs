// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.GlobalEvents;

[Token(Token = "0x200000A")]
public class GlobalEventsController
{
	[Token(Token = "0x200000B")]
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass15_0<T> where T : BaseEvent
	{
		[Token(Token = "0x4000013")]
		[FieldOffset(Offset = "0x0")]
		public Action<T> callback;

		[Token(Token = "0x4000014")]
		[FieldOffset(Offset = "0x0")]
		public GlobalEventsController _003C_003E4__this;

		[Token(Token = "0x4000015")]
		[FieldOffset(Offset = "0x0")]
		public Type type;

		[Token(Token = "0x4000016")]
		[FieldOffset(Offset = "0x0")]
		public Action<BaseEvent> callbackAction;

		[Token(Token = "0x6000034")]
		public _003C_003Ec__DisplayClass15_0()
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000034 token=0x6000034 RVA=unavailable");
		}

		[Token(Token = "0x6000035")]
		internal void _003CSubscribeOnEvent_003Eb__0(BaseEvent e)
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000035 token=0x6000035 RVA=unavailable");
		}

		[Token(Token = "0x6000036")]
		internal void _003CSubscribeOnEvent_003Eb__1()
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000036 token=0x6000036 RVA=unavailable");
		}
	}

	[Token(Token = "0x400000F")]
	[FieldOffset(Offset = "0x0")]
	private static GlobalEventsController _instance;

	[Token(Token = "0x4000010")]
	[FieldOffset(Offset = "0x8")]
	[CompilerGenerated]
	private static Action<BaseEvent> m_OnEventInvoked;

	[Token(Token = "0x4000011")]
	[FieldOffset(Offset = "0x10")]
	private bool _isInited;

	[Token(Token = "0x4000012")]
	[FieldOffset(Offset = "0x18")]
	private Dictionary<Type, List<Action<BaseEvent>>> _eventsSubscribes;

	[Token(Token = "0x17000005")]
	public static GlobalEventsController Instance
	{
		[Token(Token = "0x6000026")]
		[Address(RVA = "0x4427CC0", Offset = "0x44266C0", VA = "0x184427CC0")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000026 token=0x6000026 RVA=0x4427CC0");
		}
	}

	[Token(Token = "0x14000002")]
	public static event Action<BaseEvent> OnEventInvoked
	{
		[Token(Token = "0x6000027")]
		[Address(RVA = "0x4427E40", Offset = "0x4426840", VA = "0x184427E40")]
		[CompilerGenerated]
		add
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000027 token=0x6000027 RVA=0x4427E40");
		}
		[Token(Token = "0x6000028")]
		[Address(RVA = "0x4427F80", Offset = "0x4426980", VA = "0x184427F80")]
		[CompilerGenerated]
		remove
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000028 token=0x6000028 RVA=0x4427F80");
		}
	}

	[Token(Token = "0x6000029")]
	[Address(RVA = "0x44280C0", Offset = "0x4426AC0", VA = "0x1844280C0")]
	public void Initialize()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000029 token=0x6000029 RVA=0x44280C0");
	}

	[Token(Token = "0x600002A")]
	[Address(RVA = "0x44282B0", Offset = "0x4426CB0", VA = "0x1844282B0")]
	private void OnBaseEventInvoked(Type eventType, BaseEvent invokedEvent)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002A token=0x600002A RVA=0x44282B0");
	}

	[Token(Token = "0x600002B")]
	public T CreateCommonEvent<T>() where T : BaseEvent
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002B token=0x600002B RVA=unavailable");
	}

	[Token(Token = "0x600002C")]
	public static T CreateEvent<T>() where T : BaseEvent
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002C token=0x600002C RVA=unavailable");
	}

	[Token(Token = "0x600002D")]
	public static bool TryGetEvents<T>(out List<T> eventList) where T : BaseEvent
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002D token=0x600002D RVA=unavailable");
	}

	[Token(Token = "0x600002E")]
	[Address(RVA = "0x4428410", Offset = "0x4426E10", VA = "0x184428410")]
	public static bool TryGetEvents(string eventName, out List<IEvent> eventList)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002E token=0x600002E RVA=0x4428410");
	}

	[Token(Token = "0x600002F")]
	public G CreateEvent<T, G>() where T : CommonEventData where G : BaseEvent
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002F token=0x600002F RVA=unavailable");
	}

	[Token(Token = "0x6000030")]
	public Action SubscribeOnEvent<T>(Action<T> callback) where T : BaseEvent
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000030 token=0x6000030 RVA=unavailable");
	}

	[Token(Token = "0x6000031")]
	[Address(RVA = "0x4428510", Offset = "0x4426F10", VA = "0x184428510")]
	public void ApplyEvents()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000031 token=0x6000031 RVA=0x4428510");
	}

	[Token(Token = "0x6000032")]
	[Address(RVA = "0x4428590", Offset = "0x4426F90", VA = "0x184428590")]
	public void ClearEvents()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000032 token=0x6000032 RVA=0x4428590");
	}

	[Token(Token = "0x6000033")]
	[Address(RVA = "0x4428610", Offset = "0x4427010", VA = "0x184428610")]
	public GlobalEventsController()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000033 token=0x6000033 RVA=0x4428610");
	}
}
