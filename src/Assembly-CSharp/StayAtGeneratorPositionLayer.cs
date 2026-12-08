// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20003E8")]
public class StayAtGeneratorPositionLayer : PatrolStayAtPositionLayer
{
    [Token(Token = "0x4001425")]
    [FieldOffset(Offset = "0xD0")]
    private float _lastResetCoverTime;

    [Token(Token = "0x4001426")]
    [FieldOffset(Offset = "0xD4")]
    private readonly float _usingLayerDelay;

    [Token(Token = "0x4001427")]
    [FieldOffset(Offset = "0xD8")]
    private float _firstTimeShallUse;

    [Token(Token = "0x4001428")]
    private const float RESET_COVER_TIMEOUT = 5f;

    [Token(Token = "0x6001B11")]
    [Address(RVA = "0x123DB20", Offset = "0x123C520", VA = "0x18123DB20")]
    public StayAtGeneratorPositionLayer(
        BotOwner bot,
        int priority,
        bool tryFinGreenFirst,
        CoverLevel minGreenPointCoverLevel = CoverLevel.Lay,
        bool usePeriodForceReched = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B11 token=0x6001B11 RVA=0x123DB20");
    }

    [Token(Token = "0x6001B12")]
    [Address(RVA = "0x123DBE0", Offset = "0x123C5E0", VA = "0x18123DBE0", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B12 token=0x6001B12 RVA=0x123DBE0");
    }

    [Token(Token = "0x6001B13")]
    [Address(RVA = "0x123E100", Offset = "0x123CB00", VA = "0x18123E100", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B13 token=0x6001B13 RVA=0x123E100");
    }

    [Token(Token = "0x6001B14")]
    [Address(RVA = "0x123E3D0", Offset = "0x123CDD0", VA = "0x18123E3D0", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B14 token=0x6001B14 RVA=0x123E3D0");
    }

    [Token(Token = "0x6001B15")]
    [Address(RVA = "0x123E410", Offset = "0x123CE10", VA = "0x18123E410", Slot = "10")]
    protected override void OnActivate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B15 token=0x6001B15 RVA=0x123E410");
    }

    [Token(Token = "0x6001B16")]
    [Address(RVA = "0x123E540", Offset = "0x123CF40", VA = "0x18123E540")]
    private bool ActivationDelayPassed(bool shallUse)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B16 token=0x6001B16 RVA=0x123E540");
    }

    [Token(Token = "0x6001B17")]
    [Address(RVA = "0x123E610", Offset = "0x123D010", VA = "0x18123E610")]
    private static bool IsNear(Vector3 left, Vector3 right, int radius)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B17 token=0x6001B17 RVA=0x123E610");
    }
}
