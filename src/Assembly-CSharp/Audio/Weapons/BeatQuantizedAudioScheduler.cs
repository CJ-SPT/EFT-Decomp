// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

namespace Audio.Weapons;

[Token(Token = "0x20010E5")]
public class BeatQuantizedAudioScheduler : BaseAudioScheduler
{
    [Token(Token = "0x40067E3")]
    private const double MAX_BEATS_ADVANCE = 1000.0;

    [Token(Token = "0x6006F56")]
    [Address(RVA = "0x21B2F70", Offset = "0x21B1970", VA = "0x1821B2F70")]
    private static double CalculateResetScheduledTime(double adjustedAligned, double alignedDspNow, double beatDuration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F56 token=0x6006F56 RVA=0x21B2F70");
    }

    [Token(Token = "0x6006F57")]
    [Address(RVA = "0x21B3010", Offset = "0x21B1A10", VA = "0x1821B3010")]
    private static double ClampToNextBeat(double value, double minValue, double beatDuration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F57 token=0x6006F57 RVA=0x21B3010");
    }

    [Token(Token = "0x6006F58")]
    [Address(RVA = "0x21B30A0", Offset = "0x21B1AA0", VA = "0x1821B30A0")]
    public BeatQuantizedAudioScheduler([Optional] AudioScheduleOptions options)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F58 token=0x6006F58 RVA=0x21B30A0");
    }

    [Token(Token = "0x6006F59")]
    [Address(RVA = "0x21B30B0", Offset = "0x21B1AB0", VA = "0x1821B30B0", Slot = "10")]
    public override double GetScheduledTime(double timeToHear, double previousIdeal, double beatDuration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F59 token=0x6006F59 RVA=0x21B30B0");
    }
}
