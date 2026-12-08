// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ChatShared;
using Comfort.Common;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.UI.Chat;

[Token(Token = "0x2003F5D")]
public sealed class ChatMemberContextInteractions : ContextInteractions<EFriendInteractionButton>
{
    [Token(Token = "0x2003F5E")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x401489C")]
        [FieldOffset(Offset = "0x0")]
        public static Callback _003C0_003E__HandleFailedResultAsWarning;
    }

    [Serializable]
    [Token(Token = "0x2003F5F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x401489D")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x401489E")]
        [FieldOffset(Offset = "0x8")]
        public static Func<UpdatableFriendsInvitation, UpdatableChatMember> _003C_003E9__10_0;

        [Token(Token = "0x401489F")]
        [FieldOffset(Offset = "0x10")]
        public static Func<UpdatableFriendsInvitation, UpdatableChatMember> _003C_003E9__10_1;

        [Token(Token = "0x40148A0")]
        [FieldOffset(Offset = "0x18")]
        public static Callback _003C_003E9__18_0;

        [Token(Token = "0x40148A1")]
        [FieldOffset(Offset = "0x20")]
        public static Callback _003C_003E9__19_0;

        [Token(Token = "0x60182B3")]
        [Address(RVA = "0x18C3090", Offset = "0x18C1A90", VA = "0x1818C3090")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182B3 token=0x60182B3 RVA=0x18C3090");
        }

        [Token(Token = "0x60182B4")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182B4 token=0x60182B4 RVA=0x6C2000");
        }

        [Token(Token = "0x60182B5")]
        [Address(RVA = "0xAD7900", Offset = "0xAD6300", VA = "0x180AD7900")]
        internal UpdatableChatMember _003C_002Ector_003Eb__10_0(UpdatableFriendsInvitation x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182B5 token=0x60182B5 RVA=0xAD7900");
        }

        [Token(Token = "0x60182B6")]
        [Address(RVA = "0xD16030", Offset = "0xD14A30", VA = "0x180D16030")]
        internal UpdatableChatMember _003C_002Ector_003Eb__10_1(UpdatableFriendsInvitation x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182B6 token=0x60182B6 RVA=0xD16030");
        }

        [Token(Token = "0x60182B7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CMutePlayer_003Eb__18_0(IResult arg)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182B7 token=0x60182B7 RVA=0x6C2000");
        }

        [Token(Token = "0x60182B8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CUnmutePlayer_003Eb__19_0(IResult arg)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182B8 token=0x60182B8 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x4014894")]
    [FieldOffset(Offset = "0x38")]
    private readonly SocialNetwork _social;

    [Token(Token = "0x4014895")]
    [FieldOffset(Offset = "0x40")]
    private readonly UpdatableChatMember _selectedMember;

    [Token(Token = "0x4014896")]
    [FieldOffset(Offset = "0x48")]
    private readonly UpdatableChatMember _playerMember;

    [Token(Token = "0x4014897")]
    [FieldOffset(Offset = "0x50")]
    [CanBeNull]
    private readonly UpdatableFriendsInvitation _invitation;

    [Token(Token = "0x4014898")]
    [FieldOffset(Offset = "0x58")]
    [CanBeNull]
    private readonly BanTimeWindow _banTimeWindow;

    [Token(Token = "0x4014899")]
    [FieldOffset(Offset = "0x60")]
    private readonly bool _activeInput;

    [Token(Token = "0x401489A")]
    [FieldOffset(Offset = "0x61")]
    private readonly bool _activeOutput;

    [Token(Token = "0x401489B")]
    [FieldOffset(Offset = "0x0")]
    public static readonly Dictionary<string, int> BanTimeNotches;

    [Token(Token = "0x17003C97")]
    public override bool HasIcons
    {
        [Token(Token = "0x6018295")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "8")]
        get
        {
            // Reimplemented token=0x06018295 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x6018296")]
    [Address(RVA = "0x18BFA10", Offset = "0x18BE410", VA = "0x1818BFA10")]
    public ChatMemberContextInteractions(
        SocialNetwork social,
        [CanBeNull] BanTimeWindow banTimeWindow,
        UpdatableChatMember member,
        UpdatableFriendsInvitation invitation
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018296 token=0x6018296 RVA=0x18BFA10");
    }

    [Token(Token = "0x6018297")]
    [Address(RVA = "0x18BFF00", Offset = "0x18BE900", VA = "0x1818BFF00", Slot = "10")]
    protected override void ExecuteInteractionInternal(EFriendInteractionButton interaction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018297 token=0x6018297 RVA=0x18BFF00");
    }

    [Token(Token = "0x6018298")]
    [Address(RVA = "0x18C07C0", Offset = "0x18BF1C0", VA = "0x1818C07C0")]
    private void StartDialogue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018298 token=0x6018298 RVA=0x18C07C0");
    }

    [Token(Token = "0x6018299")]
    [Address(RVA = "0x18C0CE0", Offset = "0x18BF6E0", VA = "0x1818C0CE0")]
    private void SendFriendsRequest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018299 token=0x6018299 RVA=0x18C0CE0");
    }

