// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using BitPacking;
using Il2CppDummyDll;

namespace EFT.GlobalEvents;

[Token(Token = "0x20032BA")]
[Obfuscation(Exclude = true)]
public sealed class QuestLocationObjectStateEvent : SyncEventFromServer
{
	[Token(Token = "0x40105D4")]
	[FieldOffset(Offset = "0x18")]
	[CompilerGenerated]
	private int PlayerRaidId__BackingField;

	[Token(Token = "0x40105D5")]
	[FieldOffset(Offset = "0x1C")]
	[CompilerGenerated]
	private int SyncId__BackingField;

	[Token(Token = "0x40105D6")]
	[FieldOffset(Offset = "0x20")]
	[CompilerGenerated]
	private bool IsActive__BackingField;

	[Token(Token = "0x1700316B")]
	public int PlayerRaidId
	{
		[Token(Token = "0x601339B")]
		[Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
		[CompilerGenerated]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601339B token=0x601339B RVA=0x78F5F0");
		}
		[Token(Token = "0x601339C")]
		[Address(RVA = "0x7D6760", Offset = "0x7D5160", VA = "0x1807D6760")]
		[CompilerGenerated]
		private set
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601339C token=0x601339C RVA=0x7D6760");
		}
	}

	[Token(Token = "0x1700316C")]
	public int SyncId
	{
		[Token(Token = "0x601339D")]
		[Address(RVA = "0x7DDD20", Offset = "0x7DC720", VA = "0x1807DDD20")]
		[CompilerGenerated]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601339D token=0x601339D RVA=0x7DDD20");
		}
		[Token(Token = "0x601339E")]
		[Address(RVA = "0x7DDD30", Offset = "0x7DC730", VA = "0x1807DDD30")]
		[CompilerGenerated]
		private set
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601339E token=0x601339E RVA=0x7DDD30");
		}
	}

	[Token(Token = "0x1700316D")]
	public bool IsActive
	{
		[Token(Token = "0x601339F")]
		[Address(RVA = "0x6C3750", Offset = "0x6C2150", VA = "0x1806C3750")]
		[CompilerGenerated]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601339F token=0x601339F RVA=0x6C3750");
		}
		[Token(Token = "0x60133A0")]
		[Address(RVA = "0x6C3760", Offset = "0x6C2160", VA = "0x1806C3760")]
		[CompilerGenerated]
		private set
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133A0 token=0x60133A0 RVA=0x6C3760");
		}
	}

	[Token(Token = "0x60133A1")]
	[Address(RVA = "0x12237A0", Offset = "0x12221A0", VA = "0x1812237A0")]
	public void Invoke(int playerRaidId, int netId, bool isActive)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133A1 token=0x60133A1 RVA=0x12237A0");
	}

	[Token(Token = "0x60133A2")]
	[Address(RVA = "0x12237C0", Offset = "0x12221C0", VA = "0x1812237C0", Slot = "11")]
	public override void Serialize(ref IBitWriterStream writerStream)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133A2 token=0x60133A2 RVA=0x12237C0");
	}

	[Token(Token = "0x60133A3")]
	[Address(RVA = "0x1223860", Offset = "0x1222260", VA = "0x181223860", Slot = "12")]
	public override void Deserialize(ref IBitReaderStream readerStream)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133A3 token=0x60133A3 RVA=0x1223860");
	}

	[Token(Token = "0x60133A4")]
	[Address(RVA = "0x1223900", Offset = "0x1222300", VA = "0x181223900", Slot = "7")]
	public override void Reset()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133A4 token=0x60133A4 RVA=0x1223900");
	}

	[Token(Token = "0x60133A5")]
	[Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
	public QuestLocationObjectStateEvent()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133A5 token=0x60133A5 RVA=0x6C2000");
	}
}
