// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using ChatShared;
using Comfort.Common;
using Il2CppDummyDll;

namespace EFT.UI.Matchmaker;

[Token(Token = "0x2003E1D")]
public sealed class RaidGroupContextInteractions : ContextInteractions<ERaidPlayerButton>
{
    [Serializable]
    [Token(Token = "0x2003E1E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4014120")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4014121")]
        [FieldOffset(Offset = "0x8")]
        public static Action _003C_003E9__17_1;

        [Token(Token = "0x4014122")]
        [FieldOffset(Offset = "0x10")]
        public static Action _003C_003E9__18_1;

        [Token(Token = "0x4014123")]
        [FieldOffset(Offset = "0x18")]
        public static Action _003C_003E9__25_1;

        [Token(Token = "0x60179A6")]
        [Address(RVA = "0x17F3EF0", Offset = "0x17F28F0", VA = "0x1817F3EF0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179A6 token=0x60179A6 RVA=0x17F3EF0");
        }

        [Token(Token = "0x60179A7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179A7 token=0x60179A7 RVA=0x6C2000");
        }

        [Token(Token = "0x60179A8")]
        [Address(RVA = "0x17F3F90", Offset = "0x17F2990", VA = "0x1817F3F90")]
        internal void _003CTransferLeadership_003Eb__17_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179A8 token=0x60179A8 RVA=0x17F3F90");
        }

