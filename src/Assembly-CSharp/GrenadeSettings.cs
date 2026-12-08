// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20008FF")]
public class GrenadeSettings : ThrowableSettings
{
    [Token(Token = "0x2000900")]
    public enum CollisionSounds
    {
        [Token(Token = "0x4003499")]
        frag,

        [Token(Token = "0x400349A")]
        smoke,

        [Token(Token = "0x400349B")]
        stun,

        [Token(Token = "0x400349C")]
        smokeM18,

        [Token(Token = "0x400349D")]
        stunM7920,
    }

    [Token(Token = "0x4003496")]
    [FieldOffset(Offset = "0x30")]
    public CollisionSounds CollisionSound;

    [Token(Token = "0x4003497")]
    [FieldOffset(Offset = "0x38")]
    public Transform Skoba;

    [Token(Token = "0x17000A22")]
    public string EmmisionEffect
    {
        [Token(Token = "0x60040C9")]
        [Address(RVA = "0x1D41E90", Offset = "0x1D40890", VA = "0x181D41E90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040C9 token=0x60040C9 RVA=0x1D41E90"); }
    }

    [Token(Token = "0x60040CA")]
    [Address(RVA = "0x1D41F00", Offset = "0x1D40900", VA = "0x181D41F00")]
    public GrenadeSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040CA token=0x60040CA RVA=0x1D41F00");
    }
}
