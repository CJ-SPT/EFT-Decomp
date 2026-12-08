// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.Interactive;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x200175F")]
public sealed class TransitGlobalSettings
{
    [Token(Token = "0x4008BB2")]
    [FieldOffset(Offset = "0x10")]
    public bool active;

    [Token(Token = "0x4008BB3")]
    [FieldOffset(Offset = "0x14")]
    public int DeliveryMinPrice;

    [Token(Token = "0x4008BB4")]
    [FieldOffset(Offset = "0x18")]
    public int DeliveryPrice;

    [Token(Token = "0x4008BB5")]
    [FieldOffset(Offset = "0x1C")]
    public float ModDeliveryCost;

    [Token(Token = "0x4008BB6")]
    [FieldOffset(Offset = "0x20")]
    public float BearPriceMod;

    [Token(Token = "0x4008BB7")]
    [FieldOffset(Offset = "0x24")]
    public float UsecPriceMod;

    [Token(Token = "0x4008BB8")]
    [FieldOffset(Offset = "0x28")]
    public float ScavPriceMod;

    [Token(Token = "0x4008BB9")]
    [FieldOffset(Offset = "0x2C")]
    public float CoefficientDiscountCharisma;

    [Token(Token = "0x4008BBA")]
    [FieldOffset(Offset = "0x30")]
    public bool ClearAllPlayerEffectsOnTransit;

    [Token(Token = "0x4008BBB")]
    [FieldOffset(Offset = "0x31")]
    public bool RestoreHealthOnDestroyedParts;

    [Token(Token = "0x4008BBC")]
    [FieldOffset(Offset = "0x34")]
    public int PercentageOfMissingHealthRestore;

    [Token(Token = "0x4008BBD")]
    [FieldOffset(Offset = "0x38")]
    public int PercentageOfMissingWaterRestore;

    [Token(Token = "0x4008BBE")]
    [FieldOffset(Offset = "0x3C")]
    public int PercentageOfMissingEnergyRestore;

    [Token(Token = "0x4008BBF")]
    [FieldOffset(Offset = "0x40")]
    public Dictionary<string, TransitConditions> TransitRequirementsReferences;

    [Token(Token = "0x6009833")]
    [Address(RVA = "0x2525130", Offset = "0x2523B30", VA = "0x182525130")]
    public TransitGlobalSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009833 token=0x6009833 RVA=0x2525130");
    }
}
