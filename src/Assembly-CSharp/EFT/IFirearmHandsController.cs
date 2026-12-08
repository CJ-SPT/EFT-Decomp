// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using Comfort.Common;
using Diz.Binding;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT;

[Token(Token = "0x2001B0A")]
public interface IFirearmHandsController : IWeaponController, IHandsController, ICompassController
{
    [Token(Token = "0x17001AAE")]
    bool IsOverlap
    {
        [Token(Token = "0x600B188")]
        get;
    }

    [Token(Token = "0x17001AAF")]
    new Weapon Item
    {
        [Token(Token = "0x600B189")]
        get;
    }

    [Token(Token = "0x17001AB0")]
    BindableState<bool> CompassState
    {
        [Token(Token = "0x600B18A")]
        get;
    }

    [Token(Token = "0x600B18B")]
    void SetTriggerPressed(bool pressed);

    [Token(Token = "0x600B18C")]
    bool ChangeFireMode(Weapon.EFireMode fireMode);

    [Token(Token = "0x600B18D")]
    bool CheckFireMode();

    [Token(Token = "0x600B18E")]
    void ChangeAimingMode();

    [Token(Token = "0x600B18F")]
    void ToggleAim();

    [Token(Token = "0x600B190")]
    void ClickAim();

    [Token(Token = "0x600B191")]
    void PressingAim();

    [Token(Token = "0x600B192")]
    void UnpressingAim();

    [Token(Token = "0x600B193")]
    void SetAim(bool value);

    [Token(Token = "0x600B194")]
    void ReloadMag(Magazine foundItem, [CanBeNull] ItemAddress itemAddress, [CanBeNull] Callback callback);

    [Token(Token = "0x600B195")]
    bool ExamineWeapon();

    [Token(Token = "0x600B196")]
    void RollCylinder(bool rollToZeroCamora);

    [Token(Token = "0x600B197")]
    void QuickReloadMag(Magazine foundItem, [CanBeNull] Callback callback);

    [Token(Token = "0x600B198")]
    void ReloadWithAmmo(AmmoPack foundItem, [CanBeNull] Callback callback);

    [Token(Token = "0x600B199")]
    void ReloadCylinderMagazine(AmmoPack ammoPack, [CanBeNull] Callback callback, bool quickReload);

    [Token(Token = "0x600B19A")]
    void ReloadBarrels(AmmoPack ammoPack, ItemAddress placeToPutContainedAmmoMagazine, [CanBeNull] Callback callback);

    [Token(Token = "0x600B19B")]
    void ReloadGrenadeLauncher(AmmoPack foundItem, [CanBeNull] Callback callback);

    [Token(Token = "0x600B19C")]
    bool CheckAmmo();

    [Token(Token = "0x600B19D")]
    bool CheckChamber();

    [Token(Token = "0x600B19E")]
    bool SetLightsState(LightsState[] lightsStates, bool force = false, bool animated = true);

    [Token(Token = "0x600B19F")]
    bool ToggleLauncher([Optional] Action callback);

    [Token(Token = "0x600B1A0")]
    bool CanStartReload(bool checkWeaponMalfunctions = true);

    [Token(Token = "0x600B1A1")]
    bool ShouldForceQuickReload();

    [Token(Token = "0x600B1A2")]
    bool CanPressTrigger();

    [Token(Token = "0x600B1A3")]
    bool IsInLauncherMode();

    [Token(Token = "0x600B1A4")]
    void SetScopeMode(ScopeState[] scopeStates);

    [Token(Token = "0x600B1A5")]
    void ReloadMagNotFound();

    [Token(Token = "0x600B1A6")]
    void OpticCalibrationSwitchUp(ScopeState[] scopeStates);

    [Token(Token = "0x600B1A7")]
    void OpticCalibrationSwitchDown(ScopeState[] scopeStates);

    [Token(Token = "0x600B1A8")]
    void UnderbarrelSightingRangeUp();

    [Token(Token = "0x600B1A9")]
    void UnderbarrelSightingRangeDown();

    [Token(Token = "0x600B1AA")]
    bool HasScopeAimBone(SightComponent sightComp);

    [Token(Token = "0x600B1AB")]
    void ChangeLeftStance();

    [Token(Token = "0x600B1AC")]
    bool ToggleBipod();
}
