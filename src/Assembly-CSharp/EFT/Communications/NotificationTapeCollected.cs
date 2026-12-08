// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.UI;
using Il2CppDummyDll;

namespace EFT.Communications;

[Token(Token = "0x20023EE")]
public sealed class NotificationTapeCollected : NotificationWithText, ICustomDurationNotification
{
	[Token(Token = "0x400CC95")]
	[FieldOffset(Offset = "0x38")]
	[CompilerGenerated]
	private bool HasRecorder__BackingField;

	[Token(Token = "0x400CC96")]
	[FieldOffset(Offset = "0x3C")]
	[CompilerGenerated]
	private float AnimatorSpeed__BackingField;

	[Token(Token = "0x17002090")]
	public bool HasRecorder
	{
		[Token(Token = "0x600E37C")]
		[Address(RVA = "0x73CB70", Offset = "0x73B570", VA = "0x18073CB70")]
		[CompilerGenerated]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E37C token=0x600E37C RVA=0x73CB70");
		}
		[Token(Token = "0x600E37D")]
		[Address(RVA = "0x73CB80", Offset = "0x73B580", VA = "0x18073CB80")]
		[CompilerGenerated]
		private set
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E37D token=0x600E37D RVA=0x73CB80");
		}
	}

	[Token(Token = "0x17002091")]
	public float AnimatorSpeed
	{
		[Token(Token = "0x600E37E")]
		[Address(RVA = "0x715F20", Offset = "0x714920", VA = "0x180715F20", Slot = "12")]
		[CompilerGenerated]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E37E token=0x600E37E RVA=0x715F20");
		}
		[Token(Token = "0x600E37F")]
		[Address(RVA = "0x715F30", Offset = "0x714930", VA = "0x180715F30")]
		[CompilerGenerated]
		private set
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E37F token=0x600E37F RVA=0x715F30");
		}
	}

	[Token(Token = "0x600E380")]
	[Address(RVA = "0xC9DE10", Offset = "0xC9C810", VA = "0x180C9DE10")]
	public NotificationTapeCollected()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E380 token=0x600E380 RVA=0xC9DE10");
	}

	[Token(Token = "0x600E381")]
	[Address(RVA = "0xC9DE30", Offset = "0xC9C830", VA = "0x180C9DE30")]
	public static NotificationTapeCollected New(string tapeName, bool hasRecorder, float durationMul = 1f)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E381 token=0x600E381 RVA=0xC9DE30");
	}

	[Token(Token = "0x600E382")]
	[Address(RVA = "0xC9DF30", Offset = "0xC9C930", VA = "0x180C9DF30", Slot = "11")]
	public override BaseNotificationView CreateView(INotificationViewFactory viewFactory)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E382 token=0x600E382 RVA=0xC9DF30");
	}
}
