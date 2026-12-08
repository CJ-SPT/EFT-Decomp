// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20003D9")]
public class FollowerBoarStationaryLayer : StationaryWithSuppressLayer
{
    [Token(Token = "0x20003DA")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass5_0
    {
        [Token(Token = "0x40013D5")]
        [FieldOffset(Offset = "0x10")]
        public EnemyInfo enemy;

        [Token(Token = "0x6001A96")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass5_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A96 token=0x6001A96 RVA=0x6C2000");
        }

        [Token(Token = "0x6001A97")]
        [Address(RVA = "0x10ADB30", Offset = "0x10AC530", VA = "0x1810ADB30")]
        internal Vector3 _003CCheckingWantStartSuppress_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A97 token=0x6001A97 RVA=0x10ADB30");
        }
    }

    [Token(Token = "0x40013D1")]
    [FieldOffset(Offset = "0xA0")]
    private float _nextTimeCheck;

    [Token(Token = "0x40013D2")]
    [FieldOffset(Offset = "0xA8")]
    private IBossAskingForSuppress _bossSuppresser;

    [Token(Token = "0x40013D3")]
    [FieldOffset(Offset = "0xB0")]
    private bool _boosFound;

    [Token(Token = "0x40013D4")]
    [FieldOffset(Offset = "0xB1")]
    private bool _isSubs;

    [Token(Token = "0x6001A8B")]
    [Address(RVA = "0x10AC7D0", Offset = "0x10AB1D0", VA = "0x1810AC7D0")]
    public FollowerBoarStationaryLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A8B token=0x6001A8B RVA=0x10AC7D0");
    }

    [Token(Token = "0x6001A8C")]
    [Address(RVA = "0x10AC890", Offset = "0x10AB290", VA = "0x1810AC890")]
    private void CheckingWantStartSuppress()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A8C token=0x6001A8C RVA=0x10AC890");
    }

    [Token(Token = "0x6001A8D")]
    [Address(RVA = "0x10ACDA0", Offset = "0x10AB7A0", VA = "0x1810ACDA0", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A8D token=0x6001A8D RVA=0x10ACDA0");
    }

    [Token(Token = "0x6001A8E")]
    [Address(RVA = "0x10AD070", Offset = "0x10ABA70", VA = "0x1810AD070", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A8E token=0x6001A8E RVA=0x10AD070");
    }

    [Token(Token = "0x6001A8F")]
    [Address(RVA = "0x10AD0B0", Offset = "0x10ABAB0", VA = "0x1810AD0B0", Slot = "10")]
    protected override void OnActivate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A8F token=0x6001A8F RVA=0x10AD0B0");
    }

    [Token(Token = "0x6001A90")]
    [Address(RVA = "0x10AD320", Offset = "0x10ABD20", VA = "0x1810AD320", Slot = "13")]
    protected override void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A90 token=0x6001A90 RVA=0x10AD320");
    }

    [Token(Token = "0x6001A91")]
    [Address(RVA = "0x10AD360", Offset = "0x10ABD60", VA = "0x1810AD360", Slot = "56")]
    protected override AICoreActionEnd EndSuppressStationary()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A91 token=0x6001A91 RVA=0x10AD360");
    }

    [Token(Token = "0x6001A92")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "29")]
    protected override AICoreActionEnd EndRunToEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A92 token=0x6001A92 RVA=0xF21D40");
    }

    [Token(Token = "0x6001A93")]
    [Address(RVA = "0x10AD740", Offset = "0x10AC140", VA = "0x1810AD740")]
    private void OnBossFinded(IBossToFollow obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A93 token=0x6001A93 RVA=0x10AD740");
    }

    [Token(Token = "0x6001A94")]
    [Address(RVA = "0x10ADA10", Offset = "0x10AC410", VA = "0x1810ADA10")]
    private bool BossWannaSuppress()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A94 token=0x6001A94 RVA=0x10ADA10");
    }

    [Token(Token = "0x6001A95")]
    [Address(RVA = "0x10ADA70", Offset = "0x10AC470", VA = "0x1810ADA70", Slot = "14")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A95 token=0x6001A95 RVA=0x10ADA70");
    }
}
