// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using EFT.InventoryLogic;
using Il2CppDummyDll;

[Token(Token = "0x2000344")]
public class BotLight : BotData
{
    [Token(Token = "0x4001106")]
    private const float DELAY = 3f;

    [Token(Token = "0x4001107")]
    [FieldOffset(Offset = "0x18")]
    private bool _haveLight;

    [Token(Token = "0x4001108")]
    [FieldOffset(Offset = "0x19")]
    private bool _canUseNow;

    [Token(Token = "0x4001109")]
    [FieldOffset(Offset = "0x1A")]
    private bool _isInDarkPlace;

    [Token(Token = "0x400110A")]
    [FieldOffset(Offset = "0x1C")]
    private float _curLightDist;

    [Token(Token = "0x400110B")]
    [FieldOffset(Offset = "0x20")]
    private Player.FirearmController _firearmController;

    [Token(Token = "0x400110C")]
    [FieldOffset(Offset = "0x28")]
    private float _nextTimeUpdaDist;

    [Token(Token = "0x400110D")]
    [FieldOffset(Offset = "0x30")]
    private LightComponent _lightMod;

    [Token(Token = "0x400110E")]
    [FieldOffset(Offset = "0x38")]
    private float _nextCanToggleTime;

    [Token(Token = "0x400110F")]
    [FieldOffset(Offset = "0x40")]
    private BotStroboscopeLight _stroboscope;

    [Token(Token = "0x170004DC")]
    public BotStroboscopeLight Stroboscope
    {
        [Token(Token = "0x6001553")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get
        {
            // Reimplemented token=0x06001553 nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._stroboscope;
        }
    }

    [Token(Token = "0x170004DD")]
    public bool IsEnable
    {
        [Token(Token = "0x6001554")]
        [Address(RVA = "0xA62800", Offset = "0xA61200", VA = "0x180A62800")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001554 token=0x6001554 RVA=0xA62800"); }
    }

    [Token(Token = "0x170004DE")]
    private Player.FirearmController FirearmController
    {
        [Token(Token = "0x6001556")]
        [Address(RVA = "0xA62950", Offset = "0xA61350", VA = "0x180A62950")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001556 token=0x6001556 RVA=0xA62950"); }
    }

    [Token(Token = "0x170004DF")]
    public bool IsInDarkPlace
    {
        [Token(Token = "0x6001557")]
        [Address(RVA = "0xA62B00", Offset = "0xA61500", VA = "0x180A62B00")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001557 token=0x6001557 RVA=0xA62B00"); }
    }

    [Token(Token = "0x170004E0")]
    public bool CanUseBySettings
    {
        [Token(Token = "0x600155D")]
        [Address(RVA = "0xA639F0", Offset = "0xA623F0", VA = "0x180A639F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600155D token=0x600155D RVA=0xA639F0"); }
    }

    [Token(Token = "0x6001555")]
    [Address(RVA = "0xA62820", Offset = "0xA61220", VA = "0x180A62820")]
    public void UpdateStrope()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001555 token=0x6001555 RVA=0xA62820");
    }

    [Token(Token = "0x6001558")]
    [Address(RVA = "0xA62B20", Offset = "0xA61520", VA = "0x180A62B20")]
    public BotLight(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001558 token=0x6001558 RVA=0xA62B20");
    }

    [Token(Token = "0x6001559")]
    [Address(RVA = "0xA62D80", Offset = "0xA61780", VA = "0x180A62D80")]
    public float UpdateLightEnable(float curLightDist)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001559 token=0x6001559 RVA=0xA62D80");
    }

    [Token(Token = "0x600155A")]
    [Address(RVA = "0xA631E0", Offset = "0xA61BE0", VA = "0x180A631E0")]
    public void FindLight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600155A token=0x600155A RVA=0xA631E0");
    }

    [Token(Token = "0x600155B")]
    [Address(RVA = "0xA633C0", Offset = "0xA61DC0", VA = "0x180A633C0")]
    public void TurnOff(bool dependceOnEnemy = true, bool anyTime = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600155B token=0x600155B RVA=0xA633C0");
    }

    [Token(Token = "0x600155C")]
    [Address(RVA = "0xA636E0", Offset = "0xA620E0", VA = "0x180A636E0")]
    public void TurnOn(bool anyTime = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600155C token=0x600155C RVA=0xA636E0");
    }

    [Token(Token = "0x600155E")]
    [Address(RVA = "0xA63A30", Offset = "0xA62430", VA = "0x180A63A30")]
    private void LeaveDarkPlace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600155E token=0x600155E RVA=0xA63A30");
    }

    [Token(Token = "0x600155F")]
    [Address(RVA = "0xA63D80", Offset = "0xA62780", VA = "0x180A63D80")]
    private float UpdateVision(float botVisibleDist)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600155F token=0x600155F RVA=0xA63D80");
    }
}
