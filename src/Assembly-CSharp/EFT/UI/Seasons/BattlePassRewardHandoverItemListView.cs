// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.SeasonBP;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI.Seasons;

[Token(Token = "0x2003FD5")]
public sealed class BattlePassRewardHandoverItemListView : UIElement
{
    [Token(Token = "0x4014B72")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private BattlePassRewardRequirementItemView _itemViewTemplate;

    [Token(Token = "0x4014B73")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private RectTransform _itemsContainer;

    [Token(Token = "0x4014B74")]
    [FieldOffset(Offset = "0x80")]
    private UiElementPool<BattlePassRewardRequirementItemView> _itemViews;

    [Token(Token = "0x6018579")]
    [Address(RVA = "0x1903500", Offset = "0x1901F00", VA = "0x181903500")]
    public void Show(
        IReadOnlyCollection<BattlePassController.BattlePassRewardDocumentHandover> documents,
        BattlePassController controller,
        IImageLoader imageLoader
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018579 token=0x6018579 RVA=0x1903500");
    }

    [Token(Token = "0x601857A")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public BattlePassRewardHandoverItemListView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601857A token=0x601857A RVA=0xBD6320");
    }
}
