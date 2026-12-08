// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.Binding;
using EFT;
using EFT.InventoryLogic;
using Il2CppDummyDll;

[Token(Token = "0x2000C07")]
public class PlayerIconRequest
{
    [Token(Token = "0x40047F0")]
    [FieldOffset(Offset = "0x10")]
    public readonly InventoryEquipment equipment;

    [Token(Token = "0x40047F1")]
    [FieldOffset(Offset = "0x18")]
    public readonly BodyCustomization customization;

    [Token(Token = "0x40047F2")]
    [FieldOffset(Offset = "0x20")]
    public readonly BindableEvent onProgress;

    [Token(Token = "0x40047F3")]
    [FieldOffset(Offset = "0x28")]
    public readonly int hash;

    [Token(Token = "0x40047F4")]
    [FieldOffset(Offset = "0x2C")]
    public float progress;

    [Token(Token = "0x6005506")]
    [Address(RVA = "0x1ED7360", Offset = "0x1ED5D60", VA = "0x181ED7360")]
    public PlayerIconRequest(InventoryEquipment equipment, BodyCustomization customization)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005506 token=0x6005506 RVA=0x1ED7360");
    }

    [Token(Token = "0x6005507")]
    [Address(RVA = "0x1ED74C0", Offset = "0x1ED5EC0", VA = "0x181ED74C0")]
    public void Progress(float newProgress)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005507 token=0x6005507 RVA=0x1ED74C0");
    }

    [Token(Token = "0x6005508")]
    [Address(RVA = "0x1ED7500", Offset = "0x1ED5F00", VA = "0x181ED7500")]
    private int GetHashSum()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005508 token=0x6005508 RVA=0x1ED7500");
    }
}
