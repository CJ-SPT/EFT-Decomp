// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x20038FE")]
public sealed class ConditionCharacteristicsSlider : UIElement
{
    [Token(Token = "0x401252B")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Image _border;

    [Token(Token = "0x401252C")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Image _currentDurabilityImage;

    [Token(Token = "0x401252D")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Image _selectedDurabilityImage;

    [Token(Token = "0x401252E")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Image _maximumDirabilityImage;

    [Token(Token = "0x401252F")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Image _maximumDurabilityRemovedImage;

    [Token(Token = "0x4012530")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private Image _maxDegradation;

    [Token(Token = "0x4012531")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private Slider _durabilitySlider;

    [Token(Token = "0x4012532")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private TMP_Text _durabilityLabel;

    [Token(Token = "0x4012533")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private Button _maximumSliderValueButton;

    [Token(Token = "0x4012534")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private Color _criticalColor;

    [Token(Token = "0x4012535")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private Color _defaultColor;

    [Token(Token = "0x4012536")]
    [FieldOffset(Offset = "0xD8")]
    private float _selectedDurability;

    [Token(Token = "0x4012537")]
    [FieldOffset(Offset = "0xE0")]
    [CompilerGenerated]
    private Action<float> m_OnSliderValueChangedEvent;

    [Token(Token = "0x4012538")]
    [FieldOffset(Offset = "0xE8")]
    private Vector2 _range;

    [Token(Token = "0x4012539")]
    [FieldOffset(Offset = "0xF0")]
    private IRepairStrategy _repairStrategy;

    [Token(Token = "0x1700388F")]
    private float CurrentDurability
    {
        [Token(Token = "0x6015CDC")]
        [Address(RVA = "0x155AB80", Offset = "0x1559580", VA = "0x18155AB80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CDC token=0x6015CDC RVA=0x155AB80"); }
    }

    [Token(Token = "0x17003890")]
    private float MaxDurability
    {
        [Token(Token = "0x6015CDD")]
        [Address(RVA = "0x155ABE0", Offset = "0x15595E0", VA = "0x18155ABE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CDD token=0x6015CDD RVA=0x155ABE0"); }
    }

    [Token(Token = "0x17003891")]
    private int TemplateDurability
    {
        [Token(Token = "0x6015CDE")]
        [Address(RVA = "0x155AC40", Offset = "0x1559640", VA = "0x18155AC40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CDE token=0x6015CDE RVA=0x155AC40"); }
    }

    [Token(Token = "0x17003892")]
    public float RealCurrentDurability
    {
        [Token(Token = "0x6015CDF")]
        [Address(RVA = "0x155ACA0", Offset = "0x15596A0", VA = "0x18155ACA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CDF token=0x6015CDF RVA=0x155ACA0"); }
    }

    [Token(Token = "0x17003893")]
    public float Value
    {
        [Token(Token = "0x6015CE0")]
        [Address(RVA = "0x155AD50", Offset = "0x1559750", VA = "0x18155AD50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CE0 token=0x6015CE0 RVA=0x155AD50"); }
        [Token(Token = "0x6015CE1")]
        [Address(RVA = "0x155ADE0", Offset = "0x15597E0", VA = "0x18155ADE0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CE1 token=0x6015CE1 RVA=0x155ADE0"); }
    }

    [Token(Token = "0x1400045E")]
    public event Action<float> OnSliderValueChangedEvent
    {
        [Token(Token = "0x6015CDA")]
        [Address(RVA = "0x155A940", Offset = "0x1559340", VA = "0x18155A940")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CDA token=0x6015CDA RVA=0x155A940"); }
        [Token(Token = "0x6015CDB")]
        [Address(RVA = "0x155AA60", Offset = "0x1559460", VA = "0x18155AA60")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CDB token=0x6015CDB RVA=0x155AA60"); }
    }

    [Token(Token = "0x6015CE2")]
    [Address(RVA = "0x155AEB0", Offset = "0x15598B0", VA = "0x18155AEB0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CE2 token=0x6015CE2 RVA=0x155AEB0");
    }

    [Token(Token = "0x6015CE3")]
    [Address(RVA = "0x722F40", Offset = "0x721940", VA = "0x180722F40")]
    public void Show(IRepairStrategy repairStrategy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CE3 token=0x6015CE3 RVA=0x722F40");
    }

    [Token(Token = "0x6015CE4")]
    [Address(RVA = "0x155AFE0", Offset = "0x15599E0", VA = "0x18155AFE0")]
    private void UpdateValue(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CE4 token=0x6015CE4 RVA=0x155AFE0");
    }

    [Token(Token = "0x6015CE5")]
    [Address(RVA = "0x155B000", Offset = "0x1559A00", VA = "0x18155B000")]
    public void SetSliderValues(bool setAnchors = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CE5 token=0x6015CE5 RVA=0x155B000");
    }

    [Token(Token = "0x6015CE6")]
    [Address(RVA = "0x155BCC0", Offset = "0x155A6C0", VA = "0x18155BCC0")]
    public void SetSliderActive(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CE6 token=0x6015CE6 RVA=0x155BCC0");
    }

    [Token(Token = "0x6015CE7")]
    [Address(RVA = "0x155BD80", Offset = "0x155A780", VA = "0x18155BD80")]
    public void SetSliderInteractable(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CE7 token=0x6015CE7 RVA=0x155BD80");
    }

    [Token(Token = "0x6015CE8")]
    [Address(RVA = "0x155BDB0", Offset = "0x155A7B0", VA = "0x18155BDB0")]
    public void UpdateDegradationPrediction(Vector2 range, bool setMaxValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CE8 token=0x6015CE8 RVA=0x155BDB0");
    }

    [Token(Token = "0x6015CE9")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public ConditionCharacteristicsSlider()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CE9 token=0x6015CE9 RVA=0xBD6320");
    }

    [Token(Token = "0x6015CEA")]
    [Address(RVA = "0x155BE20", Offset = "0x155A820", VA = "0x18155BE20")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__28_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CEA token=0x6015CEA RVA=0x155BE20");
    }
}
