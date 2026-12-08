// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using BitPacking;
using Il2CppDummyDll;

namespace EFT.GlobalEvents;

[Token(Token = "0x20032BE")]
[Obfuscation(Exclude = true)]
public class ChangeSpectatingTeammateEventFromServer : SyncEventFromServer
{
	[Token(Token = "0x40105DE")]
	[FieldOffset(Offset = "0x18")]
	[CompilerGenerated]
	private int PlayerRaidID__BackingField;

	[Token(Token = "0x40105DF")]
	[FieldOffset(Offset = "0x1C")]
	[CompilerGenerated]
	private int CurrentSpectatingTeammateRaidID__BackingField;

	[Token(Token = "0x40105E0")]
	[FieldOffset(Offset = "0x20")]
	public Dictionary<EBodyPart, float> SpectatingTeammateCurrentHealth;

	[Token(Token = "0x17003174")]
	public int PlayerRaidID
	{
		[Token(Token = "0x60133BB")]
		[Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
		[CompilerGenerated]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133BB token=0x60133BB RVA=0x78F5F0");
		}
		[Token(Token = "0x60133BC")]
		[Address(RVA = "0x7D6760", Offset = "0x7D5160", VA = "0x1807D6760")]
		[CompilerGenerated]
		set
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133BC token=0x60133BC RVA=0x7D6760");
		}
	}

	[Token(Token = "0x17003175")]
	public int CurrentSpectatingTeammateRaidID
	{
		[Token(Token = "0x60133BD")]
		[Address(RVA = "0x7DDD20", Offset = "0x7DC720", VA = "0x1807DDD20")]
		[CompilerGenerated]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133BD token=0x60133BD RVA=0x7DDD20");
		}
		[Token(Token = "0x60133BE")]
		[Address(RVA = "0x7DDD30", Offset = "0x7DC730", VA = "0x1807DDD30")]
		[CompilerGenerated]
		private set
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133BE token=0x60133BE RVA=0x7DDD30");
		}
	}

	[Token(Token = "0x60133BF")]
	[Address(RVA = "0x1223B20", Offset = "0x1222520", VA = "0x181223B20")]
	public void Invoke(int playerRaidId, int teammateRaidID, Dictionary<EBodyPart, float> spectatingTeammateCurrentHealth)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133BF token=0x60133BF RVA=0x1223B20");
	}

	[Token(Token = "0x60133C0")]
	[Address(RVA = "0x1223B80", Offset = "0x1222580", VA = "0x181223B80", Slot = "11")]
	public override void Serialize(ref IBitWriterStream writerStream)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133C0 token=0x60133C0 RVA=0x1223B80");
	}

	[Token(Token = "0x60133C1")]
	[Address(RVA = "0x1223F30", Offset = "0x1222930", VA = "0x181223F30", Slot = "12")]
	public override void Deserialize(ref IBitReaderStream readerStream)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133C1 token=0x60133C1 RVA=0x1223F30");
	}

	[Token(Token = "0x60133C2")]
	[Address(RVA = "0x1224280", Offset = "0x1222C80", VA = "0x181224280", Slot = "7")]
	public override void Reset()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133C2 token=0x60133C2 RVA=0x1224280");
	}

	[Token(Token = "0x60133C3")]
	[Address(RVA = "0x12242D0", Offset = "0x1222CD0", VA = "0x1812242D0")]
	public ChangeSpectatingTeammateEventFromServer()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133C3 token=0x60133C3 RVA=0x12242D0");
	}
}
