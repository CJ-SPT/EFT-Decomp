// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using EFT.InventoryLogic;
using Il2CppDummyDll;

[Token(Token = "0x200038F")]
public class BotWeaponInfo
{
    [Token(Token = "0x4001295")]
    [FieldOffset(Offset = "0x10")]
    public Weapon weapon;

    [Token(Token = "0x4001296")]
    [FieldOffset(Offset = "0x18")]
    public BotReload Reload;

    [Token(Token = "0x4001297")]
    [FieldOffset(Offset = "0x20")]
    private Func<Weapon.EFireMode, bool> _changeAction;

    [Token(Token = "0x17000515")]
    public bool IsNowAutomatic
    {
        [Token(Token = "0x600175B")]
        [Address(RVA = "0xDA7990", Offset = "0xDA6390", VA = "0x180DA7990")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600175B token=0x600175B RVA=0xDA7990"); }
    }

    [Token(Token = "0x17000516")]
    public int BulletCount
    {
        [Token(Token = "0x600175C")]
        [Address(RVA = "0xDA79C0", Offset = "0xDA63C0", VA = "0x180DA79C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600175C token=0x600175C RVA=0xDA79C0"); }
    }

    [Token(Token = "0x600175D")]
    [Address(RVA = "0xDA79E0", Offset = "0xDA63E0", VA = "0x180DA79E0")]
    public BotWeaponInfo(BotOwner owner, Weapon weapon, EquipmentSlot slot, Func<Weapon.EFireMode, bool> changeAction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600175D token=0x600175D RVA=0xDA79E0");
    }

    [Token(Token = "0x600175E")]
    [Address(RVA = "0xDA7B70", Offset = "0xDA6570", VA = "0x180DA7B70")]
    public void ChangeFireMode(Weapon.EFireMode mode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600175E token=0x600175E RVA=0xDA7B70");
    }

    [Token(Token = "0x600175F")]
    [Address(RVA = "0xDA7BA0", Offset = "0xDA65A0", VA = "0x180DA7BA0")]
    public bool CheckHaveAmmoForReload()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600175F token=0x600175F RVA=0xDA7BA0");
    }
}
