// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Dialogs;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003D04")]
[UsedImplicitly]
public class TraderDialogWindow : UIElement
{
    [Token(Token = "0x2003D05")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass21_0
    {
        [Token(Token = "0x4013B4C")]
        [FieldOffset(Offset = "0x10")]
        public ClientDialogController clientDialogController;

        [Token(Token = "0x4013B4D")]
        [FieldOffset(Offset = "0x18")]
        public TraderDialogWindow _003C_003E4__this;

        [Token(Token = "0x601731F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass21_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601731F token=0x601731F RVA=0x6C2000");
        }

        [Token(Token = "0x6017320")]
        [Address(RVA = "0x1786320", Offset = "0x1784D20", VA = "0x181786320")]
        internal void _003CShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017320 token=0x6017320 RVA=0x1786320");
        }
    }

    [Token(Token = "0x4013B39")]
    private const string NEXT_PAGE_LOCALE_KEY = "Trading/Dialog/NextPage";

    [Token(Token = "0x4013B3A")]
    private const string BACK_PAGE_LOCALE_KEY = "Trading/Dialog/BackPage";

    [Token(Token = "0x4013B3B")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private TraderDialogHistoryView _dialogHistoryView;

    [Token(Token = "0x4013B3C")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    protected ToggleButton _historyButton;

    [Token(Token = "0x4013B3D")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private TraderDialogWindowOptionRow _dialogRow;

    [Token(Token = "0x4013B3E")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    protected TextMeshProUGUI _traderText;

    [Token(Token = "0x4013B3F")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    protected TextMeshProUGUI _traderName;

    [Token(Token = "0x4013B40")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    protected Image _linesIcon;

    [Token(Token = "0x4013B41")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private RectTransform _linesContainer;

    [Token(Token = "0x4013B42")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    protected CanvasGroup _optionsCanvasGroup;

    [Token(Token = "0x4013B43")]
    [FieldOffset(Offset = "0xB0")]
    protected ClientDialogController dialogController;

    [Token(Token = "0x4013B44")]
    [FieldOffset(Offset = "0xB8")]
    protected readonly CompositeDisposable stateDisposable;

    [Token(Token = "0x4013B45")]
    [FieldOffset(Offset = "0xC0")]
    protected readonly List<TraderDialogWindowOptionRow> rowsSpawned;

    [Token(Token = "0x4013B46")]
    [FieldOffset(Offset = "0xC8")]
    protected MongoID? lastNpcId;

    [Token(Token = "0x4013B47")]
    [FieldOffset(Offset = "0xE8")]
    protected Dictionary<MongoID, Profile.TraderInfo> traderInfos;

    [Token(Token = "0x4013B48")]
    [FieldOffset(Offset = "0xF0")]
    protected MongoID mainTraderId;

    [Token(Token = "0x4013B49")]
    [FieldOffset(Offset = "0x108")]
    private bool _hasAnimator;

    [Token(Token = "0x4013B4A")]
    [FieldOffset(Offset = "0x10C")]
    private int _currentPageIndex;

    [Token(Token = "0x4013B4B")]
    [FieldOffset(Offset = "0x110")]
    private BaseTraderDialog _lastDialog;

    [Token(Token = "0x17003ACB")]
    private int LinesOnPage
    {
        [Token(Token = "0x601730F")]
        [Address(RVA = "0x1784230", Offset = "0x1782C30", VA = "0x181784230")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601730F token=0x601730F RVA=0x1784230"); }
    }

    [Token(Token = "0x6017310")]
    [Address(RVA = "0x17842B0", Offset = "0x1782CB0", VA = "0x1817842B0")]
    public void Show(
        ClientDialogController clientDialogController,
        MongoID traderId,
        Dictionary<MongoID, Profile.TraderInfo> profileTraderInfos,
        bool hasAnimator = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017310 token=0x6017310 RVA=0x17842B0");
    }

    [Token(Token = "0x6017311")]
    [Address(RVA = "0x1784C00", Offset = "0x1783600", VA = "0x181784C00")]
    protected void HideHistory()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017311 token=0x6017311 RVA=0x1784C00");
    }

    [Token(Token = "0x6017312")]
    [Address(RVA = "0x1784C60", Offset = "0x1783660", VA = "0x181784C60")]
    private void ToggleHistory(bool isActive)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017312 token=0x6017312 RVA=0x1784C60");
    }

    [Token(Token = "0x6017313")]
    [Address(RVA = "0x1784CC0", Offset = "0x17836C0", VA = "0x181784CC0", Slot = "19")]
    protected virtual void SetHidePlayerChoices(bool isHidden)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017313 token=0x6017313 RVA=0x1784CC0");
    }

    [Token(Token = "0x6017314")]
    [Address(RVA = "0x1784D10", Offset = "0x1783710", VA = "0x181784D10", Slot = "20")]
    protected virtual void Redraw(BaseTraderDialog dialog)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017314 token=0x6017314 RVA=0x1784D10");
    }

    [Token(Token = "0x6017315")]
    [Address(RVA = "0x17853C0", Offset = "0x1783DC0", VA = "0x1817853C0", Slot = "21")]
    protected virtual void AssemblePlayerRows(BaseTraderDialog dialog)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017315 token=0x6017315 RVA=0x17853C0");
    }

    [Token(Token = "0x6017316")]
    [Address(RVA = "0x1785620", Offset = "0x1784020", VA = "0x181785620")]
    protected TraderDialogWindowOptionRow AddLine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017316 token=0x6017316 RVA=0x1785620");
    }

    [Token(Token = "0x6017317")]
    [Address(RVA = "0x1785730", Offset = "0x1784130", VA = "0x181785730")]
    private void Block(bool block)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017317 token=0x6017317 RVA=0x1785730");
    }

    [Token(Token = "0x6017318")]
    [Address(RVA = "0x17857E0", Offset = "0x17841E0", VA = "0x1817857E0")]
    private void RebuildCurrentPage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017318 token=0x6017318 RVA=0x17857E0");
    }

    [Token(Token = "0x6017319")]
    [Address(RVA = "0x17858C0", Offset = "0x17842C0", VA = "0x1817858C0")]
    private int RenderLines(IReadOnlyCollection<BaseTraderDialogLine> lines, int linesReady)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017319 token=0x6017319 RVA=0x17858C0");
    }

