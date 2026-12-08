// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.HealthSystem;
using EFT.UI.HealthTreatment;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003BD4")]
public sealed class HealthTreatmentFactorView : HealthTreatmentView
{
    [Serializable]
    [Token(Token = "0x2003BD5")]
    public struct HealthFactorSettings
    {
        [Token(Token = "0x4013518")]
        [FieldOffset(Offset = "0x0")]
        [SerializeField]
        public Color Color;

        [Token(Token = "0x4013519")]
        [FieldOffset(Offset = "0x10")]
        [SerializeField]
        public Sprite Icon;
    }

    [Token(Token = "0x4013514")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private TextMeshProUGUI _valueToHealField;

    [Token(Token = "0x4013515")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private Image _icon;

    [Token(Token = "0x4013516")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private Dictionary<EHealthFactorType, HealthFactorSettings> _healthFactorsSettings;

    [Token(Token = "0x4013517")]
    [FieldOffset(Offset = "0xC8")]
    private IHealthFactorObserver _healthObserver;

    [Token(Token = "0x6016C4B")]
    [Address(RVA = "0x16CCC80", Offset = "0x16CB680", VA = "0x1816CCC80")]
    public void Show(IHealthFactorObserver observer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C4B token=0x6016C4B RVA=0x16CCC80");
    }

    [Token(Token = "0x6016C4C")]
    [Address(RVA = "0x16CCEF0", Offset = "0x16CB8F0", VA = "0x1816CCEF0")]
    private void UpdateFactor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C4C token=0x6016C4C RVA=0x16CCEF0");
    }

    [Token(Token = "0x6016C4D")]
    [Address(RVA = "0x16CD0D0", Offset = "0x16CBAD0", VA = "0x1816CD0D0")]
    public HealthTreatmentFactorView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C4D token=0x6016C4D RVA=0x16CD0D0");
    }
}
