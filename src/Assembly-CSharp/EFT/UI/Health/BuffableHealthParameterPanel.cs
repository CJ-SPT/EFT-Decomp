// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Health;

[Token(Token = "0x2003F81")]
public class BuffableHealthParameterPanel : HealthParameterPanel
{
    [Token(Token = "0x4014978")]
    private const string ACTIVE_TRIGGER = "Active";

    [Token(Token = "0x4014979")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private Image _upBuffArrow;

    [Token(Token = "0x401497A")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private Image _downBuffArrow;

    [Token(Token = "0x401497B")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private TMP_Text _buffValue;

    [Token(Token = "0x401497C")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Color PositiveColor;

    [Token(Token = "0x401497D")]
    [FieldOffset(Offset = "0x10")]
    private static readonly Color NegativeColor;

    [Token(Token = "0x401497E")]
    [FieldOffset(Offset = "0xB8")]
    private Animator _upArrowAnimator;

    [Token(Token = "0x401497F")]
    [FieldOffset(Offset = "0xC0")]
    private Animator _downArrowAnimator;

    [Token(Token = "0x4014980")]
    [FieldOffset(Offset = "0xC8")]
    private float _cachedValue;

    [Token(Token = "0x4014981")]
    [FieldOffset(Offset = "0xCC")]
    private bool? _cachedActiveness;

    [Token(Token = "0x4014982")]
    [FieldOffset(Offset = "0xCE")]
    private bool _inited;

    [Token(Token = "0x6018389")]
    [Address(RVA = "0x18D5930", Offset = "0x18D4330", VA = "0x1818D5930")]
    public void SetBuffValue(float value, bool active, bool positiveIncrease = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018389 token=0x6018389 RVA=0x18D5930");
    }

    [Token(Token = "0x601838A")]
    [Address(RVA = "0x18D5DD0", Offset = "0x18D47D0", VA = "0x1818D5DD0")]
    public void DisableBuff()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601838A token=0x601838A RVA=0x18D5DD0");
    }

    [Token(Token = "0x601838B")]
    [Address(RVA = "0x18D5E60", Offset = "0x18D4860", VA = "0x1818D5E60", Slot = "5")]
    protected virtual void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601838B token=0x601838B RVA=0x18D5E60");
    }

    [Token(Token = "0x601838C")]
    [Address(RVA = "0x18D5EE0", Offset = "0x18D48E0", VA = "0x1818D5EE0", Slot = "4")]
    protected override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601838C token=0x601838C RVA=0x18D5EE0");
    }

    [Token(Token = "0x601838D")]
    [Address(RVA = "0x18D5F30", Offset = "0x18D4930", VA = "0x1818D5F30")]
    private void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601838D token=0x601838D RVA=0x18D5F30");
    }

    [Token(Token = "0x601838E")]
    [Address(RVA = "0x18D6090", Offset = "0x18D4A90", VA = "0x1818D6090")]
    public BuffableHealthParameterPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601838E token=0x601838E RVA=0x18D6090");
    }

    [Token(Token = "0x601838F")]
    [Address(RVA = "0x18D6120", Offset = "0x18D4B20", VA = "0x1818D6120")]
    static BuffableHealthParameterPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601838F token=0x601838F RVA=0x18D6120");
    }
}
