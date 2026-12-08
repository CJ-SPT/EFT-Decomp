// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Diz.Binding;
using Il2CppDummyDll;

namespace EFT.SeasonBP;

[Token(Token = "0x2002417")]
public sealed class BattlePass : IDisposable
{
    [Token(Token = "0x400CCCE")]
    [FieldOffset(Offset = "0x10")]
    private readonly BindableEvent<BattlePassReward> _onRewardClaimed;

    [Token(Token = "0x400CCCF")]
    [FieldOffset(Offset = "0x18")]
    public readonly MongoID Id;

    [Token(Token = "0x400CCD0")]
    [FieldOffset(Offset = "0x30")]
    public readonly int ExchangeRateDocuments;

    [Token(Token = "0x400CCD1")]
    [FieldOffset(Offset = "0x38")]
    public readonly IReadOnlyList<BattlePassDocumentScheme> Documents;

    [Token(Token = "0x400CCD2")]
    [FieldOffset(Offset = "0x40")]
    public readonly BattlePassItemExchangeSettings ItemExchangeSettings;

    [Token(Token = "0x400CCD3")]
    [FieldOffset(Offset = "0x48")]
    public readonly BattlePassDocumentLimitSettings DocumentLimits;

    [Token(Token = "0x400CCD4")]
    [FieldOffset(Offset = "0x50")]
    private readonly List<BattlePassPage> _pages;

    [Token(Token = "0x400CCD5")]
    [FieldOffset(Offset = "0x58")]
    public readonly Profile.BattlePassDocumentLimitData Limit;

    [Token(Token = "0x400CCD6")]
    [FieldOffset(Offset = "0x60")]
    private readonly CompositeDisposable _unsubscriber;

    [Token(Token = "0x170020D3")]
    public IBindableEvent<BattlePassReward> OnRewardClaimed
    {
        [Token(Token = "0x600E408")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E408 token=0x600E408 RVA=0x747140"); }
    }

    [Token(Token = "0x170020D4")]
    public IReadOnlyList<IBattlePassPage> Pages
    {
        [Token(Token = "0x600E409")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E409 token=0x600E409 RVA=0x7226E0"); }
    }

    [Token(Token = "0x600E40A")]
    [Address(RVA = "0xCA2170", Offset = "0xCA0B70", VA = "0x180CA2170")]
    public BattlePass(BattlePassData template, BattlePassProgressData progressData, Profile.BattlePassDocumentLimitData limit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E40A token=0x600E40A RVA=0xCA2170");
    }

    [Token(Token = "0x600E40B")]
    [Address(RVA = "0xCA2AF0", Offset = "0xCA14F0", VA = "0x180CA2AF0", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E40B token=0x600E40B RVA=0xCA2AF0");
    }
}
