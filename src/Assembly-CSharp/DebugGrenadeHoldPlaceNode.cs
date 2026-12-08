// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20001DF")]
public class DebugGrenadeHoldPlaceNode : BaseNode<CoreActionResultParams>
{
    [Token(Token = "0x4000930")]
    private const float ThrowPeriodSecAfterThrow = 5f;

    [Token(Token = "0x4000931")]
    private const float ThrowPeriodSec = 1f;

    [Token(Token = "0x4000932")]
    private const float CheatVisionSDist = 10000f;

    [Token(Token = "0x4000933")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Color ThrowArrowColor;

    [Token(Token = "0x4000934")]
    private const float ThrowArrowDrawDuration = 4f;

    [Token(Token = "0x4000935")]
    private const float ThrowArrowHeadFraction = 0.22f;

    [Token(Token = "0x4000936")]
    private const float ThrowArrowHeadWidth = 0.18f;

    [Token(Token = "0x4000937")]
    [FieldOffset(Offset = "0x10")]
    private static readonly AIGreandeAng[] AngleCycle;

    [Token(Token = "0x4000938")]
    [FieldOffset(Offset = "0x18")]
    private readonly AIPeriodAction _ensureEnemies;

    [Token(Token = "0x4000939")]
    [FieldOffset(Offset = "0x20")]
    private int _angleIndex;

    [Token(Token = "0x400093A")]
    [FieldOffset(Offset = "0x24")]
    private float _nextThrowTime;

    [Token(Token = "0x6000ACD")]
    [Address(RVA = "0x1E6A5E0", Offset = "0x1E68FE0", VA = "0x181E6A5E0")]
    public DebugGrenadeHoldPlaceNode(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000ACD token=0x6000ACD RVA=0x1E6A5E0");
    }

    [Token(Token = "0x6000ACE")]
    [Address(RVA = "0x1E6A790", Offset = "0x1E69190", VA = "0x181E6A790", Slot = "7")]
    public override void UpdateNodeByBrain(CoreActionResultParams data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000ACE token=0x6000ACE RVA=0x1E6A790");
    }

    [Token(Token = "0x6000ACF")]
    [Address(RVA = "0x1E6AD00", Offset = "0x1E69700", VA = "0x181E6AD00")]
    private static void DrawOrangeThrowArrow(AIGreanageThrowData d)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000ACF token=0x6000ACF RVA=0x1E6AD00");
    }

    [Token(Token = "0x6000AD0")]
    [Address(RVA = "0x1E6B690", Offset = "0x1E6A090", VA = "0x181E6B690")]
    private Vector3? GetTargetPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AD0 token=0x6000AD0 RVA=0x1E6B690");
    }

    [Token(Token = "0x6000AD1")]
    [Address(RVA = "0x1E6BCB0", Offset = "0x1E6A6B0", VA = "0x181E6BCB0")]
    private void CheatReportNearbyEnemies()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AD1 token=0x6000AD1 RVA=0x1E6BCB0");
    }

    [Token(Token = "0x6000AD2")]
    [Address(RVA = "0x1E6C0D0", Offset = "0x1E6AAD0", VA = "0x181E6C0D0")]
    static DebugGrenadeHoldPlaceNode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AD2 token=0x6000AD2 RVA=0x1E6C0D0");
    }
}
