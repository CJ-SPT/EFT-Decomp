// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000429")]
internal class LeaveMapLayer : BaseLogicLayer
{
    [Token(Token = "0x400156A")]
    private const float DIST_NOT_TO_LEAVE = 50f;

    [Token(Token = "0x400156B")]
    [FieldOffset(Offset = "0x90")]
    private float _nextClosestDist;

    [Token(Token = "0x400156C")]
    [FieldOffset(Offset = "0x94")]
    [CompilerGenerated]
    private float ClosestPlayerDist__BackingField;

    [Token(Token = "0x17000567")]
    private float ClosestPlayerDist
    {
        [Token(Token = "0x6001DCF")]
        [Address(RVA = "0x884CB0", Offset = "0x8836B0", VA = "0x180884CB0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001DCF nativeRVA=0x884CB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ClosestPlayerDist__BackingField;
        }
        [Token(Token = "0x6001DD0")]
        [Address(RVA = "0x1571390", Offset = "0x156FD90", VA = "0x181571390")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06001DD0 nativeRVA=0x1571390.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ClosestPlayerDist__BackingField = value;
        }
    }

    [Token(Token = "0x6001DD1")]
    [Address(RVA = "0xF206C0", Offset = "0xF1F0C0", VA = "0x180F206C0")]
    public LeaveMapLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DD1 token=0x6001DD1 RVA=0xF206C0");
    }

    [Token(Token = "0x6001DD2")]
    [Address(RVA = "0x15713A0", Offset = "0x156FDA0", VA = "0x1815713A0", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DD2 token=0x6001DD2 RVA=0x15713A0");
    }

    [Token(Token = "0x6001DD3")]
    [Address(RVA = "0x1571470", Offset = "0x156FE70", VA = "0x181571470", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DD3 token=0x6001DD3 RVA=0x1571470");
    }

    [Token(Token = "0x6001DD4")]
    [Address(RVA = "0x15714D0", Offset = "0x156FED0", VA = "0x1815714D0", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DD4 token=0x6001DD4 RVA=0x15714D0");
    }

    [Token(Token = "0x6001DD5")]
    [Address(RVA = "0x1571510", Offset = "0x156FF10", VA = "0x181571510", Slot = "13")]
    protected override void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DD5 token=0x6001DD5 RVA=0x1571510");
    }

    [Token(Token = "0x6001DD6")]
    [Address(RVA = "0x1571CF0", Offset = "0x15706F0", VA = "0x181571CF0", Slot = "60")]
    protected override AICoreActionEnd EndLeaveMap()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DD6 token=0x6001DD6 RVA=0x1571CF0");
    }

    [Token(Token = "0x6001DD7")]
    [Address(RVA = "0x1571DC0", Offset = "0x15707C0", VA = "0x181571DC0", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DD7 token=0x6001DD7 RVA=0x1571DC0");
    }
}
