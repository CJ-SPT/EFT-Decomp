// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000ADC")]
public class BetterSourceHRTFCalculator : IHRTFCalculator
{
    [Token(Token = "0x40041A5")]
    private const float SQR_TOO_CLOSE_FOR_BINAURAL = 2.25f;

    [Token(Token = "0x40041A6")]
    [FieldOffset(Offset = "0x10")]
    private readonly AudioGroupPreset _preset;

    [Token(Token = "0x40041A7")]
    [FieldOffset(Offset = "0x18")]
    private readonly AudioGroupPreset.SpatializerSettings _spatializationSettings;

    [Token(Token = "0x40041A8")]
    [FieldOffset(Offset = "0x20")]
    private readonly float _sqrEnableBinauralDistance;

    [Token(Token = "0x6004C76")]
    [Address(RVA = "0x1E2DA80", Offset = "0x1E2C480", VA = "0x181E2DA80")]
    public BetterSourceHRTFCalculator(AudioGroupPreset preset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C76 token=0x6004C76 RVA=0x1E2DA80");
    }

    [Token(Token = "0x6004C77")]
    [Address(RVA = "0x1E2DB70", Offset = "0x1E2C570", VA = "0x181E2DB70", Slot = "4")]
    public float CalculateHRTF(Vector3 sourcePosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C77 token=0x6004C77 RVA=0x1E2DB70");
    }
}
