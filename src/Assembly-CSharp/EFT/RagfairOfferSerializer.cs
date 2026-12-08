// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.UI.Ragfair;
using Il2CppDummyDll;
using JsonType;

namespace EFT;

[Token(Token = "0x20021B1")]
public sealed class RagfairOfferSerializer : ISerializer<Offer>
{
    [Token(Token = "0x400C228")]
    [FieldOffset(Offset = "0x10")]
    public string _id;

    [Token(Token = "0x400C229")]
    [FieldOffset(Offset = "0x18")]
    public long intId;

    [Token(Token = "0x400C22A")]
    [FieldOffset(Offset = "0x20")]
    public Offer.Merchant user;

    [Token(Token = "0x400C22B")]
    [FieldOffset(Offset = "0x28")]
    public FlatItem[] items;

    [Token(Token = "0x400C22C")]
    [FieldOffset(Offset = "0x30")]
    public string root;

    [Token(Token = "0x400C22D")]
    [FieldOffset(Offset = "0x38")]
    public int itemsCost;

    [Token(Token = "0x400C22E")]
    [FieldOffset(Offset = "0x3C")]
    public int requirementsCost;

    [Token(Token = "0x400C22F")]
    [FieldOffset(Offset = "0x40")]
    public HandoverRequirement[] requirements;

    [Token(Token = "0x400C230")]
    [FieldOffset(Offset = "0x48")]
    public double startTime;

    [Token(Token = "0x400C231")]
    [FieldOffset(Offset = "0x50")]
    public double endTime;

    [Token(Token = "0x400C232")]
    [FieldOffset(Offset = "0x58")]
    public bool wasEdit;

    [Token(Token = "0x400C233")]
    [FieldOffset(Offset = "0x59")]
    public bool exchange;

    [Token(Token = "0x400C234")]
    [FieldOffset(Offset = "0x5C")]
    public int loyaltyLevel;

    [Token(Token = "0x400C235")]
    [FieldOffset(Offset = "0x60")]
    public bool locked;

    [Token(Token = "0x400C236")]
    [FieldOffset(Offset = "0x61")]
    public bool unlimitedCount;

    [Token(Token = "0x400C237")]
    [FieldOffset(Offset = "0x64")]
    public int buyRestrictionMax;

    [Token(Token = "0x400C238")]
    [FieldOffset(Offset = "0x68")]
    public int buyRestrictionCurrent;

    [Token(Token = "0x400C239")]
    [FieldOffset(Offset = "0x6C")]
    public bool sellInOnePiece;

    [Token(Token = "0x400C23A")]
    [FieldOffset(Offset = "0x70")]
    public int summaryCost;

    [Token(Token = "0x400C23B")]
    [FieldOffset(Offset = "0x74")]
    public int quantity;

    [Token(Token = "0x600D9CD")]
    [Address(RVA = "0xBC5EA0", Offset = "0xBC48A0", VA = "0x180BC5EA0", Slot = "4")]
    public Offer Deserialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D9CD token=0x600D9CD RVA=0xBC5EA0");
    }

    [Token(Token = "0x600D9CE")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "5")]
    public object Serialize(Offer t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D9CE token=0x600D9CE RVA=0x6C36F0");
    }

    [Token(Token = "0x600D9CF")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public RagfairOfferSerializer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D9CF token=0x600D9CF RVA=0x6C2000");
    }
}
