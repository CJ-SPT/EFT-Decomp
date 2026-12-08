// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x20018D4")]
public sealed class TransitTransferItemsController : TransferItemsController
{
    [Token(Token = "0x4009356")]
    [FieldOffset(Offset = "0x50")]
    private readonly TransitGlobalSettings _settings;

    [Token(Token = "0x6009DF6")]
    [Address(RVA = "0x2583580", Offset = "0x2581F80", VA = "0x182583580")]
    public TransitTransferItemsController(GameWorld gameWorld, TransitGlobalSettings settings, bool isOfflineGame)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009DF6 token=0x6009DF6 RVA=0x2583580");
    }

    [Token(Token = "0x6009DF7")]
    [Address(RVA = "0x2583600", Offset = "0x2582000", VA = "0x182583600", Slot = "4")]
    protected override Vector3 GetGridSize(Profile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009DF7 token=0x6009DF7 RVA=0x2583600");
    }

    [Token(Token = "0x6009DF8")]
    [Address(RVA = "0x2583640", Offset = "0x2582040", VA = "0x182583640", Slot = "5")]
    public override int GetGridItemsPrice(Stash stashContainer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009DF8 token=0x6009DF8 RVA=0x2583640");
    }

    [Token(Token = "0x6009DF9")]
    [Address(RVA = "0x2583690", Offset = "0x2582090", VA = "0x182583690", Slot = "6")]
    public override double GetDeliveryPriceForProfile(string profileId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009DF9 token=0x6009DF9 RVA=0x2583690");
    }

    [Token(Token = "0x6009DFA")]
    [Address(RVA = "0x2583710", Offset = "0x2582110", VA = "0x182583710", Slot = "7")]
    public override int CalculateServicePrice(string profileId, ETraderServiceType serviceType, int basePrice)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009DFA token=0x6009DFA RVA=0x2583710");
    }
}
