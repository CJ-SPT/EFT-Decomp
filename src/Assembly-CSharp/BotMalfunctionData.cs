// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using EFT.InventoryLogic;
using Il2CppDummyDll;

[Token(Token = "0x200036E")]
public class BotMalfunctionData : BotData
{
    [Token(Token = "0x200036F")]
    private enum EInnerMalfunctionState
    {
        [Token(Token = "0x40011FD")]
        None,

        [Token(Token = "0x40011FE")]
        UnknownMalfunction,

        [Token(Token = "0x40011FF")]
        KnownMalfunction,

        [Token(Token = "0x4001200")]
        MalfunctionFixInProgress,

        [Token(Token = "0x4001201")]
        MalfunctionFixed,
    }

    [Token(Token = "0x40011F5")]
    private const float END_OPERATION_DURATION = 8.5f;

    [Token(Token = "0x40011F6")]
    [FieldOffset(Offset = "0x18")]
    private EInnerMalfunctionState _malfState;

    [Token(Token = "0x40011F7")]
    [FieldOffset(Offset = "0x1C")]
    private float _nextOperationTime;

    [Token(Token = "0x40011F8")]
    [FieldOffset(Offset = "0x20")]
    private bool _malfFixed;

    [Token(Token = "0x40011F9")]
    [FieldOffset(Offset = "0x21")]
    private bool _ignoreMalfunction;

    [Token(Token = "0x40011FA")]
    [FieldOffset(Offset = "0x22")]
    private bool _preFixed;

    [Token(Token = "0x40011FB")]
    [FieldOffset(Offset = "0x23")]
    private bool _weaponExamined;

    [Token(Token = "0x600168A")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public BotMalfunctionData(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600168A token=0x600168A RVA=0x700780");
    }

    [Token(Token = "0x600168B")]
    [Address(RVA = "0xC1F9B0", Offset = "0xC1E3B0", VA = "0x180C1F9B0")]
    public bool ValidateMalfunction(Weapon.EMalfunctionState malfState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600168B token=0x600168B RVA=0xC1F9B0");
    }

    [Token(Token = "0x600168C")]
    [Address(RVA = "0xC1FDC0", Offset = "0xC1E7C0", VA = "0x180C1FDC0")]
    private bool AllowMalfunction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600168C token=0x600168C RVA=0xC1FDC0");
    }

    [Token(Token = "0x600168D")]
    [Address(RVA = "0xC1FEB0", Offset = "0xC1E8B0", VA = "0x180C1FEB0")]
    public bool HaveMalfunction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600168D token=0x600168D RVA=0xC1FEB0");
    }

    [Token(Token = "0x600168E")]
    [Address(RVA = "0xC1FF00", Offset = "0xC1E900", VA = "0x180C1FF00")]
    public Weapon.EMalfunctionState MalfunctionType()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600168E token=0x600168E RVA=0xC1FF00");
    }

    [Token(Token = "0x600168F")]
    [Address(RVA = "0xC20070", Offset = "0xC1EA70", VA = "0x180C20070")]
    private bool IsWeaponInIdleState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600168F token=0x600168F RVA=0xC20070");
    }

    [Token(Token = "0x6001690")]
    [Address(RVA = "0xC20220", Offset = "0xC1EC20", VA = "0x180C20220")]
    public string GetCustomBotInfoData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001690 token=0x6001690 RVA=0xC20220");
    }

    [Token(Token = "0x6001691")]
    [Address(RVA = "0xC20540", Offset = "0xC1EF40", VA = "0x180C20540")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001691 token=0x6001691 RVA=0xC20540");
    }

    [Token(Token = "0x6001692")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001692 token=0x6001692 RVA=0x6C2000");
    }
}
