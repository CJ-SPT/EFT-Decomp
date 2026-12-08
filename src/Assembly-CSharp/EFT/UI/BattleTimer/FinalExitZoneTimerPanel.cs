// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Text;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;

namespace EFT.UI.BattleTimer;

[Token(Token = "0x2003E15")]
public sealed class FinalExitZoneTimerPanel : TimerPanel
{
    [Token(Token = "0x40140E7")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private TextMeshProUGUI _name;

    [Token(Token = "0x40140E8")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private TextMeshProUGUI _description;

    [Token(Token = "0x40140E9")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private TextMeshProUGUI _condition;

    [Token(Token = "0x40140EA")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private GameObject _conditionPanel;

    [Token(Token = "0x40140EB")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private Color _lockedTextColor;

    [Token(Token = "0x40140EC")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private Color _defaultTextColor;

    [Token(Token = "0x601794F")]
    [Address(RVA = "0x17EF2C0", Offset = "0x17EDCC0", VA = "0x1817EF2C0")]
    public void InitExitPointInfo(string pointName, string pointDes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601794F token=0x601794F RVA=0x17EF2C0");
    }

    [Token(Token = "0x6017950")]
    [Address(RVA = "0x17EF3B0", Offset = "0x17EDDB0", VA = "0x1817EF3B0")]
    public void InitTimer(string pointName, string pointDes, string condition, DateTime dateTime, StringBuilder stringBuilder)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017950 token=0x6017950 RVA=0x17EF3B0");
    }

    [Token(Token = "0x6017951")]
    [Address(RVA = "0x17EF470", Offset = "0x17EDE70", VA = "0x1817EF470")]
    public void SetConditionState(string condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017951 token=0x6017951 RVA=0x17EF470");
    }

    [Token(Token = "0x6017952")]
    [Address(RVA = "0x17EF4F0", Offset = "0x17EDEF0", VA = "0x1817EF4F0")]
    public void SetLockedState(bool locked)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017952 token=0x6017952 RVA=0x17EF4F0");
    }

    [Token(Token = "0x6017953")]
    [Address(RVA = "0x17EF600", Offset = "0x17EE000", VA = "0x1817EF600", Slot = "23")]
    protected override void SetTimerText(TimeSpan timeSpan)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017953 token=0x6017953 RVA=0x17EF600");
    }

    [Token(Token = "0x6017954")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public FinalExitZoneTimerPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017954 token=0x6017954 RVA=0xBD6320");
    }
}
