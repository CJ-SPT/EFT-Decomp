// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Text;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;

namespace EFT.UI.BattleTimer;

[Token(Token = "0x2003E19")]
public class TimerPanel : UIElement
{
    [Token(Token = "0x40140FB")]
    private const float TICK_COOLDOWN = 1f;

    [Token(Token = "0x40140FC")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private TextMeshProUGUI _timerText;

    [Token(Token = "0x40140FD")]
    [FieldOffset(Offset = "0x78")]
    protected TimeSpan TimeSpan;

    [Token(Token = "0x40140FE")]
    [FieldOffset(Offset = "0x80")]
    private DateTime _dateTime;

    [Token(Token = "0x40140FF")]
    [FieldOffset(Offset = "0x88")]
    private StringBuilder _stringBuilder;

    [Token(Token = "0x4014100")]
    [FieldOffset(Offset = "0x90")]
    private string _stringBuilderString;

    [Token(Token = "0x4014101")]
    [FieldOffset(Offset = "0x98")]
    private double _lastUpdateTime;

    [Token(Token = "0x4014102")]
    [FieldOffset(Offset = "0xA0")]
    private bool _localeListenerAdded;

    [Token(Token = "0x17003B98")]
    protected TextMeshProUGUI TimerText
    {
        [Token(Token = "0x6017965")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
        get
        {
            // Reimplemented token=0x06017965 nativeRVA=0x6F3AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._timerText;
        }
    }

    [Token(Token = "0x17003B99")]
    protected virtual bool DisplayTime
    {
        [Token(Token = "0x6017966")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "19")]
        get
        {
            // Reimplemented token=0x06017966 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x6017967")]
    [Address(RVA = "0x17EFDF0", Offset = "0x17EE7F0", VA = "0x1817EFDF0", Slot = "20")]
    protected virtual void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017967 token=0x6017967 RVA=0x17EFDF0");
    }

    [Token(Token = "0x6017968")]
    [Address(RVA = "0x17EFEC0", Offset = "0x17EE8C0", VA = "0x1817EFEC0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017968 token=0x6017968 RVA=0x17EFEC0");
    }

    [Token(Token = "0x6017969")]
    [Address(RVA = "0x17EFEF0", Offset = "0x17EE8F0", VA = "0x1817EFEF0")]
    public void Show(DateTime dateTime, StringBuilder stringBuilder)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017969 token=0x6017969 RVA=0x17EFEF0");
    }

    [Token(Token = "0x601796A")]
    [Address(RVA = "0x17F0140", Offset = "0x17EEB40", VA = "0x1817F0140")]
    private void HandleLocaleUpdated()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601796A token=0x601796A RVA=0x17F0140");
    }

    [Token(Token = "0x601796B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "21")]
    protected virtual void OnLocaleUpdated()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601796B token=0x601796B RVA=0x6C2000");
    }

    [Token(Token = "0x601796C")]
    [Address(RVA = "0x17F0220", Offset = "0x17EEC20", VA = "0x1817F0220", Slot = "22")]
    protected virtual void UpdateTimer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601796C token=0x601796C RVA=0x17F0220");
    }

    [Token(Token = "0x601796D")]
    [Address(RVA = "0x17F0300", Offset = "0x17EED00", VA = "0x1817F0300", Slot = "23")]
    protected virtual void SetTimerText(TimeSpan timeSpan)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601796D token=0x601796D RVA=0x17F0300");
    }

    [Token(Token = "0x601796E")]
    [Address(RVA = "0x17F0740", Offset = "0x17EF140", VA = "0x1817F0740", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601796E token=0x601796E RVA=0x17F0740");
    }

    [Token(Token = "0x601796F")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public TimerPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601796F token=0x601796F RVA=0xBD6320");
    }
}
