// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.SeasonBP;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;

namespace EFT.UI.Seasons;

[Token(Token = "0x2003FED")]
public sealed class BattlePassUniversalDocumentsHandoverWindow : Window<BattlePassUniversalDocumentsHandoverWindowContext>
{
    [Token(Token = "0x4014BDD")]
    private const string TITLE = "UI/BattlePass/HandoverDocuments";

    [Token(Token = "0x4014BDE")]
    private const string MISSING_DOCUMENTS_DESCRIPTION = "UI/BattlePass/HandoverDocuments/MissingDescription";

    [Token(Token = "0x4014BDF")]
    private const string HANDOVER_DESCRIPTION = "UI/BattlePass/HandoverDocuments/ReplaceDescription";

    [Token(Token = "0x4014BE0")]
    private const string SHOP_DESCRIPTION = "UI/BattlePass/HandoverDocuments/ShopDescription";

    [Token(Token = "0x4014BE1")]
    private const string HANDOVER_BUTTON = "UI/BattlePass/HandoverDocuments/HandoverButton";

    [Token(Token = "0x4014BE2")]
    private const string SHOP_BUTTON = "UI/BattlePass/HandoverDocuments/ShopButton";

    [Token(Token = "0x4014BE3")]
    private const string OWNED_LABEL = "UI/BattlePass/HandoverDocuments/Owned";

    [Token(Token = "0x4014BE4")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private BattlePassRewardHandoverItemListView _missingDocuments;

    [Token(Token = "0x4014BE5")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private BattlePassUniversalItemView _universalDocument;

    [Token(Token = "0x4014BE6")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private TMP_Text _missingDocumentsDescription;

    [Token(Token = "0x4014BE7")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private TMP_Text _description;

    [Token(Token = "0x4014BE8")]
    [FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private DefaultUIButton _handoverButton;

    [Token(Token = "0x4014BE9")]
    [FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private DefaultUIButton _shopButton;

    [Token(Token = "0x4014BEA")]
    [FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private GameObject[] _handoverStateObjects;

    [Token(Token = "0x4014BEB")]
    [FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private GameObject[] _shopStateObjects;

    [Token(Token = "0x17003CDE")]
    protected override bool ShowOnTop
    {
        [Token(Token = "0x60185CE")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "35")]
        get
        {
            // Reimplemented token=0x060185CE nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x60185CF")]
    [Address(RVA = "0x190BE70", Offset = "0x190A870", VA = "0x18190BE70")]
    public BattlePassUniversalDocumentsHandoverWindowContext Show(
        BattlePassController.BattlePassRewardHandover handover,
        BattlePassController controller,
        IImageLoader imageLoader
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060185CF token=0x60185CF RVA=0x190BE70");
    }

    [Token(Token = "0x60185D0")]
    [Address(RVA = "0x190C470", Offset = "0x190AE70", VA = "0x18190C470")]
    private void SetState(EBattlePassUniversalDocumentsHandoverState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060185D0 token=0x60185D0 RVA=0x190C470");
    }

    [Token(Token = "0x60185D1")]
    [Address(RVA = "0x190C660", Offset = "0x190B060", VA = "0x18190C660")]
    private void Handover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060185D1 token=0x60185D1 RVA=0x190C660");
    }

    [Token(Token = "0x60185D2")]
    [Address(RVA = "0x190C6B0", Offset = "0x190B0B0", VA = "0x18190C6B0")]
    private void OpenShop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060185D2 token=0x60185D2 RVA=0x190C6B0");
    }

    [Token(Token = "0x60185D3")]
    [Address(RVA = "0x190C700", Offset = "0x190B100", VA = "0x18190C700")]
    public BattlePassUniversalDocumentsHandoverWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060185D3 token=0x60185D3 RVA=0x190C700");
    }
}
