// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using EFT;
using EFT.Interactive;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200035C")]
public class BotRequestController
{
    [Token(Token = "0x40011A1")]
    public const float PHRASE_DIST_SQRT = 25f;

    [Token(Token = "0x40011A2")]
    private const float DELTA_TIME_ACTIVATE_REQUEST_SEC = 10f;

    [Token(Token = "0x40011A3")]
    private const float DELTA_TIME_SEARCH_REQUEST_FO_SELF = 10f;

    [Token(Token = "0x40011A4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    public BotRequest CurRequest;

    [Token(Token = "0x40011A5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly BotOwner _owner;

    [Token(Token = "0x40011A6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private float _nextFindTime;

    [Token(Token = "0x40011A7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
    private float _nextRequestTime;

    [Token(Token = "0x40011A8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private float _nextGoToPointRequestTime;

    [Token(Token = "0x40011A9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
    private float _nextThrowGrenadeRequestTime;

    [Token(Token = "0x40011AA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private BotGroupRequestController _groupRequestController;

    [Token(Token = "0x40011AB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private readonly Dictionary<BotRequestType, float> _blockUntil;

    [Token(Token = "0x40011AC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private float _lastSetRequestTime;

    [Token(Token = "0x170004E8")]
    public float LastSetRequestTime
    {
        [Token(Token = "0x60015DE")]
        [Address(RVA = "0x715F40", Offset = "0x714940", VA = "0x180715F40")]
        get
        {
            // Reimplemented token=0x060015DE nativeRVA=0x715F40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._lastSetRequestTime;
        }
    }

    [Token(Token = "0x170004E9")]
    public BotGroupRequestController GroupRequestController
    {
        [Token(Token = "0x60015DF")]
        [Address(RVA = "0xC0E750", Offset = "0xC0D150", VA = "0x180C0E750")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015DF token=0x60015DF RVA=0xC0E750"); }
    }

    [Token(Token = "0x60015E0")]
    public int GetRequestsCount<T>()
        where T : BotRequest
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015E0 token=0x60015E0 RVA=unavailable");
    }

    [Token(Token = "0x60015E1")]
    [Address(RVA = "0xC0E980", Offset = "0xC0D380", VA = "0x180C0E980")]
    private void OnAddRequest(BotRequest obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015E1 token=0x60015E1 RVA=0xC0E980");
    }

    [Token(Token = "0x60015E2")]
    [Address(RVA = "0xC0EA20", Offset = "0xC0D420", VA = "0x180C0EA20")]
    public BotRequestController(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015E2 token=0x60015E2 RVA=0xC0EA20");
    }

    [Token(Token = "0x60015E3")]
    [Address(RVA = "0xC0EE60", Offset = "0xC0D860", VA = "0x180C0EE60")]
    public bool TryThrowSuppressionRequest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015E3 token=0x60015E3 RVA=0xC0EE60");
    }

    [Token(Token = "0x60015E4")]
    [Address(RVA = "0xC0EFA0", Offset = "0xC0D9A0", VA = "0x180C0EFA0")]
    public bool TryActivateGoToPointRequest(Vector3 point, [Optional] Action completeCallback, [Optional] Action disposeCallback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015E4 token=0x60015E4 RVA=0xC0EFA0");
    }

    [Token(Token = "0x60015E5")]
    [Address(RVA = "0xC0F060", Offset = "0xC0DA60", VA = "0x180C0F060")]
    public bool TryActivateThrowGrenadeRequest(Vector3 placeToThrow, ThrowWeapType? throwType, out ThrowGrenadePointRequest request)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015E5 token=0x60015E5 RVA=0xC0F060");
    }

    [Token(Token = "0x60015E6")]
    [Address(RVA = "0xC0F320", Offset = "0xC0DD20", VA = "0x180C0F320")]
    public bool TryActivateOpenDoorRequest(Door door, Action completeCallback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015E6 token=0x60015E6 RVA=0xC0F320");
    }

    [Token(Token = "0x60015E7")]
    [Address(RVA = "0xC0F3C0", Offset = "0xC0DDC0", VA = "0x180C0F3C0")]
    public bool TryActivateThrowGrenadeRequestToPlace(Player targetToThrow, [Optional] Action callbackFinish)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015E7 token=0x60015E7 RVA=0xC0F3C0");
    }

    [Token(Token = "0x60015E8")]
    [Address(RVA = "0xC0F510", Offset = "0xC0DF10", VA = "0x180C0F510")]
    public bool TryActivateThrowGrenadeRequest(
        Player targetToThrow,
        [Optional] [DefaultParameterValue(false)] bool onlyCached,
        [Optional] Action callbackFinish
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015E8 token=0x60015E8 RVA=0xC0F510");
    }

    [Token(Token = "0x60015E9")]
    [Address(RVA = "0xC0F870", Offset = "0xC0E270", VA = "0x180C0F870")]
    public void TrySayNegative(IPlayer player, BotRequestType rejectedRequest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015E9 token=0x60015E9 RVA=0xC0F870");
    }

    [Token(Token = "0x60015EA")]
    [Address(RVA = "0xC0F9D0", Offset = "0xC0E3D0", VA = "0x180C0F9D0")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015EA token=0x60015EA RVA=0xC0F9D0");
    }

    [Token(Token = "0x60015EB")]
    [Address(RVA = "0xC0FAC0", Offset = "0xC0E4C0", VA = "0x180C0FAC0")]
    public void TryToFind()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015EB token=0x60015EB RVA=0xC0FAC0");
    }

    [Token(Token = "0x60015EC")]
    [Address(RVA = "0xC0FBB0", Offset = "0xC0E5B0", VA = "0x180C0FBB0")]
    public void SetCurrentRequest(BotRequest possibleRequest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015EC token=0x60015EC RVA=0xC0FBB0");
    }

    [Token(Token = "0x60015ED")]
    [Address(RVA = "0xC0FD40", Offset = "0xC0E740", VA = "0x180C0FD40")]
    public void CompleteRequest(BotRequest botRequest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015ED token=0x60015ED RVA=0xC0FD40");
    }

    [Token(Token = "0x60015EE")]
    [Address(RVA = "0xC10160", Offset = "0xC0EB60", VA = "0x180C10160")]
    public void ResetTimer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015EE token=0x60015EE RVA=0xC10160");
    }

    [Token(Token = "0x60015EF")]
    [Address(RVA = "0xC10170", Offset = "0xC0EB70", VA = "0x180C10170")]
    public void RemoveAllRequestByRequester(Player getPlayer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015EF token=0x60015EF RVA=0xC10170");
    }

    [Token(Token = "0x60015F0")]
    [Address(RVA = "0x7B4490", Offset = "0x7B2E90", VA = "0x1807B4490")]
    public bool HaveActivatedRequests()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015F0 token=0x60015F0 RVA=0x7B4490");
    }

    [Token(Token = "0x60015F1")]
    [Address(RVA = "0xC10190", Offset = "0xC0EB90", VA = "0x180C10190")]
    public bool TryStopCurrent(Player player, bool withTalk = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015F1 token=0x60015F1 RVA=0xC10190");
    }

    [Token(Token = "0x60015F2")]
    [Address(RVA = "0xC10260", Offset = "0xC0EC60", VA = "0x180C10260")]
    public void DoNotAcceptRequests(BotRequest lastRequestFailed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015F2 token=0x60015F2 RVA=0xC10260");
    }

    [Token(Token = "0x60015F3")]
    [Address(RVA = "0xC10330", Offset = "0xC0ED30", VA = "0x180C10330")]
    public bool IsAvailableByTime(BotRequestType brt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015F3 token=0x60015F3 RVA=0xC10330");
    }

    [Token(Token = "0x60015F4")]
    [Address(RVA = "0xC103E0", Offset = "0xC0EDE0", VA = "0x180C103E0")]
    private bool CanActivateRequest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015F4 token=0x60015F4 RVA=0xC103E0");
    }

    [Token(Token = "0x60015F5")]
    [Address(RVA = "0xC10430", Offset = "0xC0EE30", VA = "0x180C10430")]
    private void CheckIsCurRequestEnds()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015F5 token=0x60015F5 RVA=0xC10430");
    }

    [Token(Token = "0x60015F6")]
    [Address(RVA = "0xC104C0", Offset = "0xC0EEC0", VA = "0x180C104C0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015F6 token=0x60015F6 RVA=0xC104C0");
    }
}
