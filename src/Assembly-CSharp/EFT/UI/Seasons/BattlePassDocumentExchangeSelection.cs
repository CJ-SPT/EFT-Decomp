// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.SeasonBP;
using Il2CppDummyDll;

namespace EFT.UI.Seasons;

[Token(Token = "0x2003FB6")]
public readonly struct BattlePassDocumentExchangeSelection
{
    [Token(Token = "0x4014AB5")]
    [FieldOffset(Offset = "0x0")]
    public readonly IEnumerable<BattlePassDocumentScheme> SourceDocuments;

    [Token(Token = "0x4014AB6")]
    [FieldOffset(Offset = "0x8")]
    public readonly BattlePassDocumentScheme TargetDocument;

    [Token(Token = "0x4014AB7")]
    [FieldOffset(Offset = "0x10")]
    public readonly EBattlePassExchangeMode ExchangeMode;

    [Token(Token = "0x60184E4")]
    [Address(RVA = "0x18F02E0", Offset = "0x18EECE0", VA = "0x1818F02E0")]
    public BattlePassDocumentExchangeSelection(
        IReadOnlyCollection<BattlePassDocumentScheme> sourceDocuments,
        BattlePassDocumentScheme targetDocument,
        EBattlePassExchangeMode exchangeMode
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184E4 token=0x60184E4 RVA=0x18F02E0");
    }
}
