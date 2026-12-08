// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using EFT.HealthSystem;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Health;

[Token(Token = "0x2003F80")]
public sealed class BodyPartView : UIElement
{
    [Token(Token = "0x401496A")]
    private const float HEALTHBAR_FILL_TIME = 1f;

    [Token(Token = "0x401496B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private CustomTextMeshProUGUI _valueText;

    [Token(Token = "0x401496C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Image _healthBar;

    [Token(Token = "0x401496D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Image _healthBarBorder;

    [Token(Token = "0x401496E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Image _image;

    [Token(Token = "0x401496F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Image _brokenCross;

    [Token(Token = "0x4014970")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private EffectsPanel _effectsPanel;

    [Token(Token = "0x4014971")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private DamagePanel _damagePanel;

    [Token(Token = "0x4014972")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private HealthBarButton _button;

    [Token(Token = "0x4014973")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private Color _normalBorderColor;

    [Token(Token = "0x4014974")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private IHealthController _healthController;

    [Token(Token = "0x4014975")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private EBodyPart _bodyPart;

    [Token(Token = "0x4014976")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xCC")]
    private float _oldValue;

    [Token(Token = "0x4014977")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    private bool _firstUpdate;

    [Token(Token = "0x6018384")]
    [Address(RVA = "0x18D5010", Offset = "0x18D3A10", VA = "0x1818D5010")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018384 token=0x6018384 RVA=0x18D5010");
    }

    [Token(Token = "0x6018385")]
    [Address(RVA = "0x18D5060", Offset = "0x18D3A60", VA = "0x1818D5060")]
    public void Show(IHealthController healthController, EBodyPart bodyPart, SimpleTooltip tooltip, [Optional] DamageHistory damageHistory)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018385 token=0x6018385 RVA=0x18D5060");
    }

    [Token(Token = "0x6018386")]
    [Address(RVA = "0x18D5310", Offset = "0x18D3D10", VA = "0x1818D5310")]
    public void SetEffectsFilter(IEnumerable<Type> effectsFilter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018386 token=0x6018386 RVA=0x18D5310");
    }

    [Token(Token = "0x6018387")]
    [Address(RVA = "0x18D5380", Offset = "0x18D3D80", VA = "0x1818D5380")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018387 token=0x6018387 RVA=0x18D5380");
    }

    [Token(Token = "0x6018388")]
    [Address(RVA = "0x18D5910", Offset = "0x18D4310", VA = "0x1818D5910")]
    public BodyPartView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018388 token=0x6018388 RVA=0x18D5910");
    }
}
