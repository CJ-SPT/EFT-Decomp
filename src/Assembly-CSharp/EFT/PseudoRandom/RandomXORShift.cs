// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.PseudoRandom;

[Token(Token = "0x2002812")]
public class RandomXORShift
{
    [Token(Token = "0x400E02F")]
    [FieldOffset(Offset = "0x10")]
    private int _x;

    [Token(Token = "0x400E030")]
    [FieldOffset(Offset = "0x14")]
    private int _y;

    [Token(Token = "0x400E031")]
    [FieldOffset(Offset = "0x18")]
    private int _z;

    [Token(Token = "0x400E032")]
    [FieldOffset(Offset = "0x1C")]
    private int _localSeed;

    [Token(Token = "0x600FA4F")]
    [Address(RVA = "0xE79920", Offset = "0xE78320", VA = "0x180E79920")]
    public RandomXORShift(Seed seed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA4F token=0x600FA4F RVA=0xE79920");
    }

    [Token(Token = "0x600FA50")]
    [Address(RVA = "0xE79940", Offset = "0xE78340", VA = "0x180E79940")]
    public int Random(int min, int max)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA50 token=0x600FA50 RVA=0xE79940");
    }

    [Token(Token = "0x600FA51")]
    [Address(RVA = "0xE79990", Offset = "0xE78390", VA = "0x180E79990")]
    private int XORShift()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA51 token=0x600FA51 RVA=0xE79990");
    }

    [Token(Token = "0x600FA52")]
    [Address(RVA = "0xE799C0", Offset = "0xE783C0", VA = "0x180E799C0")]
    public Seed GetNewSeed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA52 token=0x600FA52 RVA=0xE799C0");
    }
}
