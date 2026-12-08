// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.SeasonalPerks;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x20037B3")]
public sealed class SeasonalPersonalPerksConfirmationWindow : DialogWindow<DialogWindowContext>
{
    [Token(Token = "0x4011EA3")]
    private const int SMALL_WINDOW_MAX_PERKS = 5;

    [Token(Token = "0x4011EA4")]
    private const float SMALL_WINDOW_HEIGHT = 546f;

    [Token(Token = "0x4011EA5")]
    private const float LARGE_WINDOW_HEIGHT = 800f;

    [Token(Token = "0x4011EA6")]
    private const string POSITIVE_HEADER = "Perks/Season/Personal/Confirm/Positive{0}";

    [Token(Token = "0x4011EA7")]
    private const string NEGATIVE_HEADER = "Perks/Season/Personal/Confirm/Negative{0}";

    [Token(Token = "0x4011EA8")]
    private const string EMPTY_MESSAGE = "Perks/Season/Personal/Confirm/Empty";

    [Token(Token = "0x4011EA9")]
    private const string ACCEPT_BUTTON = "Perks/Season/Personal/Confirm/Accept";

    [Token(Token = "0x4011EAA")]
    private const string CANCEL_BUTTON = "Perks/Season/Personal/Confirm/Cancel";

    [Token(Token = "0x4011EAB")]
    [FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private TextMeshProUGUI _description;

    [Token(Token = "0x4011EAC")]
    [FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private GameObject _emptyState;

    [Token(Token = "0x4011EAD")]
    [FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private TextMeshProUGUI _emptyMessage;

    [Token(Token = "0x4011EAE")]
    [FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private GameObject _positiveGroup;

    [Token(Token = "0x4011EAF")]
    [FieldOffset(Offset = "0x100")]
    [SerializeField]
    private TextMeshProUGUI _positiveHeader;

    [Token(Token = "0x4011EB0")]
    [FieldOffset(Offset = "0x108")]
    [SerializeField]
    private Transform _positiveContainer;

    [Token(Token = "0x4011EB1")]
    [FieldOffset(Offset = "0x110")]
    [SerializeField]
    private GameObject _negativeGroup;

    [Token(Token = "0x4011EB2")]
    [FieldOffset(Offset = "0x118")]
    [SerializeField]
    private TextMeshProUGUI _negativeHeader;

    [Token(Token = "0x4011EB3")]
    [FieldOffset(Offset = "0x120")]
    [SerializeField]
    private Transform _negativeContainer;

    [Token(Token = "0x4011EB4")]
    [FieldOffset(Offset = "0x128")]
    [SerializeField]
    private SeasonalPersonalPerkConfirmationRow _rowTemplate;

    [Token(Token = "0x4011EB5")]
    [FieldOffset(Offset = "0x130")]
    private UiElementPool<SeasonalPersonalPerkConfirmationRow> _positiveRows;

    [Token(Token = "0x4011EB6")]
    [FieldOffset(Offset = "0x138")]
    private UiElementPool<SeasonalPersonalPerkConfirmationRow> _negativeRows;

    [Token(Token = "0x170037C9")]
    protected override bool DragEnabled
    {
        [Token(Token = "0x60155D0")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "33")]
        get
        {
            // Reimplemented token=0x060155D0 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x60155D1")]
    [Address(RVA = "0x14C0490", Offset = "0x14BEE90", VA = "0x1814C0490")]
    public DialogWindowContext Show(
        string title,
        string description,
        IReadOnlyCollection<PersonalPerk> selectedPerks,
        IImageLoader imageLoader
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155D1 token=0x60155D1 RVA=0x14C0490");
    }

    [Token(Token = "0x60155D2")]
    [Address(RVA = "0x14C0C90", Offset = "0x14BF690", VA = "0x1814C0C90")]
    private static void SetGroup(GameObject group, TextMeshProUGUI header, int count, string localizationKey)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155D2 token=0x60155D2 RVA=0x14C0C90");
    }

    [Token(Token = "0x60155D3")]
    [Address(RVA = "0x14C0D80", Offset = "0x14BF780", VA = "0x1814C0D80", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155D3 token=0x60155D3 RVA=0x14C0D80");
    }

    [Token(Token = "0x60155D4")]
    [Address(RVA = "0x14C0E60", Offset = "0x14BF860", VA = "0x1814C0E60")]
    public SeasonalPersonalPerksConfirmationWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155D4 token=0x60155D4 RVA=0x14C0E60");
    }
}
