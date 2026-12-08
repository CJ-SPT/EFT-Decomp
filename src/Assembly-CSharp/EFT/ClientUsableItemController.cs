// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Threading.Tasks;
using EFT.InventoryLogic;
using EFT.NetworkPackets;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2002101")]
internal sealed class ClientUsableItemController : Player.UsableItemController
{
    [Token(Token = "0x400BF1B")]
    [FieldOffset(Offset = "0xE0")]
    public UsableItemPacket UsableItemPacket;

    [Token(Token = "0x600D54E")]
    [Address(RVA = "0xB66AF0", Offset = "0xB654F0", VA = "0x180B66AF0")]
    internal static ClientUsableItemController Create(ClientPlayer player, Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D54E token=0x600D54E RVA=0xB66AF0");
    }

    [Token(Token = "0x600D54F")]
    [Address(RVA = "0xB66B70", Offset = "0xB65570", VA = "0x180B66B70")]
    internal static Task<ClientUsableItemController> CreateAsync(ClientPlayer player, string itemId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D54F token=0x600D54F RVA=0xB66B70");
    }

    [Token(Token = "0x600D550")]
    [Address(RVA = "0x7DE790", Offset = "0x7DD190", VA = "0x1807DE790", Slot = "175")]
    protected override void CompassStateHandler(bool isActive)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D550 token=0x600D550 RVA=0x7DE790");
    }

    [Token(Token = "0x600D551")]
    [Address(RVA = "0xB66C90", Offset = "0xB65690", VA = "0x180B66C90", Slot = "99")]
    public override void ShowGesture(EInteraction gesture)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D551 token=0x600D551 RVA=0xB66C90");
    }

    [Token(Token = "0x600D552")]
    [Address(RVA = "0xB66CF0", Offset = "0xB656F0", VA = "0x180B66CF0", Slot = "185")]
    public override bool ExamineWeapon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D552 token=0x600D552 RVA=0xB66CF0");
    }

    [Token(Token = "0x600D553")]
    [Address(RVA = "0xB66D20", Offset = "0xB65720", VA = "0x180B66D20", Slot = "111")]
    public override void SetInventoryOpened(bool opened)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D553 token=0x600D553 RVA=0xB66D20");
    }

    [Token(Token = "0x600D554")]
    [Address(RVA = "0xB66D40", Offset = "0xB65740", VA = "0x180B66D40", Slot = "187")]
    public override void SetAim(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D554 token=0x600D554 RVA=0xB66D40");
    }

    [Token(Token = "0x600D555")]
    [Address(RVA = "0xB66DD0", Offset = "0xB657D0", VA = "0x180B66DD0")]
    public ClientUsableItemController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D555 token=0x600D555 RVA=0xB66DD0");
    }
}
