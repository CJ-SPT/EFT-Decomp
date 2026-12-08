// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000313")]
public class BotAssaultDangerArea : BotData
{
    [Token(Token = "0x4000FDC")]
    private const float DIST_TO_COME_CLOSE = 20f;

    [Token(Token = "0x4000FDD")]
    [FieldOffset(Offset = "0x18")]
    private CustomNavigationPoint _pointToBeClose;

    [Token(Token = "0x4000FDE")]
    [FieldOffset(Offset = "0x20")]
    private float _lastEndHoldPos;

    [Token(Token = "0x4000FDF")]
    [FieldOffset(Offset = "0x24")]
    private float _lastCHeckHoldPoint;

    [Token(Token = "0x4000FE0")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private MiniAssaultBotsGroup AssaultGroup__BackingField;

    [Token(Token = "0x1700048B")]
    public MiniAssaultBotsGroup AssaultGroup
    {
        [Token(Token = "0x60013A4")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060013A4 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AssaultGroup__BackingField;
        }
        [Token(Token = "0x60013A5")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013A5 token=0x60013A5 RVA=0x7246B0"); }
    }

    [Token(Token = "0x1700048C")]
    public bool HaveTarget
    {
        [Token(Token = "0x60013A6")]
        [Address(RVA = "0x8BC6D0", Offset = "0x8BB0D0", VA = "0x1808BC6D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013A6 token=0x60013A6 RVA=0x8BC6D0"); }
    }

    [Token(Token = "0x1700048D")]
    public EBotAssaultAreaStatus ShallAssault
    {
        [Token(Token = "0x60013A7")]
        [Address(RVA = "0x8BC6E0", Offset = "0x8BB0E0", VA = "0x1808BC6E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013A7 token=0x60013A7 RVA=0x8BC6E0"); }
    }

    [Token(Token = "0x60013A8")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public BotAssaultDangerArea(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013A8 token=0x60013A8 RVA=0x700780");
    }

    [Token(Token = "0x60013A9")]
    [Address(RVA = "0x8BC700", Offset = "0x8BB100", VA = "0x1808BC700")]
    public void AreaCompleted()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013A9 token=0x60013A9 RVA=0x8BC700");
    }

    [Token(Token = "0x60013AA")]
    [Address(RVA = "0x8BC760", Offset = "0x8BB160", VA = "0x1808BC760")]
    public void FindCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013AA token=0x60013AA RVA=0x8BC760");
    }

    [Token(Token = "0x60013AB")]
    [Address(RVA = "0x8BC700", Offset = "0x8BB100", VA = "0x1808BC700")]
    public void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013AB token=0x60013AB RVA=0x8BC700");
    }

    [Token(Token = "0x60013AC")]
    [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
    public void SetActivaArea(MiniAssaultBotsGroup botZoneDangerArea)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013AC token=0x60013AC RVA=0x7246B0");
    }

    [Token(Token = "0x60013AD")]
    [Address(RVA = "0x8BC9D0", Offset = "0x8BB3D0", VA = "0x1808BC9D0")]
    public bool ShallEndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013AD token=0x60013AD RVA=0x8BC9D0");
    }

    [Token(Token = "0x60013AE")]
    [Address(RVA = "0x8BCA90", Offset = "0x8BB490", VA = "0x1808BCA90")]
    public CustomNavigationPoint GetCloseCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013AE token=0x60013AE RVA=0x8BCA90");
    }
}
