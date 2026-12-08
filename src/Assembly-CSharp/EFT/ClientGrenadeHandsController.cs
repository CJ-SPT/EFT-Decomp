// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.NetworkPackets;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x20020F8")]
internal sealed class ClientGrenadeHandsController : Player.GrenadeHandsController
{
    [Token(Token = "0x400BF13")]
    [FieldOffset(Offset = "0x100")]
    public GrenadePacket GrenadePacket;

    [Token(Token = "0x600D50F")]
    [Address(RVA = "0xB648A0", Offset = "0xB632A0", VA = "0x180B648A0")]
    internal static ClientGrenadeHandsController Create(ClientPlayer player, ThrowWeap item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D50F token=0x600D50F RVA=0xB648A0");
    }

    [Token(Token = "0x600D510")]
    [Address(RVA = "0xB648F0", Offset = "0xB632F0", VA = "0x180B648F0")]
    internal static Task<ClientGrenadeHandsController> CreateAsync(ClientPlayer player, string itemId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D510 token=0x600D510 RVA=0xB648F0");
    }

    [Token(Token = "0x600D511")]
    [Address(RVA = "0xB64A40", Offset = "0xB63440", VA = "0x180B64A40", Slot = "200")]
    public override void ExamineWeapon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D511 token=0x600D511 RVA=0xB64A40");
    }

    [Token(Token = "0x600D512")]
    [Address(RVA = "0xB64A80", Offset = "0xB63480", VA = "0x180B64A80", Slot = "180")]
    protected override void Cook()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D512 token=0x600D512 RVA=0xB64A80");
    }

    [Token(Token = "0x600D513")]
    [Address(RVA = "0xB64A90", Offset = "0xB63490", VA = "0x180B64A90", Slot = "201")]
    public override void PullRingForHighThrow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D513 token=0x600D513 RVA=0xB64A90");
    }

    [Token(Token = "0x600D514")]
    [Address(RVA = "0xB64AD0", Offset = "0xB634D0", VA = "0x180B64AD0", Slot = "202")]
    public override void HighThrow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D514 token=0x600D514 RVA=0xB64AD0");
    }

    [Token(Token = "0x600D515")]
    [Address(RVA = "0xB64B10", Offset = "0xB63510", VA = "0x180B64B10", Slot = "207")]
    public override void PullRingForLowThrow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D515 token=0x600D515 RVA=0xB64B10");
    }

    [Token(Token = "0x600D516")]
    [Address(RVA = "0xB64B50", Offset = "0xB63550", VA = "0x180B64B50", Slot = "208")]
    public override void LowThrow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D516 token=0x600D516 RVA=0xB64B50");
    }

    [Token(Token = "0x600D517")]
    [Address(RVA = "0xB64B90", Offset = "0xB63590", VA = "0x180B64B90", Slot = "203")]
    public override void ChangeFireMode(Weapon.EFireMode fireMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D517 token=0x600D517 RVA=0xB64B90");
    }

    [Token(Token = "0x600D518")]
    [Address(RVA = "0xB64CB0", Offset = "0xB636B0", VA = "0x180B64CB0", Slot = "206")]
    public override void PlantTripwire()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D518 token=0x600D518 RVA=0xB64CB0");
    }

    [Token(Token = "0x600D519")]
    [Address(RVA = "0xB64CF0", Offset = "0xB636F0", VA = "0x180B64CF0", Slot = "175")]
    protected override void CompassStateHandler(bool isActive)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D519 token=0x600D519 RVA=0xB64CF0");
    }

    [Token(Token = "0x600D51A")]
    [Address(RVA = "0xB64D10", Offset = "0xB63710", VA = "0x180B64D10", Slot = "179")]
    public override void ActualDrop(Result<IGrenadeController> controller, float animationSpeed, Action callback, bool fastDrop)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D51A token=0x600D51A RVA=0xB64D10");
    }

    [Token(Token = "0x600D51B")]
    [Address(RVA = "0xB64D60", Offset = "0xB63760", VA = "0x180B64D60", Slot = "111")]
    public override void SetInventoryOpened(bool opened)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D51B token=0x600D51B RVA=0xB64D60");
    }

    [Token(Token = "0x600D51C")]
    [Address(RVA = "0xB64DD0", Offset = "0xB637D0", VA = "0x180B64DD0", Slot = "182")]
    protected override void ThrowGrenade(
        float timeSinceSafetyLevelRemoved,
        Vector3 position,
        Quaternion rotation,
        Vector3 force,
        bool lowThrow
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D51C token=0x600D51C RVA=0xB64DD0");
    }

    [Token(Token = "0x600D51D")]
    [Address(RVA = "0xB64EC0", Offset = "0xB638C0", VA = "0x180B64EC0", Slot = "211")]
    public override bool CanThrow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D51D token=0x600D51D RVA=0xB64EC0");
    }

    [Token(Token = "0x600D51E")]
    [Address(RVA = "0xB64F70", Offset = "0xB63970", VA = "0x180B64F70", Slot = "99")]
    public override void ShowGesture(EInteraction gesture)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D51E token=0x600D51E RVA=0xB64F70");
    }

    [Token(Token = "0x600D51F")]
    [Address(RVA = "0x7C4890", Offset = "0x7C3290", VA = "0x1807C4890")]
    public ClientGrenadeHandsController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D51F token=0x600D51F RVA=0x7C4890");
    }
}
