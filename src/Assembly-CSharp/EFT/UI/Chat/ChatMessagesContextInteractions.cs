// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using ChatShared;
using Comfort.Common;
using Il2CppDummyDll;

namespace EFT.UI.Chat;

[Token(Token = "0x2003F61")]
public sealed class ChatMessagesContextInteractions : ContextInteractions<EMessageContextInteraction>
{
    [Token(Token = "0x40148A7")]
    [FieldOffset(Offset = "0x38")]
    private readonly DialogueChatMessage _clickedMessage;

    [Token(Token = "0x40148A8")]
    [FieldOffset(Offset = "0x40")]
    private readonly UpdatableChatDialogue _selectedDialogue;

    [Token(Token = "0x40148A9")]
    [FieldOffset(Offset = "0x48")]
    private readonly ChatScreen _screen;

    [Token(Token = "0x40148AA")]
    [FieldOffset(Offset = "0x50")]
    private readonly BanTimeWindow _banTimeWindow;

    [Token(Token = "0x40148AB")]
    [FieldOffset(Offset = "0x58")]
    private readonly SocialNetwork _social;

    [Token(Token = "0x40148AC")]
    [FieldOffset(Offset = "0x60")]
    private readonly UpdatableChatMember _playerMember;

    [Token(Token = "0x40148AD")]
    [FieldOffset(Offset = "0x68")]
    private readonly UpdatableChatMember _selectedMember;

    [Token(Token = "0x60182B9")]
    [Address(RVA = "0x18C3130", Offset = "0x18C1B30", VA = "0x1818C3130")]
    public ChatMessagesContextInteractions(
        ChatScreen screen,
        SocialNetwork social,
        BanTimeWindow banTimeWindow,
        UpdatableChatDialogue dialogue,
        DialogueChatMessage clickedMessage
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182B9 token=0x60182B9 RVA=0x18C3130");
    }

    [Token(Token = "0x60182BA")]
    [Address(RVA = "0x18C3420", Offset = "0x18C1E20", VA = "0x1818C3420")]
    private void BanPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182BA token=0x60182BA RVA=0x18C3420");
    }

    [Token(Token = "0x60182BB")]
    [Address(RVA = "0x18C34A0", Offset = "0x18C1EA0", VA = "0x1818C34A0")]
    private void UnbanPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182BB token=0x60182BB RVA=0x18C34A0");
    }

    [Token(Token = "0x60182BC")]
    [Address(RVA = "0x18C34D0", Offset = "0x18C1ED0", VA = "0x1818C34D0")]
    private void SetMessageResponse()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182BC token=0x60182BC RVA=0x18C34D0");
    }

    [Token(Token = "0x60182BD")]
    [Address(RVA = "0x18C3500", Offset = "0x18C1F00", VA = "0x1818C3500")]
    private void DeleteMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182BD token=0x60182BD RVA=0x18C3500");
    }

    [Token(Token = "0x60182BE")]
    [Address(RVA = "0x18C3530", Offset = "0x18C1F30", VA = "0x1818C3530")]
    private DialogWindowContext ShowBanMessageWindow(Action<int> acceptAction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182BE token=0x60182BE RVA=0x18C3530");
    }

    [Token(Token = "0x60182BF")]
    [Address(RVA = "0x18C3730", Offset = "0x18C2130", VA = "0x1818C3730", Slot = "10")]
    protected override void ExecuteInteractionInternal(EMessageContextInteraction interaction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182BF token=0x60182BF RVA=0x18C3730");
    }

    [Token(Token = "0x60182C0")]
    [Address(RVA = "0x18C38A0", Offset = "0x18C22A0", VA = "0x1818C38A0", Slot = "11")]
    public override bool IsActive(EMessageContextInteraction button)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182C0 token=0x60182C0 RVA=0x18C38A0");
    }

    [Token(Token = "0x60182C1")]
    [Address(RVA = "0x18C3C00", Offset = "0x18C2600", VA = "0x1818C3C00", Slot = "12")]
    public override IResult IsInteractive(EMessageContextInteraction button)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182C1 token=0x60182C1 RVA=0x18C3C00");
    }

    [Token(Token = "0x60182C2")]
    [Address(RVA = "0x18C3C60", Offset = "0x18C2660", VA = "0x1818C3C60")]
    [CompilerGenerated]
    private void _003CBanPlayer_003Eb__8_0(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182C2 token=0x60182C2 RVA=0x18C3C60");
    }
}
