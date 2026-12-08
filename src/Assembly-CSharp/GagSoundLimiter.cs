// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000AE3")]
public class GagSoundLimiter
{
    [Token(Token = "0x40041C2")]
    [FieldOffset(Offset = "0x10")]
    private readonly Dictionary<string, List<Gag>> Gags;

    [Token(Token = "0x40041C3")]
    [FieldOffset(Offset = "0x18")]
    private readonly PoolWithoutAlloc<Gag> _gagPool;

    [Token(Token = "0x6004CAD")]
    [Address(RVA = "0x1E2FAF0", Offset = "0x1E2E4F0", VA = "0x181E2FAF0")]
    public void PrecacheGag(string chokeKey)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CAD token=0x6004CAD RVA=0x1E2FAF0");
    }

    [Token(Token = "0x6004CAE")]
    [Address(RVA = "0x1E2FC60", Offset = "0x1E2E660", VA = "0x181E2FC60")]
    public void InitGag(Vector3 position, float clipLength, float rolloff, float chokeTime, Vector2 gagRadius, string chokeKey = "")
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CAE token=0x6004CAE RVA=0x1E2FC60");
    }

    [Token(Token = "0x6004CAF")]
    [Address(RVA = "0x1E2FF30", Offset = "0x1E2E930", VA = "0x181E2FF30")]
    public bool CheckGagsLimit(Vector3 position, Vector3 listenerPos, float sqrDistance, string chokeKey = "")
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CAF token=0x6004CAF RVA=0x1E2FF30");
    }

    [Token(Token = "0x6004CB0")]
    [Address(RVA = "0x1E301D0", Offset = "0x1E2EBD0", VA = "0x181E301D0")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CB0 token=0x6004CB0 RVA=0x1E301D0");
    }

    [Token(Token = "0x6004CB1")]
    [Address(RVA = "0x1E305C0", Offset = "0x1E2EFC0", VA = "0x181E305C0")]
    public GagSoundLimiter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CB1 token=0x6004CB1 RVA=0x1E305C0");
    }
}
