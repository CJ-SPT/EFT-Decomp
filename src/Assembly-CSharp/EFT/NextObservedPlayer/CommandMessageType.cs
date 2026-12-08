// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x20029BF")]
public enum CommandMessageType
{
    [Token(Token = "0x400E6C1")]
    None,

    [Token(Token = "0x400E6C2")]
    Phrase,

    [Token(Token = "0x400E6C3")]
    SkillParameters,

    [Token(Token = "0x400E6C4")]
    Temperature,

    [Token(Token = "0x400E6C5")]
    HealthStatus,

    [Token(Token = "0x400E6C6")]
    MedEffectStatus,

    [Token(Token = "0x400E6C7")]
    MedEffectResource,

    [Token(Token = "0x400E6C8")]
    PhysicalParameters,

    [Token(Token = "0x400E6C9")]
    VoIP,

    [Token(Token = "0x400E6CA")]
    SoundDamageInfo,

    [Token(Token = "0x400E6CB")]
    HeadDeviceInfo,

    [Token(Token = "0x400E6CC")]
    EffectOnPlayer,

    [Token(Token = "0x400E6CD")]
    SetAnimationLayerWeight,

    [Token(Token = "0x400E6CE")]
    SetHands,

    [Token(Token = "0x400E6CF")]
    ShotFirearm,

    [Token(Token = "0x400E6D0")]
    DryShotFirearm,

    [Token(Token = "0x400E6D1")]
    FlareShotFirearm,

    [Token(Token = "0x400E6D2")]
    SwingGrenade,

    [Token(Token = "0x400E6D3")]
    ThrowGrenade,

    [Token(Token = "0x400E6D4")]
    Gesture,

    [Token(Token = "0x400E6D5")]
    ArmorChangedInfo,

    [Token(Token = "0x400E6D6")]
    ArmorDurabilityChanged,

    [Token(Token = "0x400E6D7")]
    EquipChanged,

    [Token(Token = "0x400E6D8")]
    Fold,

    [Token(Token = "0x400E6D9")]
    ExamineWeapon,

    [Token(Token = "0x400E6DA")]
    ChangeFireMode,

    [Token(Token = "0x400E6DB")]
    HeadGearToggle,

    [Token(Token = "0x400E6DC")]
    TacticalModeToggle,

    [Token(Token = "0x400E6DD")]
    ScopeModeToggle,

    [Token(Token = "0x400E6DE")]
    ModChanged,

    [Token(Token = "0x400E6DF")]
    SingleBarrelReloadStart,

    [Token(Token = "0x400E6E0")]
    SetChamberState,

    [Token(Token = "0x400E6E1")]
    Malfunction,

    [Token(Token = "0x400E6E2")]
    RepairMalfunction,

    [Token(Token = "0x400E6E3")]
    ReloadExternalMagazine,

    [Token(Token = "0x400E6E4")]
    SetExternalMagazineState,

    [Token(Token = "0x400E6E5")]
    ReloadInternalMagazine,

    [Token(Token = "0x400E6E6")]
    ReloadCylinderMagazine,

    [Token(Token = "0x400E6E7")]
    AbortReloadCylinderMagazine,

    [Token(Token = "0x400E6E8")]
    SyncCylinderMagazine,

    [Token(Token = "0x400E6E9")]
    RollCylinder,

    [Token(Token = "0x400E6EA")]
    CylinderCamoraIndex,

    [Token(Token = "0x400E6EB")]
    Rechamber,

    [Token(Token = "0x400E6EC")]
    LoadAmmoToChamber,

    [Token(Token = "0x400E6ED")]
    DischargeChamber,

    [Token(Token = "0x400E6EE")]
    LoadAmmoToCamora,

    [Token(Token = "0x400E6EF")]
    DischargeAmmoFromCamora,

    [Token(Token = "0x400E6F0")]
    ToggleUnderbarrel,

    [Token(Token = "0x400E6F1")]
    UnderbarrelShot,

    [Token(Token = "0x400E6F2")]
    UnderbarrelReload,

    [Token(Token = "0x400E6F3")]
    UnderbarrelRangeValue,

