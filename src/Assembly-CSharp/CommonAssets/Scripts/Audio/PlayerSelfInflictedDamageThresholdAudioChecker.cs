// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using CommonAssets.Scripts.Utilities;
using EFT;
using EFT.HealthSystem;
using Il2CppDummyDll;

namespace CommonAssets.Scripts.Audio;

[Token(Token = "0x2001608")]
public class PlayerSelfInflictedDamageThresholdAudioChecker
{
    [Token(Token = "0x4008456")]
    private const int DEFAULT_TICK_COUNT = 16;

    [Token(Token = "0x4008457")]
    [FieldOffset(Offset = "0x10")]
    private readonly List<IHealthEffect> _activeSelfInflictedDamageEffects;

    [Token(Token = "0x4008458")]
    [FieldOffset(Offset = "0x18")]
    private readonly List<Type> _selfInflictedHealthEffects;

    [Token(Token = "0x4008459")]
    [FieldOffset(Offset = "0x20")]
    private readonly ThresholdCounter _thresholdCounter;

    [Token(Token = "0x6008DCF")]
    [Address(RVA = "0x24781F0", Offset = "0x2476BF0", VA = "0x1824781F0")]
    public PlayerSelfInflictedDamageThresholdAudioChecker()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DCF token=0x6008DCF RVA=0x24781F0");
    }

    [Token(Token = "0x6008DD0")]
    [Address(RVA = "0x2478410", Offset = "0x2476E10", VA = "0x182478410")]
    public void AddHealthEffect(IHealthEffect healthEffect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DD0 token=0x6008DD0 RVA=0x2478410");
    }

    [Token(Token = "0x6008DD1")]
    [Address(RVA = "0x2478540", Offset = "0x2476F40", VA = "0x182478540")]
    public void RemoveHealthEffect(IHealthEffect healthEffect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DD1 token=0x6008DD1 RVA=0x2478540");
    }

    [Token(Token = "0x6008DD2")]
    [Address(RVA = "0x2478650", Offset = "0x2477050", VA = "0x182478650")]
    public bool TryReachThreshold(EDamageType damageType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DD2 token=0x6008DD2 RVA=0x2478650");
    }

    [Token(Token = "0x6008DD3")]
    [Address(RVA = "0x2478720", Offset = "0x2477120", VA = "0x182478720")]
    private void FillSelfInflictedHealthEffects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DD3 token=0x6008DD3 RVA=0x2478720");
    }
}
