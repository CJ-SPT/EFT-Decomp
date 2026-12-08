// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.GlobalEvents;
using Il2CppDummyDll;
using UnityEngine;

namespace CommonAssets.Scripts.GlobalEventsSystem;

[Token(Token = "0x200155C")]
public class ExplosionShakeEffectEvent : BaseEvent
{
    [Token(Token = "0x40081DD")]
    [FieldOffset(Offset = "0x18")]
    public Vector3 ExplosionPosition;

    [Token(Token = "0x40081DE")]
    [FieldOffset(Offset = "0x24")]
    public float MaxReactionDistanceSqr;

    [Token(Token = "0x40081DF")]
    [FieldOffset(Offset = "0x28")]
    public float ExponentValue;

    [Token(Token = "0x40081E0")]
    [FieldOffset(Offset = "0x30")]
    public CustomExplosionShakeSettings ExplosionShakeSettings;

    [Token(Token = "0x6008A5F")]
    [Address(RVA = "0x2417C30", Offset = "0x2416630", VA = "0x182417C30")]
    public void Invoke(
        Vector3 explosionPosition,
        float maxReactionDistance,
        float exponentValue,
        CustomExplosionShakeSettings explosionShakeSettings
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A5F token=0x6008A5F RVA=0x2417C30");
    }

    [Token(Token = "0x6008A60")]
    [Address(RVA = "0x2417CB0", Offset = "0x24166B0", VA = "0x182417CB0", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A60 token=0x6008A60 RVA=0x2417CB0");
    }

    [Token(Token = "0x6008A61")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ExplosionShakeEffectEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A61 token=0x6008A61 RVA=0x6C2000");
    }
}