    [Token(Token = "0x400E6F4")]
    LoadAmmoToUnderbarrel,

    [Token(Token = "0x400E6F5")]
    DischargeAmmoFromUnderbarrel,

    [Token(Token = "0x400E6F6")]
    BoltActionReloadAfterFire,

    [Token(Token = "0x400E6F7")]
    Interact,

    [Token(Token = "0x400E6F8")]
    DoorUnlockInteraction,

    [Token(Token = "0x400E6F9")]
    DoorBreachInteraction,

    [Token(Token = "0x400E6FA")]
    BtrGoInInteraction,

    [Token(Token = "0x400E6FB")]
    BtrGoOutInteraction,

    [Token(Token = "0x400E6FC")]
    InventoryOpenStatus,

    [Token(Token = "0x400E6FD")]
    Aiming,

    [Token(Token = "0x400E6FE")]
    CompassState,

    [Token(Token = "0x400E6FF")]
    MeleeAttack,

    [Token(Token = "0x400E700")]
    BreakMeleeCombo,

    [Token(Token = "0x400E701")]
    IdleStateSync,

    [Token(Token = "0x400E702")]
    RadioTransmitterStatus,

    [Token(Token = "0x400E703")]
    UseRecorder,

    [Token(Token = "0x400E704")]
    SetStationaryWeapon,

    [Token(Token = "0x400E705")]
    SyncStationaryMagazine,

    [Token(Token = "0x400E706")]
    InsertMagazine,

    [Token(Token = "0x400E707")]
    PullOutMagazine,

    [Token(Token = "0x400E708")]
    MagAndChamberState,

    [Token(Token = "0x400E709")]
    ThrowPatronAsLoot,

    [Token(Token = "0x400E70A")]
    ReloadInternalMagWithOpenBolt,

    [Token(Token = "0x400E70B")]
    SetAbortReloadInternalMagWithOpenBolt,

    [Token(Token = "0x400E70C")]
    SetFinishReloadInternalMagWithOpenBolt,

    [Token(Token = "0x400E70D")]
    ReloadMultiBarrelWeapon,

    [Token(Token = "0x400E70E")]
    Pickup,

    [Token(Token = "0x400E70F")]
    StartSearchContent,

    [Token(Token = "0x400E710")]
    StopSearchContent,

    [Token(Token = "0x400E711")]
    SetLeftStance,

    [Token(Token = "0x400E712")]
    SetVoiceMuffledStatus,

    [Token(Token = "0x400E713")]
    SetUnderRoofStatus,

    [Token(Token = "0x400E714")]
    Vaulting,

    [Token(Token = "0x400E715")]
    AcceptQuest,

    [Token(Token = "0x400E716")]
    Interaction,

    [Token(Token = "0x400E717")]
    InventoryInteraction,

    [Token(Token = "0x400E718")]
    Mounting,

    [Token(Token = "0x400E719")]
    ToggleBipod,

    [Token(Token = "0x400E71A")]
    TripwireSoundInteraction,

    [Token(Token = "0x400E71B")]
    ZombieAlert,

    [Token(Token = "0x400E71C")]
    ZombieLost,

    [Token(Token = "0x400E71D")]
    ZombieMeleeAttack,

    [Token(Token = "0x400E71E")]
    ZombieSetTurnDelta,

    [Token(Token = "0x400E71F")]
    LaunchRocket,

    [Token(Token = "0x400E720")]
    LeftHandInfo,

    [Token(Token = "0x400E721")]
    SpectatorInventoryOperation,

    [Token(Token = "0x400E722")]
    SpectatorWhiteNoiseStatus,

    [Token(Token = "0x400E723")]
    SpectatorScopeZoomStatus,

    [Token(Token = "0x400E724")]
    SpectatorHealthEffectDisplay,

    [Token(Token = "0x400E725")]
    SpectatorBlindness,

    [Token(Token = "0x400E726")]
    SpectatorFaceshieldCracking,

    [Token(Token = "0x400E727")]
    PerkParameters,

    [Token(Token = "0x400E728")]
    DetailTraumaStage,
}
