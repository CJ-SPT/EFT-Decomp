// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x20018CC")]
public sealed class BtrTransferItemsController : TransferItemsController
{
    [Token(Token = "0x4009347")]
    [FieldOffset(Offset = "0x50")]
    private readonly BTRGlobalSettings _settings;

    [Token(Token = "0x6009DD1")]
    [Address(RVA = "0x257FC40", Offset = "0x257E640", VA = "0x18257FC40")]
    public BtrTransferItemsController(GameWorld gameWorld, BTRGlobalSettings settings, bool isOfflineGame)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009DD1 token=0x6009DD1 RVA=0x257FC40");
    }

    [Token(Token = "0x6009DD2")]
    [Address(RVA = "0x257FCC0", Offset = "0x257E6C0", VA = "0x18257FCC0", Slot = "4")]
    protected override Vector3 GetGridSize(Profile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009DD2 token=0x6009DD2 RVA=0x257FCC0");
    }

    [Token(Token = "0x6009DD3")]
    [Address(RVA = "0x257FD00", Offset = "0x257E700", VA = "0x18257FD00", Slot = "5")]
    public override int GetGridItemsPrice(Stash stashContainer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009DD3 token=0x6009DD3 RVA=0x257FD00");
    }

    [Token(Token = "0x6009DD4")]
    [Address(RVA = "0x257FD50", Offset = "0x257E750", VA = "0x18257FD50", Slot = "6")]
    public override double GetDeliveryPriceForProfile(string profileId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009DD4 token=0x6009DD4 RVA=0x257FD50");
    }

    [Token(Token = "0x6009DD5")]
    [Address(RVA = "0x257FDD0", Offset = "0x257E7D0", VA = "0x18257FDD0", Slot = "7")]
    public override int CalculateServicePrice(string profileId, ETraderServiceType serviceType, int basePrice)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009DD5 token=0x6009DD5 RVA=0x257FDD0");
    }
}
