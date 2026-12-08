// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000330")]
public class BotHalloweenWithZombiesGameEvent : BotData
{
    [Token(Token = "0x400108D")]
    [FieldOffset(Offset = "0x18")]
    private float _holdPeriod;

    [Token(Token = "0x400108E")]
    [FieldOffset(Offset = "0x1C")]
    private float _nextChangePositionTime;

    [Token(Token = "0x400108F")]
    [FieldOffset(Offset = "0x20")]
    private Vector3 _findPointCenterPosition;

    [Token(Token = "0x4001090")]
    [FieldOffset(Offset = "0x30")]
    private IBotOwner _cachedLeader;

    [Token(Token = "0x4001091")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private Action<Vector3, float, BotHalloweenEventPursuit> m_OnCallAction;

    [Token(Token = "0x4001092")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private Action<IPlayer> m_OnReportSeenEnemy;

    [Token(Token = "0x170004B7")]
    public float HoldPeriod
    {
        [Token(Token = "0x6001477")]
        [Address(RVA = "0x8CE650", Offset = "0x8CD050", VA = "0x1808CE650")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001477 token=0x6001477 RVA=0x8CE650"); }
    }

    [Token(Token = "0x170004B8")]
    public Vector3 FindPointCenterPosition
    {
        [Token(Token = "0x6001478")]
        [Address(RVA = "0x8CE670", Offset = "0x8CD070", VA = "0x1808CE670")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001478 token=0x6001478 RVA=0x8CE670"); }
    }

    [Token(Token = "0x14000030")]
    public event Action<Vector3, float, BotHalloweenEventPursuit> OnCallAction
    {
        [Token(Token = "0x6001479")]
        [Address(RVA = "0x8CE7A0", Offset = "0x8CD1A0", VA = "0x1808CE7A0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001479 token=0x6001479 RVA=0x8CE7A0"); }
        [Token(Token = "0x600147A")]
        [Address(RVA = "0x8CE8B0", Offset = "0x8CD2B0", VA = "0x1808CE8B0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600147A token=0x600147A RVA=0x8CE8B0"); }
    }

    [Token(Token = "0x14000031")]
    public event Action<IPlayer> OnReportSeenEnemy
    {
        [Token(Token = "0x600147B")]
        [Address(RVA = "0x8CE9C0", Offset = "0x8CD3C0", VA = "0x1808CE9C0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600147B token=0x600147B RVA=0x8CE9C0"); }
        [Token(Token = "0x600147C")]
        [Address(RVA = "0x8CEAD0", Offset = "0x8CD4D0", VA = "0x1808CEAD0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600147C token=0x600147C RVA=0x8CEAD0"); }
    }

    [Token(Token = "0x600147D")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public BotHalloweenWithZombiesGameEvent(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600147D token=0x600147D RVA=0x700780");
    }

    [Token(Token = "0x600147E")]
    [Address(RVA = "0x8CEBE0", Offset = "0x8CD5E0", VA = "0x1808CEBE0")]
    private IBotOwner GetLeader()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600147E token=0x600147E RVA=0x8CEBE0");
    }

    [Token(Token = "0x600147F")]
    [Address(RVA = "0x8CEE10", Offset = "0x8CD810", VA = "0x1808CEE10")]
    public void ReportSeenEnemy(IPlayer target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600147F token=0x600147F RVA=0x8CEE10");
    }

    [Token(Token = "0x6001480")]
    [Address(RVA = "0x8CEE30", Offset = "0x8CD830", VA = "0x1808CEE30")]
    public void Call(Vector3 positionToCheck, float callRadiusSqr, BotHalloweenEventPursuit pursuit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001480 token=0x6001480 RVA=0x8CEE30");
    }

    [Token(Token = "0x6001481")]
    [Address(RVA = "0x8CEE70", Offset = "0x8CD870", VA = "0x1808CEE70")]
    public void TryRecalcPatrolParams()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001481 token=0x6001481 RVA=0x8CEE70");
    }
}
