// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Achievements;
using EFT.HealthSystem;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.Quests;
using EFT.Trading;
using EFT.UI.Screens;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003B68")]
public sealed class MerchantsList : UIScreen
{
    [Token(Token = "0x2003B69")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass14_0
    {
        [Token(Token = "0x40132B2")]
        [FieldOffset(Offset = "0x10")]
        public Trader trader;

        [Token(Token = "0x40132B3")]
        [FieldOffset(Offset = "0x18")]
        public MerchantsList _003C_003E4__this;

        [Token(Token = "0x6016990")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass14_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016990 token=0x6016990 RVA=0x6C2000");
        }

        [Token(Token = "0x6016991")]
        [Address(RVA = "0x16931C0", Offset = "0x1691BC0", VA = "0x1816931C0")]
        internal void _003CShow_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016991 token=0x6016991 RVA=0x16931C0");
        }
    }

    [Token(Token = "0x40132A6")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private RectTransform _tradersContainer;

    [Token(Token = "0x40132A7")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private TraderTooltip _tooltip;

    [Token(Token = "0x40132A8")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private TraderPanel _traderPanelTemplate;

    [Token(Token = "0x40132A9")]
    [FieldOffset(Offset = "0xA8")]
    private Trader _currentTrader;

    [Token(Token = "0x40132AA")]
    [FieldOffset(Offset = "0xB0")]
    private QuestController _questController;

    [Token(Token = "0x40132AB")]
    [FieldOffset(Offset = "0xB8")]
    private AchievementsController _achievementsController;

    [Token(Token = "0x40132AC")]
    [FieldOffset(Offset = "0xC0")]
    private InventoryController _inventoryController;

    [Token(Token = "0x40132AD")]
    [FieldOffset(Offset = "0xC8")]
    private IHealthController _healthController;

    [Token(Token = "0x40132AE")]
    [FieldOffset(Offset = "0xD0")]
    private Profile _profile;

    [Token(Token = "0x40132AF")]
    [FieldOffset(Offset = "0xD8")]
    private IEftSession _session;

    [Token(Token = "0x40132B0")]
    [FieldOffset(Offset = "0xE0")]
    private List<Trader> _tradersList;

    [Token(Token = "0x40132B1")]
    [FieldOffset(Offset = "0xE8")]
    [CompilerGenerated]
    private Action<Trader> m_TraderSelectedEvent;

    [Token(Token = "0x14000488")]
    public event Action<Trader> TraderSelectedEvent
    {
        [Token(Token = "0x6016988")]
        [Address(RVA = "0x16925D0", Offset = "0x1690FD0", VA = "0x1816925D0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016988 token=0x6016988 RVA=0x16925D0"); }
        [Token(Token = "0x6016989")]
        [Address(RVA = "0x16926F0", Offset = "0x16910F0", VA = "0x1816926F0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016989 token=0x6016989 RVA=0x16926F0"); }
    }

    [Token(Token = "0x601698A")]
    [Address(RVA = "0x1692810", Offset = "0x1691210", VA = "0x181692810")]
    public void Show(
        IEnumerable<Trader> tradersList,
        QuestController questController,
        AchievementsController achievementsController,
        InventoryController inventoryController,
        IHealthController healthController,
        IEftSession session,
        Profile profile
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601698A token=0x601698A RVA=0x1692810");
    }

    [Token(Token = "0x601698B")]
    [Address(RVA = "0x1692C80", Offset = "0x1691680", VA = "0x181692C80")]
    private void ShowTrader(Trader trader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601698B token=0x601698B RVA=0x1692C80");
    }

    [Token(Token = "0x601698C")]
    [Address(RVA = "0x1692D00", Offset = "0x1691700", VA = "0x181692D00", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601698C token=0x601698C RVA=0x1692D00");
    }

    [Token(Token = "0x601698D")]
    [Address(RVA = "0x1692DE0", Offset = "0x16917E0", VA = "0x181692DE0", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601698D token=0x601698D RVA=0x1692DE0");
    }

    [Token(Token = "0x601698E")]
    [Address(RVA = "0xDC8C00", Offset = "0xDC7600", VA = "0x180DC8C00")]
    public MerchantsList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601698E token=0x601698E RVA=0xDC8C00");
    }

    [Token(Token = "0x601698F")]
    [Address(RVA = "0x1692F60", Offset = "0x1691960", VA = "0x181692F60")]
    [CompilerGenerated]
    private void _003CShow_003Eb__14_0(Trader trader, TraderPanel traderPanel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601698F token=0x601698F RVA=0x1692F60");
    }
}
