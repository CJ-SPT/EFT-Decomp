// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.Vehicle;
using Il2CppDummyDll;

namespace EFT;

[Serializable]
[Token(Token = "0x2001761")]
public sealed class BTRGlobalSettings
{
    [Token(Token = "0x4008BD2")]
    [FieldOffset(Offset = "0x10")]
    public string[] LocationsWithBTR;

    [Token(Token = "0x4008BD3")]
    [FieldOffset(Offset = "0x18")]
    public int BasePriceTaxi;

    [Token(Token = "0x4008BD4")]
    [FieldOffset(Offset = "0x1C")]
    public int AddPriceTaxi;

    [Token(Token = "0x4008BD5")]
    [FieldOffset(Offset = "0x20")]
    public int CleanUpPrice;

    [Token(Token = "0x4008BD6")]
    [FieldOffset(Offset = "0x24")]
    public int DeliveryPrice;

    [Token(Token = "0x4008BD7")]
    [FieldOffset(Offset = "0x28")]
    public float ModDeliveryCost;

    [Token(Token = "0x4008BD8")]
    [FieldOffset(Offset = "0x2C")]
    public float BearPriceMod;

    [Token(Token = "0x4008BD9")]
    [FieldOffset(Offset = "0x30")]
    public float UsecPriceMod;

    [Token(Token = "0x4008BDA")]
    [FieldOffset(Offset = "0x34")]
    public float ScavPriceMod;

    [Token(Token = "0x4008BDB")]
    [FieldOffset(Offset = "0x38")]
    public float CoefficientDiscountCharisma;

    [Token(Token = "0x4008BDC")]
    [FieldOffset(Offset = "0x3C")]
    public int TaxiMinPrice;

    [Token(Token = "0x4008BDD")]
    [FieldOffset(Offset = "0x40")]
    public int DeliveryMinPrice;

    [Token(Token = "0x4008BDE")]
    [FieldOffset(Offset = "0x44")]
    public int BotCoverMinPrice;

    [Token(Token = "0x4008BDF")]
    [FieldOffset(Offset = "0x48")]
    public Dictionary<string, BTRMapPath> MapsConfigs;

    [Token(Token = "0x6009837")]
    [Address(RVA = "0x25254B0", Offset = "0x2523EB0", VA = "0x1825254B0")]
    public BTRGlobalSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009837 token=0x6009837 RVA=0x25254B0");
    }
}