    [Token(Token = "0x601829A")]
    [Address(RVA = "0x18C0E40", Offset = "0x18BF840", VA = "0x1818C0E40")]
    private void CancelFriendRequest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601829A token=0x601829A RVA=0x18C0E40");
    }

    [Token(Token = "0x601829B")]
    [Address(RVA = "0x18C0F00", Offset = "0x18BF900", VA = "0x1818C0F00")]
    private void AcceptFriendsRequest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601829B token=0x601829B RVA=0x18C0F00");
    }

    [Token(Token = "0x601829C")]
    [Address(RVA = "0x18C1000", Offset = "0x18BFA00", VA = "0x1818C1000")]
    private void DeclineFriendsRequest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601829C token=0x601829C RVA=0x18C1000");
    }

    [Token(Token = "0x601829D")]
    [Address(RVA = "0x18C1100", Offset = "0x18BFB00", VA = "0x1818C1100")]
    private void DeleteFromFriendsList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601829D token=0x601829D RVA=0x18C1100");
    }

    [Token(Token = "0x601829E")]
    [Address(RVA = "0x18C1270", Offset = "0x18BFC70", VA = "0x1818C1270")]
    private void MutePlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601829E token=0x601829E RVA=0x18C1270");
    }

    [Token(Token = "0x601829F")]
    [Address(RVA = "0x18C1450", Offset = "0x18BFE50", VA = "0x1818C1450")]
    private void UnmutePlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601829F token=0x601829F RVA=0x18C1450");
    }

    [Token(Token = "0x60182A0")]
    [Address(RVA = "0x18C1630", Offset = "0x18C0030", VA = "0x1818C1630")]
    private void KickPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182A0 token=0x60182A0 RVA=0x18C1630");
    }

    [Token(Token = "0x60182A1")]
    [Address(RVA = "0x18C1740", Offset = "0x18C0140", VA = "0x1818C1740")]
    private void WatchPlayerProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182A1 token=0x60182A1 RVA=0x18C1740");
    }

    [Token(Token = "0x60182A2")]
    [Address(RVA = "0x18C1860", Offset = "0x18C0260", VA = "0x1818C1860")]
    private void InviteToGroupDialogue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182A2 token=0x60182A2 RVA=0x18C1860");
    }

    [Token(Token = "0x60182A3")]
    [Address(RVA = "0x18C18A0", Offset = "0x18C02A0", VA = "0x1818C18A0")]
    private void BanPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182A3 token=0x60182A3 RVA=0x18C18A0");
    }

    [Token(Token = "0x60182A4")]
    [Address(RVA = "0x18C1920", Offset = "0x18C0320", VA = "0x1818C1920")]
    private void UnbanPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182A4 token=0x60182A4 RVA=0x18C1920");
    }

    [Token(Token = "0x60182A5")]
    [Address(RVA = "0x18C1950", Offset = "0x18C0350", VA = "0x1818C1950")]
    private void ShowBanMessageWindow(Action<int> acceptAction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182A5 token=0x60182A5 RVA=0x18C1950");
    }

    [Token(Token = "0x60182A6")]
    [Address(RVA = "0x18C1B80", Offset = "0x18C0580", VA = "0x1818C1B80")]
    private void TransferLeadership()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182A6 token=0x60182A6 RVA=0x18C1B80");
    }

    [Token(Token = "0x60182A7")]
    [Address(RVA = "0x18C1C90", Offset = "0x18C0690", VA = "0x1818C1C90")]
    private void ReportNickname()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182A7 token=0x60182A7 RVA=0x18C1C90");
    }

    [Token(Token = "0x60182A8")]
    [Address(RVA = "0x18C1DD0", Offset = "0x18C07D0", VA = "0x1818C1DD0", Slot = "11")]
    public override bool IsActive(EFriendInteractionButton button)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182A8 token=0x60182A8 RVA=0x18C1DD0");
    }

    [Token(Token = "0x60182A9")]
    [Address(RVA = "0x18C23D0", Offset = "0x18C0DD0", VA = "0x1818C23D0", Slot = "12")]
    public override IResult IsInteractive(EFriendInteractionButton button)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182A9 token=0x60182A9 RVA=0x18C23D0");
    }

    [Token(Token = "0x60182AA")]
    [Address(RVA = "0x18C2430", Offset = "0x18C0E30", VA = "0x1818C2430")]
    private static void HandleFailedResultAsWarning(IResult result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182AA token=0x60182AA RVA=0x18C2430");
    }

    [Token(Token = "0x60182AB")]
    [Address(RVA = "0x18C2520", Offset = "0x18C0F20", VA = "0x1818C2520")]
    static ChatMemberContextInteractions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182AB token=0x60182AB RVA=0x18C2520");
    }

    [Token(Token = "0x60182AC")]
    [Address(RVA = "0x18C2920", Offset = "0x18C1320", VA = "0x1818C2920")]
    [CompilerGenerated]
    private void _003CSendFriendsRequest_003Eb__13_0(IResult result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182AC token=0x60182AC RVA=0x18C2920");
    }

    [Token(Token = "0x60182AD")]
    [Address(RVA = "0x18C2A50", Offset = "0x18C1450", VA = "0x1818C2A50")]
    [CompilerGenerated]
    private void _003CAcceptFriendsRequest_003Eb__15_0(UpdatableFriendsInvitation result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182AD token=0x60182AD RVA=0x18C2A50");
    }

    [Token(Token = "0x60182AE")]
    [Address(RVA = "0x18C2B50", Offset = "0x18C1550", VA = "0x1818C2B50")]
    [CompilerGenerated]
    private void _003CDeclineFriendsRequest_003Eb__16_0(IResult result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182AE token=0x60182AE RVA=0x18C2B50");
    }

    [Token(Token = "0x60182AF")]
    [Address(RVA = "0x18C2C50", Offset = "0x18C1650", VA = "0x1818C2C50")]
    [CompilerGenerated]
    private void _003CDeleteFromFriendsList_003Eb__17_0(IResult arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182AF token=0x60182AF RVA=0x18C2C50");
    }

    [Token(Token = "0x60182B0")]
    [Address(RVA = "0x18C2D50", Offset = "0x18C1750", VA = "0x1818C2D50")]
    [CompilerGenerated]
    private void _003CKickPlayer_003Eb__20_0(IResult result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182B0 token=0x60182B0 RVA=0x18C2D50");
    }

    [Token(Token = "0x60182B1")]
    [Address(RVA = "0x18C2E60", Offset = "0x18C1860", VA = "0x1818C2E60")]
    [CompilerGenerated]
    private void _003CBanPlayer_003Eb__23_0(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182B1 token=0x60182B1 RVA=0x18C2E60");
    }

    [Token(Token = "0x60182B2")]
    [Address(RVA = "0x18C2F90", Offset = "0x18C1990", VA = "0x1818C2F90")]
    [CompilerGenerated]
    private void _003CTransferLeadership_003Eb__26_0(IResult result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182B2 token=0x60182B2 RVA=0x18C2F90");
    }
}
