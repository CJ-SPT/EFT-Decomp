// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using BitPacking;
using EFT.GlobalEvents;
using Il2CppDummyDll;

namespace CommonAssets.Scripts.Cutscenes;

[Token(Token = "0x20015D9")]
[Obfuscation(Exclude = true)]
public sealed class CutsceneSkipIntentionEventFromServer : SyncEventFromServer
{
	[Token(Token = "0x400834F")]
	[FieldOffset(Offset = "0x18")]
	[CompilerGenerated]
	private int ProcessId__BackingField;

	[Token(Token = "0x4008350")]
	[FieldOffset(Offset = "0x1C")]
	[CompilerGenerated]
	private int PlayersCount__BackingField;

	[Token(Token = "0x4008351")]
	[FieldOffset(Offset = "0x20")]
	[CompilerGenerated]
	private int[] SkippingPlayerIds__BackingField;

	[Token(Token = "0x1700148E")]
	public int ProcessId
	{
		[Token(Token = "0x6008CE2")]
		[Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
		[CompilerGenerated]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CE2 token=0x6008CE2 RVA=0x78F5F0");
		}
		[Token(Token = "0x6008CE3")]
		[Address(RVA = "0x7D6760", Offset = "0x7D5160", VA = "0x1807D6760")]
		[CompilerGenerated]
		private set
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CE3 token=0x6008CE3 RVA=0x7D6760");
		}
	}

	[Token(Token = "0x1700148F")]
	public int PlayersCount
	{
		[Token(Token = "0x6008CE4")]
		[Address(RVA = "0x7DDD20", Offset = "0x7DC720", VA = "0x1807DDD20")]
		[CompilerGenerated]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CE4 token=0x6008CE4 RVA=0x7DDD20");
		}
		[Token(Token = "0x6008CE5")]
		[Address(RVA = "0x7DDD30", Offset = "0x7DC730", VA = "0x1807DDD30")]
		[CompilerGenerated]
		private set
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CE5 token=0x6008CE5 RVA=0x7DDD30");
		}
	}

	[Token(Token = "0x17001490")]
	public int[] SkippingPlayerIds
	{
		[Token(Token = "0x6008CE6")]
		[Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
		[CompilerGenerated]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CE6 token=0x6008CE6 RVA=0x710A10");
		}
		[Token(Token = "0x6008CE7")]
		[Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
		[CompilerGenerated]
		private set
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CE7 token=0x6008CE7 RVA=0x710A20");
		}
	}

	[Token(Token = "0x6008CE8")]
	[Address(RVA = "0x24648B0", Offset = "0x24632B0", VA = "0x1824648B0")]
	public void Invoke(int processId, int playersCount, int[] skippingPlayerIds)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CE8 token=0x6008CE8 RVA=0x24648B0");
	}

	[Token(Token = "0x6008CE9")]
	[Address(RVA = "0x2464970", Offset = "0x2463370", VA = "0x182464970", Slot = "7")]
	public override void Reset()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CE9 token=0x6008CE9 RVA=0x2464970");
	}

	[Token(Token = "0x6008CEA")]
	[Address(RVA = "0x2464A10", Offset = "0x2463410", VA = "0x182464A10", Slot = "11")]
	public override void Serialize(ref IBitWriterStream writerStream)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CEA token=0x6008CEA RVA=0x2464A10");
	}

	[Token(Token = "0x6008CEB")]
	[Address(RVA = "0x2464BE0", Offset = "0x24635E0", VA = "0x182464BE0", Slot = "12")]
	public override void Deserialize(ref IBitReaderStream readerStream)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CEB token=0x6008CEB RVA=0x2464BE0");
	}

	[Token(Token = "0x6008CEC")]
	[Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
	public CutsceneSkipIntentionEventFromServer()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CEC token=0x6008CEC RVA=0x6C2000");
	}
}
