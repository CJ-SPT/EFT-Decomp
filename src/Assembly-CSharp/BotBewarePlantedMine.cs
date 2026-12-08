// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20002C9")]
public class BotBewarePlantedMine : BotData
{
    [Token(Token = "0x4000E4C")]
    [FieldOffset(Offset = "0x18")]
    private float _nextCheck;

    [Token(Token = "0x4000E4D")]
    [FieldOffset(Offset = "0x20")]
    private PlantedMineAIInfo _deactivating;

    [Token(Token = "0x4000E4E")]
    [FieldOffset(Offset = "0x28")]
    private bool _nextChance;

    [Token(Token = "0x4000E4F")]
    [FieldOffset(Offset = "0x29")]
    private bool _isAtProcessDeactivating;

    [Token(Token = "0x4000E50")]
    [FieldOffset(Offset = "0x2C")]
    private float _deativateFinish;

    [Token(Token = "0x4000E51")]
    [FieldOffset(Offset = "0x30")]
    private AIPeriodAction _pringError;

    [Token(Token = "0x4000E52")]
    [FieldOffset(Offset = "0x38")]
    private float _distCheck;

    [Token(Token = "0x4000E53")]
    [FieldOffset(Offset = "0x3C")]
    private bool _lastDistCheck;

    [Token(Token = "0x4000E54")]
    [FieldOffset(Offset = "0x40")]
    private float POSSIBLE_TIME_ENEMY_TO_DEAC;

    [Token(Token = "0x4000E55")]
    private const float SDITS_TO_WORK_WITH = 25f;

    [Token(Token = "0x17000422")]
    public PlantedMineAIInfo DeactivatingPlace
    {
        [Token(Token = "0x600108C")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x0600108C nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._deactivating;
        }
    }

    [Token(Token = "0x600108D")]
    [Address(RVA = "0x2445CB0", Offset = "0x24446B0", VA = "0x182445CB0")]
    public BotBewarePlantedMine(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600108D token=0x600108D RVA=0x2445CB0");
    }

    [Token(Token = "0x600108E")]
    [Address(RVA = "0x2445E60", Offset = "0x2444860", VA = "0x182445E60")]
    public void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600108E token=0x600108E RVA=0x2445E60");
    }

    [Token(Token = "0x600108F")]
    [Address(RVA = "0x2445FF0", Offset = "0x24449F0", VA = "0x182445FF0")]
    private void SetMineToDeactivate(PlantedMineAIInfo toDeactivate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600108F token=0x600108F RVA=0x2445FF0");
    }

    [Token(Token = "0x6001090")]
    [Address(RVA = "0x24462C0", Offset = "0x2444CC0", VA = "0x1824462C0")]
    private void OnDisposed(PlantedMineAIInfo obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001090 token=0x6001090 RVA=0x24462C0");
    }

    [Token(Token = "0x6001091")]
    [Address(RVA = "0x24462D0", Offset = "0x2444CD0", VA = "0x1824462D0")]
    private void OnVoxelChange(NavGraphVoxelSimple obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001091 token=0x6001091 RVA=0x24462D0");
    }

    [Token(Token = "0x6001092")]
    [Address(RVA = "0x2446330", Offset = "0x2444D30", VA = "0x182446330")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001092 token=0x6001092 RVA=0x2446330");
    }

    [Token(Token = "0x6001093")]
    [Address(RVA = "0x2446540", Offset = "0x2444F40", VA = "0x182446540")]
    private void ActivateInfoPrint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001093 token=0x6001093 RVA=0x2446540");
    }

    [Token(Token = "0x6001094")]
    [Address(RVA = "0x2446650", Offset = "0x2445050", VA = "0x182446650")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001094 token=0x6001094 RVA=0x2446650");
    }

    [Token(Token = "0x6001095")]
    [Address(RVA = "0x2446F80", Offset = "0x2445980", VA = "0x182446F80")]
    public bool CanDeactivate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001095 token=0x6001095 RVA=0x2446F80");
    }

    [Token(Token = "0x6001096")]
    [Address(RVA = "0x2447250", Offset = "0x2445C50", VA = "0x182447250")]
    public void DoDeactivateCurrent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001096 token=0x6001096 RVA=0x2447250");
    }
}