        [Token(Token = "0x60179A9")]
        [Address(RVA = "0x17F4060", Offset = "0x17F2A60", VA = "0x1817F4060")]
        internal void _003CRemovePlayer_003Eb__18_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179A9 token=0x60179A9 RVA=0x17F4060");
        }

        [Token(Token = "0x60179AA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CReportNickname_003Eb__25_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179AA token=0x60179AA RVA=0x6C2000");
        }
    }

    [Token(Token = "0x4014119")]
    [FieldOffset(Offset = "0x38")]
    private readonly string _accountId;

    [Token(Token = "0x401411A")]
    [FieldOffset(Offset = "0x40")]
    private readonly GroupPlayer _selectedPlayer;

    [Token(Token = "0x401411B")]
    [FieldOffset(Offset = "0x48")]
    private readonly Action<ERaidPlayerButton, Action> _onButtonSelected;

    [Token(Token = "0x401411C")]
    [FieldOffset(Offset = "0x50")]
    private readonly IMatchmakerController _matchmakerPlayersController;

    [Token(Token = "0x401411D")]
    [FieldOffset(Offset = "0x58")]
    private readonly bool _inLobby;

    [Token(Token = "0x401411E")]
    [FieldOffset(Offset = "0x59")]
    private readonly bool _canShowProfile;

    [Token(Token = "0x401411F")]
    [FieldOffset(Offset = "0x5A")]
    private readonly bool _allowFriendPin;

    [Token(Token = "0x17003B9C")]
    private bool IsLookingForGroup
    {
        [Token(Token = "0x6017987")]
        [Address(RVA = "0x17F1960", Offset = "0x17F0360", VA = "0x1817F1960")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017987 token=0x6017987 RVA=0x17F1960"); }
    }

    [Token(Token = "0x17003B9D")]
    private bool LookingForGroupBlocked
    {
        [Token(Token = "0x6017988")]
        [Address(RVA = "0x17F19B0", Offset = "0x17F03B0", VA = "0x1817F19B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017988 token=0x6017988 RVA=0x17F19B0"); }
    }

    [Token(Token = "0x17003B9E")]
    public override bool HasIcons
    {
        [Token(Token = "0x6017989")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "8")]
        get
        {
            // Reimplemented token=0x06017989 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x601798A")]
    [Address(RVA = "0x17F1A20", Offset = "0x17F0420", VA = "0x1817F1A20")]
    public RaidGroupContextInteractions(
        string accountId,
        GroupPlayer selectedPlayer,
        IMatchmakerController matchmakerPlayersController,
        bool inLobby,
        bool canShowProfile,
        Action<ERaidPlayerButton, Action> onButtonSelected,
        bool allowFriendPin = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601798A token=0x601798A RVA=0x17F1A20");
    }

    [Token(Token = "0x601798B")]
    [Address(RVA = "0x17F1C10", Offset = "0x17F0610", VA = "0x1817F1C10", Slot = "10")]
    protected override void ExecuteInteractionInternal(ERaidPlayerButton interaction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601798B token=0x601798B RVA=0x17F1C10");
    }

    [Token(Token = "0x601798C")]
    [Address(RVA = "0x17F2270", Offset = "0x17F0C70", VA = "0x1817F2270")]
    private bool IsInvited(string profileAid)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601798C token=0x601798C RVA=0x17F2270");
    }

    [Token(Token = "0x601798D")]
    [Address(RVA = "0x17F22D0", Offset = "0x17F0CD0", VA = "0x1817F22D0")]
    private void LeaveGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601798D token=0x601798D RVA=0x17F22D0");
    }

    [Token(Token = "0x601798E")]
    [Address(RVA = "0x17F2370", Offset = "0x17F0D70", VA = "0x1817F2370")]
    private void TransferLeadership()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601798E token=0x601798E RVA=0x17F2370");
    }

    [Token(Token = "0x601798F")]
    [Address(RVA = "0x17F2410", Offset = "0x17F0E10", VA = "0x1817F2410")]
    private void RemovePlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601798F token=0x601798F RVA=0x17F2410");
    }

    [Token(Token = "0x6017990")]
    [Address(RVA = "0x17F24B0", Offset = "0x17F0EB0", VA = "0x1817F24B0")]
    private void DisbandGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017990 token=0x6017990 RVA=0x17F24B0");
    }

    [Token(Token = "0x6017991")]
    [Address(RVA = "0x17F2550", Offset = "0x17F0F50", VA = "0x1817F2550")]
    private void InviteInGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017991 token=0x6017991 RVA=0x17F2550");
    }

    [Token(Token = "0x6017992")]
    [Address(RVA = "0x17F26A0", Offset = "0x17F10A0", VA = "0x1817F26A0")]
    private void CancelInvite()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017992 token=0x6017992 RVA=0x17F26A0");
    }

    [Token(Token = "0x6017993")]
    [Address(RVA = "0x17F2770", Offset = "0x17F1170", VA = "0x1817F2770")]
    private void StartLookingForGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017993 token=0x6017993 RVA=0x17F2770");
    }

    [Token(Token = "0x6017994")]
    [Address(RVA = "0x17F2850", Offset = "0x17F1250", VA = "0x1817F2850")]
    private void CancelLookingForGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017994 token=0x6017994 RVA=0x17F2850");
    }

    [Token(Token = "0x6017995")]
    [Address(RVA = "0x17F2930", Offset = "0x17F1330", VA = "0x1817F2930")]
    private void CreateGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017995 token=0x6017995 RVA=0x17F2930");
    }

    [Token(Token = "0x6017996")]
    [Address(RVA = "0x17F2980", Offset = "0x17F1380", VA = "0x1817F2980")]
    private void ReportNickname()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017996 token=0x6017996 RVA=0x17F2980");
    }

    [Token(Token = "0x6017997")]
    [Address(RVA = "0x17F2BF0", Offset = "0x17F15F0", VA = "0x1817F2BF0")]
    private void WatchProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017997 token=0x6017997 RVA=0x17F2BF0");
    }

    [Token(Token = "0x6017998")]
    [Address(RVA = "0x17F2C50", Offset = "0x17F1650", VA = "0x1817F2C50")]
    private bool CanToggleFriendPin(bool pinned)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017998 token=0x6017998 RVA=0x17F2C50");
    }

    [Token(Token = "0x6017999")]
    [Address(RVA = "0x17F2D40", Offset = "0x17F1740", VA = "0x1817F2D40")]
    private void SetFriendPinned(bool pinned)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017999 token=0x6017999 RVA=0x17F2D40");
    }

    [Token(Token = "0x601799A")]
    [Address(RVA = "0x17F2E10", Offset = "0x17F1810", VA = "0x1817F2E10")]
    private UpdatableChatMember FindEftFriend()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601799A token=0x601799A RVA=0x17F2E10");
    }

    [Token(Token = "0x601799B")]
    [Address(RVA = "0x17F2FA0", Offset = "0x17F19A0", VA = "0x1817F2FA0")]
    private bool CanReportPlayer(string aId, EReportType reportType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601799B token=0x601799B RVA=0x17F2FA0");
    }

    [Token(Token = "0x601799C")]
    [Address(RVA = "0x17F3010", Offset = "0x17F1A10", VA = "0x1817F3010", Slot = "11")]
    public override bool IsActive(ERaidPlayerButton button)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601799C token=0x601799C RVA=0x17F3010");
    }

    [Token(Token = "0x601799D")]
    [Address(RVA = "0x17F3460", Offset = "0x17F1E60", VA = "0x1817F3460", Slot = "12")]
    public override IResult IsInteractive(ERaidPlayerButton button)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601799D token=0x601799D RVA=0x17F3460");
    }

    [Token(Token = "0x601799E")]
    [Address(RVA = "0x17F36B0", Offset = "0x17F20B0", VA = "0x1817F36B0")]
    [CompilerGenerated]
    private void _003CLeaveGroup_003Eb__16_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601799E token=0x601799E RVA=0x17F36B0");
    }

    [Token(Token = "0x601799F")]
    [Address(RVA = "0x17F3790", Offset = "0x17F2190", VA = "0x1817F3790")]
    [CompilerGenerated]
    private void _003CTransferLeadership_003Eb__17_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601799F token=0x601799F RVA=0x17F3790");
    }

    [Token(Token = "0x60179A0")]
    [Address(RVA = "0x17F3930", Offset = "0x17F2330", VA = "0x1817F3930")]
    [CompilerGenerated]
    private void _003CRemovePlayer_003Eb__18_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179A0 token=0x60179A0 RVA=0x17F3930");
    }

    [Token(Token = "0x60179A1")]
    [Address(RVA = "0x17F3AD0", Offset = "0x17F24D0", VA = "0x1817F3AD0")]
    [CompilerGenerated]
    private void _003CDisbandGroup_003Eb__19_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179A1 token=0x60179A1 RVA=0x17F3AD0");
    }

    [Token(Token = "0x60179A2")]
    [Address(RVA = "0x17F3B80", Offset = "0x17F2580", VA = "0x1817F3B80")]
    [CompilerGenerated]
    private void _003CDisbandGroup_003Eb__19_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179A2 token=0x60179A2 RVA=0x17F3B80");
    }

    [Token(Token = "0x60179A3")]
    [Address(RVA = "0x17F3C90", Offset = "0x17F2690", VA = "0x1817F3C90")]
    [CompilerGenerated]
    private void _003CInviteInGroup_003Eb__20_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179A3 token=0x60179A3 RVA=0x17F3C90");
    }

    [Token(Token = "0x60179A4")]
    [Address(RVA = "0x17F3D90", Offset = "0x17F2790", VA = "0x1817F3D90")]
    [CompilerGenerated]
    private void _003CCancelInvite_003Eb__21_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179A4 token=0x60179A4 RVA=0x17F3D90");
    }

    [Token(Token = "0x60179A5")]
    [Address(RVA = "0x17F3E90", Offset = "0x17F2890", VA = "0x1817F3E90")]
    [CompilerGenerated]
    private void _003CReportNickname_003Eb__25_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179A5 token=0x60179A5 RVA=0x17F3E90");
    }
}
