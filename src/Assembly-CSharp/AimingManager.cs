// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using EFT.InventoryLogic;
using Il2CppDummyDll;

[Token(Token = "0x20002C0")]
public class AimingManager : BotData
{
    [Token(Token = "0x4000E28")]
    [FieldOffset(Offset = "0x18")]
    private EAimingType _current;

    [Token(Token = "0x4000E29")]
    [FieldOffset(Offset = "0x20")]
    private readonly Dictionary<EAimingType, IBotAiming> _aimingTypes;

    [Token(Token = "0x1700041F")]
    public IBotAiming CurrentAiming
    {
        [Token(Token = "0x600105A")]
        [Address(RVA = "0x243F200", Offset = "0x243DC00", VA = "0x18243F200")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600105A token=0x600105A RVA=0x243F200"); }
    }

    [Token(Token = "0x600105B")]
    [Address(RVA = "0x243F250", Offset = "0x243DC50", VA = "0x18243F250")]
    public AimingManager(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600105B token=0x600105B RVA=0x243F250");
    }

    [Token(Token = "0x600105C")]
    [Address(RVA = "0x243F470", Offset = "0x243DE70", VA = "0x18243F470")]
    public void SetAimingType(EAimingType newAimingType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600105C token=0x600105C RVA=0x243F470");
    }

    [Token(Token = "0x600105D")]
    [Address(RVA = "0x243F510", Offset = "0x243DF10", VA = "0x18243F510")]
    public void SetWeapon(Weapon weapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600105D token=0x600105D RVA=0x243F510");
    }

    [Token(Token = "0x600105E")]
    [Address(RVA = "0x243F5B0", Offset = "0x243DFB0", VA = "0x18243F5B0")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600105E token=0x600105E RVA=0x243F5B0");
    }

    [Token(Token = "0x600105F")]
    [Address(RVA = "0x243F640", Offset = "0x243E040", VA = "0x18243F640")]
    public void NodeUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600105F token=0x600105F RVA=0x243F640");
    }
}
