// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003B31")]
public sealed class SkillRequirementIcon : UIElement
{
    [Token(Token = "0x4013181")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Image _border;

    [Token(Token = "0x4013182")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Image _icon;

    [Token(Token = "0x4013183")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private SkillLevelPanel _levelPanel;

    [Token(Token = "0x4013184")]
    [FieldOffset(Offset = "0x88")]
    private Skill _skill;

    [Token(Token = "0x4013185")]
    [FieldOffset(Offset = "0x90")]
    private Action<bool, PointerEventData> _onHover;

    [Token(Token = "0x4013186")]
    [FieldOffset(Offset = "0x98")]
    private readonly Color EliteBorderColor;

    [Token(Token = "0x6016876")]
    [Address(RVA = "0x167AA60", Offset = "0x1679460", VA = "0x18167AA60")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016876 token=0x6016876 RVA=0x167AA60");
    }

    [Token(Token = "0x6016877")]
    [Address(RVA = "0x167AB70", Offset = "0x1679570", VA = "0x18167AB70")]
    public void Show(Skill skill, Action<bool, PointerEventData> onHover)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016877 token=0x6016877 RVA=0x167AB70");
    }

    [Token(Token = "0x6016878")]
    [Address(RVA = "0x167ADD0", Offset = "0x16797D0", VA = "0x18167ADD0")]
    [CanBeNull]
    private static Sprite LoadSkillIcon(Skill skill)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016878 token=0x6016878 RVA=0x167ADD0");
    }

    [Token(Token = "0x6016879")]
    [Address(RVA = "0x167AE70", Offset = "0x1679870", VA = "0x18167AE70")]
    public SkillRequirementIcon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016879 token=0x6016879 RVA=0x167AE70");
    }

    [Token(Token = "0x601687A")]
    [Address(RVA = "0x167AF10", Offset = "0x1679910", VA = "0x18167AF10")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__6_0(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601687A token=0x601687A RVA=0x167AF10");
    }

    [Token(Token = "0x601687B")]
    [Address(RVA = "0x167AF40", Offset = "0x1679940", VA = "0x18167AF40")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__6_1(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601687B token=0x601687B RVA=0x167AF40");
    }

    [Token(Token = "0x601687C")]
    [Address(RVA = "0x167AF70", Offset = "0x1679970", VA = "0x18167AF70")]
    [CompilerGenerated]
    private void _003CShow_003Eb__7_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601687C token=0x601687C RVA=0x167AF70");
    }
}
