// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.SeasonalPerks;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003A2D")]
public sealed class SeasonalModifiersList : UIElement
{
    [Token(Token = "0x4012C68")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private SeasonalModifierIconView _template;

    [Token(Token = "0x4012C69")]
    [FieldOffset(Offset = "0x78")]
    [Header("Common")]
    [SerializeField]
    private Transform _commonContainer;

    [Token(Token = "0x4012C6A")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private GameObject _commonSection;

    [Token(Token = "0x4012C6B")]
    [FieldOffset(Offset = "0x88")]
    [Header("Personal")]
    [SerializeField]
    private Transform _positiveContainer;

    [Token(Token = "0x4012C6C")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private GameObject _positiveSection;

    [Token(Token = "0x4012C6D")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private Transform _negativeContainer;

    [Token(Token = "0x4012C6E")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private GameObject _negativeSection;

    [Token(Token = "0x4012C6F")]
    [FieldOffset(Offset = "0xA8")]
    private readonly List<SeasonalModifierIconView> _activeViews;

    [Token(Token = "0x4012C70")]
    [FieldOffset(Offset = "0xB0")]
    private readonly Queue<SeasonalModifierIconView> _viewsPool;

    [Token(Token = "0x6016405")]
    [Address(RVA = "0x1611780", Offset = "0x1610180", VA = "0x181611780")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016405 token=0x6016405 RVA=0x1611780");
    }

    [Token(Token = "0x6016406")]
    [Address(RVA = "0x1611880", Offset = "0x1610280", VA = "0x181611880")]
    public void Show(IEnumerable<CommonPerk> commonPerks, IEnumerable<PersonalPerk> personalPerks, IImageLoader imageLoader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016406 token=0x6016406 RVA=0x1611880");
    }

    [Token(Token = "0x6016407")]
    [Address(RVA = "0x1611DB0", Offset = "0x16107B0", VA = "0x181611DB0")]
    private void ShowPerk(ISeasonalPerk perk, Transform container, IImageLoader imageLoader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016407 token=0x6016407 RVA=0x1611DB0");
    }

    [Token(Token = "0x6016408")]
    [Address(RVA = "0x16120A0", Offset = "0x1610AA0", VA = "0x1816120A0")]
    private void RecycleViews()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016408 token=0x6016408 RVA=0x16120A0");
    }

    [Token(Token = "0x6016409")]
    [Address(RVA = "0x1612210", Offset = "0x1610C10", VA = "0x181612210")]
    private static void SetSectionActive(GameObject section, Transform container, bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016409 token=0x6016409 RVA=0x1612210");
    }

    [Token(Token = "0x601640A")]
    [Address(RVA = "0x16123B0", Offset = "0x1610DB0", VA = "0x1816123B0", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601640A token=0x601640A RVA=0x16123B0");
    }

    [Token(Token = "0x601640B")]
    [Address(RVA = "0x1612400", Offset = "0x1610E00", VA = "0x181612400")]
    public SeasonalModifiersList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601640B token=0x601640B RVA=0x1612400");
    }
}
