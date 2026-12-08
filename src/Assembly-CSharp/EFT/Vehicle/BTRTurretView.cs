// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.NextObservedPlayer;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Vehicle;

[Token(Token = "0x2003221")]
public class BTRTurretView : MonoBehaviour
{
    [Token(Token = "0x40103ED")]
    [FieldOffset(Offset = "0x20")]
    public Transform gunsBlockRoot;

    [Token(Token = "0x40103EE")]
    [FieldOffset(Offset = "0x28")]
    public Transform machineGunRoot;

    [Token(Token = "0x40103EF")]
    [FieldOffset(Offset = "0x30")]
    public Transform machineGunLaunchPoint;

    [Token(Token = "0x40103F0")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private string[] _gunModsToDisable;

    [Token(Token = "0x40103F1")]
    [FieldOffset(Offset = "0x40")]
    public Transform GunRoot;

    [Token(Token = "0x40103F2")]
    [FieldOffset(Offset = "0x48")]
    public Transform BotRoot;

    [Token(Token = "0x40103F3")]
    [FieldOffset(Offset = "0x50")]
    private float _targetTurretRotate;

    [Token(Token = "0x40103F4")]
    [FieldOffset(Offset = "0x54")]
    private float _targetGunsBlockRotate;

    [Token(Token = "0x40103F5")]
    [FieldOffset(Offset = "0x58")]
    public float rotateLerpValue;

    [Token(Token = "0x40103F6")]
    [FieldOffset(Offset = "0x60")]
    private (ObservedPlayerView player, bool initialized) _bot;

    [Token(Token = "0x40103F7")]
    [FieldOffset(Offset = "0x70")]
    private (LocalPlayer player, bool initialized) _offlineBot;

    [Token(Token = "0x601304E")]
    [Address(RVA = "0x11E9440", Offset = "0x11E7E40", VA = "0x1811E9440")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601304E token=0x601304E RVA=0x11E9440");
    }

    [Token(Token = "0x601304F")]
    [Address(RVA = "0x11E94A0", Offset = "0x11E7EA0", VA = "0x1811E94A0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601304F token=0x601304F RVA=0x11E94A0");
    }

    [Token(Token = "0x6013050")]
    [Address(RVA = "0x11E94B0", Offset = "0x11E7EB0", VA = "0x1811E94B0")]
    private void LerpRotate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013050 token=0x6013050 RVA=0x11E94B0");
    }

    [Token(Token = "0x6013051")]
    [Address(RVA = "0x11E9A30", Offset = "0x11E8430", VA = "0x1811E9A30")]
    public void AttachBot(int btrBotId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013051 token=0x6013051 RVA=0x11E9A30");
    }

    [Token(Token = "0x6013052")]
    [Address(RVA = "0x11EAAE0", Offset = "0x11E94E0", VA = "0x1811EAAE0")]
    private bool TryGetWeapon(ObservedPlayerView player, out WeaponPrefab weaponPrefab, out Transform weapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013052 token=0x6013052 RVA=0x11EAAE0");
    }

    [Token(Token = "0x6013053")]
    [Address(RVA = "0x11EADD0", Offset = "0x11E97D0", VA = "0x1811EADD0")]
    private bool TryGetWeapon(LocalPlayer player, out WeaponPrefab weaponPrefab, out Transform weapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013053 token=0x6013053 RVA=0x11EADD0");
    }

    [Token(Token = "0x6013054")]
    [Address(RVA = "0x11EB140", Offset = "0x11E9B40", VA = "0x1811EB140")]
    private void ToggleGunMods(ObservedPlayerView player, bool enable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013054 token=0x6013054 RVA=0x11EB140");
    }

    [Token(Token = "0x6013055")]
    [Address(RVA = "0x11EB3F0", Offset = "0x11E9DF0", VA = "0x1811EB3F0")]
    private void HideBotTacticalVest(ObservedPlayerView player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013055 token=0x6013055 RVA=0x11EB3F0");
    }

    [Token(Token = "0x6013056")]
    [Address(RVA = "0x11EB570", Offset = "0x11E9F70", VA = "0x1811EB570")]
    private void HideBotTacticalVest(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013056 token=0x6013056 RVA=0x11EB570");
    }

    [Token(Token = "0x6013057")]
    [Address(RVA = "0x11EB6F0", Offset = "0x11EA0F0", VA = "0x1811EB6F0")]
    private void ToggleGunMods(LocalPlayer player, bool enable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013057 token=0x6013057 RVA=0x11EB6F0");
    }

    [Token(Token = "0x6013058")]
    [Address(RVA = "0x11EB9A0", Offset = "0x11EA3A0", VA = "0x1811EB9A0")]
    private bool TryBotInitialization(int btrBotId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013058 token=0x6013058 RVA=0x11EB9A0");
    }

    [Token(Token = "0x6013059")]
    [Address(RVA = "0x8A9140", Offset = "0x8A7B40", VA = "0x1808A9140")]
    public void SetTurretRotation(float eulerAngle)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013059 token=0x6013059 RVA=0x8A9140");
    }

    [Token(Token = "0x601305A")]
    [Address(RVA = "0xE7E6E0", Offset = "0xE7D0E0", VA = "0x180E7E6E0")]
    public void SetGunsBlockRotation(float eulerAngle)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601305A token=0x601305A RVA=0xE7E6E0");
    }

    [Token(Token = "0x601305B")]
    [Address(RVA = "0x11EBDC0", Offset = "0x11EA7C0", VA = "0x1811EBDC0")]
    public BTRTurretView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601305B token=0x601305B RVA=0x11EBDC0");
    }
}
