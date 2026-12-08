// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using BitPacking;
using EFT.Ballistics;
using EFT.NetworkPackets;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001B53")]
public struct FirearmPacket
{
    [Token(Token = "0x4009F13")]
    private const int MIN_SCOPE_INDEX = -1;

    [Token(Token = "0x4009F14")]
    private const int MAX_SCOPE_INDEX = 15;

    [Token(Token = "0x4009F15")]
    [FieldOffset(Offset = "0x0")]
    public FireModePacket ChangeFireMode;

    [Token(Token = "0x4009F16")]
    [FieldOffset(Offset = "0x2")]
    public bool ChangeCalibrationPoint;

    [Token(Token = "0x4009F17")]
    [FieldOffset(Offset = "0x3")]
    public bool ToggleAim;

    [Token(Token = "0x4009F18")]
    [FieldOffset(Offset = "0x4")]
    public int AimingIndex;

    [Token(Token = "0x4009F19")]
    [FieldOffset(Offset = "0x8")]
    public bool ExamineWeapon;

    [Token(Token = "0x4009F1A")]
    [FieldOffset(Offset = "0x9")]
    public bool CheckAmmo;

    [Token(Token = "0x4009F1B")]
    [FieldOffset(Offset = "0xA")]
    public bool CheckChamber;

    [Token(Token = "0x4009F1C")]
    [FieldOffset(Offset = "0xB")]
    public bool CheckFireMode;

    [Token(Token = "0x4009F1D")]
    [FieldOffset(Offset = "0xC")]
    public bool ToggleLauncher;

    [Token(Token = "0x4009F1E")]
    [FieldOffset(Offset = "0xD")]
    public bool ReloadBoltAction;

    [Token(Token = "0x4009F1F")]
    [FieldOffset(Offset = "0xE")]
    public bool ToggleBipod;

    [Token(Token = "0x4009F20")]
    [FieldOffset(Offset = "0x10")]
    public ToggleTacticalComboPacket ToggleTacticalCombo;

    [Token(Token = "0x4009F21")]
    [FieldOffset(Offset = "0x20")]
    public SightsModePacket ChangeSightsMode;

    [Token(Token = "0x4009F22")]
    [FieldOffset(Offset = "0x30")]
    public SpectatorScopeZoomStatusPacket SpectatorScopeZoomStatus;

    [Token(Token = "0x4009F23")]
    [FieldOffset(Offset = "0x40")]
    public LauncherRangeStatePacket LauncherRangeStatePacket;

    [Token(Token = "0x4009F24")]
    [FieldOffset(Offset = "0x50")]
    public FiredShotInfo? FiredShotInfos;

    [Token(Token = "0x4009F25")]
    [FieldOffset(Offset = "0xA0")]
    public FlareShotInfo FlareShotInfo;

    [Token(Token = "0x4009F26")]
    [FieldOffset(Offset = "0xBC")]
    public RocketShotInfo RocketShotInfo;

    [Token(Token = "0x4009F27")]
    [FieldOffset(Offset = "0xD8")]
    public LauncherReloadInfo LauncherReloadInfo;

    [Token(Token = "0x4009F28")]
    [FieldOffset(Offset = "0xE8")]
    public EnableInventoryPacket EnableInventoryPacket;

    [Token(Token = "0x4009F29")]
    [FieldOffset(Offset = "0xF0")]
    public HideWeaponPacket HideWeaponPacket;

    [Token(Token = "0x4009F2A")]
    [FieldOffset(Offset = "0x100")]
    public ReloadMagPacket ReloadMagPacket;

    [Token(Token = "0x4009F2B")]
    [FieldOffset(Offset = "0x118")]
    public QuickReloadMag QuickReloadMagPacket;

    [Token(Token = "0x4009F2C")]
    [FieldOffset(Offset = "0x138")]
    public ReloadWithAmmo ReloadWithAmmoPacket;

    [Token(Token = "0x4009F2D")]
    [FieldOffset(Offset = "0x158")]
    public ReloadBarrels ReloadBarrelsPacket;

    [Token(Token = "0x4009F2E")]
    [FieldOffset(Offset = "0x170")]
    public OneAndList<ShotInfo> ShotsForApprovement;

    [Token(Token = "0x4009F2F")]
    [FieldOffset(Offset = "0x1F8")]
    public CompassPacket CompassPacket;

    [Token(Token = "0x4009F30")]
    [FieldOffset(Offset = "0x200")]
    public RadioTransmitterPacket RadioTransmitterPacket;

    [Token(Token = "0x4009F31")]
    [FieldOffset(Offset = "0x218")]
    public LighthouseTraderZoneData LighthouseTraderZoneDataPacket;

    [Token(Token = "0x4009F32")]
    [FieldOffset(Offset = "0x228")]
    public CylinderMagStatus CylinderMagStatusPacket;

    [Token(Token = "0x4009F33")]
    [FieldOffset(Offset = "0x234")]
    public RollCylinderPacket RollCylinderPacket;

    [Token(Token = "0x4009F34")]
    [FieldOffset(Offset = "0x236")]
    public bool IsInImportantState;

    [Token(Token = "0x4009F35")]
    [FieldOffset(Offset = "0x237")]
    public EInteraction Gesture;

    [Token(Token = "0x4009F36")]
    [FieldOffset(Offset = "0x238")]
    public float TimeStamp;

    [Token(Token = "0x4009F37")]
    [FieldOffset(Offset = "0x23C")]
    public SetLeftStancePacket SetLeftStancePacket;

    [Token(Token = "0x17001AC5")]
    internal bool HasCommandsForHands
    {
        [Token(Token = "0x600B293")]
        [Address(RVA = "0x833A90", Offset = "0x832490", VA = "0x180833A90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B293 token=0x600B293 RVA=0x833A90"); }
    }

    [Token(Token = "0x17001AC6")]
    internal bool HasReloadData
    {
        [Token(Token = "0x600B294")]
        [Address(RVA = "0x833C10", Offset = "0x832610", VA = "0x180833C10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B294 token=0x600B294 RVA=0x833C10"); }
    }

    [Token(Token = "0x600B295")]
    [Address(RVA = "0x833C40", Offset = "0x832640", VA = "0x180833C40")]
    public static void DeserializeDiffUsing(IBitReaderStream reader, ref FirearmPacket firearmPacket, FirearmPacket prevFrame)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B295 token=0x600B295 RVA=0x833C40");
    }

    [Token(Token = "0x600B296")]
    [Address(RVA = "0x834300", Offset = "0x832D00", VA = "0x180834300")]
    public static void SerializeDiffUsing(IBitWriterStream writer, FirearmPacket current, FirearmPacket prevFrame)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B296 token=0x600B296 RVA=0x834300");
    }

    [Token(Token = "0x600B297")]
    [Address(RVA = "0x835230", Offset = "0x833C30", VA = "0x180835230")]
    public void Add(FiredShotInfo firedShotInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B297 token=0x600B297 RVA=0x835230");
    }

    [Token(Token = "0x600B298")]
    [Address(RVA = "0x8352C0", Offset = "0x833CC0", VA = "0x1808352C0")]
    public bool HasShotsRealShots()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B298 token=0x600B298 RVA=0x8352C0");
    }

    [Token(Token = "0x600B299")]
    [Address(RVA = "0x835420", Offset = "0x833E20", VA = "0x180835420", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B299 token=0x600B299 RVA=0x835420");
    }
}
