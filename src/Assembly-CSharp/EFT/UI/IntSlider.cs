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

[Token(Token = "0x2003C65")]
public class IntSlider : MonoBehaviour, IValueUpdatable<int>
{
    [Token(Token = "0x2003C66")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass12_0
    {
        [Token(Token = "0x401384A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public int outValue;

        [Token(Token = "0x401384B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public IntSlider _003C_003E4__this;

        [Token(Token = "0x6016F5B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass12_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F5B token=0x6016F5B RVA=0x6C2000");
        }

        [Token(Token = "0x6016F5C")]
        [Address(RVA = "0x1747CA0", Offset = "0x17466A0", VA = "0x181747CA0")]
        internal void _003CAwake_003Eb__0(string value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F5C token=0x6016F5C RVA=0x1747CA0");
        }
    }

    [Token(Token = "0x4013840")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Slider _slider;

    [Token(Token = "0x4013841")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [SerializeField]
    private CustomTextMeshProInputField _valueInput;

    [Token(Token = "0x4013842")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [SerializeField]
    private GameObject _notchTemplate;

    [Token(Token = "0x4013843")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [SerializeField]
    private GameObject _notchNotAvailableTemplate;

    [Token(Token = "0x4013844")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    [SerializeField]
    private RectTransform _notchContainer;

    [Token(Token = "0x4013845")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private readonly List<GameObject> _notches;

    [Token(Token = "0x4013846")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private int _currentValue;

    [Token(Token = "0x4013847")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x54")]
    private int _minValue;

    [Token(Token = "0x4013848")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private int _maxValue;

    [Token(Token = "0x4013849")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
    private bool _allowZero;

    [Token(Token = "0x17003A55")]
    private int Delta
    {
        [Token(Token = "0x6016F50")]
        [Address(RVA = "0x1747270", Offset = "0x1745C70", VA = "0x181747270")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F50 token=0x6016F50 RVA=0x1747270"); }
    }

    [Token(Token = "0x6016F51")]
    [Address(RVA = "0x1747280", Offset = "0x1745C80", VA = "0x181747280")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F51 token=0x6016F51 RVA=0x1747280");
    }

    [Token(Token = "0x6016F52")]
    [Address(RVA = "0x1747500", Offset = "0x1745F00", VA = "0x181747500")]
    private void SliderValueChanged(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F52 token=0x6016F52 RVA=0x1747500");
    }

    [Token(Token = "0x6016F53")]
    [Address(RVA = "0x1747530", Offset = "0x1745F30", VA = "0x181747530")]
    private void TextValueChanged(string text)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F53 token=0x6016F53 RVA=0x1747530");
    }

    [Token(Token = "0x6016F54")]
    [Address(RVA = "0x1747630", Offset = "0x1746030", VA = "0x181747630")]
    private void ClearNotches()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F54 token=0x6016F54 RVA=0x1747630");
    }

    [Token(Token = "0x6016F55")]
    [Address(RVA = "0x1747850", Offset = "0x1746250", VA = "0x181747850")]
    public void Show(int minSliderValue, int maxSliderValue, int minValue, int maxValue, int currentValue, bool allowZero = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F55 token=0x6016F55 RVA=0x1747850");
    }

    [Token(Token = "0x6016F56")]
    [Address(RVA = "0x17479F0", Offset = "0x17463F0", VA = "0x1817479F0")]
    public void Focus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F56 token=0x6016F56 RVA=0x17479F0");
    }

    [Token(Token = "0x6016F57")]
    [Address(RVA = "0x1747A10", Offset = "0x1746410", VA = "0x181747A10", Slot = "4")]
    public void UpdateValue(int value, [Optional] [DefaultParameterValue(true)] bool sendCallback, [Optional] int? min, [Optional] int? max)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F57 token=0x6016F57 RVA=0x1747A10");
    }

    [Token(Token = "0x6016F58")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
    public void Bind(Action<int> valueChanged)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F58 token=0x6016F58 RVA=0x6C2000");
    }

    [Token(Token = "0x6016F59")]
    [Address(RVA = "0x1747B90", Offset = "0x1746590", VA = "0x181747B90", Slot = "6")]
    public int CurrentValue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F59 token=0x6016F59 RVA=0x1747B90");
    }

    [Token(Token = "0x6016F5A")]
    [Address(RVA = "0x1747BA0", Offset = "0x17465A0", VA = "0x181747BA0")]
    public IntSlider()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F5A token=0x6016F5A RVA=0x1747BA0");
    }
}
