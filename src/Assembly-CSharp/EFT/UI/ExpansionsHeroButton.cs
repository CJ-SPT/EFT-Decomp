// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Expansions;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x200374D")]
public sealed class ExpansionsHeroButton : HeroActionButton<bool>
{
    [Token(Token = "0x4011BAE")]
    [FieldOffset(Offset = "0x160")]
    [SerializeField]
    private readonly Dictionary<bool, HeroActionButtonData> _stateData;

    [Token(Token = "0x4011BAF")]
    [FieldOffset(Offset = "0x168")]
    [SerializeField]
    private GameObject _newFlag;

    [Token(Token = "0x4011BB0")]
    [FieldOffset(Offset = "0x170")]
    [SerializeField]
    private GameObject _freeFlag;

    [Token(Token = "0x4011BB1")]
    [FieldOffset(Offset = "0x178")]
    [SerializeField]
    private GameObject _saleFlag;

    [Token(Token = "0x4011BB2")]
    [FieldOffset(Offset = "0x180")]
    [SerializeField]
    private GameObject _maintenanceFlag;

    [Token(Token = "0x4011BB3")]
    [FieldOffset(Offset = "0x188")]
    [SerializeField]
    private string _disabledTooltipText;

    [Token(Token = "0x4011BB4")]
    [FieldOffset(Offset = "0x190")]
    private ExpansionsPlayerInfo _expansionsInfo;

    [Token(Token = "0x4011BB5")]
    [FieldOffset(Offset = "0x198")]
    private Action _unsubscribeDataUpdated;

    [Token(Token = "0x1700376C")]
    protected override Dictionary<bool, HeroActionButtonData> StateData
    {
        [Token(Token = "0x6015329")]
        [Address(RVA = "0x809700", Offset = "0x808100", VA = "0x180809700", Slot = "32")]
        get
        {
            // Reimplemented token=0x06015329 nativeRVA=0x809700.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._stateData;
        }
    }

    [Token(Token = "0x1700376D")]
    public override bool Interactable
    {
        [Token(Token = "0x601532A")]
        [Address(RVA = "0x1485540", Offset = "0x1483F40", VA = "0x181485540", Slot = "19")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601532A token=0x601532A RVA=0x1485540"); }
        [Token(Token = "0x601532B")]
        [Address(RVA = "0x148D080", Offset = "0x148BA80", VA = "0x18148D080", Slot = "20")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601532B token=0x601532B RVA=0x148D080"); }
    }

    [Token(Token = "0x601532C")]
    [Address(RVA = "0x148D090", Offset = "0x148BA90", VA = "0x18148D090")]
    public void Show(ExpansionsPlayerInfo expansionsInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601532C token=0x601532C RVA=0x148D090");
    }

    [Token(Token = "0x601532D")]
    [Address(RVA = "0x148D300", Offset = "0x148BD00", VA = "0x18148D300", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601532D token=0x601532D RVA=0x148D300");
    }

    [Token(Token = "0x601532E")]
    [Address(RVA = "0x148D3C0", Offset = "0x148BDC0", VA = "0x18148D3C0")]
    private void OnExpansionsDataUpdated()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601532E token=0x601532E RVA=0x148D3C0");
    }

    [Token(Token = "0x601532F")]
    [Address(RVA = "0x148D3C0", Offset = "0x148BDC0", VA = "0x18148D3C0")]
    private void Refresh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601532F token=0x601532F RVA=0x148D3C0");
    }

    [Token(Token = "0x6015330")]
    [Address(RVA = "0x148D400", Offset = "0x148BE00", VA = "0x18148D400", Slot = "33")]
    protected override string GetDescriptionText()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015330 token=0x6015330 RVA=0x148D400");
    }

    [Token(Token = "0x6015331")]
    [Address(RVA = "0x148D460", Offset = "0x148BE60", VA = "0x18148D460")]
    private void ApplyState(bool isAvailable, bool hoverState, bool forced)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015331 token=0x6015331 RVA=0x148D460");
    }

    [Token(Token = "0x6015332")]
    [Address(RVA = "0x148D610", Offset = "0x148C010", VA = "0x18148D610")]
    private void SetNotificationFlags(bool isAvailable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015332 token=0x6015332 RVA=0x148D610");
    }

    [Token(Token = "0x6015333")]
    [Address(RVA = "0x148D730", Offset = "0x148C130", VA = "0x18148D730")]
    private int GetTarcoinsCount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015333 token=0x6015333 RVA=0x148D730");
    }

    [Token(Token = "0x6015334")]
    [Address(RVA = "0x148D750", Offset = "0x148C150", VA = "0x18148D750")]
    private int GetNewOffersCount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015334 token=0x6015334 RVA=0x148D750");
    }

    [Token(Token = "0x6015335")]
    [Address(RVA = "0x148D770", Offset = "0x148C170", VA = "0x18148D770")]
    private int GetFreeOffersCount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015335 token=0x6015335 RVA=0x148D770");
    }

    [Token(Token = "0x6015336")]
    [Address(RVA = "0x148D790", Offset = "0x148C190", VA = "0x18148D790")]
    private int GetSaleOffersCount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015336 token=0x6015336 RVA=0x148D790");
    }

    [Token(Token = "0x6015337")]
    [Address(RVA = "0x148D7B0", Offset = "0x148C1B0", VA = "0x18148D7B0")]
    public ExpansionsHeroButton()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015337 token=0x6015337 RVA=0x148D7B0");
    }

    [Token(Token = "0x6015338")]
    [Address(RVA = "0x148D890", Offset = "0x148C290", VA = "0x18148D890")]
    [CompilerGenerated]
    private void _003CShow_003Eb__13_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015338 token=0x6015338 RVA=0x148D890");
    }
}
