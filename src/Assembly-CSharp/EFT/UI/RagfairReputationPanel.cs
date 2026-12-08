// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.UI.Ragfair;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003A1C")]
public sealed class RagfairReputationPanel : UIElement
{
    [Token(Token = "0x4012C07")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private TextMeshProUGUI _myRagfairRating;

    [Token(Token = "0x4012C08")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private GameObject _positiveReputation;

    [Token(Token = "0x4012C09")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private GameObject _negativeReputation;

    [Token(Token = "0x4012C0A")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private TextMeshProUGUI _myOffersCount;

    [Token(Token = "0x4012C0B")]
    [FieldOffset(Offset = "0x90")]
    private RagFair _ragfair;

    [Token(Token = "0x4012C0C")]
    [FieldOffset(Offset = "0x98")]
    private int _maxCount;

    [Token(Token = "0x6016397")]
    [Address(RVA = "0x1608950", Offset = "0x1607350", VA = "0x181608950")]
    public void UpdateRagfairRating(float rating, bool isRatingGrowing, RagFair ragfair)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016397 token=0x6016397 RVA=0x1608950");
    }

    [Token(Token = "0x6016398")]
    [Address(RVA = "0x1608CA0", Offset = "0x16076A0", VA = "0x181608CA0")]
    public void UpdateMyOffersCount(EViewListType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016398 token=0x6016398 RVA=0x1608CA0");
    }

    [Token(Token = "0x6016399")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public RagfairReputationPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016399 token=0x6016399 RVA=0xBD6320");
    }
}
