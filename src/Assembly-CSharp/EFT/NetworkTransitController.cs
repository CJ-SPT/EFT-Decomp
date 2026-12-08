// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.GlobalEvents;
using EFT.Interactive;
using Il2CppDummyDll;
using JsonType;

namespace EFT;

[Token(Token = "0x20018DF")]
public sealed class NetworkTransitController : ClientTransitController
{
    [Token(Token = "0x20018E0")]
    private sealed class PendingTransitInit
    {
        [Token(Token = "0x400938A")]
        [FieldOffset(Offset = "0x10")]
        public int PlayerRaidId;

        [Token(Token = "0x400938B")]
        [FieldOffset(Offset = "0x18")]
        public Dictionary<int, LocationSettings.Location.TransitParameters> Points;

        [Token(Token = "0x400938C")]
        [FieldOffset(Offset = "0x20")]
        public Dictionary<int, bool> CompletedQuestMetByPointId;

        [Token(Token = "0x400938D")]
        [FieldOffset(Offset = "0x28")]
        public ushort TransitionCount;

        [Token(Token = "0x400938E")]
        [FieldOffset(Offset = "0x2A")]
        public bool EventPlayer;

        [Token(Token = "0x6009E4B")]
        [Address(RVA = "0x258DB00", Offset = "0x258C500", VA = "0x18258DB00")]
        public static PendingTransitInit Copy(TransitInitEvent data)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E4B token=0x6009E4B RVA=0x258DB00");
        }

