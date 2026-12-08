// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A88")]
public static class ObservedPlayerBurstMath
{
    [Token(Token = "0x6010A2C")]
    [Address(RVA = "0xF782B0", Offset = "0xF76CB0", VA = "0x180F782B0")]
    public static double DynamicAdjustment(
        double sendInterval,
        double jitterStandardDeviation,
        double dynamicAdjustmentTolerance,
        double maxMultiplier
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A2C token=0x6010A2C RVA=0xF782B0");
    }

    [Token(Token = "0x6010A2D")]
    [Address(RVA = "0xF78390", Offset = "0xF76D90", VA = "0x180F78390")]
    public static double Timescale(
        double drift,
        double catchupSpeed,
        double slowdownSpeed,
        double catchupNegativeThreshold,
        double catchupPositiveThreshold,
        double maxCatchupSpeed
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A2D token=0x6010A2D RVA=0xF78390");
    }

    [Token(Token = "0x6010A2E")]
    [Address(RVA = "0xF78490", Offset = "0xF76E90", VA = "0x180F78490")]
    public static void EmaAdd(ref ObservedPlayerBurstEma ema, double newValue, double alpha)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A2E token=0x6010A2E RVA=0xF78490");
    }

    [Token(Token = "0x6010A2F")]
    [Address(RVA = "0xF785F0", Offset = "0xF76FF0", VA = "0x180F785F0")]
    public static void EmaReset(ref ObservedPlayerBurstEma ema)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A2F token=0x6010A2F RVA=0xF785F0");
    }
}
