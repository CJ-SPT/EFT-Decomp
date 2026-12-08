// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Airdrop;

[Token(Token = "0x20027F7")]
public class FireworkFlarePatronSound : FlarePatronSound
{
    [Token(Token = "0x400DFAA")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private SoundBank _fireworkShotBank;

    [Token(Token = "0x400DFAB")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private SoundBank _fireworkLaunchBank;

    [Token(Token = "0x400DFAC")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private float _shotPlayingDelay;

    [Token(Token = "0x400DFAD")]
    [FieldOffset(Offset = "0x4C")]
    private float _timeToPlayShot;

    [Token(Token = "0x400DFAE")]
    [FieldOffset(Offset = "0x50")]
    private bool _isSoundPlaying;

    [Token(Token = "0x600F98E")]
    [Address(RVA = "0xE6A4D0", Offset = "0xE68ED0", VA = "0x180E6A4D0", Slot = "4")]
    public override void Init(float lifetime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F98E token=0x600F98E RVA=0xE6A4D0");
    }

    [Token(Token = "0x600F98F")]
    [Address(RVA = "0xE6A700", Offset = "0xE69100", VA = "0x180E6A700", Slot = "5")]
    protected override void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F98F token=0x600F98F RVA=0xE6A700");
    }

    [Token(Token = "0x600F990")]
    [Address(RVA = "0xE6A860", Offset = "0xE69260", VA = "0x180E6A860")]
    private void PlaySound(Vector3 position, SoundBank soundBank, bool isDistant)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F990 token=0x600F990 RVA=0xE6A860");
    }

    [Token(Token = "0x600F991")]
    [Address(RVA = "0xE6AC30", Offset = "0xE69630", VA = "0x180E6AC30")]
    private void PlayLaunchSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F991 token=0x600F991 RVA=0xE6AC30");
    }

    [Token(Token = "0x600F992")]
    [Address(RVA = "0xE6AD30", Offset = "0xE69730", VA = "0x180E6AD30")]
    private void PlayShotSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F992 token=0x600F992 RVA=0xE6AD30");
    }

    [Token(Token = "0x600F993")]
    [Address(RVA = "0xE6AE30", Offset = "0xE69830", VA = "0x180E6AE30")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F993 token=0x600F993 RVA=0xE6AE30");
    }

    [Token(Token = "0x600F994")]
    [Address(RVA = "0xE6AE40", Offset = "0xE69840", VA = "0x180E6AE40")]
    public FireworkFlarePatronSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F994 token=0x600F994 RVA=0xE6AE40");
    }
}
