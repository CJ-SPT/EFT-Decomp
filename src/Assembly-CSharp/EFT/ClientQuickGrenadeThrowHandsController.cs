// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Threading.Tasks;
using EFT.InventoryLogic;
using EFT.NetworkPackets;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x20020FB")]
internal sealed class ClientQuickGrenadeThrowHandsController : Player.QuickGrenadeThrowHandsController
{
    [Token(Token = "0x400BF15")]
    [FieldOffset(Offset = "0xE8")]
    public GrenadePacket GrenadePacket;

    [Token(Token = "0x600D52E")]
    [Address(RVA = "0xB65700", Offset = "0xB64100", VA = "0x180B65700")]
    internal static ClientQuickGrenadeThrowHandsController Create(ClientPlayer player, ThrowWeap item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D52E token=0x600D52E RVA=0xB65700");
    }

    [Token(Token = "0x600D52F")]
    [Address(RVA = "0xB65750", Offset = "0xB64150", VA = "0x180B65750")]
    internal static Task<ClientQuickGrenadeThrowHandsController> CreateAsync(ClientPlayer player, string itemId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D52F token=0x600D52F RVA=0xB65750");
    }

    [Token(Token = "0x600D530")]
    [Address(RVA = "0xB658A0", Offset = "0xB642A0", VA = "0x180B658A0", Slot = "182")]
    protected override void ThrowGrenade(
        float timeSinceSafetyLevelRemoved,
        Vector3 position,
        Quaternion rotation,
        Vector3 force,
        bool lowThrow
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D530 token=0x600D530 RVA=0xB658A0");
    }

    [Token(Token = "0x600D531")]
    [Address(RVA = "0xB65990", Offset = "0xB64390", VA = "0x180B65990", Slot = "180")]
    protected override void Cook()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D531 token=0x600D531 RVA=0xB65990");
    }

    [Token(Token = "0x600D532")]
    [Address(RVA = "0x7C85E0", Offset = "0x7C6FE0", VA = "0x1807C85E0")]
    public ClientQuickGrenadeThrowHandsController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D532 token=0x600D532 RVA=0x7C85E0");
    }
}
