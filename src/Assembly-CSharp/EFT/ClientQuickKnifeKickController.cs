// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Threading.Tasks;
using EFT.Ballistics;
using EFT.InventoryLogic;
using EFT.NetworkPackets;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x20020FC")]
internal sealed class ClientQuickKnifeKickController : Player.QuickKnifeKickController
{
    [Token(Token = "0x400BF16")]
    [FieldOffset(Offset = "0x108")]
    public KnifePacket KnifePacket;

    [Token(Token = "0x600D533")]
    [Address(RVA = "0xB659A0", Offset = "0xB643A0", VA = "0x180B659A0")]
    internal static ClientQuickKnifeKickController Create(ClientPlayer player, KnifeComponent knife)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D533 token=0x600D533 RVA=0xB659A0");
    }

    [Token(Token = "0x600D534")]
    [Address(RVA = "0xB65A60", Offset = "0xB64460", VA = "0x180B65A60")]
    internal static Task<ClientQuickKnifeKickController> CreateAsync(ClientPlayer player, string itemId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D534 token=0x600D534 RVA=0xB65A60");
    }

    [Token(Token = "0x600D535")]
    [Address(RVA = "0xB65C00", Offset = "0xB64600", VA = "0x180B65C00", Slot = "180")]
    protected override PlayerHitInfo ProcessHit(Player.KnifeRaycastHit hit, BallisticCollider ballisticCollider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D535 token=0x600D535 RVA=0xB65C00");
    }

    [Token(Token = "0x600D536")]
    [Address(RVA = "0x7CEC90", Offset = "0x7CD690", VA = "0x1807CEC90")]
    public ClientQuickKnifeKickController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D536 token=0x600D536 RVA=0x7CEC90");
    }
}
