// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x200372D")]
[RequireComponent(typeof(BattleUIComponentAnimation))]
public sealed class AmmoCountPanel : UIElement
{
    [Token(Token = "0x4011AE8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private CustomTextMeshProUGUI _ammoCount;

    [Token(Token = "0x4011AE9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private CustomTextMeshProUGUI _ammoDetails;

    [Token(Token = "0x4011AEA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private BattleUIComponentAnimation _animation;

    [Token(Token = "0x4011AEB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly string[] _lvlZero;

    [Token(Token = "0x601524B")]
    [Address(RVA = "0x147CD40", Offset = "0x147B740", VA = "0x18147CD40")]
    public void ShowFireMode(Weapon.EFireMode fireMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601524B token=0x601524B RVA=0x147CD40");
    }

    [Token(Token = "0x601524C")]
    [Address(RVA = "0x147CE20", Offset = "0x147B820", VA = "0x18147CE20")]
    public void Show(string message, [Optional] string details)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601524C token=0x601524C RVA=0x147CE20");
    }

    [Token(Token = "0x601524D")]
    [Address(RVA = "0x147D0C0", Offset = "0x147BAC0", VA = "0x18147D0C0")]
    public static string GetAmmoCountByLevel(int ammoCount, int maxAmmoCount, int level)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601524D token=0x601524D RVA=0x147D0C0");
    }

    [Token(Token = "0x601524E")]
    [Address(RVA = "0x147D320", Offset = "0x147BD20", VA = "0x18147D320")]
    public static string GetAmmoCountByLevelForFoldingMechanismWeapon(int ammoCount, int maxAmmoCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601524E token=0x601524E RVA=0x147D320");
    }

    [Token(Token = "0x601524F")]
    [Address(RVA = "0x147D420", Offset = "0x147BE20", VA = "0x18147D420")]
    public void Hide()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601524F token=0x601524F RVA=0x147D420");
    }

    [Token(Token = "0x6015250")]
    [Address(RVA = "0x147D5A0", Offset = "0x147BFA0", VA = "0x18147D5A0", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015250 token=0x6015250 RVA=0x147D5A0");
    }

    [Token(Token = "0x6015251")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public AmmoCountPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015251 token=0x6015251 RVA=0xBD6320");
    }

    [Token(Token = "0x6015252")]
    [Address(RVA = "0x147D6D0", Offset = "0x147C0D0", VA = "0x18147D6D0")]
    static AmmoCountPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015252 token=0x6015252 RVA=0x147D6D0");
    }
}
