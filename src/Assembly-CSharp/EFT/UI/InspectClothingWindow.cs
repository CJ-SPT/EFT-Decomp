// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Diz.LanguageExtensions;
using EFT.Customization;
using EFT.InventoryLogic;
using EFT.Utilities;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x20037DA")]
public sealed class InspectClothingWindow : Window<DialogWindowContext>
{
    [Token(Token = "0x4011F92")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private PlayerModelView _modelView;

    [Token(Token = "0x4011F93")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private TransformClampedTranslateController _cameraMove;

    [Token(Token = "0x4011F94")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private XCoordRotation _rotator;

    [Token(Token = "0x4011F95")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private DragTrigger _dragTrigger;

    [Token(Token = "0x4011F96")]
    [FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private Image _bearIcon;

    [Token(Token = "0x4011F97")]
    [FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private Image _usecIcon;

    [Token(Token = "0x4011F98")]
    [FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private GameObject _lockedIcon;

    [Token(Token = "0x4011F99")]
    [FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private TMP_Text _description;

    [Token(Token = "0x4011F9A")]
    [FieldOffset(Offset = "0x100")]
    [SerializeField]
    private Color _activeSideColor;

    [Token(Token = "0x4011F9B")]
    [FieldOffset(Offset = "0x110")]
    [SerializeField]
    private Color _inactiveSideColor;

    [Token(Token = "0x4011F9C")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Dictionary<EAreaType, CompoundItem> _fakeHideoutAreaStashes;

    [Token(Token = "0x4011F9D")]
    [FieldOffset(Offset = "0x8")]
    private static readonly Dictionary<EBoundItem, MongoID> _fakeFastAccess;

    [Token(Token = "0x4011F9E")]
    [FieldOffset(Offset = "0x10")]
    private static readonly Dictionary<MongoID, int> _fakeDiscardLimits;

    [Token(Token = "0x4011F9F")]
    [FieldOffset(Offset = "0x18")]
    private static readonly List<MongoID> _fakeFavoriteItems;

    [Token(Token = "0x4011FA0")]
    [FieldOffset(Offset = "0x20")]
    private static readonly List<Error> _fakeDeserializationErrors;

    [Token(Token = "0x6015696")]
    [Address(RVA = "0x14D1CB0", Offset = "0x14D06B0", VA = "0x1814D1CB0")]
    public DialogWindowContext Show(
        CustomizationSuite suite,
        Profile profile,
        InventoryController inventoryController,
        EClothingViewType viewType
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015696 token=0x6015696 RVA=0x14D1CB0");
    }

    [Token(Token = "0x6015697")]
    [Address(RVA = "0x14D2480", Offset = "0x14D0E80", VA = "0x1814D2480")]
    private void DragHandler(PointerEventData pointerData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015697 token=0x6015697 RVA=0x14D2480");
    }

    [Token(Token = "0x6015698")]
    [Address(RVA = "0x14D24C0", Offset = "0x14D0EC0", VA = "0x1814D24C0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015698 token=0x6015698 RVA=0x14D24C0");
    }

    [Token(Token = "0x6015699")]
    [Address(RVA = "0x14D26B0", Offset = "0x14D10B0", VA = "0x1814D26B0")]
    public InspectClothingWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015699 token=0x6015699 RVA=0x14D26B0");
    }

    [Token(Token = "0x601569A")]
    [Address(RVA = "0x14D2710", Offset = "0x14D1110", VA = "0x1814D2710")]
    static InspectClothingWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601569A token=0x601569A RVA=0x14D2710");
    }

    [Token(Token = "0x601569B")]
    [Address(RVA = "0x14D2AD0", Offset = "0x14D14D0", VA = "0x1814D2AD0")]
    [CompilerGenerated]
    private void _003CShow_003Eg__InitDragTrigger_007C15_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601569B token=0x601569B RVA=0x14D2AD0");
    }

    [Token(Token = "0x601569C")]
    [Address(RVA = "0x14D2C70", Offset = "0x14D1670", VA = "0x1814D2C70")]
    [CompilerGenerated]
    private void _003CShow_003Eb__15_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601569C token=0x601569C RVA=0x14D2C70");
    }
}