        [Token(Token = "0x6009E4C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public PendingTransitInit()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E4C token=0x6009E4C RVA=0x6C2000");
        }
    }

    [Token(Token = "0x4009381")]
    [FieldOffset(Offset = "0xB8")]
    private readonly Dictionary<int, bool> _completedQuestRequirementMetByPointId;

    [Token(Token = "0x4009382")]
    [FieldOffset(Offset = "0xC0")]
    private PendingTransitInit _pendingInit;

    [Token(Token = "0x4009383")]
    [FieldOffset(Offset = "0xC8")]
    private readonly Action _eventInitUnsubscribe;

    [Token(Token = "0x4009384")]
    [FieldOffset(Offset = "0xD0")]
    private readonly Action _eventUpdateUnsubscribe;

    [Token(Token = "0x4009385")]
    [FieldOffset(Offset = "0xD8")]
    private readonly Action _eventInteractUnsubscribe;

    [Token(Token = "0x4009386")]
    [FieldOffset(Offset = "0xE0")]
    private readonly Action _eventTimersUnsubscribe;

    [Token(Token = "0x4009387")]
    [FieldOffset(Offset = "0xE8")]
    private readonly Action _eventSizeUnsubscribe;

    [Token(Token = "0x4009388")]
    [FieldOffset(Offset = "0xF0")]
    private readonly Action _eventMessagesUnsubscribe;

    [Token(Token = "0x4009389")]
    [FieldOffset(Offset = "0xF8")]
    private byte _localTransitGroupSize;

    [Token(Token = "0x6009E37")]
    [Address(RVA = "0x258A640", Offset = "0x2589040", VA = "0x18258A640")]
    public NetworkTransitController(TransitGlobalSettings settings, LocationSettings.Location.TransitParameters[] parameters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E37 token=0x6009E37 RVA=0x258A640");
    }

    [Token(Token = "0x6009E38")]
    [Address(RVA = "0x258AC40", Offset = "0x2589640", VA = "0x18258AC40")]
    private void DisablePointsTrigger()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E38 token=0x6009E38 RVA=0x258AC40");
    }

    [Token(Token = "0x6009E39")]
    [Address(RVA = "0x258AF20", Offset = "0x2589920", VA = "0x18258AF20")]
    private static bool IsTargetPlayer(int playerId, out Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E39 token=0x6009E39 RVA=0x258AF20");
    }

    [Token(Token = "0x6009E3A")]
    [Address(RVA = "0x258B0C0", Offset = "0x2589AC0", VA = "0x18258B0C0")]
    private void Init(TransitInitEvent data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E3A token=0x6009E3A RVA=0x258B0C0");
    }

    [Token(Token = "0x6009E3B")]
    [Address(RVA = "0x258B4E0", Offset = "0x2589EE0", VA = "0x18258B4E0")]
    private static bool IsLocalTransit(int playerRaidId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E3B token=0x6009E3B RVA=0x258B4E0");
    }

    [Token(Token = "0x6009E3C")]
    [Address(RVA = "0x258B6A0", Offset = "0x258A0A0", VA = "0x18258B6A0")]
    public void ApplyPendingInit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E3C token=0x6009E3C RVA=0x258B6A0");
    }

    [Token(Token = "0x6009E3D")]
    [Address(RVA = "0x258B880", Offset = "0x258A280", VA = "0x18258B880")]
    private void ApplyInit(
        Player player,
        Dictionary<int, LocationSettings.Location.TransitParameters> points,
        Dictionary<int, bool> completedQuestMetByPointId,
        ushort transitionCount,
        bool eventPlayer
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E3D token=0x6009E3D RVA=0x258B880");
    }

    [Token(Token = "0x6009E3E")]
    [Address(RVA = "0x258BD40", Offset = "0x258A740", VA = "0x18258BD40")]
    private void Update(TransitUpdateEvent data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E3E token=0x6009E3E RVA=0x258BD40");
    }

    [Token(Token = "0x6009E3F")]
    [Address(RVA = "0x258BF50", Offset = "0x258A950", VA = "0x18258BF50", Slot = "16")]
    protected override bool HasMetCompletedQuestRequirement(TransitPoint transitPoint, Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E3F token=0x6009E3F RVA=0x258BF50");
    }

    [Token(Token = "0x6009E40")]
    [Address(RVA = "0x258C030", Offset = "0x258AA30", VA = "0x18258C030")]
    private List<TransitPoint> GetTransitPoints(Dictionary<int, LocationSettings.Location.TransitParameters> activePoints, EPlayerSide side)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E40 token=0x6009E40 RVA=0x258C030");
    }

    [Token(Token = "0x6009E41")]
    [Address(RVA = "0x258C490", Offset = "0x258AE90", VA = "0x18258C490")]
    private void Interact(TransitInteractionEvent data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E41 token=0x6009E41 RVA=0x258C490");
    }

    [Token(Token = "0x6009E42")]
    [Address(RVA = "0x258C7A0", Offset = "0x258B1A0", VA = "0x18258C7A0")]
    private void ManageAntiLeaveFlag(TransitInteractionEvent data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E42 token=0x6009E42 RVA=0x258C7A0");
    }

    [Token(Token = "0x6009E43")]
    [Address(RVA = "0x258C850", Offset = "0x258B250", VA = "0x18258C850")]
    private void CacheTransitionStatus(int pointId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E43 token=0x6009E43 RVA=0x258C850");
    }

    [Token(Token = "0x6009E44")]
    [Address(RVA = "0x258CD20", Offset = "0x258B720", VA = "0x18258CD20")]
    private void SetTransitHopPlayersCount(TarkovApplication app)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E44 token=0x6009E44 RVA=0x258CD20");
    }

    [Token(Token = "0x6009E45")]
    [Address(RVA = "0x258CD50", Offset = "0x258B750", VA = "0x18258CD50")]
    private void Size(TransitGroupSizeEvent data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E45 token=0x6009E45 RVA=0x258CD50");
    }

    [Token(Token = "0x6009E46")]
    [Address(RVA = "0x258CD80", Offset = "0x258B780", VA = "0x18258CD80", Slot = "9")]
    public override void Sizes(int pointId, Dictionary<int, byte> sizes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E46 token=0x6009E46 RVA=0x258CD80");
    }

    [Token(Token = "0x6009E47")]
    [Address(RVA = "0x258D1C0", Offset = "0x258BBC0", VA = "0x18258D1C0")]
    private void Timer(TransitGroupTimerEvent data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E47 token=0x6009E47 RVA=0x258D1C0");
    }

    [Token(Token = "0x6009E48")]
    [Address(RVA = "0x258D1F0", Offset = "0x258BBF0", VA = "0x18258D1F0", Slot = "10")]
    public override void Timers(int pointId, Dictionary<int, ushort> timers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E48 token=0x6009E48 RVA=0x258D1F0");
    }

    [Token(Token = "0x6009E49")]
    [Address(RVA = "0x258D640", Offset = "0x258C040", VA = "0x18258D640")]
    private void Message(TransitMessagesEvent data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E49 token=0x6009E49 RVA=0x258D640");
    }

    [Token(Token = "0x6009E4A")]
    [Address(RVA = "0x258D9F0", Offset = "0x258C3F0", VA = "0x18258D9F0", Slot = "12")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E4A token=0x6009E4A RVA=0x258D9F0");
    }
}
