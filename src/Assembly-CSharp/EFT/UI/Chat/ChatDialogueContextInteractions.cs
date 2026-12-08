// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using ChatShared;
using Comfort.Common;
using Il2CppDummyDll;

namespace EFT.UI.Chat;

[Token(Token = "0x2003F5A")]
public sealed class ChatDialogueContextInteractions : ContextInteractions<EDialogueInteractionButton>
{
    [Serializable]
    [Token(Token = "0x2003F5B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4014881")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4014882")]
        [FieldOffset(Offset = "0x8")]
        public static Action _003C_003E9__14_1;

        [Token(Token = "0x4014883")]
        [FieldOffset(Offset = "0x10")]
        public static Action _003C_003E9__15_1;

        [Token(Token = "0x6018291")]
        [Address(RVA = "0x18BF970", Offset = "0x18BE370", VA = "0x1818BF970")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018291 token=0x6018291 RVA=0x18BF970");
        }

        [Token(Token = "0x6018292")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018292 token=0x6018292 RVA=0x6C2000");
        }

        [Token(Token = "0x6018293")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CDeleteDialogMessages_003Eb__14_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018293 token=0x6018293 RVA=0x6C2000");
        }

        [Token(Token = "0x6018294")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CDeleteDialog_003Eb__15_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018294 token=0x6018294 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x4014879")]
    private const string LEAVE_GROUP_DIALOG_NOTIFICATION = "You have left the dialogue ";

    [Token(Token = "0x401487A")]
    private const string DELETE_ALL_DIALOG_MESSAGES_CONFIRMATION = "Do you really want to delete all messages with user: {0}?";

    [Token(Token = "0x401487B")]
    private const string DELETE_GROUP_DIALOG_CONFIRMATION = "UI/Chat/delete_group_dialog_confirmation";

    [Token(Token = "0x401487C")]
    private const string DELETE_DIALOG_CONFIRMATION = "UI/Chat/delete_dialog_confirmation";

    [Token(Token = "0x401487D")]
    [FieldOffset(Offset = "0x38")]
    private readonly UpdatableChatMember _playerMember;

    [Token(Token = "0x401487E")]
    [FieldOffset(Offset = "0x40")]
    private readonly ChatInvitePlayersPanel _invitePlayersPanel;

    [Token(Token = "0x401487F")]
    [FieldOffset(Offset = "0x48")]
    private readonly SocialNetwork _social;

    [Token(Token = "0x4014880")]
    [FieldOffset(Offset = "0x50")]
    private readonly UpdatableChatDialogue _selectedDialogue;

    [Token(Token = "0x17003C96")]
    private UpdatableChatMember GetRandomMember
    {
        [Token(Token = "0x6018284")]
        [Address(RVA = "0x18BEB30", Offset = "0x18BD530", VA = "0x1818BEB30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018284 token=0x6018284 RVA=0x18BEB30"); }
    }

    [Token(Token = "0x6018281")]
    [Address(RVA = "0x18BE600", Offset = "0x18BD000", VA = "0x1818BE600")]
    public ChatDialogueContextInteractions(
        SocialNetwork social,
        ChatInvitePlayersPanel invitePlayersPanel,
        UpdatableChatDialogue selectedDialogue
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018281 token=0x6018281 RVA=0x18BE600");
    }

    [Token(Token = "0x6018282")]
    [Address(RVA = "0x18BE7F0", Offset = "0x18BD1F0", VA = "0x1818BE7F0")]
    private void LeaveDialogueWithTransfer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018282 token=0x6018282 RVA=0x18BE7F0");
    }

    [Token(Token = "0x6018283")]
    [Address(RVA = "0x18BEA80", Offset = "0x18BD480", VA = "0x1818BEA80")]
    private void LeaveDialogue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018283 token=0x6018283 RVA=0x18BEA80");
    }

    [Token(Token = "0x6018285")]
    [Address(RVA = "0x18BEC30", Offset = "0x18BD630", VA = "0x1818BEC30")]
    private void InvitePlayersToDialogue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018285 token=0x6018285 RVA=0x18BEC30");
    }

    [Token(Token = "0x6018286")]
    [Address(RVA = "0x18BEC60", Offset = "0x18BD660", VA = "0x1818BEC60")]
    private void DeleteDialogMessages()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018286 token=0x6018286 RVA=0x18BEC60");
    }

    [Token(Token = "0x6018287")]
    [Address(RVA = "0x18BEED0", Offset = "0x18BD8D0", VA = "0x1818BEED0")]
    private void DeleteDialog()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018287 token=0x6018287 RVA=0x18BEED0");
    }

    [Token(Token = "0x6018288")]
    [Address(RVA = "0x18BF180", Offset = "0x18BDB80", VA = "0x1818BF180", Slot = "10")]
    protected override void ExecuteInteractionInternal(EDialogueInteractionButton interaction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018288 token=0x6018288 RVA=0x18BF180");
    }

    [Token(Token = "0x6018289")]
    [Address(RVA = "0x18BF3A0", Offset = "0x18BDDA0", VA = "0x1818BF3A0")]
    private void WatchProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018289 token=0x6018289 RVA=0x18BF3A0");
    }

    [Token(Token = "0x601828A")]
    [Address(RVA = "0x18BF4D0", Offset = "0x18BDED0", VA = "0x1818BF4D0", Slot = "11")]
    public override bool IsActive(EDialogueInteractionButton button)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601828A token=0x601828A RVA=0x18BF4D0");
    }

    [Token(Token = "0x601828B")]
    [Address(RVA = "0x18BF6D0", Offset = "0x18BE0D0", VA = "0x1818BF6D0", Slot = "12")]
    public override IResult IsInteractive(EDialogueInteractionButton button)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601828B token=0x601828B RVA=0x18BF6D0");
    }

    [Token(Token = "0x601828C")]
    [Address(RVA = "0x18BF730", Offset = "0x18BE130", VA = "0x1818BF730")]
    [CompilerGenerated]
    private void _003CLeaveDialogueWithTransfer_003Eb__9_0(IResult callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601828C token=0x601828C RVA=0x18BF730");
    }

    [Token(Token = "0x601828D")]
    [Address(RVA = "0x18BF740", Offset = "0x18BE140", VA = "0x1818BF740")]
    [CompilerGenerated]
    private void _003CLeaveDialogue_003Eb__10_0(IResult result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601828D token=0x601828D RVA=0x18BF740");
    }

    [Token(Token = "0x601828E")]
    [Address(RVA = "0x18BF880", Offset = "0x18BE280", VA = "0x1818BF880")]
    [CompilerGenerated]
    private bool _003Cget_GetRandomMember_003Eb__12_0(UpdatableChatMember item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601828E token=0x601828E RVA=0x18BF880");
    }

    [Token(Token = "0x601828F")]
    [Address(RVA = "0x18BF890", Offset = "0x18BE290", VA = "0x1818BF890")]
    [CompilerGenerated]
    private void _003CDeleteDialogMessages_003Eb__14_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601828F token=0x601828F RVA=0x18BF890");
    }

    [Token(Token = "0x6018290")]
    [Address(RVA = "0x18BF940", Offset = "0x18BE340", VA = "0x1818BF940")]
    [CompilerGenerated]
    private void _003CDeleteDialog_003Eb__15_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018290 token=0x6018290 RVA=0x18BF940");
    }
}
