// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Quests;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003B7B")]
public sealed class ItemWideView : ItemIconView, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
    [Serializable]
    [Token(Token = "0x2003B7C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4013301")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4013302")]
        [FieldOffset(Offset = "0x8")]
        public static Action<bool, PointerEventData> _003C_003E9__10_0;

        [Token(Token = "0x6016A04")]
        [Address(RVA = "0x169BBC0", Offset = "0x169A5C0", VA = "0x18169BBC0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A04 token=0x6016A04 RVA=0x169BBC0");
        }

        [Token(Token = "0x6016A05")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A05 token=0x6016A05 RVA=0x6C2000");
        }

        [Token(Token = "0x6016A06")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CShow_003Eb__10_0(bool _, PointerEventData _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A06 token=0x6016A06 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x40132F7")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private TMP_Text _name;

    [Token(Token = "0x40132F8")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private TMP_Text _itemTypeName;

    [Token(Token = "0x40132F9")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private Image _unlockRewardIcon;

    [Token(Token = "0x40132FA")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private TradingOfferTooltipArea _tradingOfferTooltipArea;

    [Token(Token = "0x40132FB")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private GameObject _foundInRaid;

    [Token(Token = "0x40132FC")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private Sprite _schemeUnlockSprite;

    [Token(Token = "0x40132FD")]
    [FieldOffset(Offset = "0xD8")]
    private SimpleTooltip _tooltip;

    [Token(Token = "0x40132FE")]
    [FieldOffset(Offset = "0xE0")]
    private ERewardType _rewardType;

    [Token(Token = "0x40132FF")]
    [FieldOffset(Offset = "0xE8")]
    private string _tooltipDescription;

    [Token(Token = "0x4013300")]
    [FieldOffset(Offset = "0xF0")]
    private bool _isTooltipParented;

    [Token(Token = "0x60169FA")]
    [Address(RVA = "0x169A2B0", Offset = "0x1698CB0", VA = "0x18169A2B0")]
    public void Show(QuestReward reward, bool isStartReward)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060169FA token=0x60169FA RVA=0x169A2B0");
    }

    [Token(Token = "0x60169FB")]
    [Address(RVA = "0x169AF80", Offset = "0x1699980", VA = "0x18169AF80")]
    private void SetDescription(QuestReward reward, bool isStartReward)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060169FB token=0x60169FB RVA=0x169AF80");
    }

    [Token(Token = "0x60169FC")]
    [Address(RVA = "0x169B4D0", Offset = "0x1699ED0", VA = "0x18169B4D0")]
    private void SetGeneratedInRaid(bool state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060169FC token=0x60169FC RVA=0x169B4D0");
    }

    [Token(Token = "0x60169FD")]
    [Address(RVA = "0x169B5D0", Offset = "0x1699FD0", VA = "0x18169B5D0")]
    private void SetupTradingOfferTooltip(QuestReward reward)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060169FD token=0x60169FD RVA=0x169B5D0");
    }

    [Token(Token = "0x60169FE")]
    [Address(RVA = "0x169B710", Offset = "0x169A110", VA = "0x18169B710", Slot = "20")]
    protected override void UpdateScale()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060169FE token=0x60169FE RVA=0x169B710");
    }

    [Token(Token = "0x60169FF")]
    [Address(RVA = "0x169B950", Offset = "0x169A350", VA = "0x18169B950")]
    private void TryHideTooltip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060169FF token=0x60169FF RVA=0x169B950");
    }

    [Token(Token = "0x6016A00")]
    [Address(RVA = "0x169BA80", Offset = "0x169A480", VA = "0x18169BA80", Slot = "21")]
    public void OnPointerEnter([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A00 token=0x6016A00 RVA=0x169BA80");
    }

    [Token(Token = "0x6016A01")]
    [Address(RVA = "0x169BBB0", Offset = "0x169A5B0", VA = "0x18169BBB0", Slot = "22")]
    public void OnPointerExit([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A01 token=0x6016A01 RVA=0x169BBB0");
    }

    [Token(Token = "0x6016A02")]
    [Address(RVA = "0x169BBB0", Offset = "0x169A5B0", VA = "0x18169BBB0")]
    public void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A02 token=0x6016A02 RVA=0x169BBB0");
    }

    [Token(Token = "0x6016A03")]
    [Address(RVA = "0x165A930", Offset = "0x1659330", VA = "0x18165A930")]
    public ItemWideView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A03 token=0x6016A03 RVA=0x165A930");
    }
}
