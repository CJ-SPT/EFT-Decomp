// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

[Token(Token = "0x200077E")]
public struct ArmorResistanceData
{
    [Token(Token = "0x4002C5D")]
    private const float MIN_CHANCE = 0f;

    [Token(Token = "0x4002C5E")]
    private const float MAX_CHANCE = 100f;

    [Token(Token = "0x4002C5F")]
    private const float MIN_DELTA_FOR_MIN_CHANCE = 15f;

    [Token(Token = "0x4002C60")]
    private const float MAX_DELTA_FOR_MAX_CHANCE = -15f;

    [Token(Token = "0x4002C61")]
    private const float CHANCE_COEFFICIENT_AT_POSITIVE_DELTA = 0.4f;

    [Token(Token = "0x4002C62")]
    private const float RESISTANCE_COEFFICIENT_AT_NEGATIVE_DELTA = 0.9f;

    [Token(Token = "0x4002C63")]
    [FieldOffset(Offset = "0x0")]
    public float RealResistance;

    [Token(Token = "0x4002C64")]
    [FieldOffset(Offset = "0x4")]
    public float ArmorClassResistance;

    [Token(Token = "0x4002C65")]
    [FieldOffset(Offset = "0x8")]
    public float CF;

    [Token(Token = "0x6003615")]
    [Address(RVA = "0x1C43220", Offset = "0x1C41C20", VA = "0x181C43220")]
    public float GetPenetrationChance(float penetrationPower)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003615 token=0x6003615 RVA=0x1C43220");
    }
}
