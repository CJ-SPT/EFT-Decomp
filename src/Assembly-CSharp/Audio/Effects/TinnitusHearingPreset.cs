// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.Effects;

[Serializable]
[Token(Token = "0x200112D")]
public sealed class TinnitusHearingPreset : HearingPreset
{
	[Token(Token = "0x4006934")]
	[FieldOffset(Offset = "0x18")]
	[Tooltip("Ringing loop played while the effect is active.")]
	[SerializeField]
	private AudioClip _ringingClip;

	[Token(Token = "0x4006935")]
	[FieldOffset(Offset = "0x20")]
	[Tooltip("Ringing volume by effect progress.")]
	[SerializeField]
	private AnimationCurve _ringingVolumeCurve;

	[Token(Token = "0x4006936")]
	[FieldOffset(Offset = "0x28")]
	[Tooltip("World lowpass frequency by effect progress.")]
	[SerializeField]
	private AnimationCurve _lowpassCurve;

	[Token(Token = "0x4006937")]
	[FieldOffset(Offset = "0x30")]
	[Tooltip("World volume offset in dB by effect progress")]
	[SerializeField]
	private AnimationCurve _worldVolumeCurve;

	[Token(Token = "0x17001119")]
	public AudioClip RingingClip
	{
		[Token(Token = "0x6007114")]
		[Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007114 token=0x6007114 RVA=0x765DD0");
		}
	}

	[Token(Token = "0x1700111A")]
	public AnimationCurve RingingVolumeCurve
	{
		[Token(Token = "0x6007115")]
		[Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007115 token=0x6007115 RVA=0x710A10");
		}
	}

	[Token(Token = "0x1700111B")]
	public AnimationCurve LowpassCurve
	{
		[Token(Token = "0x6007116")]
		[Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007116 token=0x6007116 RVA=0x7246A0");
		}
	}

	[Token(Token = "0x1700111C")]
	public AnimationCurve WorldVolumeCurve
	{
		[Token(Token = "0x6007117")]
		[Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007117 token=0x6007117 RVA=0x78C440");
		}
	}

	[Token(Token = "0x6007118")]
	[Address(RVA = "0x21CC9E0", Offset = "0x21CB3E0", VA = "0x1821CC9E0", Slot = "4")]
	public override void Preload()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007118 token=0x6007118 RVA=0x21CC9E0");
	}

	[Token(Token = "0x6007119")]
	[Address(RVA = "0x21CC9F0", Offset = "0x21CB3F0", VA = "0x1821CC9F0")]
	public TinnitusHearingPreset()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007119 token=0x6007119 RVA=0x21CC9F0");
	}
}
