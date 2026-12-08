// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using ChatShared;
using Comfort.Common;
using Diz.Binding;
using EFT.Communications;
using Il2CppDummyDll;
using JsonType;
using UnityEngine;

namespace EFT.UI.Matchmaker;

[Token(Token = "0x2003E21")]
public abstract class BaseMatchmakerController<TRaidSettings> : IMatchmakerController
    where TRaidSettings : IRaidSettings<TRaidSettings>
{
    [Serializable]
    [Token(Token = "0x2003E22")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4014164")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4014165")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Func<RaidPlayer, bool> _003C_003E9__112_0;

        [Token(Token = "0x4014166")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Func<RaidPlayer, bool> _003C_003E9__152_0;

        [Token(Token = "0x4014167")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Callback _003C_003E9__192_0;

        [Token(Token = "0x4014168")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Action _003C_003E9__228_0;

        [Token(Token = "0x4014169")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Func<GroupPlayer, RaidPlayer> _003C_003E9__249_1;

        [Token(Token = "0x6017A64")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A64 token=0x6017A64 RVA=unavailable");
        }

        [Token(Token = "0x6017A65")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A65 token=0x6017A65 RVA=unavailable");
        }

        [Token(Token = "0x6017A66")]
        internal bool _003Cget_TotalReadyGroupPlayers_003Eb__112_0(RaidPlayer item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A66 token=0x6017A66 RVA=unavailable");
        }

        [Token(Token = "0x6017A67")]
        internal bool _003Cget_CoopAvailableForGroup_003Eb__152_0(RaidPlayer player)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A67 token=0x6017A67 RVA=unavailable");
        }

        [Token(Token = "0x6017A68")]
        internal void _003CReportNickname_003Eb__192_0(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A68 token=0x6017A68 RVA=unavailable");
        }

        [Token(Token = "0x6017A69")]
        internal void _003CShowInteractionWindow_003Eb__228_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A69 token=0x6017A69 RVA=unavailable");
        }

        [Token(Token = "0x6017A6A")]
        internal RaidPlayer _003CUpdatePlayers_003Eb__249_1(GroupPlayer x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A6A token=0x6017A6A RVA=unavailable");
        }
    }

    [Token(Token = "0x2003E23")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass175_0
    {
        [Token(Token = "0x401416A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public NotificationManager notificator;

        [Token(Token = "0x401416B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public BaseMatchmakerController<TRaidSettings> _003C_003E4__this;

        [Token(Token = "0x6017A6B")]
        public _003C_003Ec__DisplayClass175_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A6B token=0x6017A6B RVA=unavailable");
        }

        [Token(Token = "0x6017A6C")]
        internal void _003C_002Ector_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A6C token=0x6017A6C RVA=unavailable");
        }
    }

    [Token(Token = "0x2003E24")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass187_0
    {
        [Token(Token = "0x401416C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x401416D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public BaseMatchmakerController<TRaidSettings> _003C_003E4__this;

        [Token(Token = "0x6017A6D")]
        public _003C_003Ec__DisplayClass187_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A6D token=0x6017A6D RVA=unavailable");
        }

        [Token(Token = "0x6017A6E")]
        internal bool _003CCheckActiveInvites_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A6E token=0x6017A6E RVA=unavailable");
        }
    }

    [Token(Token = "0x2003E25")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass194_0
    {
        [Token(Token = "0x401416E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public BaseMatchmakerController<TRaidSettings> _003C_003E4__this;

        [Token(Token = "0x401416F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public GroupInvite invite;

        [Token(Token = "0x6017A6F")]
        public _003C_003Ec__DisplayClass194_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A6F token=0x6017A6F RVA=unavailable");
        }

        [Token(Token = "0x6017A70")]
        internal void _003CAcceptInvitation_003Eb__0(Result<GroupPlayer[]> result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A70 token=0x6017A70 RVA=unavailable");
        }
    }

    [Token(Token = "0x2003E26")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass195_0
    {
        [Token(Token = "0x4014170")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public GroupInvite invite;

        [Token(Token = "0x6017A71")]
        public _003C_003Ec__DisplayClass195_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A71 token=0x6017A71 RVA=unavailable");
        }

        [Token(Token = "0x6017A72")]
        internal bool _003CCheckAndDeclineInvitation_003Eb__0(GroupInvite x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A72 token=0x6017A72 RVA=unavailable");
        }
    }

    [Token(Token = "0x2003E27")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass196_0
    {
        [Token(Token = "0x4014171")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public BaseMatchmakerController<TRaidSettings> _003C_003E4__this;

        [Token(Token = "0x4014172")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public GroupInvite invite;

        [Token(Token = "0x6017A73")]
        public _003C_003Ec__DisplayClass196_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A73 token=0x6017A73 RVA=unavailable");
        }

        [Token(Token = "0x6017A74")]
        internal void _003CDeclineInvitation_003Eb__0(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A74 token=0x6017A74 RVA=unavailable");
        }
    }

    [Token(Token = "0x2003E28")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass197_0
    {
        [Token(Token = "0x4014173")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public TaskCompletionSource<bool> source;

        [Token(Token = "0x6017A75")]
        public _003C_003Ec__DisplayClass197_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A75 token=0x6017A75 RVA=unavailable");
        }

        [Token(Token = "0x6017A76")]
        internal void _003CUpdateStatus_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A76 token=0x6017A76 RVA=unavailable");
        }
    }

    [Token(Token = "0x2003E29")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass198_0
    {
        [Token(Token = "0x4014174")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public BaseMatchmakerController<TRaidSettings> _003C_003E4__this;

        [Token(Token = "0x4014175")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Action callback;

        [Token(Token = "0x6017A77")]
        public _003C_003Ec__DisplayClass198_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A77 token=0x6017A77 RVA=unavailable");
        }

        [Token(Token = "0x6017A78")]
        internal void _003CUpdateStatus_003Eb__0(Result<MatchmakerPlayersStatus> groupStatusResult)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A78 token=0x6017A78 RVA=unavailable");
        }
    }

    [Token(Token = "0x2003E2A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass199_0
    {
        [Token(Token = "0x4014176")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public string profileAid;

        [Token(Token = "0x6017A79")]
        public _003C_003Ec__DisplayClass199_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A79 token=0x6017A79 RVA=unavailable");
        }

        [Token(Token = "0x6017A7A")]
        internal bool _003CIsInGroup_003Eb__0(RaidPlayer player)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A7A token=0x6017A7A RVA=unavailable");
        }
    }

    [Token(Token = "0x2003E2B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass200_0
    {
        [Token(Token = "0x4014177")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public BaseMatchmakerController<TRaidSettings> _003C_003E4__this;

        [Token(Token = "0x4014178")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public string newLeaderAid;

        [Token(Token = "0x4014179")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Action callback;

        [Token(Token = "0x6017A7B")]
        public _003C_003Ec__DisplayClass200_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A7B token=0x6017A7B RVA=unavailable");
        }

        [Token(Token = "0x6017A7C")]
        internal void _003CTransferLeadership_003Eb__0(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A7C token=0x6017A7C RVA=unavailable");
        }
    }

    [Token(Token = "0x2003E2C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass201_0
    {
        [Token(Token = "0x401417A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public BaseMatchmakerController<TRaidSettings> _003C_003E4__this;

        [Token(Token = "0x401417B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Action callback;

        [Token(Token = "0x6017A7D")]
        public _003C_003Ec__DisplayClass201_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A7D token=0x6017A7D RVA=unavailable");
        }

        [Token(Token = "0x6017A7E")]
        internal void _003CDisbandGroup_003Eb__0(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A7E token=0x6017A7E RVA=unavailable");
        }
    }

    [Token(Token = "0x2003E2D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass203_0
    {
        [Token(Token = "0x401417C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public string accountId;

        [Token(Token = "0x401417D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public BaseMatchmakerController<TRaidSettings> _003C_003E4__this;

        [Token(Token = "0x401417E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public RaidPlayer player;

        [Token(Token = "0x401417F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public bool inLobby;

        [Token(Token = "0x4014180")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Action callback;

        [Token(Token = "0x6017A7F")]
        public _003C_003Ec__DisplayClass203_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A7F token=0x6017A7F RVA=unavailable");
        }

        [Token(Token = "0x6017A80")]
        internal bool _003CSendInvite_003Eb__0(UpdatableChatMember item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A80 token=0x6017A80 RVA=unavailable");
        }

        [Token(Token = "0x6017A81")]
        internal bool _003CSendInvite_003Eb__1(RaidPlayer p)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A81 token=0x6017A81 RVA=unavailable");
        }

        [Token(Token = "0x6017A82")]
        internal void _003CSendInvite_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A82 token=0x6017A82 RVA=unavailable");
        }
    }

    [Token(Token = "0x2003E2E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass204_0
    {
        [Token(Token = "0x4014181")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public BaseMatchmakerController<TRaidSettings> _003C_003E4__this;

        [Token(Token = "0x4014182")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public RaidPlayer player;

        [Token(Token = "0x4014183")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Action callback;

        [Token(Token = "0x6017A83")]
        public _003C_003Ec__DisplayClass204_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A83 token=0x6017A83 RVA=unavailable");
        }

        [Token(Token = "0x6017A84")]
        internal void _003CSendInvite_003Eb__0(Result<GroupInviteResponse> result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A84 token=0x6017A84 RVA=unavailable");
        }
    }

    [Token(Token = "0x2003E2F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass206_0
    {
        [Token(Token = "0x4014184")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public string playerAid;

        [Token(Token = "0x4014185")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public BaseMatchmakerController<TRaidSettings> _003C_003E4__this;

        [Token(Token = "0x4014186")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Action callback;

        [Token(Token = "0x6017A85")]
        public _003C_003Ec__DisplayClass206_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A85 token=0x6017A85 RVA=unavailable");
        }

        [Token(Token = "0x6017A86")]
        internal bool _003CCancelInvite_003Eb__0(GroupInvite item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A86 token=0x6017A86 RVA=unavailable");
        }

        [Token(Token = "0x6017A87")]
        internal void _003CCancelInvite_003Eb__1(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A87 token=0x6017A87 RVA=unavailable");
        }
    }

    [Token(Token = "0x2003E30")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass209_0
    {
        [Token(Token = "0x4014187")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public BaseMatchmakerController<TRaidSettings> _003C_003E4__this;

        [Token(Token = "0x4014188")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public string playerAid;

        [Token(Token = "0x4014189")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Action callback;

        [Token(Token = "0x6017A88")]
        public _003C_003Ec__DisplayClass209_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A88 token=0x6017A88 RVA=unavailable");
        }

        [Token(Token = "0x6017A89")]
        internal void _003CRemovePlayerFromGroup_003Eb__0(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A89 token=0x6017A89 RVA=unavailable");
        }
    }

    [Token(Token = "0x2003E31")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass210_0
    {
        [Token(Token = "0x401418A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public string playerAid;

        [Token(Token = "0x6017A8A")]
        public _003C_003Ec__DisplayClass210_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A8A token=0x6017A8A RVA=unavailable");
        }

        [Token(Token = "0x6017A8B")]
        internal bool _003CIsInvitedByMe_003Eb__0(GroupInvite invite)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A8B token=0x6017A8B RVA=unavailable");
        }
    }

    [Token(Token = "0x2003E32")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass213_0
    {
        [Token(Token = "0x401418B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public string profileAid;

        [Token(Token = "0x6017A8C")]
        public _003C_003Ec__DisplayClass213_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A8C token=0x6017A8C RVA=unavailable");
        }

        [Token(Token = "0x6017A8D")]
        internal bool _003CGetPlayerByAid_003Eb__0(RaidPlayer groupPlayer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A8D token=0x6017A8D RVA=unavailable");
        }
    }

    [Token(Token = "0x2003E33")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass214_0
    {
        [Token(Token = "0x401418C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public BaseMatchmakerController<TRaidSettings> _003C_003E4__this;

        [Token(Token = "0x401418D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Action callback;

        [Token(Token = "0x6017A8E")]
        public _003C_003Ec__DisplayClass214_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A8E token=0x6017A8E RVA=unavailable");
        }

        [Token(Token = "0x6017A8F")]
        internal void _003CSetCurrentPlayerReadyStatus_003Eb__0(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A8F token=0x6017A8F RVA=unavailable");
        }

        [Token(Token = "0x6017A90")]
        internal void _003CSetCurrentPlayerReadyStatus_003Eb__1(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A90 token=0x6017A90 RVA=unavailable");
        }
    }

    [Token(Token = "0x2003E34")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass238_0
    {
        [Token(Token = "0x401418E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public NotificationInviteReceived notification;

        [Token(Token = "0x401418F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public GroupInvite invite;

        [Token(Token = "0x6017A91")]
        public _003C_003Ec__DisplayClass238_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A91 token=0x6017A91 RVA=unavailable");
        }

        [Token(Token = "0x6017A92")]
        internal bool _003CInviteReceived_003Eb__0(GroupPlayer player)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A92 token=0x6017A92 RVA=unavailable");
        }

        [Token(Token = "0x6017A93")]
        internal bool _003CInviteReceived_003Eb__1(GroupInvite i)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A93 token=0x6017A93 RVA=unavailable");
        }
    }

    [Token(Token = "0x2003E35")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass239_0
    {
        [Token(Token = "0x4014190")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public string ownerAid;

        [Token(Token = "0x6017A94")]
        public _003C_003Ec__DisplayClass239_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A94 token=0x6017A94 RVA=unavailable");
        }

        [Token(Token = "0x6017A95")]
        internal bool _003CRemoveInvite_003Eb__0(GroupInvite item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A95 token=0x6017A95 RVA=unavailable");
        }
    }

    [Token(Token = "0x2003E36")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass242_0
    {
        [Token(Token = "0x4014191")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public string playerAid;

        [Token(Token = "0x6017A96")]
        public _003C_003Ec__DisplayClass242_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A96 token=0x6017A96 RVA=unavailable");
        }

        [Token(Token = "0x6017A97")]
        internal bool _003CChangeLeader_003Eb__0(RaidPlayer player)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A97 token=0x6017A97 RVA=unavailable");
        }
    }

    [Token(Token = "0x2003E37")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass243_0
    {
        [Token(Token = "0x4014192")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public string playerAid;

        [Token(Token = "0x6017A98")]
        public _003C_003Ec__DisplayClass243_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A98 token=0x6017A98 RVA=unavailable");
        }

        [Token(Token = "0x6017A99")]
        internal bool _003CRemovePlayerFromGroup_003Eb__0(RaidPlayer player)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A99 token=0x6017A99 RVA=unavailable");
        }
    }

    [Token(Token = "0x2003E38")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass246_0
    {
        [Token(Token = "0x4014193")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public string playerAid;

        [Token(Token = "0x6017A9A")]
        public _003C_003Ec__DisplayClass246_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A9A token=0x6017A9A RVA=unavailable");
        }

        [Token(Token = "0x6017A9B")]
        internal bool _003CRemoveSentInvite_003Eb__0(GroupInvite x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A9B token=0x6017A9B RVA=unavailable");
        }
    }

    [Token(Token = "0x2003E39")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass248_0
    {
        [Token(Token = "0x4014194")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public RaidPlayer player;

        [Token(Token = "0x6017A9C")]
        public _003C_003Ec__DisplayClass248_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A9C token=0x6017A9C RVA=unavailable");
        }

        [Token(Token = "0x6017A9D")]
        internal bool _003CAddPlayerToGroup_003Eb__0(RaidPlayer p)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A9D token=0x6017A9D RVA=unavailable");
        }

        [Token(Token = "0x6017A9E")]
        internal bool _003CAddPlayerToGroup_003Eb__1(RaidPlayer x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A9E token=0x6017A9E RVA=unavailable");
        }
    }

    [Token(Token = "0x2003E3A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass249_0
    {
        [Token(Token = "0x4014195")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public GroupPlayer x;

        [Token(Token = "0x6017A9F")]
        public _003C_003Ec__DisplayClass249_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A9F token=0x6017A9F RVA=unavailable");
        }

        [Token(Token = "0x6017AA0")]
        internal bool _003CUpdatePlayers_003Eb__2(RaidPlayer gp)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017AA0 token=0x6017AA0 RVA=unavailable");
        }
    }

    [Token(Token = "0x2003E3B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass250_0
    {
        [Token(Token = "0x4014196")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public string fromAid;

        [Token(Token = "0x6017AA1")]
        public _003C_003Ec__DisplayClass250_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017AA1 token=0x6017AA1 RVA=unavailable");
        }

        [Token(Token = "0x6017AA2")]
        internal bool _003CCanAcceptInvite_003Eb__0(GroupInvite x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017AA2 token=0x6017AA2 RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003E3C")]
    [CompilerGenerated]
    private struct _003CCheckActiveInvites_003Ed__187 : IAsyncStateMachine
    {
        [Token(Token = "0x4014197")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4014198")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4014199")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public BaseMatchmakerController<TRaidSettings> _003C_003E4__this;

        [Token(Token = "0x401419A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private _003C_003Ec__DisplayClass187_0 _003C_003E8__1;

        [Token(Token = "0x401419B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private GroupInvite _003Cinvite_003E5__2;

        [Token(Token = "0x401419C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x401419D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter<bool> _003C_003Eu__2;

        [Token(Token = "0x6017AA3")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017AA3 token=0x6017AA3 RVA=unavailable");
        }

        [Token(Token = "0x6017AA4")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017AA4 token=0x6017AA4 RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003E3D")]
    [CompilerGenerated]
    private struct _003CDisposeAsync_003Ed__257 : IAsyncStateMachine
    {
        [Token(Token = "0x401419E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401419F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40141A0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public BaseMatchmakerController<TRaidSettings> _003C_003E4__this;

        [Token(Token = "0x40141A1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6017AA5")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017AA5 token=0x6017AA5 RVA=unavailable");
        }

        [Token(Token = "0x6017AA6")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017AA6 token=0x6017AA6 RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003E3E")]
    [CompilerGenerated]
    private struct _003CExitFromMatchMaker_003Ed__219 : IAsyncStateMachine
    {
        [Token(Token = "0x40141A2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40141A3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40141A4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public BaseMatchmakerController<TRaidSettings> _003C_003E4__this;

        [Token(Token = "0x40141A5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x6017AA7")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017AA7 token=0x6017AA7 RVA=unavailable");
        }

        [Token(Token = "0x6017AA8")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017AA8 token=0x6017AA8 RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003E3F")]
    [CompilerGenerated]
    private struct _003CLeaveGroup_003Ed__202 : IAsyncStateMachine
    {
        [Token(Token = "0x40141A6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40141A7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40141A8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public BaseMatchmakerController<TRaidSettings> _003C_003E4__this;

        [Token(Token = "0x40141A9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x6017AA9")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017AA9 token=0x6017AA9 RVA=unavailable");
        }

        [Token(Token = "0x6017AAA")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017AAA token=0x6017AAA RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003E40")]
    [CompilerGenerated]
    private struct _003CStartLookingForGroup_003Ed__207 : IAsyncStateMachine
    {
        [Token(Token = "0x40141AA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40141AB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40141AC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public BaseMatchmakerController<TRaidSettings> _003C_003E4__this;

        [Token(Token = "0x40141AD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x40141AE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter<IResult> _003C_003Eu__2;

        [Token(Token = "0x6017AAB")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017AAB token=0x6017AAB RVA=unavailable");
        }

        [Token(Token = "0x6017AAC")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017AAC token=0x6017AAC RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003E41")]
    [CompilerGenerated]
    private struct _003CStopLookingForGroup_003Ed__208 : IAsyncStateMachine
    {
        [Token(Token = "0x40141AF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40141B0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40141B1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public BaseMatchmakerController<TRaidSettings> _003C_003E4__this;

        [Token(Token = "0x40141B2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x40141B3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter<IResult> _003C_003Eu__2;

        [Token(Token = "0x6017AAD")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017AAD token=0x6017AAD RVA=unavailable");
        }

        [Token(Token = "0x6017AAE")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017AAE token=0x6017AAE RVA=unavailable");
        }
    }

    [Token(Token = "0x4014132")]
    public const int MAX_PMC_COUNT = 5;

    [Token(Token = "0x4014133")]
    public const int MAX_SCAV_COUNT = 4;

    [Token(Token = "0x4014134")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    public static bool StartLookingForGroupByDefault;

    [Token(Token = "0x4014135")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static bool _lookingForGroupBlocked;

    [Token(Token = "0x4014136")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action m_OnGroupCreated;

    [Token(Token = "0x4014137")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action m_OnGroupRemoved;

    [Token(Token = "0x4014138")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action m_OnGroupStatusChanged;

    [Token(Token = "0x4014139")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<bool> m_OnLimitedServersAvailability;

    [Token(Token = "0x401413A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action m_OnActiveInviteCancelled;

    [Token(Token = "0x401413B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action m_OnInviteAccepted;

    [Token(Token = "0x401413C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<GroupInvite> m_OnInviteReceived;

    [Token(Token = "0x401413D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action m_OnInviteInRaidAccepted;

    [Token(Token = "0x401413E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action m_OnInviteInRaidShow;

    [Token(Token = "0x401413F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<EMatchingType> m_OnMatchingTypeUpdate;

    [Token(Token = "0x4014140")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<EMatchingStatus> m_OnMatchingAvailabilityChanged;

    [Token(Token = "0x4014141")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<bool> m_OnLookingForGroupStatusChanged;

    [Token(Token = "0x4014142")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<RaidPlayer, Vector2, bool> m_OnPlayerContextRequest;

    [Token(Token = "0x4014143")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<RaidPlayer, bool> m_OnRaidReadyStatusChanged;

    [Token(Token = "0x4014144")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action m_OnInviteInRaidReceived;

    [Token(Token = "0x4014145")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action m_OnPreTransferLeadership;

    [Token(Token = "0x4014146")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action m_OnMatchingAbortReceived;

    [Token(Token = "0x4014147")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    public readonly BindableState<int> MaxGroupCount;

    [Token(Token = "0x4014148")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    public RaidPlayer CurrentPlayer;

    [Token(Token = "0x4014149")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly List<GroupInvite> _receivedInvites;

    [Token(Token = "0x401414A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private TRaidSettings _backupRaidSettings;

    [Token(Token = "0x401414B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected readonly TRaidSettings _currentRaidSettings;

    [Token(Token = "0x401414C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly string _profileAid;

    [Token(Token = "0x401414D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected readonly IMatchmakerSession<TRaidSettings> _backEndSession;

    [Token(Token = "0x401414E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected readonly ItemUiContext _itemUiContext;

    [Token(Token = "0x401414F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected readonly CompositeDisposable _compositeDisposable;

    [Token(Token = "0x4014150")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private MatchmakerUpdatableGroup _group;

    [Token(Token = "0x4014151")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private bool _isLookingForGroup;

    [Token(Token = "0x4014152")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private bool _isProcessingInvite;

    [Token(Token = "0x4014153")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private bool _isSendingInvite;

    [Token(Token = "0x4014154")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private bool _isSearchingForGame;

    [Token(Token = "0x4014155")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private bool _limitedServersAvailability;

    [Token(Token = "0x4014156")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private EMatchingStatus _matchingStatus;

    [Token(Token = "0x4014157")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected DialogWindowContext _messageWindowContext;

    [Token(Token = "0x4014158")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private SocialNetwork _socialNetwork;

    [Token(Token = "0x4014159")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private readonly BindableList<GroupInvite> SentInvites__BackingField;

    [Token(Token = "0x401415A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private MatchingProgress MatchingProgress__BackingField;

    [Token(Token = "0x401415B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private readonly BindableState<MatchmakerUpdatableGroup> GroupState__BackingField;

    [Token(Token = "0x401415C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private readonly UpdatableBindableList<RaidPlayer> RaidReadyPlayers__BackingField;

    [Token(Token = "0x401415D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private readonly BindableList<RaidPlayer> GroupPlayers__BackingField;

    [Token(Token = "0x401415E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private bool Initialized__BackingField;

    [Token(Token = "0x401415F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private bool GroupStatusSucceed__BackingField;

    [Token(Token = "0x4014160")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private readonly BindableState<bool> LeaderRaidReadyState__BackingField;

    [Token(Token = "0x4014161")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private bool Disposed__BackingField;

    [Token(Token = "0x4014162")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private bool EnforceLocationGroupLimit__BackingField;

    [Token(Token = "0x4014163")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private bool Enabled__BackingField;

    [Token(Token = "0x17003B9F")]
    public abstract bool SupportsLookingForGroup
    {
        [Token(Token = "0x60179B7")]
        get;
    }

    [Token(Token = "0x17003BA0")]
    public BindableList<GroupInvite> SentInvites
    {
        [Token(Token = "0x60179DA")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179DA token=0x60179DA RVA=unavailable"); }
    }

    [Token(Token = "0x17003BA1")]
    public bool IsSearchingForGame
    {
        [Token(Token = "0x60179DB")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179DB token=0x60179DB RVA=unavailable"); }
        [Token(Token = "0x60179DC")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179DC token=0x60179DC RVA=unavailable"); }
    }

    [Token(Token = "0x17003BA2")]
    public LocationSettings.Location SelectedLocation
    {
        [Token(Token = "0x60179DD")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179DD token=0x60179DD RVA=unavailable"); }
    }

    [Token(Token = "0x17003BA3")]
    public MatchingProgress MatchingProgress
    {
        [Token(Token = "0x60179DE")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179DE token=0x60179DE RVA=unavailable"); }
        [Token(Token = "0x60179DF")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179DF token=0x60179DF RVA=unavailable"); }
    }

    [Token(Token = "0x17003BA4")]
    public DateTime MatchingStartTime
    {
        [Token(Token = "0x60179E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179E0 token=0x60179E0 RVA=unavailable"); }
    }

    [Token(Token = "0x17003BA5")]
    public BindableState<MatchmakerUpdatableGroup> GroupState
    {
        [Token(Token = "0x60179E1")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179E1 token=0x60179E1 RVA=unavailable"); }
    }

    [Token(Token = "0x17003BA6")]
    public UpdatableBindableList<RaidPlayer> RaidReadyPlayers
    {
        [Token(Token = "0x60179E2")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179E2 token=0x60179E2 RVA=unavailable"); }
    }

    [Token(Token = "0x17003BA7")]
    public BindableList<RaidPlayer> GroupPlayers
    {
        [Token(Token = "0x60179E3")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179E3 token=0x60179E3 RVA=unavailable"); }
    }

    [Token(Token = "0x17003BA8")]
    public bool Initialized
    {
        [Token(Token = "0x60179E4")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179E4 token=0x60179E4 RVA=unavailable"); }
        [Token(Token = "0x60179E5")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179E5 token=0x60179E5 RVA=unavailable"); }
    }

    [Token(Token = "0x17003BA9")]
    public bool GroupStatusSucceed
    {
        [Token(Token = "0x60179E6")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179E6 token=0x60179E6 RVA=unavailable"); }
        [Token(Token = "0x60179E7")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179E7 token=0x60179E7 RVA=unavailable"); }
    }

    [Token(Token = "0x17003BAA")]
    public BindableState<bool> LeaderRaidReadyState
    {
        [Token(Token = "0x60179E8")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179E8 token=0x60179E8 RVA=unavailable"); }
    }

    [Token(Token = "0x17003BAB")]
    public bool LeaderRaidReadyStatus
    {
        [Token(Token = "0x60179E9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179E9 token=0x60179E9 RVA=unavailable"); }
    }

    [Token(Token = "0x17003BAC")]
    public int TotalReadyGroupPlayers
    {
        [Token(Token = "0x60179EA")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179EA token=0x60179EA RVA=unavailable"); }
    }

    [Token(Token = "0x17003BAD")]
    public bool LookingForGroupBlocked
    {
        [Token(Token = "0x60179EB")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179EB token=0x60179EB RVA=unavailable"); }
    }

    [Token(Token = "0x17003BAE")]
    public bool IsLocalGame
    {
        [Token(Token = "0x60179EC")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179EC token=0x60179EC RVA=unavailable"); }
    }

    [Token(Token = "0x17003BAF")]
    public MatchmakerUpdatableGroup Group
    {
        [Token(Token = "0x60179ED")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179ED token=0x60179ED RVA=unavailable"); }
        [Token(Token = "0x60179EE")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179EE token=0x60179EE RVA=unavailable"); }
    }

    [Token(Token = "0x17003BB0")]
    public bool LimitedServersAvailability
    {
        [Token(Token = "0x60179EF")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179EF token=0x60179EF RVA=unavailable"); }
        [Token(Token = "0x60179F0")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179F0 token=0x60179F0 RVA=unavailable"); }
    }

    [Token(Token = "0x17003BB1")]
    public EMatchingStatus MatchingStatus
    {
        [Token(Token = "0x60179F1")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179F1 token=0x60179F1 RVA=unavailable"); }
        [Token(Token = "0x60179F2")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179F2 token=0x60179F2 RVA=unavailable"); }
    }

    [Token(Token = "0x17003BB2")]
    public bool IsLookingForGroup
    {
        [Token(Token = "0x60179F3")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179F3 token=0x60179F3 RVA=unavailable"); }
        [Token(Token = "0x60179F4")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179F4 token=0x60179F4 RVA=unavailable"); }
    }

    [Token(Token = "0x17003BB3")]
    public EMatchingType CurrentProfileMatchingStatus
    {
        [Token(Token = "0x60179F5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179F5 token=0x60179F5 RVA=unavailable"); }
    }

    [Token(Token = "0x17003BB4")]
    public bool Disposed
    {
        [Token(Token = "0x60179F6")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179F6 token=0x60179F6 RVA=unavailable"); }
        [Token(Token = "0x60179F7")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179F7 token=0x60179F7 RVA=unavailable"); }
    }

    [Token(Token = "0x17003BB5")]
    public bool IsMeInGroup
    {
        [Token(Token = "0x60179F8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179F8 token=0x60179F8 RVA=unavailable"); }
    }

    [Token(Token = "0x17003BB6")]
    public string GroupId
    {
        [Token(Token = "0x60179F9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179F9 token=0x60179F9 RVA=unavailable"); }
    }

    [Token(Token = "0x17003BB7")]
    public bool IsOwner
    {
        [Token(Token = "0x60179FA")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179FA token=0x60179FA RVA=unavailable"); }
    }

    [Token(Token = "0x17003BB8")]
    public bool IsLeader
    {
        [Token(Token = "0x60179FB")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179FB token=0x60179FB RVA=unavailable"); }
    }

    [Token(Token = "0x17003BB9")]
    public bool CanShowGroupPreview
    {
        [Token(Token = "0x60179FC")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179FC token=0x60179FC RVA=unavailable"); }
    }

    [Token(Token = "0x17003BBA")]
    private bool CanHandleNextInvite
    {
        [Token(Token = "0x60179FD")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179FD token=0x60179FD RVA=unavailable"); }
    }

    [Token(Token = "0x17003BBB")]
    public bool CanHandleRaidInvite
    {
        [Token(Token = "0x60179FE")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179FE token=0x60179FE RVA=unavailable"); }
    }

    [Token(Token = "0x17003BBC")]
    private bool IsInviteBlockedByHideout
    {
        [Token(Token = "0x60179FF")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179FF token=0x60179FF RVA=unavailable"); }
    }

    [Token(Token = "0x17003BBD")]
    public virtual bool CoopAvailableForGroup
    {
        [Token(Token = "0x6017A00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A00 token=0x6017A00 RVA=unavailable"); }
    }

    [Token(Token = "0x17003BBE")]
    public bool IsInvited
    {
        [Token(Token = "0x6017A01")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A01 token=0x6017A01 RVA=unavailable"); }
    }

    [Token(Token = "0x17003BBF")]
    public GroupInvite ActiveInvite
    {
        [Token(Token = "0x6017A02")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A02 token=0x6017A02 RVA=unavailable"); }
    }

    [Token(Token = "0x17003BC0")]
    public int MaxGroupPlayersCount
    {
        [Token(Token = "0x6017A03")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A03 token=0x6017A03 RVA=unavailable"); }
    }

    [Token(Token = "0x17003BC1")]
    public bool EnforceLocationGroupLimit
    {
        [Token(Token = "0x6017A04")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A04 token=0x6017A04 RVA=unavailable"); }
        [Token(Token = "0x6017A05")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A05 token=0x6017A05 RVA=unavailable"); }
    }

    [Token(Token = "0x17003BC2")]
    private int MaxLobbyGroupPlayerCount
    {
        [Token(Token = "0x6017A06")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A06 token=0x6017A06 RVA=unavailable"); }
    }

    [Token(Token = "0x17003BC3")]
    public bool GroupIsFull
    {
        [Token(Token = "0x6017A07")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A07 token=0x6017A07 RVA=unavailable"); }
    }

    [Token(Token = "0x17003BC4")]
    public bool Enabled
    {
        [Token(Token = "0x6017A08")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A08 token=0x6017A08 RVA=unavailable"); }
        [Token(Token = "0x6017A09")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A09 token=0x6017A09 RVA=unavailable"); }
    }

    [Token(Token = "0x17003BC5")]
    public string CurrentProfileAid
    {
        [Token(Token = "0x6017A0A")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A0A token=0x6017A0A RVA=unavailable"); }
    }

    [Token(Token = "0x17003BC6")]
    public GroupPlayer MyPlayer
    {
        [Token(Token = "0x6017A0B")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A0B token=0x6017A0B RVA=unavailable"); }
    }

    [Token(Token = "0x140004BD")]
    public event Action OnGroupCreated
    {
        [Token(Token = "0x60179B8")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179B8 token=0x60179B8 RVA=unavailable"); }
        [Token(Token = "0x60179B9")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179B9 token=0x60179B9 RVA=unavailable"); }
    }

    [Token(Token = "0x140004BE")]
    public event Action OnGroupRemoved
    {
        [Token(Token = "0x60179BA")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179BA token=0x60179BA RVA=unavailable"); }
        [Token(Token = "0x60179BB")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179BB token=0x60179BB RVA=unavailable"); }
    }

    [Token(Token = "0x140004BF")]
    public event Action OnGroupStatusChanged
    {
        [Token(Token = "0x60179BC")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179BC token=0x60179BC RVA=unavailable"); }
        [Token(Token = "0x60179BD")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179BD token=0x60179BD RVA=unavailable"); }
    }

    [Token(Token = "0x140004C0")]
    public event Action<bool> OnLimitedServersAvailability
    {
        [Token(Token = "0x60179BE")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179BE token=0x60179BE RVA=unavailable"); }
        [Token(Token = "0x60179BF")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179BF token=0x60179BF RVA=unavailable"); }
    }

    [Token(Token = "0x140004C1")]
    public event Action OnActiveInviteCancelled
    {
        [Token(Token = "0x60179C0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179C0 token=0x60179C0 RVA=unavailable"); }
        [Token(Token = "0x60179C1")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179C1 token=0x60179C1 RVA=unavailable"); }
    }

    [Token(Token = "0x140004C2")]
    public event Action OnInviteAccepted
    {
        [Token(Token = "0x60179C2")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179C2 token=0x60179C2 RVA=unavailable"); }
        [Token(Token = "0x60179C3")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179C3 token=0x60179C3 RVA=unavailable"); }
    }

    [Token(Token = "0x140004C3")]
    public event Action<GroupInvite> OnInviteReceived
    {
        [Token(Token = "0x60179C4")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179C4 token=0x60179C4 RVA=unavailable"); }
        [Token(Token = "0x60179C5")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179C5 token=0x60179C5 RVA=unavailable"); }
    }

    [Token(Token = "0x140004C4")]
    public event Action OnInviteInRaidAccepted
    {
        [Token(Token = "0x60179C6")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179C6 token=0x60179C6 RVA=unavailable"); }
        [Token(Token = "0x60179C7")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179C7 token=0x60179C7 RVA=unavailable"); }
    }

    [Token(Token = "0x140004C5")]
    public event Action OnInviteInRaidShow
    {
        [Token(Token = "0x60179C8")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179C8 token=0x60179C8 RVA=unavailable"); }
        [Token(Token = "0x60179C9")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179C9 token=0x60179C9 RVA=unavailable"); }
    }

    [Token(Token = "0x140004C6")]
    public event Action<EMatchingType> OnMatchingTypeUpdate
    {
        [Token(Token = "0x60179CA")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179CA token=0x60179CA RVA=unavailable"); }
        [Token(Token = "0x60179CB")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179CB token=0x60179CB RVA=unavailable"); }
    }

    [Token(Token = "0x140004C7")]
    public event Action<EMatchingStatus> OnMatchingAvailabilityChanged
    {
        [Token(Token = "0x60179CC")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179CC token=0x60179CC RVA=unavailable"); }
        [Token(Token = "0x60179CD")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179CD token=0x60179CD RVA=unavailable"); }
    }

    [Token(Token = "0x140004C8")]
    public event Action<bool> OnLookingForGroupStatusChanged
    {
        [Token(Token = "0x60179CE")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179CE token=0x60179CE RVA=unavailable"); }
        [Token(Token = "0x60179CF")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179CF token=0x60179CF RVA=unavailable"); }
    }

    [Token(Token = "0x140004C9")]
    public event Action<RaidPlayer, Vector2, bool> OnPlayerContextRequest
    {
        [Token(Token = "0x60179D0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179D0 token=0x60179D0 RVA=unavailable"); }
        [Token(Token = "0x60179D1")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179D1 token=0x60179D1 RVA=unavailable"); }
    }

    [Token(Token = "0x140004CA")]
    public event Action<RaidPlayer, bool> OnRaidReadyStatusChanged
    {
        [Token(Token = "0x60179D2")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179D2 token=0x60179D2 RVA=unavailable"); }
        [Token(Token = "0x60179D3")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179D3 token=0x60179D3 RVA=unavailable"); }
    }

    [Token(Token = "0x140004CB")]
    public event Action OnInviteInRaidReceived
    {
        [Token(Token = "0x60179D4")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179D4 token=0x60179D4 RVA=unavailable"); }
        [Token(Token = "0x60179D5")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179D5 token=0x60179D5 RVA=unavailable"); }
    }

    [Token(Token = "0x140004CC")]
    public event Action OnPreTransferLeadership
    {
        [Token(Token = "0x60179D6")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179D6 token=0x60179D6 RVA=unavailable"); }
        [Token(Token = "0x60179D7")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179D7 token=0x60179D7 RVA=unavailable"); }
    }

    [Token(Token = "0x140004CD")]
    public event Action OnMatchingAbortReceived
    {
        [Token(Token = "0x60179D8")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179D8 token=0x60179D8 RVA=unavailable"); }
        [Token(Token = "0x60179D9")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179D9 token=0x60179D9 RVA=unavailable"); }
    }

    [Token(Token = "0x6017A0C")]
    protected BaseMatchmakerController(
        IMatchmakerSession<TRaidSettings> session,
        TRaidSettings raidSettings,
        SocialNetwork socialNetwork,
        bool notificationsEnabled
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A0C token=0x6017A0C RVA=unavailable");
    }

    [Token(Token = "0x6017A0D")]
    private void ApplicationQuittingHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A0D token=0x6017A0D RVA=unavailable");
    }

    [Token(Token = "0x6017A0E")]
    public void StartGame()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A0E token=0x6017A0E RVA=unavailable");
    }

    [Token(Token = "0x6017A0F")]
    private void RaidReadyStatusHandler(RaidPlayer _, bool __)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A0F token=0x6017A0F RVA=unavailable");
    }

    [Token(Token = "0x6017A10")]
    public bool HasLockedScav(out string playerName, out double farScavTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A10 token=0x6017A10 RVA=unavailable");
    }

    [Token(Token = "0x6017A11")]
    public void RefreshGroupStatus(bool force = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A11 token=0x6017A11 RVA=unavailable");
    }

    [Token(Token = "0x6017A12")]
    public void GetGroupStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A12 token=0x6017A12 RVA=unavailable");
    }

    [Token(Token = "0x6017A13")]
    protected void ApplyRaidSettings(TRaidSettings raidSettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A13 token=0x6017A13 RVA=unavailable");
    }

    [Token(Token = "0x6017A14")]
    public void UpdateMatchmakerSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A14 token=0x6017A14 RVA=unavailable");
    }

    [Token(Token = "0x6017A15")]
    public void UpdateMaxGroupCount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A15 token=0x6017A15 RVA=unavailable");
    }

    [Token(Token = "0x6017A16")]
    public void ResetMaxGroupCount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A16 token=0x6017A16 RVA=unavailable");
    }

    [Token(Token = "0x6017A17")]
    private void CheckAvailability()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A17 token=0x6017A17 RVA=unavailable");
    }

    [Token(Token = "0x6017A18")]
    [AsyncStateMachine(typeof(BaseMatchmakerController<>._003CCheckActiveInvites_003Ed__187))]
    private Task CheckActiveInvites()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A18 token=0x6017A18 RVA=unavailable");
    }

    [Token(Token = "0x6017A19")]
    protected abstract DialogWindowContext ShowInviteInGroupWindow(GroupInvite groupInvite);

    [Token(Token = "0x6017A1A")]
    private void RevertRaidSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A1A token=0x6017A1A RVA=unavailable");
    }

    [Token(Token = "0x6017A1B")]
    private void CreateRaidPlayer(Profile mainProfile, Profile profileOfPet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A1B token=0x6017A1B RVA=unavailable");
    }

    [Token(Token = "0x6017A1C")]
    protected abstract PlayerInfo CreateRaidPlayerInfo(Profile mainProfile, Profile profileOfPet);

    [Token(Token = "0x6017A1D")]
    public void ReportNickname(string accountID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A1D token=0x6017A1D RVA=unavailable");
    }

    [Token(Token = "0x6017A1E")]
    public bool CanReportPlayer(string accountId, EReportType reportType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A1E token=0x6017A1E RVA=unavailable");
    }

    [Token(Token = "0x6017A1F")]
    private void AcceptInvitation(GroupInvite invite)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A1F token=0x6017A1F RVA=unavailable");
    }

    [Token(Token = "0x6017A20")]
    private void CheckAndDeclineInvitation(GroupInvite invite)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A20 token=0x6017A20 RVA=unavailable");
    }

    [Token(Token = "0x6017A21")]
    private void DeclineInvitation(GroupInvite invite)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A21 token=0x6017A21 RVA=unavailable");
    }

    [Token(Token = "0x6017A22")]
    public Task UpdateStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A22 token=0x6017A22 RVA=unavailable");
    }

    [Token(Token = "0x6017A23")]
    private void UpdateStatus(Action callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A23 token=0x6017A23 RVA=unavailable");
    }

    [Token(Token = "0x6017A24")]
    public bool IsInGroup(string profileAid)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A24 token=0x6017A24 RVA=unavailable");
    }

    [Token(Token = "0x6017A25")]
    public void TransferLeadership(string newLeaderAid, Action callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A25 token=0x6017A25 RVA=unavailable");
    }

    [Token(Token = "0x6017A26")]
    public void DisbandGroup([Optional] Action callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A26 token=0x6017A26 RVA=unavailable");
    }

    [Token(Token = "0x6017A27")]
    [AsyncStateMachine(typeof(BaseMatchmakerController<>._003CLeaveGroup_003Ed__202))]
    public Task LeaveGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A27 token=0x6017A27 RVA=unavailable");
    }

    [Token(Token = "0x6017A28")]
    public void SendInvite(string accountId, bool inLobby, Action callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A28 token=0x6017A28 RVA=unavailable");
    }

    [Token(Token = "0x6017A29")]
    private void SendInvite(RaidPlayer player, bool inLobby, Action callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A29 token=0x6017A29 RVA=unavailable");
    }

    [Token(Token = "0x6017A2A")]
    private void CreateRaidGroup([Optional] Action callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A2A token=0x6017A2A RVA=unavailable");
    }

    [Token(Token = "0x6017A2B")]
    public void CancelInvite(string playerAid, Action callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A2B token=0x6017A2B RVA=unavailable");
    }

    [Token(Token = "0x6017A2C")]
    [AsyncStateMachine(typeof(BaseMatchmakerController<>._003CStartLookingForGroup_003Ed__207))]
    public Task StartLookingForGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A2C token=0x6017A2C RVA=unavailable");
    }

    [Token(Token = "0x6017A2D")]
    [AsyncStateMachine(typeof(BaseMatchmakerController<>._003CStopLookingForGroup_003Ed__208))]
    public Task StopLookingForGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A2D token=0x6017A2D RVA=unavailable");
    }

    [Token(Token = "0x6017A2E")]
    public void RemovePlayerFromGroup(string playerAid, Action callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A2E token=0x6017A2E RVA=unavailable");
    }

    [Token(Token = "0x6017A2F")]
    public bool IsInvitedByMe(string playerAid)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A2F token=0x6017A2F RVA=unavailable");
    }

    [Token(Token = "0x6017A30")]
    public EMatchingType GetMatchingType(string profileAid)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A30 token=0x6017A30 RVA=unavailable");
    }

    [Token(Token = "0x6017A31")]
    public virtual void OpenPlayerProfile(string accountId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A31 token=0x6017A31 RVA=unavailable");
    }

    [Token(Token = "0x6017A32")]
    private RaidPlayer GetPlayerByAid(string profileAid)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A32 token=0x6017A32 RVA=unavailable");
    }

    [Token(Token = "0x6017A33")]
    public void SetCurrentPlayerReadyStatus(bool isReady, [Optional] Action callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A33 token=0x6017A33 RVA=unavailable");
    }

    [Token(Token = "0x6017A34")]
    private void SetReadyRaidStatusCallback(bool status, Action callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A34 token=0x6017A34 RVA=unavailable");
    }

    [Token(Token = "0x6017A35")]
    public bool GetReadyStatus(string profileAid)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A35 token=0x6017A35 RVA=unavailable");
    }

    [Token(Token = "0x6017A36")]
    public virtual void StartSearchingForGame()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A36 token=0x6017A36 RVA=unavailable");
    }

    [Token(Token = "0x6017A37")]
    public void ResetMatchingTimeUI()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A37 token=0x6017A37 RVA=unavailable");
    }

    [Token(Token = "0x6017A38")]
    [AsyncStateMachine(typeof(BaseMatchmakerController<>._003CExitFromMatchMaker_003Ed__219))]
    public Task ExitFromMatchMaker()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A38 token=0x6017A38 RVA=unavailable");
    }

    [Token(Token = "0x6017A39")]
    protected virtual void NotificationReceivedHandler(Notification notification)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A39 token=0x6017A39 RVA=unavailable");
    }

    [Token(Token = "0x6017A3A")]
    public virtual void MatchingAbort()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A3A token=0x6017A3A RVA=unavailable");
    }

    [Token(Token = "0x6017A3B")]
    private void PlayerRaidReadyHandler(NotificationGroupMatchRaidReady notificationGroupMatchRaidReady)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A3B token=0x6017A3B RVA=unavailable");
    }

    [Token(Token = "0x6017A3C")]
    protected virtual void ShowInviteInRaidWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A3C token=0x6017A3C RVA=unavailable");
    }

    [Token(Token = "0x6017A3D")]
    protected void InvokeOnInviteInRaidReceived()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A3D token=0x6017A3D RVA=unavailable");
    }

    [Token(Token = "0x6017A3E")]
    protected void InvokeOnInviteInRaidShow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A3E token=0x6017A3E RVA=unavailable");
    }

    [Token(Token = "0x6017A3F")]
    private void PlayerRaidNotReadyHandler(NotificationGroupMatchRaidNotReady notificationGroupMatchRaidNotReady)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A3F token=0x6017A3F RVA=unavailable");
    }

    [Token(Token = "0x6017A40")]
    public abstract RaidGroupContextInteractions GetContextInteractions(
        GroupPlayer player,
        bool canShowProfile,
        bool inLobby = false,
        bool allowFriendPin = false
    );

    [Token(Token = "0x6017A41")]
    protected void ShowInteractionWindow(ERaidPlayerButton button, Action acceptAction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A41 token=0x6017A41 RVA=unavailable");
    }

    [Token(Token = "0x6017A42")]
    private void RemoveGroup(bool revertSettings = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A42 token=0x6017A42 RVA=unavailable");
    }

    [Token(Token = "0x6017A43")]
    private void GroupDisbanded()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A43 token=0x6017A43 RVA=unavailable");
    }

    [Token(Token = "0x6017A44")]
    private void GroupLeaderChanged(NotificationLeaderChanged notification)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A44 token=0x6017A44 RVA=unavailable");
    }

    [Token(Token = "0x6017A45")]
    private void PlayerAcceptInvite(NotificationInviteAccept notification)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A45 token=0x6017A45 RVA=unavailable");
    }

    [Token(Token = "0x6017A46")]
    private void PlayerDeclineInvite(NotificationInviteDecline notification)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A46 token=0x6017A46 RVA=unavailable");
    }

    [Token(Token = "0x6017A47")]
    private void PlayerLeftGroup(NotificationGroupLeft notification)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A47 token=0x6017A47 RVA=unavailable");
    }

    [Token(Token = "0x6017A48")]
    private void InviteCanceled(NotificationInviteCanceled notification)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A48 token=0x6017A48 RVA=unavailable");
    }

    [Token(Token = "0x6017A49")]
    private void InviteExpired(NotificationInviteExpired notification)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A49 token=0x6017A49 RVA=unavailable");
    }

    [Token(Token = "0x6017A4A")]
    private void InviteCanceled(string playerAid)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A4A token=0x6017A4A RVA=unavailable");
    }

    [Token(Token = "0x6017A4B")]
    private void InviteReceived(NotificationInviteReceived notification)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A4B token=0x6017A4B RVA=unavailable");
    }

    [Token(Token = "0x6017A4C")]
    private void RemoveInvite(string ownerAid)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A4C token=0x6017A4C RVA=unavailable");
    }

    [Token(Token = "0x6017A4D")]
    private void ClearInvites()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A4D token=0x6017A4D RVA=unavailable");
    }

    [Token(Token = "0x6017A4E")]
    public void CreateGroupForSoloPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A4E token=0x6017A4E RVA=unavailable");
    }

    [Token(Token = "0x6017A4F")]
    private void ChangeLeader(string playerAid)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A4F token=0x6017A4F RVA=unavailable");
    }

    [Token(Token = "0x6017A50")]
    private void RemovePlayerFromGroup(string playerAid)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A50 token=0x6017A50 RVA=unavailable");
    }

    [Token(Token = "0x6017A51")]
    private void AddSentInvite(GroupInvite invite)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A51 token=0x6017A51 RVA=unavailable");
    }

    [Token(Token = "0x6017A52")]
    private bool IsEmptyGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A52 token=0x6017A52 RVA=unavailable");
    }

    [Token(Token = "0x6017A53")]
    private void RemoveSentInvite(string playerAid)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A53 token=0x6017A53 RVA=unavailable");
    }

    [Token(Token = "0x6017A54")]
    private void ClearSentInvites()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A54 token=0x6017A54 RVA=unavailable");
    }

    [Token(Token = "0x6017A55")]
    private void AddPlayerToGroup(RaidPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A55 token=0x6017A55 RVA=unavailable");
    }

    [Token(Token = "0x6017A56")]
    private void UpdatePlayers(GroupPlayer[] players)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A56 token=0x6017A56 RVA=unavailable");
    }

    [Token(Token = "0x6017A57")]
    private bool CanAcceptInvite(string fromAid)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A57 token=0x6017A57 RVA=unavailable");
    }

    [Token(Token = "0x6017A58")]
    private bool IsInviteGroupFull(GroupInvite invite)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A58 token=0x6017A58 RVA=unavailable");
    }

    [Token(Token = "0x6017A59")]
    private bool ExceedsGroupLimit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A59 token=0x6017A59 RVA=unavailable");
    }

    [Token(Token = "0x6017A5A")]
    private void KickPlayerExceedingGroupLimit(string playerAid)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A5A token=0x6017A5A RVA=unavailable");
    }

    [Token(Token = "0x6017A5B")]
    private void DisplayGroupLimitExceededNotification()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A5B token=0x6017A5B RVA=unavailable");
    }

    [Token(Token = "0x6017A5C")]
    public void RequestContextMenuForPlayer(RaidPlayer player, Vector2 position, bool allowFriendPin = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A5C token=0x6017A5C RVA=unavailable");
    }

    [Token(Token = "0x6017A5D")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A5D token=0x6017A5D RVA=unavailable");
    }

    [Token(Token = "0x6017A5E")]
    [AsyncStateMachine(typeof(BaseMatchmakerController<>._003CDisposeAsync_003Ed__257))]
    protected virtual Task DisposeAsync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A5E token=0x6017A5E RVA=unavailable");
    }

    [Token(Token = "0x6017A5F")]
    [CompilerGenerated]
    private void _003C_002Ector_003Eb__175_0(int _, int __)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A5F token=0x6017A5F RVA=unavailable");
    }

    [Token(Token = "0x6017A60")]
    [CompilerGenerated]
    private void _003CGetGroupStatus_003Eb__181_0(Result<MatchmakerGroupStatus<TRaidSettings>> groupStatusResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A60 token=0x6017A60 RVA=unavailable");
    }

    [Token(Token = "0x6017A61")]
    [CompilerGenerated]
    private bool _003CStartLookingForGroup_003Eb__207_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A61 token=0x6017A61 RVA=unavailable");
    }

    [Token(Token = "0x6017A62")]
    [CompilerGenerated]
    private bool _003CStopLookingForGroup_003Eb__208_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A62 token=0x6017A62 RVA=unavailable");
    }

    [Token(Token = "0x6017A63")]
    [CompilerGenerated]
    private bool _003CUpdatePlayers_003Eb__249_0(GroupPlayer x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017A63 token=0x6017A63 RVA=unavailable");
    }
}
