// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.HealthSystem;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Health;

[Token(Token = "0x2003F88")]
public class HealthParameterPanel : MonoBehaviour
{
    [Token(Token = "0x4014996")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private TMP_Text _currentValue;

    [Token(Token = "0x4014997")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private TMP_Text _maxValue;

    [Token(Token = "0x4014998")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Image _statusOkGlow;

    [Token(Token = "0x4014999")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private Image _glow;

    [Token(Token = "0x401499A")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private Image _icon;

    [Token(Token = "0x401499B")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private Color _warningColor;

    [Token(Token = "0x401499C")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private Color _alternativeWarningColor;

    [Token(Token = "0x401499D")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    private int _minimalStringLength;

    [Token(Token = "0x401499E")]
    [FieldOffset(Offset = "0x6C")]
    [SerializeField]
    private Color _additionalZerosColor;

    [Token(Token = "0x401499F")]
    [FieldOffset(Offset = "0x7C")]
    private float _cachedWarningThreshold;

    [Token(Token = "0x40149A0")]
    [FieldOffset(Offset = "0x80")]
    private float _cachedRoundValue;

    [Token(Token = "0x40149A1")]
    [FieldOffset(Offset = "0x84")]
    private float _cachedCurrentValue;

    [Token(Token = "0x40149A2")]
    [FieldOffset(Offset = "0x88")]
    private float _cachedMaxValue;

    [Token(Token = "0x40149A3")]
    [FieldOffset(Offset = "0x8C")]
    private Color _defaultColor;

    [Token(Token = "0x60183AA")]
    [Address(RVA = "0x18D7E30", Offset = "0x18D6830", VA = "0x1818D7E30", Slot = "4")]
    protected virtual void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183AA token=0x60183AA RVA=0x18D7E30");
    }

    [Token(Token = "0x60183AB")]
    [Address(RVA = "0x18D7E70", Offset = "0x18D6870", VA = "0x1818D7E70")]
    public void SetParameterValue(
        ValueStruct value,
        float warningThreshold,
        int roundValue,
        bool countFromTop = false,
        bool forceUpdate = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183AB token=0x60183AB RVA=0x18D7E70");
    }

    [Token(Token = "0x60183AC")]
    [Address(RVA = "0x18D8910", Offset = "0x18D7310", VA = "0x1818D8910")]
    public void SetWarningColor(bool display, bool useAlternative)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183AC token=0x60183AC RVA=0x18D8910");
    }

    [Token(Token = "0x60183AD")]
    [Address(RVA = "0x18D8A70", Offset = "0x18D7470", VA = "0x1818D8A70")]
    private bool IsStateChanged(ValueStruct value, float warningThreshold, int roundValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183AD token=0x60183AD RVA=0x18D8A70");
    }

    [Token(Token = "0x60183AE")]
    [Address(RVA = "0x18D8BE0", Offset = "0x18D75E0", VA = "0x1818D8BE0")]
    public HealthParameterPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183AE token=0x60183AE RVA=0x18D8BE0");
    }
}
