// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using EFT.UI.Gestures;
using EFT.UI.Insurance;
using EFT.UI.Screens;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x20036F7")]
public interface IBattleUIScreenController
{
    [Token(Token = "0x17003726")]
    GamePlayerOwner Owner
    {
        [Token(Token = "0x60150DF")]
        get;
    }

    [Token(Token = "0x17003727")]
    GesturesQuickPanel GesturesQuickPanel
    {
        [Token(Token = "0x60150E0")]
        get;
    }

    [Token(Token = "0x17003728")]
    InsuranceCompany Insurance
    {
        [Token(Token = "0x60150E1")]
        get;
    }

    [Token(Token = "0x17003729")]
    bool AzimuthActive
    {
        [Token(Token = "0x60150E2")]
        get;
    }

    [Token(Token = "0x1700372A")]
    bool AllowQuickPanel
    {
        [Token(Token = "0x60150EA")]
        get;
    }

    [Token(Token = "0x1700372B")]
    bool AllowHealthPanel
    {
        [Token(Token = "0x60150EB")]
        get;
    }

    [Token(Token = "0x1700372C")]
    bool AllowStancePanel
    {
        [Token(Token = "0x60150EC")]
        get;
    }

    [Token(Token = "0x1700372D")]
    bool AmmoSelectorAvailable
    {
        [Token(Token = "0x60150ED")]
        get;
    }

    [Token(Token = "0x1700372E")]
    bool Closed
    {
        [Token(Token = "0x60150F4")]
        get;
    }

    [Token(Token = "0x14000427")]
    event Action OnShow;

    [Token(Token = "0x14000428")]
    event Action OnClose;

    [Token(Token = "0x60150E3")]
    void SubscribeOnMalfunctions(Action<Weapon> func);

    [Token(Token = "0x60150E4")]
    void UnsubscribeFromMalfunctions(Action<Weapon> func);

    [Token(Token = "0x60150E5")]
    void ShowAzimuthPanel(Func<int> valueGetter);

    [Token(Token = "0x60150E6")]
    void HideAzimuthPanel();

    [Token(Token = "0x60150E7")]
    void ShowAmmoDetails(int ammoCount, int maxAmmoCount, int mastering, string details, bool foldingMechanimWeapon);

    [Token(Token = "0x60150E8")]
    void ShowFireMode(Weapon.EFireMode fireMode);

    [Token(Token = "0x60150E9")]
    void ShowAmmoCountZeroingPanel(string message);

    [Token(Token = "0x60150F2")]
    void ShowScreen(EScreenState screenState);

    [Token(Token = "0x60150F3")]
    void CloseScreen();

    [Token(Token = "0x60150F5")]
    void ShowRaidTime();
}
