// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000421")]
public class FollowerKolontaySecurityPatrol : BaseLogicLayer
{
    [Token(Token = "0x2000422")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass14_0
    {
        [Token(Token = "0x4001558")]
        [FieldOffset(Offset = "0x10")]
        public FollowerKolontaySecurityPatrol _003C_003E4__this;

        [Token(Token = "0x4001559")]
        [FieldOffset(Offset = "0x18")]
        public Vector3? otherTrg;

        [Token(Token = "0x6001D9B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass14_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D9B token=0x6001D9B RVA=0x6C2000");
        }

        [Token(Token = "0x6001D9C")]
        [Address(RVA = "0x156D5E0", Offset = "0x156BFE0", VA = "0x18156D5E0")]
        internal bool _003CRecheckCoverAtMiddle_003Eb__0(GroupPoint point)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D9C token=0x6001D9C RVA=0x156D5E0");
        }
    }

    [Token(Token = "0x4001550")]
    [FieldOffset(Offset = "0x90")]
    private readonly bool _secutiry;

    [Token(Token = "0x4001551")]
    [FieldOffset(Offset = "0x94")]
    private Vector3 _offset;

    [Token(Token = "0x4001552")]
    [FieldOffset(Offset = "0xA0")]
    private readonly BossFinder<BossKolontay> _boss;

    [Token(Token = "0x4001553")]
    [FieldOffset(Offset = "0xA8")]
    private PatrolPointContainer _bossPatrolPoint;

    [Token(Token = "0x4001554")]
    [FieldOffset(Offset = "0xB0")]
    private CustomNavigationPoint _coverInMiddle;

    [Token(Token = "0x4001555")]
    [FieldOffset(Offset = "0xB8")]
    private float _nextCheckCoverInMiddle;

    [Token(Token = "0x4001556")]
    [FieldOffset(Offset = "0xBC")]
    private float _offsetDist;

    [Token(Token = "0x4001557")]
    [FieldOffset(Offset = "0xC0")]
    private float SDIST_OFFSET;

    [Token(Token = "0x6001D8E")]
    [Address(RVA = "0x156BB70", Offset = "0x156A570", VA = "0x18156BB70")]
    public FollowerKolontaySecurityPatrol(BotOwner bot, int priority, bool secutiry)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D8E token=0x6001D8E RVA=0x156BB70");
    }

    [Token(Token = "0x6001D8F")]
    [Address(RVA = "0x156BD40", Offset = "0x156A740", VA = "0x18156BD40", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D8F token=0x6001D8F RVA=0x156BD40");
    }

    [Token(Token = "0x6001D90")]
    [Address(RVA = "0x156BE70", Offset = "0x156A870", VA = "0x18156BE70", Slot = "114")]
    public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D90 token=0x6001D90 RVA=0x156BE70");
    }

    [Token(Token = "0x6001D91")]
    [Address(RVA = "0x10A76E0", Offset = "0x10A60E0", VA = "0x1810A76E0", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D91 token=0x6001D91 RVA=0x10A76E0");
    }

    [Token(Token = "0x6001D92")]
    [Address(RVA = "0x156C130", Offset = "0x156AB30", VA = "0x18156C130", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D92 token=0x6001D92 RVA=0x156C130");
    }

    [Token(Token = "0x6001D93")]
    [Address(RVA = "0x156C170", Offset = "0x156AB70", VA = "0x18156C170", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D93 token=0x6001D93 RVA=0x156C170");
    }

    [Token(Token = "0x6001D94")]
    [Address(RVA = "0x156C340", Offset = "0x156AD40", VA = "0x18156C340")]
    protected void RecheckCoverAtMiddle(PatrolPointContainer obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D94 token=0x6001D94 RVA=0x156C340");
    }

    [Token(Token = "0x6001D95")]
    [Address(RVA = "0x156CB90", Offset = "0x156B590", VA = "0x18156CB90")]
    protected CoverSearchData RecheckCoverData(PatrolPointContainer obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D95 token=0x6001D95 RVA=0x156CB90");
    }

    [Token(Token = "0x6001D96")]
    [Address(RVA = "0x156CE80", Offset = "0x156B880", VA = "0x18156CE80")]
    private void OnFinded()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D96 token=0x6001D96 RVA=0x156CE80");
    }

    [Token(Token = "0x6001D97")]
    [Address(RVA = "0x156D180", Offset = "0x156BB80", VA = "0x18156D180")]
    private void OnBossPatrolChanged(PatrolPointContainer obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D97 token=0x6001D97 RVA=0x156D180");
    }

    [Token(Token = "0x6001D98")]
    [Address(RVA = "0x156D1E0", Offset = "0x156BBE0", VA = "0x18156D1E0")]
    private Vector3 CenterFindCoverPos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D98 token=0x6001D98 RVA=0x156D1E0");
    }

    [Token(Token = "0x6001D99")]
    [Address(RVA = "0x156D3D0", Offset = "0x156BDD0", VA = "0x18156D3D0", Slot = "14")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D99 token=0x6001D99 RVA=0x156D3D0");
    }

    [Token(Token = "0x6001D9A")]
    [Address(RVA = "0x156D580", Offset = "0x156BF80", VA = "0x18156D580")]
    [CompilerGenerated]
    private void _003COnFinded_003Eb__16_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D9A token=0x6001D9A RVA=0x156D580");
    }
}
