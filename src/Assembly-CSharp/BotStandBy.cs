// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000369")]
public class BotStandBy : BotData
{
    [Token(Token = "0x40011DF")]
    [FieldOffset(Offset = "0x18")]
    private float DIST_TO_SLEEP;

    [Token(Token = "0x40011E0")]
    [FieldOffset(Offset = "0x1C")]
    private float DIST_TO_ACTIVATE;

    [Token(Token = "0x40011E1")]
    [FieldOffset(Offset = "0x20")]
    private readonly float MIN_TIME_AFTER_HIT;

    [Token(Token = "0x40011E2")]
    [FieldOffset(Offset = "0x24")]
    private float _nextCheckTime;

    [Token(Token = "0x40011E3")]
    [FieldOffset(Offset = "0x28")]
    private float _nextTimePosibleGoTo;

    [Token(Token = "0x40011E4")]
    [FieldOffset(Offset = "0x2C")]
    private BotStandByType standByType;

    [Token(Token = "0x40011E5")]
    [FieldOffset(Offset = "0x30")]
    private Vector3? _curPoint;

    [Token(Token = "0x40011E6")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private bool CanDoStandBy__BackingField;

    [Token(Token = "0x170004FA")]
    public BotStandByType StandByType
    {
        [Token(Token = "0x600166A")]
        [Address(RVA = "0x871A50", Offset = "0x870450", VA = "0x180871A50")]
        get
        {
            // Reimplemented token=0x0600166A nativeRVA=0x871A50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.standByType;
        }
        [Token(Token = "0x600166B")]
        [Address(RVA = "0xC1D9A0", Offset = "0xC1C3A0", VA = "0x180C1D9A0")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600166B token=0x600166B RVA=0xC1D9A0"); }
    }

    [Token(Token = "0x170004FB")]
    public bool CanDoStandBy
    {
        [Token(Token = "0x600166C")]
        [Address(RVA = "0x756830", Offset = "0x755230", VA = "0x180756830")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600166C nativeRVA=0x756830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CanDoStandBy__BackingField;
        }
        [Token(Token = "0x600166D")]
        [Address(RVA = "0x756840", Offset = "0x755240", VA = "0x180756840")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600166D nativeRVA=0x756840.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CanDoStandBy__BackingField = value;
        }
    }

    [Token(Token = "0x600166E")]
    [Address(RVA = "0xC1D9F0", Offset = "0xC1C3F0", VA = "0x180C1D9F0")]
    public BotStandBy(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600166E token=0x600166E RVA=0xC1D9F0");
    }

    [Token(Token = "0x600166F")]
    [Address(RVA = "0xC1DA60", Offset = "0xC1C460", VA = "0x180C1DA60")]
    public void InitPoints(float distToActivate, float distToSleep)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600166F token=0x600166F RVA=0xC1DA60");
    }

    [Token(Token = "0x6001670")]
    [Address(RVA = "0xC1DB10", Offset = "0xC1C510", VA = "0x180C1DB10")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001670 token=0x6001670 RVA=0xC1DB10");
    }

    [Token(Token = "0x6001671")]
    [Address(RVA = "0xC1E320", Offset = "0xC1CD20", VA = "0x180C1E320")]
    public void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001671 token=0x6001671 RVA=0xC1E320");
    }

    [Token(Token = "0x6001672")]
    [Address(RVA = "0xC1E3A0", Offset = "0xC1CDA0", VA = "0x180C1E3A0")]
    public void UpdateNode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001672 token=0x6001672 RVA=0xC1E3A0");
    }

    [Token(Token = "0x6001673")]
    [Address(RVA = "0xC1E890", Offset = "0xC1D290", VA = "0x180C1E890")]
    public void GetHit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001673 token=0x6001673 RVA=0xC1E890");
    }

    [Token(Token = "0x6001674")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void DebugActivate(bool val)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001674 token=0x6001674 RVA=0x6C2000");
    }

    [Token(Token = "0x6001675")]
    [Address(RVA = "0xC1E8F0", Offset = "0xC1D2F0", VA = "0x180C1E8F0")]
    public string DistancesInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001675 token=0x6001675 RVA=0xC1E8F0");
    }

    [Token(Token = "0x6001676")]
    [Address(RVA = "0xC1EA20", Offset = "0xC1D420", VA = "0x180C1EA20")]
    private void Pause()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001676 token=0x6001676 RVA=0xC1EA20");
    }

    [Token(Token = "0x6001677")]
    [Address(RVA = "0xC1EAD0", Offset = "0xC1D4D0", VA = "0x180C1EAD0")]
    private void DoStay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001677 token=0x6001677 RVA=0xC1EAD0");
    }
}