    [Token(Token = "0x601731A")]
    [Address(RVA = "0x1785B60", Offset = "0x1784560", VA = "0x181785B60")]
    private int RenderPaginatedLines(IReadOnlyCollection<BaseTraderDialogLine> playerLines, int linesReady)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601731A token=0x601731A RVA=0x1785B60");
    }

    [Token(Token = "0x601731B")]
    [Address(RVA = "0x1786070", Offset = "0x1784A70", VA = "0x181786070")]
    private void HideUnusedRows(int usedCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601731B token=0x601731B RVA=0x1786070");
    }

    [Token(Token = "0x601731C")]
    [Address(RVA = "0x1786150", Offset = "0x1784B50", VA = "0x181786150")]
    public TraderDialogWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601731C token=0x601731C RVA=0x1786150");
    }

    [Token(Token = "0x601731D")]
    [Address(RVA = "0x1786300", Offset = "0x1784D00", VA = "0x181786300")]
    [CompilerGenerated]
    private void _003CRenderPaginatedLines_003Eb__31_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601731D token=0x601731D RVA=0x1786300");
    }

    [Token(Token = "0x601731E")]
    [Address(RVA = "0x1786310", Offset = "0x1784D10", VA = "0x181786310")]
    [CompilerGenerated]
    private void _003CRenderPaginatedLines_003Eb__31_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601731E token=0x601731E RVA=0x1786310");
    }
}
