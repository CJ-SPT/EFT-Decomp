// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT.InputSystem;

[Token(Token = "0x2002318")]
public enum ECommand
{
    [Token(Token = "0x400C986")]
    None,

    [Token(Token = "0x400C987")]
    ToggleShooting,

    [Token(Token = "0x400C988")]
    EndShooting,

    [Token(Token = "0x400C989")]
    ToggleAlternativeShooting,

    [Token(Token = "0x400C98A")]
    ToggleSpeed,

    [Token(Token = "0x400C98B")]
    ChangeScope,

    [Token(Token = "0x400C98C")]
    ChangeScopeMagnification,

    [Token(Token = "0x400C98D")]
    CheckFireMode,

    [Token(Token = "0x400C98E")]
    DecreaseWalkSpeed,

    [Token(Token = "0x400C98F")]
    BeginInteracting,

    [Token(Token = "0x400C990")]
    EndInteracting,

    [Token(Token = "0x400C991")]
    BeginSpecialInteracting,

    [Token(Token = "0x400C992")]
    EndSpecialInteracting,

    [Token(Token = "0x400C993")]
    ThrowGrenade,

    [Token(Token = "0x400C994")]
    PressThrowGrenade,

    [Token(Token = "0x400C995")]
    NextGrenadeStage,

    [Token(Token = "0x400C996")]
    ReloadWeapon,

    [Token(Token = "0x400C997")]
    NextMagazine,

    [Token(Token = "0x400C998")]
    PreviousMagazine,

    [Token(Token = "0x400C999")]
    QuickReloadWeapon,

    [Token(Token = "0x400C99A")]
    ChangeWeaponMode,

    [Token(Token = "0x400C99B")]
    ForceAutoWeaponMode,

    [Token(Token = "0x400C99C")]
    ToggleDuck,

    [Token(Token = "0x400C99D")]
    PressSprinting,

    [Token(Token = "0x400C99E")]
    ToggleSprinting,

    [Token(Token = "0x400C99F")]
    EndSprinting,

    [Token(Token = "0x400C9A0")]
    ToggleBreathing,

    [Token(Token = "0x400C9A1")]
    EndBreathing,

    [Token(Token = "0x400C9A2")]
    ToggleProne,

    [Token(Token = "0x400C9A3")]
    ResetLookDirection,

    [Token(Token = "0x400C9A4")]
    NextWalkPose,

    [Token(Token = "0x400C9A5")]
    PreviousWalkPose,

    [Token(Token = "0x400C9A6")]
    ToggleStepLeft,

    [Token(Token = "0x400C9A7")]
    ToggleStepRight,

    [Token(Token = "0x400C9A8")]
    ReturnFromLeftStep,

    [Token(Token = "0x400C9A9")]
    ReturnFromRightStep,

    [Token(Token = "0x400C9AA")]
    ExamineWeapon,

    [Token(Token = "0x400C9AB")]
    ToggleInventory,

    [Token(Token = "0x400C9AC")]
    SelectKnife,

    [Token(Token = "0x400C9AD")]
    ToggleTacticalDevice,

    [Token(Token = "0x400C9AE")]
    Jump,

    [Token(Token = "0x400C9AF")]
    SelectFirstPrimaryWeapon,

    [Token(Token = "0x400C9B0")]
    SelectSecondPrimaryWeapon,

    [Token(Token = "0x400C9B1")]
    SelectSecondaryWeapon,

    [Token(Token = "0x400C9B2")]
    QuickSelectSecondaryWeapon,

    [Token(Token = "0x400C9B3")]
    LeftStanceToggle,

    [Token(Token = "0x400C9B4")]
    SetLeftStance,

    [Token(Token = "0x400C9B5")]
    SelectFastSlot4,

    [Token(Token = "0x400C9B6")]
    SelectFastSlot5,

    [Token(Token = "0x400C9B7")]
    SelectFastSlot6,

    [Token(Token = "0x400C9B8")]
    SelectFastSlot7,

    [Token(Token = "0x400C9B9")]
    SelectFastSlot8,

    [Token(Token = "0x400C9BA")]
    SelectFastSlot9,

    [Token(Token = "0x400C9BB")]
    SelectFastSlot0,

    [Token(Token = "0x400C9BC")]
    FoldStock,

    [Token(Token = "0x400C9BD")]
    ChangePointOfView,

    [Token(Token = "0x400C9BE")]
    Escape,

    [Token(Token = "0x400C9BF")]
    Enter,

    [Token(Token = "0x400C9C0")]
    CheckAmmo,

    [Token(Token = "0x400C9C1")]
    EndAlternativeShooting,

    [Token(Token = "0x400C9C2")]
    NextTacticalDevice,

    [Token(Token = "0x400C9C3")]
    QuickKnifeKick,

    [Token(Token = "0x400C9C4")]
    MumbleEnd,

    [Token(Token = "0x400C9C5")]
    DisplayTimer,

    [Token(Token = "0x400C9C6")]
    DisplayTimerAndExits,

    [Token(Token = "0x400C9C7")]
    ToggleGoggles,

    [Token(Token = "0x400C9C8")]
    ToggleLeanRight,

    [Token(Token = "0x400C9C9")]
    ToggleLeanLeft,

    [Token(Token = "0x400C9CA")]
    ToggleAnimBlindFireAbove,

    [Token(Token = "0x400C9CB")]
    ToggleAnimBlindFireRight,

    [Token(Token = "0x400C9CC")]
    EndAnimBlindFireAbove,

    [Token(Token = "0x400C9CD")]
    EndAnimBlindFireRight,

    [Token(Token = "0x400C9CE")]
    BlindShootEnd,

    [Token(Token = "0x400C9CF")]
    LeanLeftSlow,

    [Token(Token = "0x400C9D0")]
    CheckChamber,

