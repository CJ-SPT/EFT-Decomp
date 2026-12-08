// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT;
using EFT.Interactive;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20005B4")]
public class BotGroupRequestController
{
    [Serializable]
    [Token(Token = "0x20005B5")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4001F21")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4001F22")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Action _003C_003E9__16_0;

        [Token(Token = "0x6002A8C")]
        [Address(RVA = "0x1B36AD0", Offset = "0x1B354D0", VA = "0x181B36AD0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A8C token=0x6002A8C RVA=0x1B36AD0");
        }

        [Token(Token = "0x6002A8D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A8D token=0x6002A8D RVA=0x6C2000");
        }

        [Token(Token = "0x6002A8E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CTryActivateThrowGrenadeRequest_003Eb__16_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A8E token=0x6002A8E RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x20005B6")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__8<T>
        where T : BotRequest
    {
        [Token(Token = "0x4001F23")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec__8<T> _003C_003E9;

        [Token(Token = "0x4001F24")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Func<BotRequest, bool> _003C_003E9__8_0;

        [Token(Token = "0x6002A8F")]
        static _003C_003Ec__8()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A8F token=0x6002A8F RVA=unavailable");
        }

        [Token(Token = "0x6002A90")]
        public _003C_003Ec__8()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A90 token=0x6002A90 RVA=unavailable");
        }

        [Token(Token = "0x6002A91")]
        internal bool _003CGetRequestsCount_003Eb__8_0(BotRequest x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A91 token=0x6002A91 RVA=unavailable");
        }
    }

    [Token(Token = "0x20005B7")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass10_0
    {
        [Token(Token = "0x4001F25")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Player requester;

        [Token(Token = "0x6002A92")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass10_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A92 token=0x6002A92 RVA=0x6C2000");
        }

        [Token(Token = "0x6002A93")]
        [Address(RVA = "0x1B36B70", Offset = "0x1B35570", VA = "0x181B36B70")]
        internal bool _003CRemoveAllRequestByRequester_003Eb__0(BotRequest x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A93 token=0x6002A93 RVA=0x1B36B70");
        }
    }

    [Token(Token = "0x4001F1E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly List<BotRequest> _listOfRequests;

    [Token(Token = "0x4001F1F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly BotsGroup _botGroup;

    [Token(Token = "0x4001F20")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Action<BotRequest> m_OnAddRequest;

    [Token(Token = "0x17000696")]
    public int RequestsCount
    {
        [Token(Token = "0x6002A72")]
        [Address(RVA = "0x1B33000", Offset = "0x1B31A00", VA = "0x181B33000")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A72 token=0x6002A72 RVA=0x1B33000"); }
    }

    [Token(Token = "0x14000052")]
    public event Action<BotRequest> OnAddRequest
    {
        [Token(Token = "0x6002A70")]
        [Address(RVA = "0x1B32DE0", Offset = "0x1B317E0", VA = "0x181B32DE0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A70 token=0x6002A70 RVA=0x1B32DE0"); }
        [Token(Token = "0x6002A71")]
        [Address(RVA = "0x1B32EF0", Offset = "0x1B318F0", VA = "0x181B32EF0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A71 token=0x6002A71 RVA=0x1B32EF0"); }
    }

    [Token(Token = "0x6002A73")]
    [Address(RVA = "0x1B33050", Offset = "0x1B31A50", VA = "0x181B33050")]
    public BotGroupRequestController(BotsGroup botGroup)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A73 token=0x6002A73 RVA=0x1B33050");
    }

    [Token(Token = "0x6002A74")]
    public int GetRequestsCount<T>()
        where T : BotRequest
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A74 token=0x6002A74 RVA=unavailable");
    }

    [Token(Token = "0x6002A75")]
    [Address(RVA = "0x1B33170", Offset = "0x1B31B70", VA = "0x181B33170")]
    public void FindForMe(BotOwner executer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A75 token=0x6002A75 RVA=0x1B33170");
    }

    [Token(Token = "0x6002A76")]
    [Address(RVA = "0x1B335E0", Offset = "0x1B31FE0", VA = "0x181B335E0")]
    public void RemoveAllRequestByRequester(Player requester)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A76 token=0x6002A76 RVA=0x1B335E0");
    }

    [Token(Token = "0x6002A77")]
    [Address(RVA = "0x1B337E0", Offset = "0x1B321E0", VA = "0x181B337E0")]
    public bool TryAddRequest(BotRequest request)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A77 token=0x6002A77 RVA=0x1B337E0");
    }

    [Token(Token = "0x6002A78")]
    [Address(RVA = "0x1B33BA0", Offset = "0x1B325A0", VA = "0x181B33BA0")]
    public bool TryActivateSuppressionRequest(IPlayer requester, EnemyInfo enemy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A78 token=0x6002A78 RVA=0x1B33BA0");
    }

    [Token(Token = "0x6002A79")]
    [Address(RVA = "0x1B33D70", Offset = "0x1B32770", VA = "0x181B33D70")]
    public bool TryActivateThrowGrenadeRequest(
        IPlayer requester,
        Vector3 placeToThrow,
        ThrowWeapType? throwType,
        out ThrowGrenadePointRequest request
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A79 token=0x6002A79 RVA=0x1B33D70");
    }

    [Token(Token = "0x6002A7A")]
    [Address(RVA = "0x1B33F00", Offset = "0x1B32900", VA = "0x181B33F00")]
    public bool TryActivateThrowGrenadeRequest(IPlayer requester, AIGreanageThrowData throwData, out ThrowGrenadePointRequest request)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A7A token=0x6002A7A RVA=0x1B33F00");
    }

    [Token(Token = "0x6002A7B")]
    [Address(RVA = "0x1B340E0", Offset = "0x1B32AE0", VA = "0x181B340E0")]
    public bool TryActivateGoToPointRequest(
        IPlayer requester,
        Vector3 point,
        [Optional] Action completeCallback,
        [Optional] Action disposeCallback
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A7B token=0x6002A7B RVA=0x1B340E0");
    }

    [Token(Token = "0x6002A7C")]
    [Address(RVA = "0x1B34580", Offset = "0x1B32F80", VA = "0x181B34580")]
    public bool TryActivateThrowGrenadeRequest(IPlayer requester, Player targetToThrow, bool onlyCached)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A7C token=0x6002A7C RVA=0x1B34580");
    }

    [Token(Token = "0x6002A7D")]
    [Address(RVA = "0x1B34880", Offset = "0x1B33280", VA = "0x181B34880")]
    public bool TryAskSuppressionRequest(IPlayer requester, EnemyInfo player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A7D token=0x6002A7D RVA=0x1B34880");
    }

    [Token(Token = "0x6002A7E")]
    [Address(RVA = "0x1B34A50", Offset = "0x1B33450", VA = "0x181B34A50")]
    public bool TryAskHideRequest(IPlayer requester)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A7E token=0x6002A7E RVA=0x1B34A50");
    }

    [Token(Token = "0x6002A7F")]
    [Address(RVA = "0x1B34C10", Offset = "0x1B33610", VA = "0x181B34C10")]
    public void TryAskHideRequest(IPlayer player, BotOwner posibleExecuter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A7F token=0x6002A7F RVA=0x1B34C10");
    }

    [Token(Token = "0x6002A80")]
    [Address(RVA = "0x1B34E00", Offset = "0x1B33800", VA = "0x181B34E00")]
    public bool TryAskFollowMeRequest(IPlayer player, BotOwner posibleExecuter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A80 token=0x6002A80 RVA=0x1B34E00");
    }

    [Token(Token = "0x6002A81")]
    [Address(RVA = "0x1B34FF0", Offset = "0x1B339F0", VA = "0x181B34FF0")]
    public void TryActivateSuppressionRequest(IPlayer player, BotOwner posibleExecuter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A81 token=0x6002A81 RVA=0x1B34FF0");
    }

    [Token(Token = "0x6002A82")]
    [Address(RVA = "0x1B351A0", Offset = "0x1B33BA0", VA = "0x181B351A0")]
    public bool TryActivateGetInCover(IPlayer player, BotOwner posibleExecuter, Vector3? nearestPoint, float period = -1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A82 token=0x6002A82 RVA=0x1B351A0");
    }

    [Token(Token = "0x6002A83")]
    [Address(RVA = "0x1B354E0", Offset = "0x1B33EE0", VA = "0x181B354E0")]
    public bool TryActivateThrowGrenadeRequest(IPlayer requester, BotOwner posibleExecuter, [Optional] ThrowWeapType? throwType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A83 token=0x6002A83 RVA=0x1B354E0");
    }

    [Token(Token = "0x6002A84")]
    [Address(RVA = "0x1B35700", Offset = "0x1B34100", VA = "0x181B35700")]
    public void TryAskHoldRequest(IPlayer player, BotOwner posibleExecuter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A84 token=0x6002A84 RVA=0x1B35700");
    }

    [Token(Token = "0x6002A85")]
    [Address(RVA = "0x1B35B70", Offset = "0x1B34570", VA = "0x181B35B70")]
    public void TryActivateGoToCheckRequest(IPlayer player, BotOwner posibleExecuter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A85 token=0x6002A85 RVA=0x1B35B70");
    }

    [Token(Token = "0x6002A86")]
    [Address(RVA = "0x1B35DB0", Offset = "0x1B347B0", VA = "0x181B35DB0")]
    public void RemoveRequest(BotRequest botRequest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A86 token=0x6002A86 RVA=0x1B35DB0");
    }

    [Token(Token = "0x6002A87")]
    [Address(RVA = "0x1B35E10", Offset = "0x1B34810", VA = "0x181B35E10")]
    public bool TryActivateThrowGrenadeRequest(
        IPlayer requester,
        Player targetToThrow,
        [Optional] [DefaultParameterValue(false)] bool onlyCached,
        [Optional] Action callbackFinish
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A87 token=0x6002A87 RVA=0x1B35E10");
    }

    [Token(Token = "0x6002A88")]
    [Address(RVA = "0x1B36000", Offset = "0x1B34A00", VA = "0x181B36000")]
    public bool TryActivateWait(IPlayer player, BotOwner posibleExecuter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A88 token=0x6002A88 RVA=0x1B36000");
    }

    [Token(Token = "0x6002A89")]
    [Address(RVA = "0x1B361C0", Offset = "0x1B34BC0", VA = "0x181B361C0")]
    public bool TryActivateOpenDoorRequest(IPlayer requester, Door door, Action completeCallback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A89 token=0x6002A89 RVA=0x1B361C0");
    }

    [Token(Token = "0x6002A8A")]
    [Address(RVA = "0x1B363A0", Offset = "0x1B34DA0", VA = "0x181B363A0")]
    public bool TryActivateThrowGrenadePlaceRequest(IPlayer requester, Player targetToThrow, [Optional] Action callbackFinish)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A8A token=0x6002A8A RVA=0x1B363A0");
    }

    [Token(Token = "0x6002A8B")]
    [Address(RVA = "0x1B36860", Offset = "0x1B35260", VA = "0x181B36860")]
    private bool TryAddRequestByPlayer(IPlayer player, BotRequest request, BotOwner posibleExecuter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A8B token=0x6002A8B RVA=0x1B36860");
    }
}
