// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000C60")]
public class BotInfoIconsPanel : MonoBehaviour
{
    [Token(Token = "0x40049F7")]
    [FieldOffset(Offset = "0x20")]
    public BotInfoIcon GrenadeObj;

    [Token(Token = "0x40049F8")]
    [FieldOffset(Offset = "0x28")]
    public BotInfoIcon HaveTargetCover;

    [Token(Token = "0x40049F9")]
    [FieldOffset(Offset = "0x30")]
    public BotInfoIcon CoverObj;

    [Token(Token = "0x40049FA")]
    [FieldOffset(Offset = "0x38")]
    public BotInfoIcon EnemyVisibleObj;

    [Token(Token = "0x40049FB")]
    [FieldOffset(Offset = "0x40")]
    public BotInfoIcon LookThoughtGrass;

    [Token(Token = "0x40049FC")]
    [FieldOffset(Offset = "0x48")]
    public BotInfoIcon AimObstacleTypeIcon;

    [Token(Token = "0x40049FD")]
    [FieldOffset(Offset = "0x50")]
    public BotInfoIcon CanShoot;

    [Token(Token = "0x40049FE")]
    [FieldOffset(Offset = "0x58")]
    public BotInfoIcon InBuildingTarget;

    [Token(Token = "0x40049FF")]
    [FieldOffset(Offset = "0x60")]
    public BotInfoIcon InBuildingMe;

    [Token(Token = "0x4004A00")]
    [FieldOffset(Offset = "0x68")]
    public BotInfoIcon UnderFire;

    [Token(Token = "0x4004A01")]
    [FieldOffset(Offset = "0x70")]
    public BotInfoIcon HealObj;

    [Token(Token = "0x4004A02")]
    [FieldOffset(Offset = "0x78")]
    public BotInfoIcon DamagedObj;

    [Token(Token = "0x4004A03")]
    [FieldOffset(Offset = "0x80")]
    public BotInfoIcon SurgicalObj;

    [Token(Token = "0x4004A04")]
    [FieldOffset(Offset = "0x88")]
    public BotInfoIcon StimulatorObj;

    [Token(Token = "0x4004A05")]
    [FieldOffset(Offset = "0x90")]
    public BotInfoIcon BotMoverCurrentStateIcon;

    [Token(Token = "0x4004A06")]
    [FieldOffset(Offset = "0x98")]
    public BotInfoIcon ParametersChange;

    [Token(Token = "0x4004A07")]
    [FieldOffset(Offset = "0xA0")]
    public TextMeshProUGUI AmmoRemainField;

    [Token(Token = "0x4004A08")]
    [FieldOffset(Offset = "0xA8")]
    public Image IconsBackImageUpper;

    [Token(Token = "0x4004A09")]
    [FieldOffset(Offset = "0xB0")]
    public Image IconsBackImageLower;

    [Token(Token = "0x4004A0A")]
    [FieldOffset(Offset = "0xB8")]
    public BotInfoIcon UnderbarrelLauncherActivityIcon;

    [Token(Token = "0x4004A0B")]
    [FieldOffset(Offset = "0xC0")]
    public BotInfoIcon UnderbarrelLauncherAmmoIcon;

    [Token(Token = "0x4004A0C")]
    [FieldOffset(Offset = "0xC8")]
    private Color _noMedsColor;

    [Token(Token = "0x4004A0D")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Color AimObstacleNoneColor;

    [Token(Token = "0x4004A0E")]
    [FieldOffset(Offset = "0x10")]
    private static readonly Color AimObstacleGrassColor;

    [Token(Token = "0x4004A0F")]
    [FieldOffset(Offset = "0x20")]
    private static readonly Color AimObstacleTreeColor;

    [Token(Token = "0x4004A10")]
    [FieldOffset(Offset = "0x30")]
    private static readonly Color AimObstacleSmokeColor;

    [Token(Token = "0x4004A11")]
    [FieldOffset(Offset = "0xD8")]
    private RectTransform _rectTransf;

    [Token(Token = "0x17000D45")]
    public RectTransform RectTransform
    {
        [Token(Token = "0x60056AE")]
        [Address(RVA = "0x1F07AB0", Offset = "0x1F064B0", VA = "0x181F07AB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060056AE token=0x60056AE RVA=0x1F07AB0"); }
    }

    [Token(Token = "0x60056AF")]
    [Address(RVA = "0x1F07B90", Offset = "0x1F06590", VA = "0x181F07B90")]
    private void EnsureAimObstacleTypeIcon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060056AF token=0x60056AF RVA=0x1F07B90");
    }

    [Token(Token = "0x60056B0")]
    [Address(RVA = "0x1F07EA0", Offset = "0x1F068A0", VA = "0x181F07EA0")]
    public void SetBackgroundColor(Color color)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060056B0 token=0x60056B0 RVA=0x1F07EA0");
    }

    [Token(Token = "0x60056B1")]
    [Address(RVA = "0x1F07F20", Offset = "0x1F06920", VA = "0x181F07F20")]
    public void UpdateIcons(
        DebugBotStruct actorDataStruct,
        EEnemyPartVisibleType panelsPlayerVisibleType,
        ELookObstacleType aimObstacleType = ELookObstacleType.None
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060056B1 token=0x60056B1 RVA=0x1F07F20");
    }

    [Token(Token = "0x60056B2")]
    [Address(RVA = "0x1F088A0", Offset = "0x1F072A0", VA = "0x181F088A0")]
    private void UpdateAimObstacleTypeIcon(ELookObstacleType aimObstacleType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060056B2 token=0x60056B2 RVA=0x1F088A0");
    }

    [Token(Token = "0x60056B3")]
    [Address(RVA = "0x1F08AE0", Offset = "0x1F074E0", VA = "0x181F08AE0")]
    private static Color GetAimObstacleTypeColor(ELookObstacleType aimObstacleType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060056B3 token=0x60056B3 RVA=0x1F08AE0");
    }

    [Token(Token = "0x60056B4")]
    [Address(RVA = "0x1F08C00", Offset = "0x1F07600", VA = "0x181F08C00")]
    public BotInfoIconsPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060056B4 token=0x60056B4 RVA=0x1F08C00");
    }

    [Token(Token = "0x60056B5")]
    [Address(RVA = "0x1F08C60", Offset = "0x1F07660", VA = "0x181F08C60")]
    static BotInfoIconsPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060056B5 token=0x60056B5 RVA=0x1F08C60");
    }
}
