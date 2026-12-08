// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Comfort.Common;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.UI.Ragfair;

[Token(Token = "0x200402B")]
public sealed class OfferIdContextInteractions : ContextInteractions<OfferIdContextInteractions.EOfferIdContextInteraction>
{
    [Token(Token = "0x200402C")]
    public enum EOfferIdContextInteraction
    {
        [Token(Token = "0x4014D46")]
        CopyId,

        [Token(Token = "0x4014D47")]
        PasteId,

        [Token(Token = "0x4014D48")]
        ReportOffer,
    }

    [Token(Token = "0x4014D40")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly Dictionary<EOfferIdContextInteraction, string> _customNames;

    [Token(Token = "0x4014D41")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private readonly Action _closeAction;

    [Token(Token = "0x4014D42")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    [CanBeNull]
    private readonly Action _pasteAction;

    [Token(Token = "0x4014D43")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [CanBeNull]
    private readonly RagFair _ragfair;

    [Token(Token = "0x4014D44")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    [CanBeNull]
    private readonly Offer _offer;

    [Token(Token = "0x17003D22")]
    public override bool HasIcons
    {
        [Token(Token = "0x601878B")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "8")]
        get
        {
            // Reimplemented token=0x0601878B nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17003D23")]
    public override Dictionary<EOfferIdContextInteraction, string> CustomNames
    {
        [Token(Token = "0x601878C")]
        [Address(RVA = "0x1933980", Offset = "0x1932380", VA = "0x181933980", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601878C token=0x601878C RVA=0x1933980"); }
    }

    [Token(Token = "0x601878D")]
    [Address(RVA = "0x19339E0", Offset = "0x19323E0", VA = "0x1819339E0")]
    public OfferIdContextInteractions(Action closeAction, [Optional] Offer offer, [Optional] RagFair ragfair, [Optional] Action pasteAction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601878D token=0x601878D RVA=0x19339E0");
    }

    [Token(Token = "0x601878E")]
    [Address(RVA = "0x1933BB0", Offset = "0x19325B0", VA = "0x181933BB0", Slot = "10")]
    protected override void ExecuteInteractionInternal(EOfferIdContextInteraction interaction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601878E token=0x601878E RVA=0x1933BB0");
    }

    [Token(Token = "0x601878F")]
    [Address(RVA = "0x1933E60", Offset = "0x1932860", VA = "0x181933E60", Slot = "11")]
    public override bool IsActive(EOfferIdContextInteraction button)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601878F token=0x601878F RVA=0x1933E60");
    }

    [Token(Token = "0x6018790")]
    [Address(RVA = "0x1933F40", Offset = "0x1932940", VA = "0x181933F40", Slot = "12")]
    public override IResult IsInteractive(EOfferIdContextInteraction button)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018790 token=0x6018790 RVA=0x1933F40");
    }

    [Token(Token = "0x6018791")]
    [Address(RVA = "0x1933FA0", Offset = "0x19329A0", VA = "0x181933FA0")]
    private void CopyId()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018791 token=0x6018791 RVA=0x1933FA0");
    }

    [Token(Token = "0x6018792")]
    [Address(RVA = "0x1934050", Offset = "0x1932A50", VA = "0x181934050")]
    private void PasteId()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018792 token=0x6018792 RVA=0x1934050");
    }

    [Token(Token = "0x6018793")]
    [Address(RVA = "0x19340A0", Offset = "0x1932AA0", VA = "0x1819340A0")]
    private void ReportOffer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018793 token=0x6018793 RVA=0x19340A0");
    }

    [Token(Token = "0x6018794")]
    [Address(RVA = "0x1934210", Offset = "0x1932C10", VA = "0x181934210")]
    private void HandleFailedResultAsWarning(IResult result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018794 token=0x6018794 RVA=0x1934210");
    }

    [Token(Token = "0x6018795")]
    [Address(RVA = "0x1934300", Offset = "0x1932D00", VA = "0x181934300")]
    static OfferIdContextInteractions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018795 token=0x6018795 RVA=0x1934300");
    }
}
