// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Text;
using EFT.Interactive;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;

namespace EFT.UI.BattleTimer;

[Token(Token = "0x2003E1A")]
public sealed class TransitTimerPanel : TimerPanel
{
    [Token(Token = "0x4014103")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private TextMeshProUGUI _name;

    [Token(Token = "0x4014104")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private TextMeshProUGUI _description;

    [Token(Token = "0x4014105")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private TextMeshProUGUI _condition;

    [Token(Token = "0x4014106")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private GameObject _conditionPanel;

    [Token(Token = "0x4014107")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private Color _lockedTextColor;

    [Token(Token = "0x4014108")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private Color _defaultTextColor;

    [Token(Token = "0x4014109")]
    [FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private Color _eventTextColor;

    [Token(Token = "0x401410A")]
    [FieldOffset(Offset = "0xF8")]
    private bool _events;

    [Token(Token = "0x401410B")]
    [FieldOffset(Offset = "0xF9")]
    private bool _paused;

    [Token(Token = "0x401410C")]
    [FieldOffset(Offset = "0x100")]
    private TransitPoint _point;

    [Token(Token = "0x17003B9A")]
    protected override bool DisplayTime
    {
        [Token(Token = "0x6017970")]
        [Address(RVA = "0x17F0790", Offset = "0x17EF190", VA = "0x1817F0790", Slot = "19")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017970 token=0x6017970 RVA=0x17F0790"); }
    }

    [Token(Token = "0x6017971")]
    [Address(RVA = "0x17F07A0", Offset = "0x17EF1A0", VA = "0x1817F07A0", Slot = "21")]
    protected override void OnLocaleUpdated()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017971 token=0x6017971 RVA=0x17F07A0");
    }

    [Token(Token = "0x6017972")]
    [Address(RVA = "0x17F0880", Offset = "0x17EF280", VA = "0x1817F0880")]
    private void FillTimer(TransitPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017972 token=0x6017972 RVA=0x17F0880");
    }

    [Token(Token = "0x6017973")]
    [Address(RVA = "0x17F0A60", Offset = "0x17EF460", VA = "0x1817F0A60")]
    public void SetTimer(TransitPoint point, DateTime dateTime, StringBuilder stringBuilder, bool events)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017973 token=0x6017973 RVA=0x17F0A60");
    }

    [Token(Token = "0x6017974")]
    [Address(RVA = "0x17F0AC0", Offset = "0x17EF4C0", VA = "0x1817F0AC0")]
    public void SetLockedTimer(TransitPoint point, StringBuilder stringBuilder, bool events)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017974 token=0x6017974 RVA=0x17F0AC0");
    }

    [Token(Token = "0x6017975")]
    [Address(RVA = "0x17F0BE0", Offset = "0x17EF5E0", VA = "0x1817F0BE0")]
    public void SetPausedTimer(TimeSpan timeSpan)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017975 token=0x6017975 RVA=0x17F0BE0");
    }

    [Token(Token = "0x6017976")]
    [Address(RVA = "0x17F0C00", Offset = "0x17EF600", VA = "0x1817F0C00", Slot = "23")]
    protected override void SetTimerText(TimeSpan timeSpan)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017976 token=0x6017976 RVA=0x17F0C00");
    }

    [Token(Token = "0x6017977")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public TransitTimerPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017977 token=0x6017977 RVA=0xBD6320");
    }
}
