// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003C7F")]
public class StepSlider : MonoBehaviour, IValueUpdatable<float>
{
    [Token(Token = "0x2003C80")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass15_0
    {
        [Token(Token = "0x40138C6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public int value;

        [Token(Token = "0x601700F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass15_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601700F token=0x601700F RVA=0x6C2000");
        }

        [Token(Token = "0x6017010")]
        [Address(RVA = "0x1752380", Offset = "0x1750D80", VA = "0x181752380")]
        internal int _003CGetIndexOfClosest_003Eb__0(int x, int y)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017010 token=0x6017010 RVA=0x1752380");
        }
    }

    [Token(Token = "0x40138BC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Slider _slider;

    [Token(Token = "0x40138BD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [SerializeField]
    private CustomTextMeshProInputField _valueInput;

    [Token(Token = "0x40138BE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [SerializeField]
    private GameObject _notchTemplate;

    [Token(Token = "0x40138BF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [SerializeField]
    private RectTransform _notchContainer;

    [Token(Token = "0x40138C0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private readonly List<GameObject> _notches;

    [Token(Token = "0x40138C1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private readonly List<int> _realValues;

    [Token(Token = "0x40138C2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private int _minValue;

    [Token(Token = "0x40138C3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x54")]
    private int _maxValue;

    [Token(Token = "0x40138C4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private int _oneNotchValue;

    [Token(Token = "0x40138C5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
    private int _currentValue;

    [Token(Token = "0x6017000")]
    [Address(RVA = "0x1750BE0", Offset = "0x174F5E0", VA = "0x181750BE0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017000 token=0x6017000 RVA=0x1750BE0");
    }

    [Token(Token = "0x6017001")]
    [Address(RVA = "0x17479F0", Offset = "0x17463F0", VA = "0x1817479F0")]
    public void Focus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017001 token=0x6017001 RVA=0x17479F0");
    }

    [Token(Token = "0x6017002")]
    [Address(RVA = "0x1750D80", Offset = "0x174F780", VA = "0x181750D80")]
    public void Show(int minValue, int maxValue, int currentValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017002 token=0x6017002 RVA=0x1750D80");
    }

    [Token(Token = "0x6017003")]
    [Address(RVA = "0x1751200", Offset = "0x174FC00", VA = "0x181751200")]
    private void CreateNotch(int value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017003 token=0x6017003 RVA=0x1751200");
    }

    [Token(Token = "0x6017004")]
    [Address(RVA = "0x17513B0", Offset = "0x174FDB0", VA = "0x1817513B0")]
    private static int Ceil(decimal value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017004 token=0x6017004 RVA=0x17513B0");
    }

    [Token(Token = "0x6017005")]
    [Address(RVA = "0x1751540", Offset = "0x174FF40", VA = "0x181751540")]
    private int GetIndexOfClosest(IList<int> list, int value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017005 token=0x6017005 RVA=0x1751540");
    }

    [Token(Token = "0x6017006")]
    [Address(RVA = "0x1751680", Offset = "0x1750080", VA = "0x181751680")]
    private void SetCurrentValue(int realValue, float sliderValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017006 token=0x6017006 RVA=0x1751680");
    }

    [Token(Token = "0x6017007")]
    [Address(RVA = "0x1751810", Offset = "0x1750210", VA = "0x181751810", Slot = "4")]
    public void UpdateValue(
        float value,
        [Optional] [DefaultParameterValue(true)] bool sendCallback,
        [Optional] float? min,
        [Optional] float? max
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017007 token=0x6017007 RVA=0x1751810");
    }

    [Token(Token = "0x6017008")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
    public void Bind(Action<float> valueChanged)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017008 token=0x6017008 RVA=0x6C2000");
    }

    [Token(Token = "0x6017009")]
    [Address(RVA = "0x1751840", Offset = "0x1750240", VA = "0x181751840", Slot = "6")]
    public float CurrentValue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017009 token=0x6017009 RVA=0x1751840");
    }

    [Token(Token = "0x601700A")]
    [Address(RVA = "0x1751850", Offset = "0x1750250", VA = "0x181751850")]
    private void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601700A token=0x601700A RVA=0x1751850");
    }

    [Token(Token = "0x601700B")]
    [Address(RVA = "0x1751A90", Offset = "0x1750490", VA = "0x181751A90")]
    public StepSlider()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601700B token=0x601700B RVA=0x1751A90");
    }

    [Token(Token = "0x601700C")]
    [Address(RVA = "0x1751C20", Offset = "0x1750620", VA = "0x181751C20")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__10_0(float arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601700C token=0x601700C RVA=0x1751C20");
    }

    [Token(Token = "0x601700D")]
    [Address(RVA = "0x1751CE0", Offset = "0x17506E0", VA = "0x181751CE0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__10_1(string arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601700D token=0x601700D RVA=0x1751CE0");
    }

    [Token(Token = "0x601700E")]
    [Address(RVA = "0x1751EB0", Offset = "0x17508B0", VA = "0x181751EB0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__10_2(string value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601700E token=0x601700E RVA=0x1751EB0");
    }
}
