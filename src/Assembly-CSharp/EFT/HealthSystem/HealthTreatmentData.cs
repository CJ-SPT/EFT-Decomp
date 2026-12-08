// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT.HealthSystem;

[Token(Token = "0x2002C89")]
public sealed class HealthTreatmentData
{
    [Token(Token = "0x400F25E")]
    [FieldOffset(Offset = "0x10")]
    public readonly Dictionary<EBodyPart, HealthTreatmentBodyPartData> BodyParts;

    [Token(Token = "0x400F25F")]
    [FieldOffset(Offset = "0x18")]
    public float Energy;

    [Token(Token = "0x400F260")]
    [FieldOffset(Offset = "0x1C")]
    public float Hydration;

    [Token(Token = "0x601155B")]
    [Address(RVA = "0x1034AF0", Offset = "0x10334F0", VA = "0x181034AF0")]
    public HealthTreatmentData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601155B token=0x601155B RVA=0x1034AF0");
    }
}
