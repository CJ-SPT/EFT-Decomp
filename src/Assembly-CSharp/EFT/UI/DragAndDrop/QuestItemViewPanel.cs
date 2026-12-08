// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT.InventoryLogic;
using EFT.Quests;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.DragAndDrop;

[Token(Token = "0x2003EFF")]
public sealed class QuestItemViewPanel : UIElement
{
    [Token(Token = "0x2003F00")]
    private enum EPanelViewType
    {
        [Token(Token = "0x401464D")]
        None,

        [Token(Token = "0x401464E")]
        Quest,

        [Token(Token = "0x401464F")]
        QuestFoundInRaid,

        [Token(Token = "0x4014650")]
        FoundInRaid,
    }

    [Token(Token = "0x401463D")]
    private const string FOUND_IN_RAID_DESCRIPTION = "Item found in raid";

    [Token(Token = "0x401463E")]
    private const string QUEST_ITEM = "QUEST ITEM";

    [Token(Token = "0x401463F")]
    private const string RELATED_QUEST_ITEM_DESCRIPTION = "Item is related to an active {0} quest";

    [Token(Token = "0x4014640")]
    private const string ITEM_FITS_QUEST_DESCRIPTION = "Item fits the active {0} quest requirements";

    [Token(Token = "0x4014641")]
    private const string FOUND_QUEST_ITEM_DESCRIPTION = "Item that has been found in raid for the {0} quest";

    [Token(Token = "0x4014642")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Image _questIconImage;

    [Token(Token = "0x4014643")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Sprite _questItemSprite;

    [Token(Token = "0x4014644")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Sprite _foundInRaidSprite;

    [Token(Token = "0x4014645")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private TextMeshProUGUI _questItemLabel;

    [Token(Token = "0x4014646")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [CanBeNull]
    private SimpleTooltip _tooltip;

    [Token(Token = "0x4014647")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private string _tooltipDescription;

    [Token(Token = "0x4014648")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private Quest _tooltipQuest;

    [Token(Token = "0x4014649")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private string _tooltipText;

    [Token(Token = "0x401464A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private bool _tooltipShown;

    [Token(Token = "0x401464B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private Action _showItemTooltip;

    [Token(Token = "0x6018065")]
    [Address(RVA = "0x18737B0", Offset = "0x18721B0", VA = "0x1818737B0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018065 token=0x6018065 RVA=0x18737B0");
    }

    [Token(Token = "0x6018066")]
    [Address(RVA = "0x18738B0", Offset = "0x18722B0", VA = "0x1818738B0")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018066 token=0x6018066 RVA=0x18738B0");
    }

    [Token(Token = "0x6018067")]
    [Address(RVA = "0x1873900", Offset = "0x1872300", VA = "0x181873900", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018067 token=0x6018067 RVA=0x1873900");
    }

    [Token(Token = "0x6018068")]
    [Address(RVA = "0x18739D0", Offset = "0x18723D0", VA = "0x1818739D0")]
    public void Show(QuestController questController, Item item, [CanBeNull] SimpleTooltip tooltip, [Optional] Action showItemTooltip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018068 token=0x6018068 RVA=0x18739D0");
    }

    [Token(Token = "0x6018069")]
    [Address(RVA = "0x18738B0", Offset = "0x18722B0", VA = "0x1818738B0")]
    private void CloseTooltip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018069 token=0x6018069 RVA=0x18738B0");
    }

    [Token(Token = "0x601806A")]
    [Address(RVA = "0x1873F10", Offset = "0x1872910", VA = "0x181873F10")]
    private EPanelViewType PanelType(QuestController questController, Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601806A token=0x601806A RVA=0x1873F10");
    }

    [Token(Token = "0x601806B")]
    [Address(RVA = "0x1874240", Offset = "0x1872C40", VA = "0x181874240")]
    private string GetTooltipText()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601806B token=0x601806B RVA=0x1874240");
    }

    [Token(Token = "0x601806C")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public QuestItemViewPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601806C token=0x601806C RVA=0xBD6320");
    }

    [Token(Token = "0x601806D")]
    [Address(RVA = "0x1874380", Offset = "0x1872D80", VA = "0x181874380")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__16_0(PointerEventData arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601806D token=0x601806D RVA=0x1874380");
    }

    [Token(Token = "0x601806E")]
    [Address(RVA = "0x18745F0", Offset = "0x1872FF0", VA = "0x1818745F0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__16_1(PointerEventData arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601806E token=0x601806E RVA=0x18745F0");
    }
}