    [Token(Token = "0x400C9D1")]
    MumbleToggle,

    [Token(Token = "0x400C9D2")]
    ToggleMumbleDropdown,

    [Token(Token = "0x400C9D3")]
    MumbleDropdownHide,

    [Token(Token = "0x400C9D4")]
    QuickMumbleStart,

    [Token(Token = "0x400C9D5")]
    ScrollNext,

    [Token(Token = "0x400C9D6")]
    ScrollPrevious,

    [Token(Token = "0x400C9D7")]
    ToggleWalk,

    [Token(Token = "0x400C9D8")]
    EndWalk,

    [Token(Token = "0x400C9D9")]
    EndLeanLeft,

    [Token(Token = "0x400C9DA")]
    EndLeanRight,

    [Token(Token = "0x400C9DB")]
    RestorePose,

    [Token(Token = "0x400C9DC")]
    OpticCalibrationSwitchUp,

    [Token(Token = "0x400C9DD")]
    OpticCalibrationSwitchDown,

    [Token(Token = "0x400C9DE")]
    MakeScreenshot,

    [Token(Token = "0x400C9DF")]
    ShowConsole,

    [Token(Token = "0x400C9E0")]
    ThrowItem,

    [Token(Token = "0x400C9E1")]
    ToggleInfo,

    [Token(Token = "0x400C9E2")]
    DropBackpack,

    [Token(Token = "0x400C9E3")]
    ChamberUnload,

    [Token(Token = "0x400C9E4")]
    UnloadMagazine,

    [Token(Token = "0x400C9E5")]
    TryHighThrow,

    [Token(Token = "0x400C9E6")]
    FinishHighThrow,

    [Token(Token = "0x400C9E7")]
    TryLowThrow,

    [Token(Token = "0x400C9E8")]
    FinishLowThrow,

    [Token(Token = "0x400C9E9")]
    F1,

    [Token(Token = "0x400C9EA")]
    F2,

    [Token(Token = "0x400C9EB")]
    F3,

    [Token(Token = "0x400C9EC")]
    F4,

    [Token(Token = "0x400C9ED")]
    F5,

    [Token(Token = "0x400C9EE")]
    F6,

    [Token(Token = "0x400C9EF")]
    F7,

    [Token(Token = "0x400C9F0")]
    F8,

    [Token(Token = "0x400C9F1")]
    F9,

    [Token(Token = "0x400C9F2")]
    F10,

    [Token(Token = "0x400C9F3")]
    F11,

    [Token(Token = "0x400C9F4")]
    F12,

    [Token(Token = "0x400C9F5")]
    DoubleF1,

    [Token(Token = "0x400C9F6")]
    DoubleF2,

    [Token(Token = "0x400C9F7")]
    DoubleF3,

    [Token(Token = "0x400C9F8")]
    DoubleF4,

    [Token(Token = "0x400C9F9")]
    DoubleF5,

    [Token(Token = "0x400C9FA")]
    DoubleF6,

    [Token(Token = "0x400C9FB")]
    DoubleF7,

    [Token(Token = "0x400C9FC")]
    DoubleF8,

    [Token(Token = "0x400C9FD")]
    DoubleF9,

    [Token(Token = "0x400C9FE")]
    DoubleF10,

    [Token(Token = "0x400C9FF")]
    DoubleF11,

    [Token(Token = "0x400CA00")]
    DoubleF12,

    [Token(Token = "0x400CA01")]
    ToggleTalk,

    [Token(Token = "0x400CA02")]
    StopTalk,

    [Token(Token = "0x400CA03")]
    ToggleVoip,

    [Token(Token = "0x400CA04")]
    Vaulting,

    [Token(Token = "0x400CA05")]
    VaultingEnd,

    [Token(Token = "0x400CA06")]
    PressSlot4,

    [Token(Token = "0x400CA07")]
    PressSlot5,

    [Token(Token = "0x400CA08")]
    PressSlot6,

    [Token(Token = "0x400CA09")]
    PressSlot7,

    [Token(Token = "0x400CA0A")]
    PressSlot8,

    [Token(Token = "0x400CA0B")]
    PressSlot9,

    [Token(Token = "0x400CA0C")]
    PressSlot0,

    [Token(Token = "0x400CA0D")]
    ToggleHeadLight,

    [Token(Token = "0x400CA0E")]
    SwitchHeadLight,

    [Token(Token = "0x400CA0F")]
    ToggleBlindAbove,

    [Token(Token = "0x400CA10")]
    ToggleBlindRight,

    [Token(Token = "0x400CA11")]
    ScopeZoomIn,

    [Token(Token = "0x400CA12")]
    ScopeZoomOut,

    [Token(Token = "0x400CA13")]
    WeaponMounting,

    [Token(Token = "0x400CA14")]
    ToggleBipods,

    [Token(Token = "0x400CA15")]
    ReleaseTactical,

    [Token(Token = "0x400CA16")]
    ToggleTacticalInteraction,

    [Token(Token = "0x400CA17")]
    TogglePinMode,

    [Token(Token = "0x400CA18")]
    ToggleLockMode,

    [Token(Token = "0x400CA19")]
    ExitPinLockMode,

    [Token(Token = "0x400CA1A")]
    Recorder,

    [Token(Token = "0x400CA1B")]
    PressAlternativeShooting,

    [Token(Token = "0x400CA1C")]
    PageNext,

    [Token(Token = "0x400CA1D")]
    PagePrevious,

    [Token(Token = "0x400CA1E")]
    ScrollToStart,

    [Token(Token = "0x400CA1F")]
    ScrollToEnd,

    [Token(Token = "0x400CA20")]
    ScrollPageUp,

    [Token(Token = "0x400CA21")]
    ScrollPageDown,
}
