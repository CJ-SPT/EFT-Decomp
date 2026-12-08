// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Customization;
using EFT.InventoryLogic;
using EFT.Prestige;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x2003A22")]
public sealed class RewardDetailsActionState : IDisposable
{
    [Token(Token = "0x4012C28")]
    [FieldOffset(Offset = "0x10")]
    private readonly ItemContext _itemContext;

    [Token(Token = "0x4012C29")]
    [FieldOffset(Offset = "0x18")]
    private readonly VoicePreviewSpeaker _voicePreviewSpeaker;

    [Token(Token = "0x4012C2A")]
    [FieldOffset(Offset = "0x20")]
    private readonly string _soundToPlay;

    [Token(Token = "0x4012C2B")]
    [FieldOffset(Offset = "0x28")]
    private readonly CustomizationSuite _suiteToShow;

    [Token(Token = "0x4012C2C")]
    [FieldOffset(Offset = "0x30")]
    private readonly PrestigeReward _reward;

    [Token(Token = "0x17003963")]
    public bool HasItemInfoAction
    {
        [Token(Token = "0x60163C3")]
        [Address(RVA = "0x160AA00", Offset = "0x1609400", VA = "0x18160AA00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163C3 token=0x60163C3 RVA=0x160AA00"); }
    }

    [Token(Token = "0x17003964")]
    public bool HasSoundAction
    {
        [Token(Token = "0x60163C4")]
        [Address(RVA = "0x160AA20", Offset = "0x1609420", VA = "0x18160AA20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163C4 token=0x60163C4 RVA=0x160AA20"); }
    }

    [Token(Token = "0x17003965")]
    public bool HasAnimationAction
    {
        [Token(Token = "0x60163C5")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680")]
        get
        {
            // Reimplemented token=0x060163C5 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17003966")]
    public bool HasTradingOfferAction
    {
        [Token(Token = "0x60163C6")]
        [Address(RVA = "0x160AA40", Offset = "0x1609440", VA = "0x18160AA40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163C6 token=0x60163C6 RVA=0x160AA40"); }
    }

    [Token(Token = "0x17003967")]
    public bool HasCraftAction
    {
        [Token(Token = "0x60163C7")]
        [Address(RVA = "0x160AA70", Offset = "0x1609470", VA = "0x18160AA70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163C7 token=0x60163C7 RVA=0x160AA70"); }
    }

    [Token(Token = "0x17003968")]
    public bool HasUnmetTradingOfferLoyalty
    {
        [Token(Token = "0x60163C8")]
        [Address(RVA = "0x160AA90", Offset = "0x1609490", VA = "0x18160AA90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163C8 token=0x60163C8 RVA=0x160AA90"); }
    }

    [Token(Token = "0x60163C9")]
    [Address(RVA = "0x160AC50", Offset = "0x1609650", VA = "0x18160AC50")]
    public RewardDetailsActionState(PrestigeReward reward)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163C9 token=0x60163C9 RVA=0x160AC50");
    }

    [Token(Token = "0x60163CA")]
    [Address(RVA = "0x160B290", Offset = "0x1609C90", VA = "0x18160B290")]
    public void SetupCraftTooltip(HoverTooltipArea tooltipArea)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163CA token=0x60163CA RVA=0x160B290");
    }

    [Token(Token = "0x60163CB")]
    [Address(RVA = "0x160B6A0", Offset = "0x160A0A0", VA = "0x18160B6A0")]
    public void SetupTradingOfferTooltip(TradingOfferTooltipArea tooltipArea)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163CB token=0x60163CB RVA=0x160B6A0");
    }

    [Token(Token = "0x60163CC")]
    [Address(RVA = "0x160B7A0", Offset = "0x160A1A0", VA = "0x18160B7A0")]
    public bool CanExecute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163CC token=0x60163CC RVA=0x160B7A0");
    }

    [Token(Token = "0x60163CD")]
    [Address(RVA = "0x160B7D0", Offset = "0x160A1D0", VA = "0x18160B7D0")]
    public void ExecuteAction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163CD token=0x60163CD RVA=0x160B7D0");
    }

    [Token(Token = "0x60163CE")]
    [Address(RVA = "0x160BA80", Offset = "0x160A480", VA = "0x18160BA80")]
    public void ShowItemInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163CE token=0x60163CE RVA=0x160BA80");
    }

    [Token(Token = "0x60163CF")]
    [Address(RVA = "0x160BC20", Offset = "0x160A620", VA = "0x18160BC20")]
    public void PlaySound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163CF token=0x60163CF RVA=0x160BC20");
    }

    [Token(Token = "0x60163D0")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void PlayAnimation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163D0 token=0x60163D0 RVA=0x6C2000");
    }

    [Token(Token = "0x60163D1")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163D1 token=0x60163D1 RVA=0x6C2000");
    }
}
