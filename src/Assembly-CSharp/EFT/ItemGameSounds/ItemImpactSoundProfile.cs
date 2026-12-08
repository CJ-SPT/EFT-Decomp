// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.ItemGameSounds;

[Serializable]
[Token(Token = "0x200246D")]
public class ItemImpactSoundProfile
{
	[Serializable]
	[Token(Token = "0x200246E")]
	private class SurfaceSoundDictionary : SerializableEnumDictionary<BaseBallistic.ESurfaceSound, SoundBank>
	{
		[Token(Token = "0x600E5FE")]
		[Address(RVA = "0xCCD540", Offset = "0xCCBF40", VA = "0x180CCD540")]
		public SurfaceSoundDictionary()
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5FE token=0x600E5FE RVA=0xCCD540");
		}
	}

	[Token(Token = "0x400CE63")]
	[FieldOffset(Offset = "0x10")]
	[SerializeField]
	private string _soundId;

	[Token(Token = "0x400CE64")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private SurfaceSoundDictionary _soundBanks;

	[Token(Token = "0x17002140")]
	public string SoundID
	{
		[Token(Token = "0x600E5FB")]
		[Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5FB token=0x600E5FB RVA=0x747140");
		}
	}

	[Token(Token = "0x600E5FC")]
	[Address(RVA = "0xCCD400", Offset = "0xCCBE00", VA = "0x180CCD400")]
	public bool TryGetBank(BaseBallistic.ESurfaceSound surface, out SoundBank bank)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5FC token=0x600E5FC RVA=0xCCD400");
	}

	[Token(Token = "0x600E5FD")]
	[Address(RVA = "0xCCD470", Offset = "0xCCBE70", VA = "0x180CCD470")]
	public ItemImpactSoundProfile()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5FD token=0x600E5FD RVA=0xCCD470");
	}
}
