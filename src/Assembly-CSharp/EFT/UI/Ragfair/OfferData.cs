// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.HandBook;
using EFT.InventoryLogic;
using EFT.UI.Insurance;
using Il2CppDummyDll;

namespace EFT.UI.Ragfair;

[Token(Token = "0x200405C")]
public sealed class OfferData : Data
{
    [Token(Token = "0x4014E81")]
    [FieldOffset(Offset = "0x18")]
    public Handbook Handbook;

    [Token(Token = "0x4014E82")]
    [FieldOffset(Offset = "0x20")]
    public string ProfileId;

    [Token(Token = "0x4014E83")]
    [FieldOffset(Offset = "0x28")]
    public Offer Offer;

    [Token(Token = "0x4014E84")]
    [FieldOffset(Offset = "0x30")]
    public Profile.TraderInfo TraderInfo;

    [Token(Token = "0x4014E85")]
    [FieldOffset(Offset = "0x38")]
    public ItemUiContext ItemUiContext;

    [Token(Token = "0x4014E86")]
    [FieldOffset(Offset = "0x40")]
    public RagFair Ragfair;

    [Token(Token = "0x4014E87")]
    [FieldOffset(Offset = "0x48")]
    public InventoryController InventoryController;

    [Token(Token = "0x4014E88")]
    [FieldOffset(Offset = "0x50")]
    public InsuranceCompany InsuranceCompany;

    [Token(Token = "0x4014E89")]
    [FieldOffset(Offset = "0x58")]
    public SocialNetwork SocialNetwork;

    [Token(Token = "0x4014E8A")]
    [FieldOffset(Offset = "0x60")]
    public Action<Offer, Action> OnRenew;

    [Token(Token = "0x4014E8B")]
    [FieldOffset(Offset = "0x68")]
    public Action<bool, Dictionary<IExchangeable, int>> OnPurchase;

    [Token(Token = "0x4014E8C")]
    [FieldOffset(Offset = "0x70")]
    public Action<Offer> OnExpired;

    [Token(Token = "0x4014E8D")]
    [FieldOffset(Offset = "0x78")]
    public Action<Offer, Action> OnRemove;

    [Token(Token = "0x17003D57")]
    public override ERagFairOfferDataType DataType
    {
        [Token(Token = "0x60188B8")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188B8 token=0x60188B8 RVA=0x6C36F0"); }
    }

    [Token(Token = "0x60188B9")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public OfferData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188B9 token=0x60188B9 RVA=0x6C2000");
    }
}
