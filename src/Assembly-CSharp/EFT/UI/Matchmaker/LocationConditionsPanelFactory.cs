// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using JsonType;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Matchmaker;

[Token(Token = "0x2003E68")]
public sealed class LocationConditionsPanelFactory : UIElement
{
    [Token(Token = "0x4014280")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private TextMeshProUGUI _currentPhaseTime;

    [Token(Token = "0x4014281")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private TextMeshProUGUI _nextPhaseTime;

    [Token(Token = "0x4014282")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Image _weatherIcon;

    [Token(Token = "0x4014283")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Toggle _amTimeToggle;

    [Token(Token = "0x4014284")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Toggle _pmTimeToggle;

    [Token(Token = "0x4014285")]
    [FieldOffset(Offset = "0x98")]
    private Coroutine _updateCoroutine;

    [Token(Token = "0x4014286")]
    [FieldOffset(Offset = "0xA0")]
    private Action<EDateTime> _onDateTimeSelected;

    [Token(Token = "0x4014287")]
    [FieldOffset(Offset = "0xA8")]
    [CompilerGenerated]
    private EDateTime SelectedDateTime__BackingField;

    [Token(Token = "0x17003BED")]
    private EDateTime SelectedDateTime
    {
        [Token(Token = "0x6017BB6")]
        [Address(RVA = "0x7298F0", Offset = "0x7282F0", VA = "0x1807298F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06017BB6 nativeRVA=0x7298F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SelectedDateTime__BackingField;
        }
        [Token(Token = "0x6017BB7")]
        [Address(RVA = "0x729900", Offset = "0x728300", VA = "0x180729900")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06017BB7 nativeRVA=0x729900.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.SelectedDateTime__BackingField = value;
        }
    }

    [Token(Token = "0x17003BEE")]
    private static DateTime DayTime
    {
        [Token(Token = "0x6017BB8")]
        [Address(RVA = "0x18069B0", Offset = "0x18053B0", VA = "0x1818069B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BB8 token=0x6017BB8 RVA=0x18069B0"); }
    }

    [Token(Token = "0x17003BEF")]
    private static DateTime NightTime
    {
        [Token(Token = "0x6017BB9")]
        [Address(RVA = "0x1806A30", Offset = "0x1805430", VA = "0x181806A30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BB9 token=0x6017BB9 RVA=0x1806A30"); }
    }

    [Token(Token = "0x6017BBA")]
    [Address(RVA = "0x1808990", Offset = "0x1807390", VA = "0x181808990")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BBA token=0x6017BBA RVA=0x1808990");
    }

    [Token(Token = "0x6017BBB")]
    [Address(RVA = "0x1808BF0", Offset = "0x18075F0", VA = "0x181808BF0")]
    public void Set(EDateTime selectedTime, Action<EDateTime> onDateTimeSelected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BBB token=0x6017BBB RVA=0x1808BF0");
    }

    [Token(Token = "0x6017BBC")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public LocationConditionsPanelFactory()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BBC token=0x6017BBC RVA=0xBD6320");
    }

    [Token(Token = "0x6017BBD")]
    [Address(RVA = "0x1809100", Offset = "0x1807B00", VA = "0x181809100")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__15_0(bool arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BBD token=0x6017BBD RVA=0x1809100");
    }

    [Token(Token = "0x6017BBE")]
    [Address(RVA = "0x1809140", Offset = "0x1807B40", VA = "0x181809140")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__15_1(bool arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BBE token=0x6017BBE RVA=0x1809140");
    }
}
