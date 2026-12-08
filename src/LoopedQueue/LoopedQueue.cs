// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Microsoft.Extensions.ObjectPool;

[Token(Token = "0x2000004")]
public class LoopedQueue<T> : IDisposable
{
	[Token(Token = "0x4000002")]
	[FieldOffset(Offset = "0x0")]
	private ObjectPool<T[]> _pool;

	[Token(Token = "0x4000003")]
	[FieldOffset(Offset = "0x0")]
	private T[] _array;

	[Token(Token = "0x4000004")]
	[FieldOffset(Offset = "0x0")]
	private int _head;

	[Token(Token = "0x4000005")]
	[FieldOffset(Offset = "0x0")]
	private int _tail;

	[Token(Token = "0x4000006")]
	[FieldOffset(Offset = "0x0")]
	[CompilerGenerated]
	private int Size__BackingField;

	[Token(Token = "0x17000001")]
	public int Size
	{
		[Token(Token = "0x6000003")]
		[CompilerGenerated]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000003 token=0x6000003 RVA=unavailable");
		}
		[Token(Token = "0x6000004")]
		[CompilerGenerated]
		private set
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000004 token=0x6000004 RVA=unavailable");
		}
	}

	[Token(Token = "0x17000002")]
	public int ReservedSize
	{
		[Token(Token = "0x6000005")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000005 token=0x6000005 RVA=unavailable");
		}
	}

	[Token(Token = "0x17000003")]
	public T this[int index]
	{
		[Token(Token = "0x6000011")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000011 token=0x6000011 RVA=unavailable");
		}
		[Token(Token = "0x6000012")]
		set
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000012 token=0x6000012 RVA=unavailable");
		}
	}

	[Token(Token = "0x6000006")]
	public LoopedQueue(int length)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000006 token=0x6000006 RVA=unavailable");
	}

	[Token(Token = "0x6000007")]
	public LoopedQueue(ObjectPool<T[]> pool)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000007 token=0x6000007 RVA=unavailable");
	}

	[Token(Token = "0x6000008")]
	public LoopedQueue(IList<T> list)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000008 token=0x6000008 RVA=unavailable");
	}

	[Token(Token = "0x6000009")]
	public virtual void Dispose()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000009 token=0x6000009 RVA=unavailable");
	}

	[Token(Token = "0x600000A")]
	public virtual void Enqueue(T packet)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000A token=0x600000A RVA=unavailable");
	}

	[Token(Token = "0x600000B")]
	public virtual T Dequeue()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000B token=0x600000B RVA=unavailable");
	}

	[Token(Token = "0x600000C")]
	public T Peek()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000C token=0x600000C RVA=unavailable");
	}

	[Token(Token = "0x600000D")]
	public T PeekBack()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000D token=0x600000D RVA=unavailable");
	}

	[Token(Token = "0x600000E")]
	public bool TryPeekBack(out T value)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000E token=0x600000E RVA=unavailable");
	}

	[Token(Token = "0x600000F")]
	public virtual void RemoveValues(int count)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000F token=0x600000F RVA=unavailable");
	}

	[Token(Token = "0x6000010")]
	public virtual void Clear()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000010 token=0x6000010 RVA=unavailable");
	}
}
