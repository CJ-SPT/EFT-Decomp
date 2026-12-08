// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20002D9")]
public class BossDecider : ABossLogic
{
    [Serializable]
    [Token(Token = "0x20002DA")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4000EC2")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4000EC3")]
        [FieldOffset(Offset = "0x8")]
        public static Func<IBotOwner, bool> _003C_003E9__11_0;

        [Token(Token = "0x4000EC4")]
        [FieldOffset(Offset = "0x10")]
        public static Func<BotGroupEnemyInfo, float> _003C_003E9__14_0;

        [Token(Token = "0x4000EC5")]
        [FieldOffset(Offset = "0x18")]
        public static Func<PlaceForCheck, bool> _003C_003E9__14_1;

        [Token(Token = "0x4000EC6")]
        [FieldOffset(Offset = "0x20")]
        public static Func<PlaceForCheck, float> _003C_003E9__14_2;

        [Token(Token = "0x600112C")]
        [Address(RVA = "0x24544E0", Offset = "0x2452EE0", VA = "0x1824544E0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600112C token=0x600112C RVA=0x24544E0");
        }

        [Token(Token = "0x600112D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600112D token=0x600112D RVA=0x6C2000");
        }

        [Token(Token = "0x600112E")]
        [Address(RVA = "0x2454580", Offset = "0x2452F80", VA = "0x182454580")]
        internal bool _003CSendToAttackFollowers_003Eb__11_0(IBotOwner x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600112E token=0x600112E RVA=0x2454580");
        }

        [Token(Token = "0x600112F")]
        [Address(RVA = "0x1E92310", Offset = "0x1E90D10", VA = "0x181E92310")]
        internal float _003CGetPlacesForCheck_003Eb__14_0(BotGroupEnemyInfo x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600112F token=0x600112F RVA=0x1E92310");
        }

        [Token(Token = "0x6001130")]
        [Address(RVA = "0x7E42A0", Offset = "0x7E2CA0", VA = "0x1807E42A0")]
        internal bool _003CGetPlacesForCheck_003Eb__14_1(PlaceForCheck x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001130 token=0x6001130 RVA=0x7E42A0");
        }

        [Token(Token = "0x6001131")]
        [Address(RVA = "0x1E92310", Offset = "0x1E90D10", VA = "0x181E92310")]
        internal float _003CGetPlacesForCheck_003Eb__14_2(PlaceForCheck x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001131 token=0x6001131 RVA=0x1E92310");
        }
    }

    [Token(Token = "0x4000EBD")]
    [FieldOffset(Offset = "0x20")]
    private float _nextSendToSearch;

    [Token(Token = "0x4000EBE")]
    [FieldOffset(Offset = "0x24")]
    private float _logicUpdate;

    [Token(Token = "0x4000EBF")]
    [FieldOffset(Offset = "0x28")]
    private bool _canSendAttack;

    [Token(Token = "0x4000EC0")]
    [FieldOffset(Offset = "0x2C")]
    private int RemainCheckcers;

    [Token(Token = "0x4000EC1")]
    [FieldOffset(Offset = "0x30")]
    private int _killedFollowers;

    [Token(Token = "0x6001120")]
    [Address(RVA = "0x75E710", Offset = "0x75D110", VA = "0x18075E710")]
    public BossDecider(BotOwner owner, BotBoss bossLogic)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001120 token=0x6001120 RVA=0x75E710");
    }

    [Token(Token = "0x6001121")]
    [Address(RVA = "0x73DD90", Offset = "0x73C790", VA = "0x18073DD90", Slot = "4")]
    public override void SetPatrolMode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001121 token=0x6001121 RVA=0x73DD90");
    }

    [Token(Token = "0x6001122")]
    [Address(RVA = "0x2452A10", Offset = "0x2451410", VA = "0x182452A10", Slot = "5")]
    public override void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001122 token=0x6001122 RVA=0x2452A10");
    }

    [Token(Token = "0x6001123")]
    [Address(RVA = "0x2452AC0", Offset = "0x24514C0", VA = "0x182452AC0", Slot = "6")]
    public override void BossLogicUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001123 token=0x6001123 RVA=0x2452AC0");
    }

    [Token(Token = "0x6001124")]
    [Address(RVA = "0x2452EB0", Offset = "0x24518B0", VA = "0x182452EB0")]
    private void OnFollowerStatusChange(IBotOwner arg1, FollowerStatusChange status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001124 token=0x6001124 RVA=0x2452EB0");
    }

    [Token(Token = "0x6001125")]
    [Address(RVA = "0x24530D0", Offset = "0x2451AD0", VA = "0x1824530D0")]
    private bool IsAllInCovers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001125 token=0x6001125 RVA=0x24530D0");
    }

    [Token(Token = "0x6001126")]
    [Address(RVA = "0x2453270", Offset = "0x2451C70", VA = "0x182453270")]
    private void SendToAttackFollowers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001126 token=0x6001126 RVA=0x2453270");
    }

    [Token(Token = "0x6001127")]
    [Address(RVA = "0x2453AE0", Offset = "0x24524E0", VA = "0x182453AE0")]
    private void FollowComplete()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001127 token=0x6001127 RVA=0x2453AE0");
    }

    [Token(Token = "0x6001128")]
    [Address(RVA = "0x2453AF0", Offset = "0x24524F0", VA = "0x182453AF0")]
    private void Check()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001128 token=0x6001128 RVA=0x2453AF0");
    }

    [Token(Token = "0x6001129")]
    [Address(RVA = "0x2453B90", Offset = "0x2452590", VA = "0x182453B90")]
    private List<Vector3> GetPlacesForCheck(int needElements)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001129 token=0x6001129 RVA=0x2453B90");
    }

    [Token(Token = "0x600112A")]
    [Address(RVA = "0x2454430", Offset = "0x2452E30", VA = "0x182454430", Slot = "8")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600112A token=0x600112A RVA=0x2454430");
    }

    [Token(Token = "0x600112B")]
    [Address(RVA = "0x2453AE0", Offset = "0x24524E0", VA = "0x182453AE0")]
    private void DisposeComplete()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600112B token=0x600112B RVA=0x2453AE0");
    }
}
