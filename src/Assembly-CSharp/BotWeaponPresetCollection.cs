// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using EFT.Interactive;
using Il2CppDummyDll;

[Token(Token = "0x2000391")]
public class BotWeaponPresetCollection : BotData
{
    [Token(Token = "0x40012AD")]
    [FieldOffset(Offset = "0x18")]
    private BotGlobalShootData _shootSettings;

    [Token(Token = "0x40012AE")]
    [FieldOffset(Offset = "0x20")]
    private BotCurrentSettings _currentSettings;

    [Token(Token = "0x40012AF")]
    [FieldOffset(Offset = "0x28")]
    private WeaponAIPreset _weaponAIPreset;

    [Token(Token = "0x40012B0")]
    [FieldOffset(Offset = "0x30")]
    private readonly Dictionary<EWeaponAIPresetType, WeaponAIPreset> _presets;

    [Token(Token = "0x17000533")]
    public WeaponAIPreset WeaponAIPreset
    {
        [Token(Token = "0x600179E")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x0600179E nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._weaponAIPreset;
        }
        [Token(Token = "0x600179F")]
        [Address(RVA = "0xDAC2C0", Offset = "0xDAACC0", VA = "0x180DAC2C0")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600179F token=0x600179F RVA=0xDAC2C0"); }
    }

    [Token(Token = "0x60017A0")]
    [Address(RVA = "0xDAC4B0", Offset = "0xDAAEB0", VA = "0x180DAC4B0")]
    public BotWeaponPresetCollection(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017A0 token=0x60017A0 RVA=0xDAC4B0");
    }

    [Token(Token = "0x60017A1")]
    [Address(RVA = "0xDAC5D0", Offset = "0xDAAFD0", VA = "0x180DAC5D0")]
    public void PreActivate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017A1 token=0x60017A1 RVA=0xDAC5D0");
    }

    [Token(Token = "0x60017A2")]
    [Address(RVA = "0xDACB50", Offset = "0xDAB550", VA = "0x180DACB50")]
    public void UpdateFirearmsController(StationaryWeapon stationaryWeapon, bool isNowAutomatic)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017A2 token=0x60017A2 RVA=0xDACB50");
    }

    [Token(Token = "0x60017A3")]
    [Address(RVA = "0xDACCA0", Offset = "0xDAB6A0", VA = "0x180DACCA0")]
    private float GetHoldDownSingle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017A3 token=0x60017A3 RVA=0xDACCA0");
    }

    [Token(Token = "0x60017A4")]
    [Address(RVA = "0xDACCE0", Offset = "0xDAB6E0", VA = "0x180DACCE0")]
    private float GetWaitUpTriggerSelfWeapon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017A4 token=0x60017A4 RVA=0xDACCE0");
    }

    [Token(Token = "0x60017A5")]
    [Address(RVA = "0xDACD00", Offset = "0xDAB700", VA = "0x180DACD00")]
    private float GetWaitUpTriggerStationaryBullet()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017A5 token=0x60017A5 RVA=0xDACD00");
    }

    [Token(Token = "0x60017A6")]
    [Address(RVA = "0xDACD20", Offset = "0xDAB720", VA = "0x180DACD20")]
    private float GetWaitUpTriggerStationaryGrenade()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017A6 token=0x60017A6 RVA=0xDACD20");
    }

    [Token(Token = "0x60017A7")]
    [Address(RVA = "0xDACD40", Offset = "0xDAB740", VA = "0x180DACD40")]
    private float GetHoldDownStationaryBullet()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017A7 token=0x60017A7 RVA=0xDACD40");
    }

    [Token(Token = "0x60017A8")]
    [Address(RVA = "0xDACD80", Offset = "0xDAB780", VA = "0x180DACD80")]
    private float GetHoldDownStationaryGrenade()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017A8 token=0x60017A8 RVA=0xDACD80");
    }

    [Token(Token = "0x60017A9")]
    [Address(RVA = "0xDACDC0", Offset = "0xDAB7C0", VA = "0x180DACDC0")]
    private float GetHoldDownAuto()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017A9 token=0x60017A9 RVA=0xDACDC0");
    }
}
