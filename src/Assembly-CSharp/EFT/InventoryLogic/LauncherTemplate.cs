// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002ECA")]
public class LauncherTemplate : GearModTemplate
{
    [Token(Token = "0x400F869")]
    [FieldOffset(Offset = "0x1A0")]
    private WeaponTemplate _linkedWeapon;

    [Token(Token = "0x400F86A")]
    [FieldOffset(Offset = "0x1A8")]
    public bool UseAmmoWithoutShell;

    [Token(Token = "0x400F86B")]
    [FieldOffset(Offset = "0x1B0")]
    public string LinkedWeapon;

    [Token(Token = "0x400F86C")]
    [FieldOffset(Offset = "0x1B8")]
    public Slot[] Chambers;

    [Token(Token = "0x17002D4C")]
    public WeaponTemplate GhostWeapon
    {
        [Token(Token = "0x6011F8C")]
        [Address(RVA = "0x10DDFE0", Offset = "0x10DC9E0", VA = "0x1810DDFE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011F8C token=0x6011F8C RVA=0x10DDFE0"); }
    }

    [Token(Token = "0x6011F8D")]
    [Address(RVA = "0x10DE290", Offset = "0x10DCC90", VA = "0x1810DE290")]
    public LauncherTemplate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011F8D token=0x6011F8D RVA=0x10DE290");
    }
}
